using System;
using System.IO;
using UnityEngine;
using Casinha.Core;
using Casinha.World;
using Casinha.Audio;
using Casinha.Persistence;
using Casinha.Platform;
using Casinha.Interaction;
using static UnityEngine.Mathf;

namespace Casinha.UI
{
    /// <summary>
    /// Composition Root enxuto do jogo (substitui a God-Class monolítica partial class Jogo).
    /// </summary>
    public sealed class CasinhaApp : MonoBehaviour
    {
        public static CasinhaApp Instance { get; private set; }
        public static bool SuppressAutoBootstrap { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            if (SuppressAutoBootstrap || Instance != null)
                return;
            new GameObject("Casinha").AddComponent<CasinhaApp>();
        }

        public GameSession Session { get; private set; }
        public UserPreferences Preferences { get; private set; }
        public SaveRepository Saves { get; private set; }
        public WorldSceneRenderer WorldRenderer { get; private set; }
        public SoundscapeController Sound { get; private set; }
        public BuildEditorController Editor { get; private set; }
        public ExplorationController Exploration { get; private set; }
        public ThumbnailRenderer Thumbnails { get; private set; }
        public LegacyHudController Hud { get; private set; }
        public Camera MainCamera { get; private set; }
        public Light SunLight { get; private set; }

        public bool SuppressCursorLock { get; set; }
        public bool DisableFileSaves { get; set; }

        void Awake()
        {
            Instance = this;
            Initialize(Application.persistentDataPath);
        }

        public void Initialize(string saveRootFolder)
        {
            if (Session != null)
                return;

            foreach (var c in FindObjectsByType<Camera>(FindObjectsSortMode.None))
                c.enabled = false;
            foreach (var al in FindObjectsByType<AudioListener>(FindObjectsSortMode.None))
                al.enabled = false;
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None))
                l.enabled = false;

            Physics.queriesHitBackfaces = true;

            MainCamera = new GameObject("Olhar").AddComponent<Camera>();
            MainCamera.nearClipPlane = 0.035f;
            MainCamera.farClipPlane = 140f;
            MainCamera.clearFlags = CameraClearFlags.Skybox;
            var skyShader = Resources.Load<Shader>("Ceu");
            if (skyShader)
                RenderSettings.skybox = new Material(skyShader);
            MainCamera.backgroundColor = new Color(0.48f, 0.79f, 0.91f);
            MainCamera.gameObject.AddComponent<AudioListener>();

            SunLight = new GameObject("Sol").AddComponent<Light>();
            SunLight.type = LightType.Directional;
            SunLight.intensity = 1.18f;
            SunLight.color = new Color(1f, 0.935f, 0.82f);
            SunLight.shadows = LightShadows.Soft;
            SunLight.shadowStrength = 0.87f;
            SunLight.shadowBias = 0.22f;
            SunLight.shadowNormalBias = 0.24f;
            RenderSettings.sun = SunLight;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.97f, 0.88f, 0.73f);
            RenderSettings.fogStartDistance = 16f;
            RenderSettings.fogEndDistance = 66f;

            var barroShader = Resources.Load<Shader>("Barro");
            var barroMat = new Material(barroShader ? barroShader : Shader.Find("Universal Render Pipeline/Lit"));

            Session = new GameSession { Slot = PlayerPrefs.GetInt("slot", 0) };
            Preferences = new UserPreferences();
            Preferences.Load();

            Saves = new SaveRepository(saveRootFolder);
            WorldRenderer = new WorldSceneRenderer(barroMat);
            Sound = new SoundscapeController(gameObject)
            {
                MusicVolume = Preferences.MusicVolume,
                AmbientVolume = Preferences.AmbientVolume,
                EffectsVolume = Preferences.EffectsVolume,
                UiVolume = Preferences.UiVolume
            };

            Editor = new BuildEditorController(Session, WorldRenderer, Sound, Preferences, MainCamera);
            Exploration = new ExplorationController(Session, WorldRenderer, Sound, Preferences, MainCamera, this, Path.Combine(saveRootFolder, "Fotos"));
            Thumbnails = new ThumbnailRenderer(WorldRenderer, MainCamera);
            Hud = new LegacyHudController(Session, Editor, Exploration, WorldRenderer, Sound, Saves, Preferences, Thumbnails,
                OpenHouse, SaveHouse, LoadHouse, ApplyLights);

            Sound.RefreshTracks(Session);
            Application.targetFrameRate = 60;
        }

        public void OpenHouse(Casa house)
        {
            Session.ActiveCasa = house;
            Session.InMenu = false;
            Session.Lot = house.scene;
            Session.Mode = InteractionMode.Edit;
            Session.Level = 0;
            Session.Cutaway = false;
            Session.Paused = false;
            Session.Dirty = false;
            Session.SelectedPiece = null;
            Session.History.Clear();
            Hud.ResetUiState();
            Editor.ResetTool();

            WorldRenderer.ClearAllPieces();
            WorldRenderer.RebuildTerrain(house, true);
            Session.ShowGrid = false;
            WorldRenderer.RebuildGrid(Session.GridStep, 0f, false);
            Editor.ViewStreet();
            Session.NotifyUntil = 0f;
            if (house.pieces.Count == 0)
                Editor.ResetToEmptyLotView();

            WorldRenderer.Sync(Session);
            Exploration.SpawnAvatar();
            ApplyLights();
            Editor.ApplyCamera();
            Sound.RefreshTracks(Session);
        }

        public void ApplyLights()
        {
            if (!SunLight)
                return;
            SunLight.transform.rotation = Quaternion.Euler(Preferences.SunElevation, 34f, 0f);
            SunLight.color = Color.Lerp(new Color(1f, 0.78f, 0.53f), new Color(1f, 0.975f, 0.91f), InverseLerp(15f, 65f, Preferences.SunElevation));
        }

        public void SaveHouse(bool auto = false)
        {
            if (DisableFileSaves)
                return;
            try
            {
                Saves.SaveSlot(Session.Slot, Session.ActiveCasa, auto);
                Session.Dirty = false;
                PlayerPrefs.SetInt("slot", Session.Slot);
                PlayerPrefs.Save();
                Session.Notify(auto ? "Salvo automaticamente" : "Casa salva");
                Sound.PlayTap(3);
            }
            catch (Exception e)
            {
                Session.Notify("Falha ao salvar. Verifique o espaço livre.");
                Debug.LogWarning(e.Message);
                Session.AutosaveAt = Time.unscaledTime + 30f;
            }
        }

        public void LoadHouse(bool manualOnly = false)
        {
            if (Saves.TryLoadSlot(Session.Slot, manualOnly, out var casa, out bool recovered))
            {
                OpenHouse(casa);
                Session.Notify(recovered ? "Cópia recuperada" : casa.title);
                return;
            }
            Session.Notify("Nenhuma casa válida neste espaço");
        }

        void Update()
        {
            if (Session == null)
                return;

            Sound.Tick(Session, Exploration.Actor ? Exploration.Actor.transform : null);
            if (Session.InMenu || Hud.RebindingIndex >= 0)
                return;

            if (Session.Dirty && Time.unscaledTime > Session.AutosaveAt && !Session.IsPlacing)
                SaveHouse(true);

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (Session.Mode == InteractionMode.Photo)
                    Exploration.SetMode(Exploration.PriorMode, Editor, SuppressCursorLock);
                else if (Session.IsPickEntryMode || Session.IsTerrainTool || Session.IsPlacing || Hud.ActiveCategory >= 0 || !string.IsNullOrEmpty(Session.PendingLinkParentId))
                {
                    Editor.ResetTool();
                    Hud.CloseCatalogAndSearch();
                }
                else if (Session.Mode != InteractionMode.Edit)
                    Exploration.SetMode(InteractionMode.Edit, Editor, SuppressCursorLock);
                else if (Session.SelectedPiece != null)
                    Editor.Select(null);
                else
                {
                    Session.Paused = !Session.Paused;
                    if (!Session.Paused)
                        Hud.ResetUiState();
                    Exploration.UpdateCursorLock(SuppressCursorLock);
                }
                return;
            }

            if (Session.Paused || (GUIUtility.keyboardControl != 0 && Hud.ActiveCategory >= 0))
                return;

            if (Input.GetKeyDown(Preferences.Bindings[6]) && Session.Mode != InteractionMode.Photo)
                Exploration.SetMode(InteractionMode.Photo, Editor, SuppressCursorLock);

            if (Input.GetKeyDown(Preferences.Bindings[7]) && Session.Mode != InteractionMode.Photo)
                Exploration.SetMode((InteractionMode)(((int)Session.Mode + 1) % 3), Editor, SuppressCursorLock);

            if (Session.Mode == InteractionMode.Edit)
                Editor.Tick(Hud.IsPointerOverUi(), ray => Exploration.TryEnterAtRay(ray, Editor, SuppressCursorLock), () => SaveHouse(false));
            else if (Session.Mode == InteractionMode.Photo)
                Exploration.TickPhoto();
            else
                Exploration.TickWalk(Editor);
        }

        void LateUpdate()
        {
            if (Session == null)
                return;
            Thumbnails.ProcessQueue(!Session.InMenu && Hud.ActiveCategory >= 0);
        }

        void OnGUI()
        {
            Hud?.DrawGui();
        }

        void OnApplicationQuit()
        {
            if (Session != null && !Session.InMenu && Session.Dirty)
                SaveHouse(true);
        }

        void OnDestroy()
        {
            WorldRenderer?.Dispose();
            Thumbnails?.Dispose();
            if (Exploration != null && Exploration.Actor)
                Destroy(Exploration.Actor);
            if (MainCamera)
                Destroy(MainCamera.gameObject);
            if (SunLight)
                Destroy(SunLight.gameObject);
            if (Instance == this)
                Instance = null;
        }
    }
}
