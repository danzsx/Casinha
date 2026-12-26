using System;
using System.Collections;
using System.IO;
using UnityEngine;
using Casinha.Core;
using Casinha.Catalog;
using Casinha.Architecture;
using Casinha.World;
using Casinha.Audio;
using Casinha.Platform;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha.Interaction
{
    /// <summary>
    /// Controla visita em 1ª/3ª pessoa, avatar, interações e Modo Foto (BUG-03 corrigido: sem gimbal lock).
    /// </summary>
    public sealed class ExplorationController
    {
        readonly GameSession session;
        readonly WorldSceneRenderer renderer;
        readonly SoundscapeController sound;
        readonly UserPreferences prefs;
        readonly Camera cam;
        readonly MonoBehaviour coroutineHost;
        readonly string photoFolder;

        public GameObject Actor { get; private set; }
        public CharacterController Controller { get; private set; }
        public string ActiveHint { get; private set; } = "";
        public float PhotoYaw { get; private set; }
        public float PhotoPitch { get; private set; }
        public float PhotoFov { get; private set; } = 55f;

        GameObject body;
        readonly Transform[] limbs = new Transform[4];
        float look, tilt, speedY, walk, nextStepAt;
        V moveVelocity;
        float thirdPersonBoom = 2.62f;
        float smoothEyeHeight = float.NaN;
        float stepPhase;
        Peca nearby;
        V returnPos;
        bool sitting;

        InteractionMode priorMode;
        V savedCamPos;
        Quaternion savedCamRot;

        public ExplorationController(GameSession session, WorldSceneRenderer renderer, SoundscapeController sound, UserPreferences prefs, Camera cam, MonoBehaviour coroutineHost, string photoFolder)
        {
            this.session = session;
            this.renderer = renderer;
            this.sound = sound;
            this.prefs = prefs;
            this.cam = cam;
            this.coroutineHost = coroutineHost;
            this.photoFolder = photoFolder;
        }

        public void SpawnAvatar()
        {
            if (Actor)
            {
                foreach (var mf in Actor.GetComponentsInChildren<MeshFilter>(true))
                    if (mf && mf.sharedMesh) UnityEngine.Object.Destroy(mf.sharedMesh);
                UnityEngine.Object.Destroy(Actor);
            }

            Actor = new GameObject("Morador");
            Controller = Actor.AddComponent<CharacterController>();
            Controller.radius = Escala.Raio;
            Controller.height = Escala.Pessoa;
            Controller.center = V.up * (Escala.Pessoa * 0.5f + 0.008f);
            Controller.stepOffset = 0.235f;
            Controller.skinWidth = 0.021f;
            Controller.minMoveDistance = 0f;

            moveVelocity = V.zero;
            speedY = stepPhase = 0f;
            Actor.transform.position = new V(-2.19f, 0.06f, -8.52f);
            look = 0f;
            tilt = 1.5f;
            sitting = false;
            DressAvatar();
            Actor.SetActive(false);
        }

        public void DressAvatar()
        {
            if (body)
            {
                foreach (var m in body.GetComponentsInChildren<MeshFilter>())
                    if (m && m.sharedMesh) UnityEngine.Object.Destroy(m.sharedMesh);
                UnityEngine.Object.Destroy(body);
            }

            var casa = session.ActiveCasa;
            int skin = Palette.SkinTones[casa.skin % Palette.SkinTones.Length];
            int shirt = Palette.BuildPalette[casa.shirt % Palette.BuildPalette.Length];
            int hair = Palette.HairTones[casa.hair % Palette.HairTones.Length];

            var f = new Forma();
            f.Rod(V.up * 1.26f, V.up * 1.47f, 0.084f, skin);
            f.Ball(0, 1.106f, 0, 0.468f, 0.621f, 0.326f, shirt, 18);
            f.Rod(V.up * 0.86f, V.up * 1.16f, 0.201f, shirt, 0.19f, 20);
            f.Rod(V.up * 0.851f, V.up * 0.892f, 0.208f, 0x8F4D30, 0.208f, 20);
            f.Rod(V.up * 1.378f, V.up * 1.41f, 0.118f, Forma.Tint(shirt, 0.71f), 0.094f, 20);
            for (int n = 0; n < 8; n++)
            {
                float a = n * PI / 4f;
                f.Ball(Cos(a) * 0.025f, 1.236f + 0.025f * Sin(a), -0.155f, 0.031f, 0.032f, 0.014f, Palette.IpeHex, 8);
            }
            f.Ball(0, 1.22f, -0.15f, 0.017f, 0.03f, 0.019f, Palette.CalHex);
            f.Ball(0, 0.83f, 0, 0.43f, 0.29f, 0.32f, 0x24455E);
            f.Ball(0, 1.568f, 0, 0.315f, 0.368f, 0.326f, skin, 16);
            f.Ball(0, 1.648f, -0.05f, 0.361f, 0.264f, 0.374f, hair, 14);
            for (int n = 0; n < 11; n++)
            {
                float a = n * 0.351f - 0.19f;
                f.Ball(Cos(a) * 0.13f, 1.602f + 0.018f * Sin(n * 2), -0.057f - Sin(a) * 0.118f, 0.117f, 0.154f, 0.112f, hair, 10);
            }
            if (casa.hair % 2 == 1)
                f.Ball(0, 1.4f, -0.14f, 0.43f, 0.57f, 0.23f, hair, 12);
            foreach (int s in new[] { -1, 1 })
            {
                f.Ball(s * 0.073f, 1.612f, 0.147f, 0.029f, 0.05f, 0.027f, Palette.CafeHex);
                f.Ball(0.16f * s, 1.578f, 0, 0.058f, 0.085f, 0.08f, skin);
            }

            body = renderer.CreateMeshObject(f, "Pessoa", false);
            body.transform.SetParent(Actor.transform, false);

            for (int i = 0; i < 4; i++)
            {
                bool arm = i > 1;
                f = new Forma();
                f.Rod(V.zero, V.down * (arm ? 0.53f : 0.73f), arm ? 0.072f : 0.098f, arm ? skin : 0x24455E, arm ? 0.049f : 0.063f);
                if (arm)
                {
                    f.Ball(0, -0.023f, 0, 0.19f, 0.19f, 0.195f, shirt, 12);
                    f.Rod(V.zero, V.down * 0.21f, 0.095f, shirt, 0.086f, 14);
                    f.Rod(V.down * 0.195f, V.down * 0.222f, 0.09f, Forma.Tint(shirt, 0.78f), 0.086f, 14);
                }
                f.Ball(0, arm ? -0.545f : -0.74f, arm ? 0 : 0.04f, arm ? 0.115f : 0.15f, 0.13f, arm ? 0.109f : 0.25f, arm ? skin : 0x582C1F);
                var limb = renderer.CreateMeshObject(f, "Membro", false).transform;
                limbs[i] = limb;
                limb.SetParent(body.transform, false);
                limb.localPosition = new V((i % 2 == 0 ? -1 : 1) * (arm ? 0.237f : 0.108f), arm ? 1.29f : 0.82f, 0);
            }
        }

        public void UpdateCursorLock(bool suppressLock = false)
        {
            bool lockIt = !suppressLock && !session.InMenu && !session.Paused &&
                          (session.Mode == InteractionMode.FirstPerson || session.Mode == InteractionMode.ThirdPerson);
            Cursor.visible = !lockIt;
            Cursor.lockState = lockIt ? CursorLockMode.Locked : CursorLockMode.None;
        }

        public void SetMode(InteractionMode next, BuildEditorController editor, bool suppressCursorLock = false)
        {
            cam.orthographic = false;
            if (next == InteractionMode.ThirdPerson && session.Mode != InteractionMode.Photo)
                tilt = Clamp(tilt + 8f, -80f, 80f);
            if (next == InteractionMode.FirstPerson && session.Mode == InteractionMode.ThirdPerson)
                tilt = Clamp(tilt - 8f, -80f, 80f);

            if (next == InteractionMode.FirstPerson || next == InteractionMode.ThirdPerson)
            {
                thirdPersonBoom = 2.62f;
                smoothEyeHeight = float.NaN;
                moveVelocity = V.zero;
                speedY = 0f;
            }

            if (next == InteractionMode.Photo)
            {
                priorMode = session.Mode;
                savedCamPos = cam.transform.position;
                savedCamRot = cam.transform.rotation;
                PhotoFov = cam.fieldOfView;
                Vector3 euler = cam.transform.eulerAngles;
                PhotoYaw = euler.y;
                float rawPitch = euler.x > 180f ? euler.x - 360f : euler.x;
                PhotoPitch = Clamp(rawPitch, -85f, 85f);
            }

            if (session.Mode == InteractionMode.Photo && next == priorMode)
                cam.transform.SetPositionAndRotation(savedCamPos, savedCamRot);

            if (next == InteractionMode.Edit && sitting)
                StandUp();

            session.Mode = next;
            editor.ResetTool();
            session.SelectedPiece = null;
            session.Paused = false;
            UpdateCursorLock(suppressCursorLock);

            renderer.SetGridTransform(session.FloorY, session.ShowGrid && next == InteractionMode.Edit);
            if (Actor) Actor.SetActive(next != InteractionMode.Edit);
            if (Controller) Controller.enabled = !sitting && (next == InteractionMode.FirstPerson || next == InteractionMode.ThirdPerson);
            if (body) body.SetActive(next == InteractionMode.ThirdPerson || (next == InteractionMode.Photo && priorMode == InteractionMode.ThirdPerson));

            if ((next == InteractionMode.FirstPerson || next == InteractionMode.ThirdPerson) && Actor)
            {
                if (Actor.transform.position.y < -7f || Actor.transform.position.y > 23f)
                    Actor.transform.position = new V(-2.19f, 0.1f, -8.5f);
            }

            renderer.Sync(session);
            sound.RefreshTracks(session);
            if (next == InteractionMode.Edit)
                editor.ApplyCamera();
        }

        public InteractionMode PriorMode => priorMode;

        public void StandUp()
        {
            sitting = false;
            if (Controller) Controller.enabled = false;
            if (Actor) Actor.transform.position = returnPos;
            if (Controller) Controller.enabled = true;
            if (body) body.transform.localPosition = V.zero;
        }

        public bool TryEnterAtRay(Ray ray, BuildEditorController editor, bool suppressCursorLock = false)
        {
            if (!Physics.Raycast(ray, out var hit, 140f) || hit.normal.y < 0.8f)
                return false;

            var p = session.ActiveCasa.pieces.Find(a => a.id == hit.collider.name);
            if (hit.collider.gameObject != renderer.TerrainObject &&
                (p == null || !(p.k == "Piso" || p.k == "Sacada" || p.k == "Laje")))
                return false;

            V basePe = hit.point + V.up * 0.043f;
            if (Physics.CheckCapsule(basePe + V.up * Escala.Raio, basePe + V.up * (Escala.Pessoa - Escala.Raio), Escala.Raio))
                return false;

            Actor.transform.position = basePe;
            look = 0f;
            tilt = 3f;
            SetMode(InteractionMode.FirstPerson, editor, suppressCursorLock);
            return true;
        }

        public void UpdateCameraPose(Quaternion rot)
        {
            var pos = Actor.transform.position;
            float dt = Min(0.1f, Time.unscaledDeltaTime);
            float alvo = pos.y + (sitting ? Escala.OlhosSentado : Escala.Olhos);
            if (float.IsNaN(smoothEyeHeight) || Abs(smoothEyeHeight - alvo) > 0.33f)
                smoothEyeHeight = alvo;
            else
                smoothEyeHeight = Lerp(smoothEyeHeight, alvo, 1f - Exp(-18f * dt));

            V eye = new V(pos.x, smoothEyeHeight, pos.z);
            if (!sitting && !prefs.GentleMovement && session.Mode == InteractionMode.FirstPerson)
            {
                float t = Clamp01(moveVelocity.magnitude / 1.55f);
                eye += V.up * (Sin(stepPhase * 2f) * 0.009f * t) + rot * V.right * (Sin(stepPhase) * 0.007f * t);
            }

            if (session.Mode == InteractionMode.ThirdPerson)
            {
                Controller.enabled = false;
                V boom = rot * new V(0.36f, 0.21f, -2.64f).normalized;
                float alvoDist = Physics.SphereCast(eye, 0.21f, boom, out var hit, 2.68f) ? Max(0f, hit.distance - 0.055f) : 2.68f;
                thirdPersonBoom = Min(alvoDist, Lerp(thirdPersonBoom, alvoDist, 1f - Exp(-6f * dt)));
                eye += boom * thirdPersonBoom;
                body.SetActive(thirdPersonBoom > 1.24f);
                Controller.enabled = !sitting;
            }

            cam.transform.SetPositionAndRotation(eye, rot);
            cam.fieldOfView = session.Mode == InteractionMode.FirstPerson ? prefs.FirstPersonFov : 57f;
        }

        public void TickWalk(BuildEditorController editor, bool allowMouseInput = true)
        {
            if (allowMouseInput)
            {
                look += Input.GetAxis("Mouse X") * 2.15f * prefs.MouseSensitivity;
                tilt = Clamp(tilt - Input.GetAxis("Mouse Y") * 1.95f * prefs.MouseSensitivity, -83f, 84f);
                if (session.Mode == InteractionMode.FirstPerson && Input.mouseScrollDelta.y != 0f)
                {
                    prefs.FirstPersonFov = Clamp(prefs.FirstPersonFov - Input.mouseScrollDelta.y * 2f, 50f, 78f);
                    session.Notify("Campo de visão   " + RoundToInt(prefs.FirstPersonFov) + "°");
                }
            }

            var heading = Quaternion.Euler(0, look, 0);
            var rot = Quaternion.Euler(tilt, look, 0);
            V vec = V.ClampMagnitude(new V(prefs.Axis(3, 1), 0, prefs.Axis(0, 2)), 1f);

            if (!sitting)
            {
                Actor.transform.rotation = heading;
                speedY = Controller.isGrounded ? -2f : Max(-15f, speedY - 18f * Time.deltaTime);
                float velocidade = prefs.GentleMovement ? 1.16f : Input.GetKey(KeyCode.LeftShift) ? 2.85f : 1.62f;
                moveVelocity = V.Lerp(moveVelocity, heading * vec * velocidade, 1f - Exp(-Time.deltaTime * 15f));
                var antes = Actor.transform.position;
                Controller.Move((moveVelocity + V.up * speedY) * Min(0.066f, Time.deltaTime));
                V desloc = Actor.transform.position - antes;
                desloc.y = 0f;
                stepPhase += desloc.magnitude * 4.63f;

                if (Abs(Actor.transform.position.x) > 34f || Abs(Actor.transform.position.z) > 34f)
                {
                    Controller.enabled = false;
                    Actor.transform.position = antes;
                    Controller.enabled = true;
                }

                if (desloc.sqrMagnitude > 0.000001f && Controller.isGrounded)
                {
                    walk = stepPhase;
                    if (Time.time > nextStepAt)
                    {
                        sound.PlayTap(2);
                        nextStepAt = Time.time + 0.37f;
                    }
                }
                else
                {
                    walk = 0f;
                }
            }

            for (int j = 0; j < 4; j++)
                limbs[j].localRotation = Quaternion.Euler((j > 1 ? -1 : 1) * (j % 2 == 1 ? -1 : 1) * Sin(walk) * 24f - (sitting && j < 2 ? 80f : 0f), 0f, 0f);

            var pos = Actor.transform.position;
            UpdateCameraPose(rot);

            nearby = null;
            ActiveHint = sitting ? "Levantar" : "";
            float minDist = 2.25f;
            if (!sitting)
            {
                foreach (var p in session.ActiveCasa.pieces)
                {
                    string stableId = CatalogRegistry.ResolveStableId(p);
                    string action = p.k == "Porta" || p.k == "Janela" || p.k == "Portão" ? (p.open ? "Fechar " : "Abrir ") + p.k
                        : CatalogRegistry.IsSeat(p) ? "Sentar"
                        : stableId == CatalogIds.Cat ? "Acariciar"
                        : CatalogRegistry.IsLight(p) ? (p.open ? "Apagar" : "Acender") : "";
                    if (action.Length == 0)
                        continue;

                    var dif = Escala.Alvo(p) - pos;
                    float distance = dif.magnitude;
                    if (distance < minDist && V.Dot(dif.normalized, heading * V.forward) > -0.15f)
                    {
                        nearby = p;
                        ActiveHint = action;
                        minDist = distance;
                    }
                }
            }

            if (Input.GetKeyDown(prefs.Bindings[4]))
            {
                if (sitting)
                {
                    StandUp();
                    return;
                }
                if (nearby == null)
                    return;

                var p = nearby;
                string stableId = CatalogRegistry.ResolveStableId(p);
                if (CatalogRegistry.IsSeat(p))
                {
                    returnPos = pos;
                    sitting = true;
                    Controller.enabled = false;
                    Actor.transform.SetPositionAndRotation(p.pos, p.Rotation * Quaternion.Euler(0, 180, 0));
                    body.transform.localPosition = V.down * 0.27f;
                    look = p.yaw + 180f;
                    walk = 0f;
                }
                else if (stableId == CatalogIds.Cat)
                {
                    session.Notify("Ronrom…");
                    sound.PlayTap(3);
                }
                else
                {
                    editor.ModifyPiece(p, b => b.open = !b.open, "Interagir com " + p.k);
                }
            }
        }

        /// <summary>
        /// Aplica rotação de Modo Foto com clamp explícito de pitch (corrige BUG-03: elimina gimbal lock).
        /// </summary>
        public void RotatePhotoCamera(float deltaYaw, float deltaPitch)
        {
            PhotoYaw += deltaYaw;
            PhotoPitch = Clamp(PhotoPitch + deltaPitch, -85f, 85f);
            cam.transform.rotation = Quaternion.Euler(PhotoPitch, PhotoYaw, 0f);
        }

        public void TickPhoto()
        {
            if (Input.GetMouseButton(1))
                RotatePhotoCamera(Input.GetAxis("Mouse X") * 2f, -Input.GetAxis("Mouse Y") * 2f);

            cam.transform.Translate(new V(prefs.Axis(3, 1), (Input.GetKey(KeyCode.E) ? 1 : 0) - (Input.GetKey(KeyCode.Q) ? 1 : 0), prefs.Axis(0, 2)) * Time.deltaTime * 3f);
            PhotoFov = Clamp(PhotoFov - Input.mouseScrollDelta.y * 3f, 20f, 85f);
            cam.fieldOfView = PhotoFov;

            if (Input.GetKeyDown(KeyCode.Space) && !session.SnapCaptureActive)
                coroutineHost.StartCoroutine(CapturePhoto());
        }

        IEnumerator CapturePhoto()
        {
            session.SnapCaptureActive = true;
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            session.SnapCaptureActive = false;
            if (tex == null)
            {
                session.Notify("Não foi possível capturar a imagem");
                yield break;
            }

            try
            {
                Directory.CreateDirectory(photoFolder);
                File.WriteAllBytes(Path.Combine(photoFolder, DateTime.Now.ToString("yyyyMMdd-HHmmssfff") + ".png"), tex.EncodeToPNG());
                sound.PlayTap(0);
                session.Notify("Foto salva • " + photoFolder);
            }
            catch (IOException)
            {
                session.Notify("Não foi possível gravar a foto");
            }
            finally
            {
                UnityEngine.Object.Destroy(tex);
            }
        }
    }
}
