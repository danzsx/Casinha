using UnityEngine;
using System.Linq;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha
{
    public partial class Jogo
    {
        readonly KeyCode[] defaults =
        {
            KeyCode.W,
            KeyCode.A,
            KeyCode.S,
            KeyCode.D,
            KeyCode.E,
            KeyCode.R,
            KeyCode.F,
            KeyCode.Tab
        };
        readonly string[] actions =
        {
            "Avançar",
            "Esquerda",
            "Recuar",
            "Direita",
            "Interagir",
            "Girar peça",
            "Fotografia",
            "Câmera"
        };
        KeyCode[] bindings;
        int rebind = -1;
        float master = 1, uiSound = .65f, typeSize = 1;
        bool gentle;
        float Axis(int positive, int negative) => (Input.GetKey(bindings[positive]) ? 1 : 0) - (Input.GetKey(bindings[negative]) ? 1 : 0);
        void Settings()
        {
            bindings = defaults.Select((k, i) => (KeyCode)PlayerPrefs.GetInt("key" + i, (int)k)).ToArray();
            master = AudioListener.volume = PlayerPrefs.GetFloat("master", .9f);
            uiSound = PlayerPrefs.GetFloat("ui", .58f);
            day = PlayerPrefs.GetFloat("sun", 37);
            campo = Clamp(PlayerPrefs.GetFloat("campo", 63), 50, 78);
            gentle = PlayerPrefs.GetInt("gentle") == 1;
            typeSize = PlayerPrefs.GetFloat("text", 1);
        }

        void Persist()
        {
            for (int i = 0; i < bindings.Length; i++)
                PlayerPrefs.SetInt("key" + i, (int)bindings[i]);
            PlayerPrefs.SetInt("gentle", gentle ? 1 : 0);
            PlayerPrefs.SetFloat("master", master);
            PlayerPrefs.SetFloat("sun", day);
            PlayerPrefs.SetFloat("campo", campo);
            PlayerPrefs.SetFloat("text", typeSize);
            PlayerPrefs.SetFloat("ui", uiSound);
            PlayerPrefs.Save();
        }

        void Controls(float x, float y)
        {
            Event ev = Event.current;
            if (rebind >= 0 && ev.type == EventType.KeyDown && ev.keyCode != KeyCode.None)
            {
                var key = ev.keyCode;
                if (key != KeyCode.Escape && key != KeyCode.LeftControl && key != KeyCode.LeftShift && key != KeyCode.Delete && key != KeyCode.Space)
                {
                    int swap = System.Array.IndexOf(bindings, key);
                    if (swap >= 0)
                        bindings[swap] = bindings[rebind];
                    bindings[rebind] = key;
                }

                rebind = -1;
                ev.Use();
            }

            for (int i = 0; i < 8; i++)
                if (Btn(actions[i] + "   " + (rebind == i ? "…" : bindings[i].ToString()), x + i % 2 * 248, y + i / 2 * 47, 237, 41, rebind == i))
                    rebind = i;
            master = Slider("Volume geral", master, 0, 1, x, y + 194, 232);
            AudioListener.volume = master;
            uiSound = Slider("Interface", uiSound, 0, 1, x + 246, y + 194, 232);
            typeSize = Slider("Tamanho do texto", typeSize, .93f, 1.12f, x, y + 252, 232);
            if (Btn("Movimento suave", x + 246, y + 261, 232, 40, gentle))
                gentle = !gentle;
            if (Btn("Restaurar teclas", x, y + 330, 236, 42))
            {
                bindings = defaults.ToArray();
                rebind = -1;
            }

            if (Btn("Salvar e voltar", x + 246, y + 330, 236, 42, true))
            {
                Persist();
                panel = "Opções";
                rebind = -1;
            }

            campo = Slider("Campo de visão em primeira pessoa   " + RoundToInt(campo) + "°", campo, 50, 78, x, y + 388, 478);
        }

        float inside, muffle;
        void Ambience()
        {
            if (!nature)
                return;
            if (!menu && (mode == 1 || mode == 2))
            {
                if (Time.unscaledTime >= muffle)
                {
                    muffle = Time.unscaledTime + .32f;
                    V p = actor.transform.position + V.up * 1.5f;
                    bool covered = Physics.Raycast(p, V.up, 9);
                    inside = covered ? (casa.pieces.Any(w => w.k == "Janela" && w.open && V.Distance(p, w.pos) < 5) ? .73f : .38f) : 1;
                }
            }
            else
                inside = 1;
            nature.volume = MoveTowards(nature.volume, ambient * (lot == 2 ? .62f : 1) * inside, Time.unscaledDeltaTime * .55f);
            if (bg.clip && !bg.isPlaying && Time.unscaledTime > nextSong)
            {
                if (nextSong == 0)
                    nextSong = Time.unscaledTime + (menu ? 4 : 12);
                else
                {
                    nextSong = 0;
                    bg.Play();
                }
            }
        }

        float nextSong;
    }
}
