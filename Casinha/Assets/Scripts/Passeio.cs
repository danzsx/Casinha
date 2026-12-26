using UnityEngine;
using V = UnityEngine.Vector3;
using System.IO;
using System.Linq;
using static UnityEngine.Mathf;

namespace Casinha
{
    public partial class Jogo
    {
        GameObject actor, body;
        CharacterController cc;
        Transform[] limbs = new Transform[4];
        float look, tilt, speedY, walk, step, fov = 55, volume = .7f, ambient = 1, effects = .5f, sense = 1;
        int prior;
        string hint = "";
        Peca nearby;
        V returnPos;
        bool sitting, snap;
        Quaternion oldRot;
        V oldCam;
        AudioSource bg, nature, fx;
        AudioClip[] taps = new AudioClip[12];
        void InitSound()
        {
            bg = gameObject.AddComponent<AudioSource>();
            fx = gameObject.AddComponent<AudioSource>();
            nature = gameObject.AddComponent<AudioSource>();
            bg.loop = false;
            nature.loop = true;
            volume = PlayerPrefs.GetFloat("music", .72f);
            ambient = PlayerPrefs.GetFloat("nature", .85f);
            effects = PlayerPrefs.GetFloat("fx", .58f);
            sense = PlayerPrefs.GetFloat("sense", 1);
            var rand = new System.Random(777);
            for (int i = 0; i < taps.Length; i++)
            {
                var a = new float[8500];
                float f = new[]
                {
                    740,
                    215,
                    86,
                    990
                }[i / 3] * (1 + i % 3 * .065f);
                float noise = 0;
                for (int j = 0; j < a.Length; j++)
                {
                    float t = j / 44100f;
                    noise = Lerp(noise, (float)rand.NextDouble() - .5f, .38f);
                    a[j] = Min(1, j / 42f) * Exp(-t * (i / 3 == 3 ? 26 : 40)) * (Sin(6.283f * f * t) * .27f + Sin(6.283f * f * 2.17f * t) * .13f + noise * (i / 3 == 2 ? .9f : .16f));
                }

                taps[i] = AudioClip.Create("Toque", a.Length, 1, 44100, false);
                taps[i].SetData(a, 0);
            }

            Music();
        }

        int tap;
        void Sound(int type)
        {
            fx.PlayOneShot(taps[type * 3 + (tap++ % 3)], type == 0 ? uiSound : effects);
        }

        void Music()
        {
            string song = menu ? "Menu" : mode == 0 ? "Obra" : "Passeio";
            if (!bg.clip || bg.clip.name != song)
            {
                nextSong = 0;
                bg.clip = Resources.Load<AudioClip>(song);
                bg.Play();
            }

            string n = new[]
            {
                "Serra",
                "Rua",
                "Mar"
            }[lot];
            if (!nature.clip || nature.clip.name != n)
            {
                nature.clip = Resources.Load<AudioClip>(n);
                nature.Play();
            }

            Volumes();
        }

        void Volumes()
        {
            bg.volume = volume * (menu ? .69f : mode == 0 ? .43f : .22f);
            nature.volume = ambient * (lot == 2 ? .62f : 1);
        }

        void Spawn()
        {
            if (actor)
            {
                foreach (var mesh in actor.GetComponentsInChildren<MeshFilter>(true))
                    Destroy(mesh.sharedMesh);
                Destroy(actor);
            }

            actor = new GameObject("Morador");
            cc = actor.AddComponent<CharacterController>();
            cc.radius = Escala.Raio;
            cc.height = Escala.Pessoa;
            cc.center = V.up * (Escala.Pessoa * .5f + .008f);
            cc.stepOffset = .235f;
            cc.skinWidth = .021f;
            cc.minMoveDistance = 0;
            andarVel = V.zero;
            speedY = passos = 0;
            actor.transform.position = new V(-2.19f, .06f, -8.52f);
            look = 0;
            tilt = 1.5f;
            sitting = false;
            Dress();
            actor.SetActive(false);
        }

        void Dress()
        {
            if (body)
            {
                foreach (var m in body.GetComponentsInChildren<MeshFilter>())
                    Destroy(m.sharedMesh);
                Destroy(body);
            }

            int skin = new[]
            {
                0xffc28f,
                0xd68e59,
                0x955032,
                0x603727
            }[casa.skin % 4], shirt = Oficina.palette[casa.shirt % 24], hair = new[]
            {
                0x40281e,
                0x231c18,
                0xa24c26,
                0xffd181
            }[casa.hair % 4];
            var f = new Oficina();
            f.Rod(V.up * 1.26f, V.up * 1.47f, .084f, skin);
            f.Ball(0, 1.106f, 0, .468f, .621f, .326f, shirt, 18);
            f.Rod(V.up * .86f, V.up * 1.16f, .201f, shirt, .19f, 20);
            f.Rod(V.up * .851f, V.up * .892f, .208f, 0x8f4d30, .208f, 20);
            f.Rod(V.up * 1.378f, V.up * 1.41f, .118f, Forma.Tint(shirt, .71f), .094f, 20);
            for (int n = 0; n < 8; n++)
            {
                float a = n * PI / 4;
                f.Ball(Cos(a) * .025f, 1.236f + .025f * Sin(a), -.155f, .031f, .032f, .014f, 0xffb927, 8);
            }

            f.Ball(0, 1.22f, -.15f, .017f, .03f, .019f, 0xfff3d2);
            f.Ball(0, .83f, 0, .43f, .29f, .32f, 0x24455e);
            f.Ball(0, 1.568f, 0, .315f, .368f, .326f, skin, 16);
            f.Ball(0, 1.648f, -.05f, .361f, .264f, .374f, hair, 14);
            for (int n = 0; n < 11; n++)
            {
                float a = n * .351f - .19f;
                f.Ball(Cos(a) * .13f, 1.602f + .018f * Sin(n * 2), -.057f - Sin(a) * .118f, .117f, .154f, .112f, hair, 10);
            }

            if (casa.hair % 2 == 1)
                f.Ball(0, 1.4f, -.14f, .43f, .57f, .23f, hair, 12);
            foreach (int s in new[]
            {
                -1,
                1
            }

            )
            {
                f.Ball(s * .073f, 1.612f, .147f, .029f, .05f, .027f, 0x38281f);
                f.Ball(.16f * s, 1.578f, 0, .058f, .085f, .08f, skin);
            }

            body = Show(f, "Pessoa", false);
            body.transform.SetParent(actor.transform, false);
            for (int i = 0; i < 4; i++)
            {
                bool arm = i > 1;
                f = new Oficina();
                f.Rod(V.zero, V.down * (arm ? .53f : .73f), arm ? .072f : .098f, arm ? skin : 0x24455e, arm ? .049f : .063f);
                if (arm)
                {
                    f.Ball(0, -.023f, 0, .19f, .19f, .195f, shirt, 12);
                    f.Rod(V.zero, V.down * .21f, .095f, shirt, .086f, 14);
                    f.Rod(V.down * .195f, V.down * .222f, .09f, Forma.Tint(shirt, .78f), .086f, 14);
                }

                f.Ball(0, arm ? -.545f : -.74f, arm ? 0 : .04f, arm ? .115f : .15f, .13f, arm ? .109f : .25f, arm ? skin : 0x582c1f);
                var a = Show(f, "Membro", false).transform;
                limbs[i] = a;
                a.SetParent(body.transform, false);
                a.localPosition = new V((i % 2 == 0 ? -1 : 1) * (arm ? .237f : .108f), arm ? 1.29f : .82f, 0);
            }
        }

        void CursorMode()
        {
            bool lockIt = !testing && !menu && !paused && (mode == 1 || mode == 2);
            Cursor.visible = !lockIt;
            Cursor.lockState = lockIt ? CursorLockMode.Locked : CursorLockMode.None;
        }

        void Mode(int n)
        {
            cam.orthographic = false;
            if (n == 2 && mode != 3)
                tilt = Clamp(tilt + 8, -80, 80);
            if (n == 1 && mode == 2)
                tilt = Clamp(tilt - 8, -80, 80);
            if (n == 1 || n == 2)
            {
                braco = 2.62f;
                alturaSuave = float.NaN;
                andarVel = V.zero;
                speedY = 0;
            }

            if (n == 3)
            {
                prior = mode;
                oldCam = cam.transform.position;
                oldRot = cam.transform.rotation;
                fov = cam.fieldOfView;
            }

            if (mode == 3 && n == prior)
                cam.transform.SetPositionAndRotation(oldCam, oldRot);
            if (n == 0 && sitting)
                Stand();
            mode = n;
            ResetTool();
            sel = null;
            paused = false;
            panel = "";
            CursorMode();
            gridObj.SetActive(grid && n == 0);
            actor.SetActive(n != 0);
            cc.enabled = !sitting && (n == 1 || n == 2);
            body.SetActive(n == 2 || n == 3 && prior == 2);
            if (n == 1 || n == 2)
            {
                if (actor.transform.position.y < -7 || actor.transform.position.y > 23)
                    actor.transform.position = new V(-2.19f, .1f, -8.5f);
            }

            Sync();
            Music();
            if (n == 0)
                CameraEdit();
        }

        void Stand()
        {
            sitting = false;
            cc.enabled = false;
            actor.transform.position = returnPos;
            cc.enabled = true;
            body.transform.localPosition = V.zero;
        }

        V andarVel;
        float braco, alturaSuave, passos, campo = 63;
        void Olhar(Quaternion rot)
        {
            var pos = actor.transform.position;
            float dt = Min(.1f, Time.unscaledDeltaTime);
            float alvo = pos.y + (sitting ? 1.16f : Escala.Olhos);
            if (float.IsNaN(alturaSuave) || Abs(alturaSuave - alvo) > .33f)
                alturaSuave = alvo;
            else
                alturaSuave = Lerp(alturaSuave, alvo, 1 - Exp(-18 * dt));
            V eye = new V(pos.x, alturaSuave, pos.z);
            if (!sitting && !gentle && mode == 1)
            {
                float t = Clamp01(andarVel.magnitude / 1.55f);
                eye += V.up * (Sin(passos * 2) * .009f * t) + rot * V.right * (Sin(passos) * .007f * t);
            }

            if (mode == 2)
            {
                cc.enabled = false;
                V boom = rot * new V(.36f, .21f, -2.64f).normalized;
                float alvoDist = Physics.SphereCast(eye, .21f, boom, out var hit, 2.68f) ? Max(0, hit.distance - .055f) : 2.68f;
                braco = Min(alvoDist, Lerp(braco, alvoDist, 1 - Exp(-6 * dt)));
                eye += boom * braco;
                body.SetActive(braco > 1.24f);
                cc.enabled = !sitting;
            }

            cam.transform.SetPositionAndRotation(eye, rot);
            cam.fieldOfView = mode == 1 ? campo : 57;
        }

        void Walk()
        {
            if (!testing)
            {
                look += Input.GetAxis("Mouse X") * 2.15f * sense;
                tilt = Clamp(tilt - Input.GetAxis("Mouse Y") * 1.95f * sense, -83, 84);
                if (mode == 1 && Input.mouseScrollDelta.y != 0)
                {
                    campo = Clamp(campo - Input.mouseScrollDelta.y * 2, 50, 78);
                    Note("Campo de visão   " + RoundToInt(campo) + "°");
                }
            }

            var heading = Quaternion.Euler(0, look, 0);
            var rot = Quaternion.Euler(tilt, look, 0);
            V vec = V.ClampMagnitude(new V(Axis(3, 1), 0, Axis(0, 2)), 1);
            if (!sitting)
            {
                actor.transform.rotation = heading;
                speedY = cc.isGrounded ? -2 : Max(-15, speedY - 18 * Time.deltaTime);
                float velocidade = gentle ? 1.16f : Input.GetKey(KeyCode.LeftShift) ? 2.85f : 1.62f;
                andarVel = V.Lerp(andarVel, heading * vec * velocidade, 1 - Exp(-Time.deltaTime * 15));
                var antes = actor.transform.position;
                cc.Move((andarVel + V.up * speedY) * Min(.066f, Time.deltaTime));
                V desloc = actor.transform.position - antes;
                desloc.y = 0;
                passos += desloc.magnitude * 4.63f;
                if (Abs(actor.transform.position.x) > 34 || Abs(actor.transform.position.z) > 34)
                {
                    cc.enabled = false;
                    actor.transform.position = antes;
                    cc.enabled = true;
                }

                if (desloc.sqrMagnitude > .000001f && cc.isGrounded)
                {
                    walk = passos;
                    if (Time.time > step)
                    {
                        Sound(2);
                        step = Time.time + .37f;
                    }
                }
                else
                    walk = 0;
            }

            for (int j = 0; j < 4; j++)
                limbs[j].localRotation = Quaternion.Euler((j > 1 ? -1 : 1) * (j % 2 == 1 ? -1 : 1) * Sin(walk) * 24 - (sitting && j < 2 ? 80 : 0), 0, 0);
            var pos = actor.transform.position;
            Olhar(rot);
            nearby = null;
            hint = sitting ? "Levantar" : "";
            float min = 2.25f;
            if (!sitting)
                foreach (var p in casa.pieces)
                {
                    var ix = Oficina.Index(p);
                    string action = p.k == "Porta" || p.k == "Janela" || p.k == "Portão" ? (p.open ? "Fechar " : "Abrir ") + p.k : ix >= 0 && ix < 8 ? "Sentar" : ix == 58 ? "Acariciar" : ix >= 76 && ix < 88 ? (p.open ? "Apagar" : "Acender") : "";
                    if (action.Length == 0)
                        continue;
                    var dif = Escala.Alvo(p) - pos;
                    float distance = dif.magnitude;
                    if (distance < min && V.Dot(dif.normalized, heading * V.forward) > -.15f)
                    {
                        nearby = p;
                        hint = action;
                        min = distance;
                    }
                }

            if (Input.GetKeyDown(bindings[4]))
            {
                if (sitting)
                {
                    Stand();
                    return;
                }

                if (nearby == null)
                    return;
                var p = nearby;
                int ix = Oficina.Index(p);
                if (ix >= 0 && ix < 8)
                {
                    returnPos = pos;
                    sitting = true;
                    cc.enabled = false;
                    actor.transform.SetPositionAndRotation(p.pos, p.Rotation * Quaternion.Euler(0, 180, 0));
                    body.transform.localPosition = V.down * .27f;
                    look = p.yaw + 180;
                    walk = 0;
                }
                else if (ix == 58)
                {
                    Note("Ronrom…");
                    Sound(3);
                }
                else
                    Modify(p, b => b.open = !b.open);
            }
        }

        void Photo()
        {
            if (Input.GetMouseButton(1))
                cam.transform.rotation = Quaternion.Euler(cam.transform.eulerAngles.x - Input.GetAxis("Mouse Y") * 2, cam.transform.eulerAngles.y + Input.GetAxis("Mouse X") * 2, 0);
            cam.transform.Translate(new V(Axis(3, 1), (Input.GetKey(KeyCode.E) ? 1 : 0) - (Input.GetKey(KeyCode.Q) ? 1 : 0), Axis(0, 2)) * Time.deltaTime * 3);
            fov = Clamp(fov - Input.mouseScrollDelta.y * 3, 20, 85);
            cam.fieldOfView = fov;
            if (Input.GetKeyDown(KeyCode.Space) && !snap)
                StartCoroutine(Capture());
        }

        System.Collections.IEnumerator Capture()
        {
            snap = true;
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            snap = false;
            if (tex == null)
            {
                Note("Não foi possível capturar a imagem");
                yield break;
            }

            try
            {
                var path = Path.Combine(Folder, "Fotos");
                Directory.CreateDirectory(path);
                File.WriteAllBytes(Path.Combine(path, System.DateTime.Now.ToString("yyyyMMdd-HHmmssfff") + ".png"), tex.EncodeToPNG());
                Sound(0);
                Note("Foto salva • " + path);
            }
            catch (IOException)
            {
                Note("Não foi possível gravar a foto");
            }
            finally
            {
                Destroy(tex);
            }
        }

        void Update()
        {
            Ambience();
            if (menu || testing || rebind >= 0)
                return;
            if (dirty && Time.unscaledTime > autosave && !placing)
                Save(true);
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (mode == 3)
                    Mode(prior);
                else if (visitar || terra || placing || cat >= 0 || link != "")
                    ResetTool();
                else if (mode != 0)
                    Mode(0);
                else if (sel != null)
                    Select(null);
                else
                {
                    paused = !paused;
                    panel = "";
                    CursorMode();
                }

                return;
            }

            if (paused || GUIUtility.keyboardControl != 0 && cat >= 0)
                return;
            if (Input.GetKeyDown(bindings[6]) && mode != 3)
                Mode(3);
            if (Input.GetKeyDown(bindings[7]) && mode != 3)
                Mode((mode + 1) % 3);
            if (mode == 0)
                Edit();
            else if (mode == 3)
                Photo();
            else
                Walk();
        }
    }
}
