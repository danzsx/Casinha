using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Casinha.Core;
using Casinha.Catalog;
using Casinha.World;
using Casinha.Audio;
using Casinha.Progression;
using Casinha.Persistence;
using Casinha.Platform;
using Casinha.Interaction;
using static UnityEngine.Mathf;

namespace Casinha.UI
{
    /// <summary>
    /// Presenter de UI legado (mantido até migração para UI Toolkit na Fase 4).
    /// Corrige BUG-01: usa cache de slots do SaveRepository em vez de ler/parsear JSON do disco a cada OnGUI.
    /// </summary>
    public sealed class LegacyHudController
    {
        readonly GameSession session;
        readonly BuildEditorController editor;
        readonly ExplorationController exploration;
        readonly WorldSceneRenderer renderer;
        readonly SoundscapeController sound;
        readonly SaveRepository saves;
        readonly UserPreferences prefs;
        readonly ThumbnailRenderer thumbnails;
        readonly Action<Casa> openHouse;
        readonly Action<bool> saveHouse;
        readonly Action<bool> loadHouse;
        readonly Action applyLights;

        Font dm;
        Font titleFont;
        readonly Dictionary<string, Texture2D> pics = new Dictionary<string, Texture2D>();
        readonly Dictionary<int, GUIStyle> styleCache = new Dictionary<int, GUIStyle>();

        public string ActivePanel { get; private set; } = "";
        public int ActiveCategory { get; private set; } = -1;
        public int RebindingIndex { get; private set; } = -1;
        string search = "";
        Vector2 scroll;

        static readonly string[] Groups =
        {
            "Construir", "Móveis", "Objetos", "Jardim", "Luzes", "Tecidos", "Detalhes", "Favoritos"
        };

        static readonly string[] Icons =
        {
            "Parede", "Moveis", "Criar", "Jardim", "Flor", "Pintura", "Janela", "Cobogo"
        };

        static readonly string[] FinishFamilies =
        {
            "Reboco", "Madeira", "Cerâmica", "Ladrilho", "Pedra", "Tecido"
        };

        float U => Min(Screen.width / 1366f, Screen.height / 768f);
        float W => Screen.width / U;
        float H => Screen.height / U;

        public LegacyHudController(
            GameSession session,
            BuildEditorController editor,
            ExplorationController exploration,
            WorldSceneRenderer renderer,
            SoundscapeController sound,
            SaveRepository saves,
            UserPreferences prefs,
            ThumbnailRenderer thumbnails,
            Action<Casa> openHouse,
            Action<bool> saveHouse,
            Action<bool> loadHouse,
            Action applyLights)
        {
            this.session = session;
            this.editor = editor;
            this.exploration = exploration;
            this.renderer = renderer;
            this.sound = sound;
            this.saves = saves;
            this.prefs = prefs;
            this.thumbnails = thumbnails;
            this.openHouse = openHouse;
            this.saveHouse = saveHouse;
            this.loadHouse = loadHouse;
            this.applyLights = applyLights;

            LoadResources();
        }

        void LoadResources()
        {
            dm = Resources.Load<Font>("DMSans_700Bold");
            titleFont = Resources.Load<Font>("Fraunces_700Bold");
            foreach (var file in new[]
            {
                "Varanda", "Casinha", "Joao",
                "UIAjustes", "UICobogo", "UIContinuar", "UICriar", "UIDesfazer",
                "UIFlor", "UIFoto", "UIJanela", "UIJardim", "UIMoveis",
                "UIParede", "UIPintura", "UIPorta", "UISair", "UISalvo"
            })
            {
                pics[file] = Resources.Load<Texture2D>(file);
            }
        }

        public void ResetUiState()
        {
            ActivePanel = "";
            ActiveCategory = -1;
            RebindingIndex = -1;
            search = "";
            scroll = Vector2.zero;
        }

        public void OpenModal(string panelName)
        {
            ActivePanel = panelName;
            if (panelName == "Continuar" || panelName == "Nova casa")
                saves.RefreshSlotCache();
        }

        public void CloseCatalogAndSearch()
        {
            ActiveCategory = -1;
            search = "";
            scroll = Vector2.zero;
        }

        public bool IsPointerOverUi()
        {
            var p = Input.mousePosition / U;
            return (p.y > H - 156 && (session.IsPickEntryMode || session.IsTerrainTool || (p.x < 597 && ActiveCategory < 0 && session.SelectedPiece == null && !session.IsPlacing)))
                || (p.y > H - 148 && p.x > W - (session.ActiveCasa.quest >= 0 ? 562 : 195))
                || p.y < 119
                || p.y > H - 92
                || (p.x < 333 && (ActiveCategory >= 0 || session.SelectedPiece != null));
        }

        void Pic(string key, float x, float y, float w, float h)
        {
            if (pics.TryGetValue(key, out var tex) && tex)
                GUI.DrawTexture(new Rect(x, y, w, h), tex, ScaleMode.ScaleToFit, true);
        }

        void Fill(Rect r, Color color, float radius = 14)
        {
            GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, radius);
        }

        void Card(float x, float y, float w, float h)
        {
            Fill(new Rect(x, y + 4, w, h), new Color(0.21f, 0.105f, 0.06f, 0.44f), 22);
            Fill(new Rect(x, y, w, h), Palette.Cal, 22);
        }

        GUIStyle GetTextStyle(int size, bool title, bool left, Color color)
        {
            int scaled = RoundToInt(size * prefs.TextScale);
            int key = (scaled << 3) | (title ? 4 : 0) | (left ? 2 : 0);
            if (!styleCache.TryGetValue(key, out var st))
            {
                st = new GUIStyle
                {
                    font = title ? titleFont : dm,
                    fontSize = scaled,
                    alignment = left ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter,
                    wordWrap = true,
                    clipping = TextClipping.Clip
                };
                styleCache[key] = st;
            }
            st.normal.textColor = color;
            return st;
        }

        void Txt(string text, float x, float y, float w, float h, int size = 18, bool title = false, bool left = false, Color? col = null)
        {
            GUI.Label(new Rect(x, y, w, h), text, GetTextStyle(size, title, left, col ?? Palette.Folha));
        }

        bool Btn(string s, float x, float y, float w, float h = 40, bool active = false, string icon = "", int size = 17)
        {
            var r = new Rect(x, y, w, h);
            bool hover = r.Contains(Event.current.mousePosition);
            Fill(r, hover ? Palette.Ipe : active ? Palette.Folha : Palette.CremeBotao, Min(h / 2, 14));
            bool click = GUI.Button(r, "", GUIStyle.none);
            if (icon != "")
            {
                if (active && !hover && icon != "Flor")
                    GUI.color = Palette.Ipe;
                Pic("UI" + icon, x + 10, y + (h - 24) / 2, 24, 24);
                GUI.color = Color.white;
                x += 23;
                w -= 23;
            }

            Txt(s, x, y, w, h, size, false, false, active && !hover ? Palette.Cal : Palette.Folha);
            if (click)
                sound.PlayTap(0);
            return click;
        }

        float Slider(string label, float value, float min, float max, float x, float y, float width)
        {
            Txt(label, x, y, width, 26, 16, false, true);
            return GUI.HorizontalSlider(new Rect(x, y + 28, width, 23), value, min, max);
        }

        bool PaintSwatch(int paletteIdx, float x, float y, float size)
        {
            var r = new Rect(x, y, size, size);
            Fill(r, Palette.FromHex(Palette.BuildPalette[paletteIdx]), size / 2);
            return GUI.Button(r, "", GUIStyle.none);
        }

        public void DrawGui()
        {
            if (!dm || session.SnapCaptureActive)
                return;

            GUI.matrix = Matrix4x4.Scale(new Vector3(U, U, 1));
            GUI.depth = 0;

            if (session.InMenu)
            {
                if (pics.TryGetValue("Varanda", out var bg) && bg)
                    GUI.DrawTexture(new Rect(0, 0, W, H), bg, ScaleMode.ScaleAndCrop);
                if (ActivePanel == "")
                    DrawHome();
                else
                    DrawModal();
            }
            else if (session.Paused)
            {
                Fill(new Rect(0, 0, W, H), new Color(0.03f, 0.13f, 0.12f, 0.5f), 0);
                DrawModal();
            }
            else if (session.Mode == InteractionMode.Edit)
            {
                DrawEditorHud();
            }
            else if (session.Mode == InteractionMode.Photo)
            {
                Card(W / 2 - 342, H - 75, 684, 52);
                Txt("Botão direito • olhar     WASD + Q/E • mover     Espaço • foto     Esc • voltar", W / 2 - 330, H - 75, 660, 52, 16);
            }
            else
            {
                Card(W / 2 - 262, H - 72, 524, 48);
                Txt(string.Concat(prefs.Bindings.Take(4)) + "   Caminhar       " + prefs.Bindings[7] + "   Câmera       " + prefs.Bindings[6] + "   Foto       Esc   Construir", W / 2 - 258, H - 72, 516, 48, 15);
                if (!string.IsNullOrEmpty(exploration.ActiveHint))
                {
                    Card(W / 2 - 98, H * 0.64f, 196, 44);
                    Txt(prefs.Bindings[4] + "    " + exploration.ActiveHint, W / 2 - 98, H * 0.64f, 196, 44);
                }
            }

            if (Time.unscaledTime < session.NotifyUntil)
            {
                float w = Min(W - 60, Max(245, session.Message.Length * 10 + 80));
                float yAviso = H - (session.IsPlacing || session.SelectedPiece != null ? 222 : 177);
                Card((W - w) / 2, yAviso, w, 52);
                Pic("Joao", (W - w) / 2 + 14, yAviso + 5, 40, 40);
                Txt(session.Message, (W - w) / 2 + 60, yAviso, w - 68, 52, 16);
            }
        }

        void DrawHome()
        {
            float x = W * 0.213f, y = H * 0.39f;
            Pic("Casinha", x - 258, y - 189, 516, 166);
            string[] labels = { "Continuar", "Nova casa", "Opções", "Sair" };
            var slots = saves.GetCachedSlots();
            bool saved = session.Slot < slots.Length && slots[session.Slot].HasAnySave;

            for (int j = 0; j < 4; j++)
            {
                var r = new Rect(x - 119, y + j * 67, 238, 53);
                bool hi = r.Contains(Event.current.mousePosition) || j == (saved ? 0 : 1);
                Fill(new Rect(r.x - 2, r.y + 1, 242, 56), Palette.Barro, 29);
                Fill(new Rect(r.x - 3, r.y - 3, 244, 59), hi ? Palette.Ipe : Palette.Barro, 30);
                Fill(r, hi ? Palette.Folha : Palette.Cal, 27);
                if (hi)
                    Pic("UIFlor", r.x + 20, r.y + 16, 21, 21);
                Txt(labels[j], r.x, r.y, 238, 53, 23, false, false, hi ? Palette.Cal : Palette.Folha);
                if (GUI.Button(r, "", GUIStyle.none))
                {
                    sound.PlayTap(0);
                    if (j == 3)
                        Application.Quit();
                    else
                        OpenModal(labels[j]);
                }
            }
        }

        void DrawModal()
        {
            float x = W / 2 - 275, y = H / 2 - 288;
            Card(x, y, 550, 576);
            x += 32;
            y += 23;
            Txt(ActivePanel == "" ? "Uma pausa" : ActivePanel, x, y, 414, 50, 34, true, true);
            if (Btn("×", x + 438, y + 3, 46, 42, false, "", 26))
            {
                RebindingIndex = -1;
                if (ActivePanel == "")
                    session.Paused = false;
                else
                    ActivePanel = "";
                return;
            }

            y += 71;
            if (ActivePanel == "Continuar" || ActivePanel == "Nova casa")
            {
                // BUG-01 corrigido: lê apenas do cache em memória
                var slots = saves.GetCachedSlots();
                for (int i = 0; i < slots.Length; i++)
                {
                    if (Btn("Espaço " + (i + 1) + "    ·    " + slots[i].DisplayTitle, x, y + i * 50, 486, 43, i == session.Slot))
                        session.Slot = i;
                }

                y += 178;
                if (ActivePanel == "Nova casa")
                {
                    Txt("Escolha a paisagem", x, y, 460, 38, 23, true, true);
                    for (int j = 0; j < 3; j++)
                        if (Btn(GameSession.LotNames[j], x + 164 * j, y + 48, 157, 42, j == session.Lot))
                            session.Lot = j;
                    Txt("Começar neste espaço substitui o progresso automático ao salvar.", x, y + 102, 485, 50, 16);
                    if (Btn("Terreno vazio", x, y + 177, 211, 56))
                    {
                        openHouse(new Casa { terrenoNatural = true, scene = session.Lot, title = "Meu canto • " + GameSession.LotNames[session.Lot] });
                        session.Notify("Botão direito para girar • WASD para mover");
                    }
                    if (Btn(Bairro.Names[session.Lot], x + 222, y + 177, 264, 56, true))
                    {
                        openHouse(Bairro.Exemplo(session.Lot));
                        session.Notify("Botão direito para girar • WASD para mover");
                    }
                }
                else
                {
                    if (Btn("Última gravação", x, y, 486, 58, true))
                        loadHouse(false);
                    if (Btn("Último salvamento manual", x, y + 74, 486, 51))
                        loadHouse(true);
                }
            }
            else if (ActivePanel == "Controles")
            {
                DrawControls(x, y);
            }
            else if (ActivePanel == "Opções")
            {
                prefs.MusicVolume = sound.MusicVolume = Slider("Música", prefs.MusicVolume, 0, 1, x, y, 482);
                prefs.AmbientVolume = sound.AmbientVolume = Slider("Natureza", prefs.AmbientVolume, 0, 1, x, y + 56, 482);
                prefs.EffectsVolume = sound.EffectsVolume = Slider("Efeitos e interface", prefs.EffectsVolume, 0, 1, x, y + 112, 482);
                prefs.MouseSensitivity = Slider("Sensibilidade", prefs.MouseSensitivity, 0.3f, 2f, x, y + 168, 482);
                prefs.SunElevation = Slider("Altura do sol", prefs.SunElevation, 18f, 78f, x, y + 224, 482);
                applyLights();
                sound.ApplyVolumes(session);

                if (Btn(Screen.fullScreen ? "Modo janela" : "Tela cheia", x, y + 285, 236))
                    Screen.fullScreen = !Screen.fullScreen;
                if (Btn("Pasta de fotos", x + 248, y + 285, 236))
                {
                    string fotos = Path.Combine(saves.RootFolder, "Fotos");
                    Directory.CreateDirectory(fotos);
                    Application.OpenURL(new Uri(fotos).AbsoluteUri);
                }
                if (Btn("Controles, texto e volumes", x, y + 332, 485, 40))
                    ActivePanel = "Controles";
                if (Btn("Salvar opções", x, y + 383, 485, 53, true))
                {
                    prefs.Save();
                    ActivePanel = "";
                }
            }
            else if (ActivePanel == "Encomendas")
            {
                var casa = session.ActiveCasa;
                for (int j = 0; j < CommissionSystem.All.Length; j++)
                {
                    bool done = (casa.done & (1 << j)) != 0;
                    if (Btn((done ? "Feita   " : "") + CommissionSystem.All[j].Title, x, y + 65 * j, 485, 36, casa.quest == j))
                    {
                        casa.quest = casa.quest == j ? -1 : j;
                        session.MarkDirty();
                    }
                    Txt(CommissionSystem.All[j].RequirementSummary, x, y + 65 * j + 36, 485, 25, 15);
                }
                if (Btn("Voltar à casa", x, y + 405, 485, 43, true))
                {
                    session.Paused = false;
                    ActivePanel = "";
                }
            }
            else if (ActivePanel == "Personagem")
            {
                var casa = session.ActiveCasa;
                Txt("Tom de pele", x, y, 480, 40, 23, true, true);
                for (int i = 0; i < 4; i++)
                {
                    if (Btn((i + 1).ToString(), x + i * 122, y + 46, 110, 44, casa.skin == i))
                    {
                        casa.skin = i;
                        exploration.DressAvatar();
                        session.MarkDirty();
                    }
                    Fill(new Rect(x + i * 122 + 9, y + 57, 22, 22), Palette.FromHex(Palette.SkinTones[i]));
                }
                if (Btn("Cabelo   ·   " + (casa.hair + 1), x, y + 112, 480))
                {
                    casa.hair = (casa.hair + 1) % 4;
                    exploration.DressAvatar();
                    session.MarkDirty();
                }
                Txt("Cor da roupa", x, y + 178, 480, 40, 23, true, true);
                for (int i = 0; i < Palette.BuildPalette.Length; i++)
                    if (PaintSwatch(i, x + i % 8 * 58, y + 226 + i / 8 * 42, 38))
                    {
                        casa.shirt = i;
                        exploration.DressAvatar();
                        session.MarkDirty();
                    }
                if (Btn("Passear", x, y + 381, 482, 50, true))
                    exploration.SetMode(InteractionMode.ThirdPerson, editor);
            }
            else
            {
                if (Btn("Voltar à casa", x, y, 485, 48, true))
                    session.Paused = false;
                if (Btn("Salvar", x, y + 61, 485, 48))
                {
                    saveHouse(false);
                    session.Paused = false;
                }
                if (Btn("Personagem", x, y + 122, 485, 48))
                    ActivePanel = "Personagem";
                if (Btn("Encomendas", x, y + 183, 485, 48))
                    ActivePanel = "Encomendas";
                if (Btn("Opções", x, y + 244, 485, 48))
                    ActivePanel = "Opções";
                if (Btn("Ir ao início", x, y + 305, 485, 48))
                {
                    if (session.Dirty)
                        saveHouse(true);
                    if (!session.Dirty)
                    {
                        session.InMenu = true;
                        session.Paused = false;
                        ActivePanel = "";
                        saves.RefreshSlotCache();
                        if (exploration.Actor) exploration.Actor.SetActive(false);
                        sound.RefreshTracks(session);
                    }
                }
                Txt("WASD move a câmera. Gire com o botão direito e use a roda para aproximar. Shift libera o encaixe.", x, y + 372, 484, 77, 17);
            }
        }

        void DrawControls(float x, float y)
        {
            Event ev = Event.current;
            if (RebindingIndex >= 0 && ev.type == EventType.KeyDown && ev.keyCode != KeyCode.None)
            {
                var key = ev.keyCode;
                if (key != KeyCode.Escape && key != KeyCode.LeftControl && key != KeyCode.LeftShift && key != KeyCode.Delete && key != KeyCode.Space)
                {
                    int swap = Array.IndexOf(prefs.Bindings, key);
                    if (swap >= 0)
                        prefs.Bindings[swap] = prefs.Bindings[RebindingIndex];
                    prefs.Bindings[RebindingIndex] = key;
                }
                RebindingIndex = -1;
                ev.Use();
            }

            for (int i = 0; i < prefs.Bindings.Length; i++)
                if (Btn(UserPreferences.ActionLabels[i] + "   " + (RebindingIndex == i ? "…" : prefs.Bindings[i].ToString()), x + i % 2 * 248, y + i / 2 * 47, 237, 41, RebindingIndex == i))
                    RebindingIndex = i;

            prefs.MasterVolume = AudioListener.volume = Slider("Volume geral", prefs.MasterVolume, 0, 1, x, y + 194, 232);
            prefs.UiVolume = sound.UiVolume = Slider("Interface", prefs.UiVolume, 0, 1, x + 246, y + 194, 232);
            prefs.TextScale = Slider("Tamanho do texto", prefs.TextScale, 0.93f, 1.12f, x, y + 252, 232);
            if (Btn("Movimento suave", x + 246, y + 261, 232, 40, prefs.GentleMovement))
                prefs.GentleMovement = !prefs.GentleMovement;
            if (Btn("Restaurar teclas", x, y + 330, 236, 42))
            {
                prefs.ResetBindings();
                RebindingIndex = -1;
            }
            if (Btn("Salvar e voltar", x + 246, y + 330, 236, 42, true))
            {
                prefs.Save();
                ActivePanel = "Opções";
                RebindingIndex = -1;
            }
            prefs.FirstPersonFov = Slider("Campo de visão em primeira pessoa   " + RoundToInt(prefs.FirstPersonFov) + "°", prefs.FirstPersonFov, 50f, 78f, x, y + 388, 478);
        }

        void DrawEditorHud()
        {
            var casa = session.ActiveCasa;
            Card(19, 17, 299, 63);
            Pic("Joao", 29, 24, 48, 48);
            Txt(casa.title, 85, 18, 218, 38, 22, true, true);
            Txt(session.Dirty ? "Alterações recentes" : "Espaço " + (session.Slot + 1), 86, 50, 208, 23, 14, false, true, Palette.Telha);

            float x = W - 1018;
            Card(x, 17, 999, 63);
            if (Btn("−", x + 11, 28, 37)) editor.ChangeLevel(-1);
            Txt(session.Level == 0 ? "Térreo" : (session.Level + 1) + "º andar", x + 50, 28, 93, 40, 16);
            if (Btn("+", x + 145, 28, 37)) editor.ChangeLevel(1);
            if (Btn("Corte", x + 191, 28, 74, 40, session.Cutaway))
            {
                session.Cutaway = !session.Cutaway;
                renderer.Sync(session);
            }
            if (Btn("Grade", x + 272, 28, 76, 40, session.ShowGrid))
            {
                session.ShowGrid = !session.ShowGrid;
                renderer.SetGridTransform(session.FloorY, session.ShowGrid);
            }
            if (Btn("Desfazer", x + 355, 28, 117, 40, false, "Desfazer")) editor.Undo();
            if (Btn("Refazer", x + 479, 28, 90)) editor.Redo();
            if (Btn("Salvar", x + 576, 28, 97, 40, false, "Salvo")) saveHouse(false);
            if (Btn("Foto", x + 680, 28, 89, 40, false, "Foto")) exploration.SetMode(InteractionMode.Photo, editor);
            if (Btn("Passear", x + 776, 28, 124, 40, true)) exploration.SetMode(InteractionMode.FirstPerson, editor);
            if (Btn("Menu", x + 908, 28, 80)) session.Paused = true;

            float bar = W / 2 - 539;
            Card(bar, H - 105, 1078, 84);
            for (int i = 0; i < 8; i++)
            {
                var r = new Rect(bar + 9 + 132.5f * i, H - 98, 129, 70);
                bool on = ActiveCategory == i || r.Contains(Event.current.mousePosition);
                if (on)
                    Fill(r, Palette.Ipe, 16);
                Pic("UI" + Icons[i], r.center.x - 15, r.y + 7, 30, 30);
                Txt(Groups[i], r.x, r.y + 37, r.width, 27, 16);
                if (GUI.Button(r, "", GUIStyle.none))
                {
                    bool close = ActiveCategory == i;
                    editor.ResetTool();
                    editor.Select(null);
                    ActiveCategory = close ? -1 : i;
                    search = "";
                    scroll = Vector2.zero;
                    GUI.FocusControl(null);
                    sound.PlayTap(0);
                }
            }

            DrawSpaceToolbar();
            if (session.IsTerrainTool || session.IsPickEntryMode)
                return;

            if (session.IsCurving && session.PreviewPiece != null)
            {
                Card(W / 2 - 334, 95, 668, 45);
                Txt("Curvatura   " + session.PreviewPiece.curve.ToString("0.00") + " m   ·   " + editor.LinkedCount + " vínculos   ·   Clique para aplicar   ·   Esc cancela", W / 2 - 329, 95, 658, 45, 16);
            }
            else if (session.IsPlacing || !string.IsNullOrEmpty(session.PendingLinkParentId))
            {
                Card(W / 2 - 334, 95, 668, 45);
                string prompt = !string.IsNullOrEmpty(session.PendingLinkParentId)
                    ? "Clique na peça que deve acompanhar a seleção   ·   Esc cancela"
                    : (session.IsRoomTool ? "Cômodo" : session.ActiveTool) + "    ·    " +
                      (session.IsDragging ? "Solte para terminar"
                        : session.OriginalPiece != null || session.IsCopying ? "Clique para colocar"
                        : (session.PreviewPiece != null && (session.PreviewPiece.wall || session.ActiveTool == "Piso" || session.ActiveTool == "Laje" || session.ActiveTool == "Muro" || session.ActiveTool == "Gradil")) ? "Arraste para desenhar" : "Clique para colocar") +
                      "    ·    R gira    ·    Esc cancela";
                Txt(prompt, W / 2 - 329, 95, 658, 45, 17);
            }
            else if (ActiveCategory >= 0)
            {
                DrawCatalog();
            }
            else if (session.SelectedPiece != null)
            {
                DrawInspector();
            }

            if ((session.IsPlacing || session.SelectedPiece != null) && string.IsNullOrEmpty(session.PendingLinkParentId))
            {
                var p = session.IsPlacing ? session.PreviewPiece : session.SelectedPiece;
                var aviso = Escala.Aviso(p);
                float bx = W / 2 - 248;
                Card(bx, H - 163, 496, 47);
                Txt((session.IsRoomTool ? "Cômodo    ·    " : "") + editor.FormatMeasurement(p), bx + 5, H - 163, 486, 47, 16);
                if (!string.IsNullOrEmpty(aviso) && !session.IsPlacing && Time.unscaledTime >= session.NotifyUntil)
                {
                    Card(bx, H - 214, 496, 42);
                    Txt(aviso, bx, H - 214, 496, 42, 16, false, false, Palette.Telha);
                }
            }

            if (session.IsPlacing || !string.IsNullOrEmpty(session.PendingLinkParentId))
                return;

            if (casa.quest >= 0 && casa.quest < CommissionSystem.All.Length)
            {
                int j = casa.quest;
                bool done = CommissionSystem.IsSatisfied(casa, j);
                if (done && (casa.done & (1 << j)) == 0)
                {
                    casa.done |= 1 << j;
                    session.Dirty = true;
                    sound.PlayTap(3);
                    session.Notify("Encomenda completa! Registre uma foto.");
                }
                var comm = CommissionSystem.All[j];
                if (Btn((done ? "Feita  " : "") + comm.Title + "   ·   " + comm.RequirementSummary, W - 550, 96, 530, 48, false, "Flor", 14))
                {
                    ActivePanel = "Encomendas";
                    session.Paused = true;
                }
            }
            else if (Btn("Encomendas", W - 190, 96, 170, 40, false, "Flor"))
            {
                session.Paused = true;
                ActivePanel = "Encomendas";
            }
        }

        void DrawSpaceToolbar()
        {
            if (session.SelectedPiece != null || ActiveCategory >= 0 || session.IsPlacing || !string.IsNullOrEmpty(session.PendingLinkParentId))
                return;

            if (session.IsPickEntryMode)
            {
                Card(W / 2 - 289, 95, 578, 48);
                Txt("Clique em um ponto livre do piso para entrar   ·   Esc cancela", W / 2 - 285, 95, 570, 48, 16);
                return;
            }

            if (session.IsTerrainTool)
            {
                float u = W / 2 - 335;
                Card(u, 95, 670, 55);
                if (Btn("Elevar", u + 9, 103, 95, 39, session.BrushDelta > 0)) session.BrushDelta = 0.25f;
                if (Btn("Baixar", u + 109, 103, 95, 39, session.BrushDelta < 0)) session.BrushDelta = -0.25f;
                if (Btn("Nivelar", u + 209, 103, 96, 39, session.BrushDelta == 0)) session.BrushDelta = 0f;
                if (Btn("−", u + 321, 103, 39, 39)) session.BrushRadius = Max(1f, session.BrushRadius - 0.5f);
                Txt("Raio " + session.BrushRadius.ToString("0.0") + " m", u + 364, 103, 122, 39, 16);
                if (Btn("+", u + 489, 103, 39, 39)) session.BrushRadius = Min(5f, session.BrushRadius + 0.5f);
                if (Btn("Concluir", u + 543, 103, 117, 39, true)) editor.ResetTool();
                return;
            }

            Card(19, 94, 572, 53);
            if (Btn("Rua", 28, 101, 60, 38)) { editor.ViewStreet(); renderer.Sync(session); }
            if (Btn("Planta", 94, 101, 76, 38, session.IsPlanView)) editor.TogglePlanView();
            if (Btn("Cômodo", 176, 101, 92, 38))
            {
                if (!session.IsPlanView) editor.TogglePlanView();
                editor.BeginPlacement(CatalogIds.Floor);
                session.IsRoomTool = true;
            }
            if (Btn("Relevo", 274, 101, 84, 38))
            {
                if (!session.IsPlanView) editor.TogglePlanView();
                editor.Dist = Max(editor.Dist, 29f);
                session.IsTerrainTool = true;
            }
            if (Btn("Entrar aqui", 476, 101, 105, 38, true, "", 15))
            {
                if (!session.IsPlanView) editor.TogglePlanView();
                session.IsPickEntryMode = true;
            }
            if (Btn(RoundToInt(session.GridStep * 100) + " cm", 364, 101, 106, 38, session.ShowGrid))
            {
                session.GridStep = session.GridStep == 0.5f ? 0.25f : session.GridStep == 0.25f ? 0.1f : 0.5f;
                session.ShowGrid = true;
                renderer.RebuildGrid(session.GridStep, session.FloorY, true);
            }
        }

        void DrawCatalog()
        {
            Card(19, 93, 304, H - 217);
            Txt(Groups[ActiveCategory], 37, 103, 220, 39, 26, true, true);
            if (Btn("×", 264, 103, 40, 36))
            {
                editor.ResetTool();
                CloseCatalogAndSearch();
                return;
            }

            var st = new GUIStyle(GUI.skin.textField)
            {
                font = dm,
                fontSize = 17,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(9, 5, 2, 2)
            };
            search = GUI.TextField(new Rect(35, 151, 271, 38), search, 32, st);
            if (search == "")
                Txt("Buscar…", 48, 151, 194, 38, 16, false, true, Color.white);

            IEnumerable<CatalogEntry> source = ActiveCategory == 7
                ? CatalogRegistry.All.Where(e => !e.IsBuildPiece && PlayerPrefs.GetInt("fav" + e.LegacyName) == 1)
                : CatalogRegistry.ByCategory((CatalogCategory)ActiveCategory);

            var entries = source
                .Where(e => e.LegacyName.ToLowerInvariant().Contains(search.ToLowerInvariant()))
                .ToList();

            scroll = GUI.BeginScrollView(new Rect(32, 199, 281, H - 337), scroll, new Rect(0, 0, 254, Max(80, ((entries.Count + 1) / 2) * 121)));
            CatalogEntry chosen = null;
            for (int i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                float y = (i / 2) * 121, x = (i % 2) * 128;
                if (y + 121 < scroll.y || y > scroll.y + H - 336)
                    continue;
                var r = new Rect(x, y, 122, 115);
                bool hover = r.Contains(Event.current.mousePosition);
                Fill(r, hover ? Palette.Ipe : Palette.CremeBotao);
                var icon = thumbnails.TryGetOrEnqueue(entry.StableId);
                if (icon)
                    GUI.DrawTexture(new Rect(x + 22, y + 3, 78, 78), icon, ScaleMode.ScaleToFit);
                Txt(entry.LegacyName, x + 3, y + 77, 116, 36, 14);

                if (ActiveCategory != 0)
                {
                    string favKey = "fav" + entry.LegacyName;
                    bool fav = PlayerPrefs.GetInt(favKey) == 1;
                    if (Btn(fav ? "♥" : "+", x + 94, y + 4, 25, 25, fav, "", 16))
                        PlayerPrefs.SetInt(favKey, fav ? 0 : 1);
                }

                if (GUI.Button(r, "", GUIStyle.none))
                {
                    chosen = entry;
                    sound.PlayTap(0);
                }
            }

            if (entries.Count == 0)
                Txt("Nenhuma peça aqui", 0, 4, 250, 45);
            GUI.EndScrollView();

            if (chosen != null)
            {
                GUI.FocusControl(null);
                CloseCatalogAndSearch();
                editor.BeginPlacement(chosen.StableId);
            }
        }

        void DrawInspector()
        {
            var p = session.SelectedPiece;
            Card(19, 93, 304, H - 217);
            Txt(p.k, 34, 103, 226, 41, 23, true, true);
            if (Btn("×", 264, 103, 40, 36))
            {
                editor.Select(null);
                return;
            }

            scroll = GUI.BeginScrollView(new Rect(30, 150, 283, H - 285), scroll, new Rect(0, 0, 259, 1230));
            float y = 0;
            if (Btn("Mover", 2, y, 123, 39, true))
            {
                editor.BeginPlacement(CatalogRegistry.ResolveStableId(p), p);
                GUI.EndScrollView();
                return;
            }
            if (Btn("Duplicar", 131, y, 123, 39))
            {
                editor.BeginPlacement(CatalogRegistry.ResolveStableId(p), p, true);
                GUI.EndScrollView();
                return;
            }

            y += 45;
            if (Btn("Girar 15°", 2, y, 123, 37))
                editor.ModifyPiece(p, a => a.yaw += 15f, "Girar peça");
            if (Btn("Excluir", 131, y, 123, 37))
            {
                editor.RemoveSelected();
                GUI.EndScrollView();
                return;
            }

            y += 43;
            if (Btn(!string.IsNullOrEmpty(p.parent) ? "Soltar vínculo" : "Vincular outra peça", 2, y, 252, 38))
            {
                if (!string.IsNullOrEmpty(p.parent))
                    editor.ModifyPiece(p, a => a.parent = "", "Soltar vínculo");
                else
                    session.PendingLinkParentId = p.id;
            }

            y += 49;
            void Row(string label, float value, float step, float min, float max, Action<Peca, float> set)
            {
                Txt(label, 4, y, 116, 33, 16, false, true);
                if (Btn("−", 115, y, 32, 32))
                    editor.ModifyPiece(p, a => set(a, Clamp(value - step, min, max)), "Ajustar " + label);
                Txt(value.ToString("0.##"), 149, y, 68, 32, 15);
                if (Btn("+", 219, y, 32, 32))
                    editor.ModifyPiece(p, a => set(a, Clamp(value + step, min, max)), "Ajustar " + label);
                y += 38;
            }

            Row("Elevação", p.pos.y, 0.1f, -0.5f, 21f, (a, v) => a.pos.y = v);
            if (CatalogRegistry.IsBuildPiece(p))
            {
                Row("Largura", p.w, 0.25f, 0.25f, 22f, (a, v) => Escala.Redimensionar(a, v));
                Row("Altura", p.h, 0.1f, 0.1f, 8f, (a, v) => a.h = v);
                Row("Fundo", p.d, p.wall ? 0.05f : 0.25f, 0.08f, 20f, (a, v) => a.d = v);

                if (p.wall)
                {
                    (string label, string id)[] choices =
                    {
                        ("Parede", CatalogIds.Wall),
                        ("Arco", CatalogIds.Arch),
                        ("Porta", CatalogIds.Door),
                        ("Janela", CatalogIds.Window)
                    };
                    for (int i = 0; i < choices.Length; i++)
                    {
                        var choice = choices[i];
                        if (Btn(choice.label, 2 + i % 2 * 129, y + i / 2 * 39, 123, 34, p.k == choice.label))
                            editor.ModifyPiece(p, a =>
                            {
                                a.k = choice.label;
                                a.assetId = choice.id;
                                a.open = false;
                                Escala.Abertura(a);
                                a.count = 1;
                            }, "Trocar tipo de parede");
                    }

                    y += 81;
                    if (Btn("Curvar com o mouse", 2, y, 251, 37))
                    {
                        editor.BeginPlacement(CatalogRegistry.ResolveStableId(p), p);
                        session.IsCurving = true;
                        GUI.EndScrollView();
                        return;
                    }

                    y += 42;
                    if (Btn("Piso pelo contorno", 2, y, p.k == "Parede" ? 167 : 251, 36, false, "", 15))
                    {
                        editor.BuildFloorFromContour(p);
                        GUI.EndScrollView();
                        return;
                    }
                    if (p.k == "Parede" && Btn("Dividir", 173, y, 80, 36))
                    {
                        editor.SplitWall(p);
                        GUI.EndScrollView();
                        return;
                    }
                    y += 43;
                }

                if (p.wall || p.k == "Sacada" || (p.k == "Piso" && (p.shape == null || p.shape.Count == 0)))
                    Row("Curvatura", p.curve, 0.2f, -5f, 5f, (a, v) => a.curve = v);
                if (p.wall && p.k != "Parede")
                {
                    Row("Vão (m)", p.Vao, 0.05f, 0.28f, p.w * 0.94f / p.Modulos, Escala.FixarVao);
                    Row("Topo (m)", p.Topo, 0.05f, p.Peitoril + 0.4f, p.h - 0.14f, (a, v) => a.lintel = v);
                    if (p.k == "Janela")
                        Row("Peitoril", p.Peitoril, 0.05f, 0.15f, p.Topo - 0.38f, (a, v) => a.sill = v);
                    Row("Posição", p.offset, 0.1f, -1f, 1f, (a, v) => a.offset = v);
                    Row("Flecha", p.rise, 0.1f, 0f, 4f, (a, v) => a.rise = v);
                }
                if (p.k == "Arco")
                    Row("Arcos", p.count, 1f, 1f, 8f, (a, v) => a.count = (int)v);
            }
            else
            {
                Row("Escala", p.scale, 0.1f, 0.2f, 4f, (a, v) => a.scale = v);
            }

            if (p.k == "Porta" || p.k == "Janela" || p.k == "Portão" || CatalogRegistry.IsLight(p))
            {
                if (Btn(p.open ? "Fechar / apagar" : "Abrir / acender", 2, y, 251, 36))
                    editor.ModifyPiece(p, a => a.open = !a.open, "Alternar estado");
                y += 43;
            }

            string mat = p.finish == 0 ? "Natural" : FinishFamilies[(p.finish - 1) / 4] + " " + ((p.finish - 1) % 4 + 1);
            if (Btn("‹", 2, y, 36, 36)) editor.ModifyPiece(p, a => a.finish = (a.finish + 24) % 25, "Alterar acabamento");
            Txt(mat, 42, y, 168, 36, 16);
            if (Btn("›", 216, y, 36, 36)) editor.ModifyPiece(p, a => a.finish = (a.finish + 1) % 25, "Alterar acabamento");

            y += 43;
            Txt("Cor da peça", 4, y, 240, 29, 17, false, true);
            y += 34;
            for (int i = 0; i < Palette.BuildPalette.Length; i++)
                if (PaintSwatch(i, 3 + i % 8 * 31, y + (i / 8) * 32, 27))
                    editor.ModifyPiece(p, a => a.color = Palette.BuildPalette[i], "Pintar peça");

            if (p.k == "Janela" || p.k == "Porta")
            {
                y += 103;
                Txt("Esquadria", 4, y, 240, 29, 17, false, true);
                y += 33;
                for (int i = 0; i < Palette.BuildPalette.Length; i++)
                    if (PaintSwatch(i, 3 + i % 8 * 31, y + (i / 8) * 32, 27))
                        editor.ModifyPiece(p, a => a.trim = Palette.BuildPalette[i], "Pintar esquadria");
            }

            GUI.EndScrollView();
        }
    }
}
