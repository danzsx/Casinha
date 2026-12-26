using System.Linq;
using UnityEngine;
using Casinha.Core;
using static UnityEngine.Mathf;

namespace Casinha.Audio
{
    public sealed class SoundscapeController
    {
        readonly AudioSource bg;
        readonly AudioSource nature;
        readonly AudioSource fx;
        readonly AudioClip[] taps = new AudioClip[12];

        int tapIndex;
        float insideFactor = 1f;
        float nextMuffleCheck;
        float nextSongAt;

        public float MusicVolume = 0.72f;
        public float AmbientVolume = 0.85f;
        public float EffectsVolume = 0.58f;
        public float UiVolume = 0.58f;

        public SoundscapeController(GameObject host)
        {
            bg = host.AddComponent<AudioSource>();
            fx = host.AddComponent<AudioSource>();
            nature = host.AddComponent<AudioSource>();
            bg.loop = false;
            nature.loop = true;

            var rand = new System.Random(777);
            for (int i = 0; i < taps.Length; i++)
            {
                var a = new float[8500];
                float f = new[] { 740f, 215f, 86f, 990f }[i / 3] * (1 + i % 3 * 0.065f);
                float noise = 0;
                for (int j = 0; j < a.Length; j++)
                {
                    float t = j / 44100f;
                    noise = Lerp(noise, (float)rand.NextDouble() - 0.5f, 0.38f);
                    a[j] = Min(1f, j / 42f) * Exp(-t * (i / 3 == 3 ? 26f : 40f)) *
                           (Sin(6.283f * f * t) * 0.27f + Sin(6.283f * f * 2.17f * t) * 0.13f + noise * (i / 3 == 2 ? 0.9f : 0.16f));
                }

                taps[i] = AudioClip.Create("Toque", a.Length, 1, 44100, false);
                taps[i].SetData(a, 0);
            }
        }

        public void PlayTap(int type)
        {
            if (fx == null)
                return;
            int idx = Clamp(type, 0, 3) * 3 + (tapIndex++ % 3);
            fx.PlayOneShot(taps[idx], type == 0 ? UiVolume : EffectsVolume);
        }

        public void RefreshTracks(GameSession session)
        {
            string song = session.InMenu ? "Menu" : session.Mode == InteractionMode.Edit ? "Obra" : "Passeio";
            if (!bg.clip || bg.clip.name != song)
            {
                nextSongAt = 0;
                bg.clip = Resources.Load<AudioClip>(song);
                if (bg.clip)
                    bg.Play();
            }

            string n = GameSession.LotNames[Clamp(session.Lot, 0, GameSession.LotNames.Length - 1)];
            string envClip = n == "Litoral" ? "Mar" : n;
            if (!nature.clip || nature.clip.name != envClip)
            {
                nature.clip = Resources.Load<AudioClip>(envClip);
                if (nature.clip)
                    nature.Play();
            }

            ApplyVolumes(session);
        }

        public void ApplyVolumes(GameSession session)
        {
            if (bg)
                bg.volume = MusicVolume * (session.InMenu ? 0.69f : session.Mode == InteractionMode.Edit ? 0.43f : 0.22f);
            if (nature)
                nature.volume = AmbientVolume * (session.Lot == 2 ? 0.62f : 1f);
        }

        public void Tick(GameSession session, Transform actorTransform)
        {
            if (!nature)
                return;

            if (!session.InMenu && (session.Mode == InteractionMode.FirstPerson || session.Mode == InteractionMode.ThirdPerson) && actorTransform)
            {
                if (Time.unscaledTime >= nextMuffleCheck)
                {
                    nextMuffleCheck = Time.unscaledTime + 0.32f;
                    Vector3 p = actorTransform.position + Vector3.up * 1.5f;
                    bool covered = Physics.Raycast(p, Vector3.up, 9f);
                    insideFactor = covered
                        ? (session.ActiveCasa.pieces.Any(w => w.k == "Janela" && w.open && Vector3.Distance(p, w.pos) < 5f) ? 0.73f : 0.38f)
                        : 1f;
                }
            }
            else
            {
                insideFactor = 1f;
            }

            nature.volume = MoveTowards(nature.volume, AmbientVolume * (session.Lot == 2 ? 0.62f : 1f) * insideFactor, Time.unscaledDeltaTime * 0.55f);

            if (bg && bg.clip && !bg.isPlaying && Time.unscaledTime > nextSongAt)
            {
                if (nextSongAt == 0)
                    nextSongAt = Time.unscaledTime + (session.InMenu ? 4f : 12f);
                else
                {
                    nextSongAt = 0;
                    bg.Play();
                }
            }
        }
    }
}
