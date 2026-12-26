using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Casinha.Platform
{
    public sealed class UserPreferences
    {
        public static readonly KeyCode[] DefaultBindings =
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

        public static readonly string[] ActionLabels =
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

        public KeyCode[] Bindings { get; private set; }
        public float MasterVolume = 0.9f;
        public float MusicVolume = 0.72f;
        public float AmbientVolume = 0.85f;
        public float EffectsVolume = 0.58f;
        public float UiVolume = 0.58f;
        public float MouseSensitivity = 1f;
        public float SunElevation = 37f;
        public float FirstPersonFov = 63f;
        public float TextScale = 1f;
        public bool GentleMovement;

        public void Load()
        {
            Bindings = DefaultBindings.Select((k, i) => (KeyCode)PlayerPrefs.GetInt("key" + i, (int)k)).ToArray();
            MasterVolume = AudioListener.volume = PlayerPrefs.GetFloat("master", 0.9f);
            MusicVolume = PlayerPrefs.GetFloat("music", 0.72f);
            AmbientVolume = PlayerPrefs.GetFloat("nature", 0.85f);
            EffectsVolume = PlayerPrefs.GetFloat("fx", 0.58f);
            UiVolume = PlayerPrefs.GetFloat("ui", 0.58f);
            MouseSensitivity = PlayerPrefs.GetFloat("sense", 1f);
            SunElevation = PlayerPrefs.GetFloat("sun", 37f);
            FirstPersonFov = Clamp(PlayerPrefs.GetFloat("campo", 63f), 50f, 78f);
            GentleMovement = PlayerPrefs.GetInt("gentle") == 1;
            TextScale = PlayerPrefs.GetFloat("text", 1f);
        }

        public void Save()
        {
            for (int i = 0; i < Bindings.Length; i++)
                PlayerPrefs.SetInt("key" + i, (int)Bindings[i]);
            PlayerPrefs.SetInt("gentle", GentleMovement ? 1 : 0);
            PlayerPrefs.SetFloat("master", MasterVolume);
            PlayerPrefs.SetFloat("music", MusicVolume);
            PlayerPrefs.SetFloat("nature", AmbientVolume);
            PlayerPrefs.SetFloat("fx", EffectsVolume);
            PlayerPrefs.SetFloat("sense", MouseSensitivity);
            PlayerPrefs.SetFloat("sun", SunElevation);
            PlayerPrefs.SetFloat("campo", FirstPersonFov);
            PlayerPrefs.SetFloat("text", TextScale);
            PlayerPrefs.SetFloat("ui", UiVolume);
            PlayerPrefs.Save();
        }

        public void ResetBindings()
        {
            Bindings = DefaultBindings.ToArray();
        }

        public float Axis(int positiveIndex, int negativeIndex) =>
            (Input.GetKey(Bindings[positiveIndex]) ? 1f : 0f) - (Input.GetKey(Bindings[negativeIndex]) ? 1f : 0f);
    }
}
