using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha
{
    [System.Serializable]
    public class Colina
    {
        public float x, z, raio, delta;
    }

    public static class Paisagem
    {
        static float Rampa(float a, float b, float t) => SmoothStep(0, 1, InverseLerp(a, b, t));
        public static float Altura(Casa c, float x, float z)
        {
            float borda = Max(Abs(x) - 7.4f, Max(z - 7.6f, -z - 8.7f));
            float nivel = -.058f;
            if (c.terrenoNatural)
            {
                float r = Rampa(0, 9, borda), n = PerlinNoise(5.1f + x * .086f, 14 + z * .099f);
                float encosta = c.scene == 0 ? (.094f * (z - 3) - .061f * x + 3.7f * n) : c.scene == 1 ? (.034f * x + .045f * z + 1.2f * n) : (.78f * n + .035f * z);
                nivel += r * encosta - .085f * Rampa(5, 7.4f, Abs(x));
                nivel -= .11f * Rampa(5.65f, 7.46f, -z);
                if (z <= -7.5f && z >= -15f)
                {
                    float rua = .55f * Sin(.11f * x) * Rampa(4, 20, Abs(x));
                    nivel = -.19f + rua - .135f * Rampa(9, 9.5f, -z) - .07f * Rampa(13.5f, 15, -z);
                }

                if (c.scene == 2 && z < -15)
                    nivel = -.38f - .2f * (-15 - z);
            }

            if (c.relevo != null)
                foreach (var t in c.relevo)
                {
                    float a = (x - t.x) / t.raio, b = (z - t.z) / t.raio;
                    float f = Max(0, 1 - a * a - b * b);
                    nivel = Lerp(nivel, t.delta == 0 ? -.058f : nivel + t.delta, f * f * (3 - 2 * f));
                }

            return Clamp(nivel, -7, 9);
        }

        public static bool Terreo(Peca p) => (p.k == "Piso" || p.k == "Laje") && Abs(p.pos.y) < .025f;
        public static Forma Solo(Casa c)
        {
            var f = new Forma();
            const int n = 160;
            V[, ] pontos = new V[n + 1, n + 1];
            for (int i = 0; i <= n; i++)
                for (int j = 0; j <= n; j++)
                {
                    float x = i * .5f - 40, z = j * .5f - 40;
                    pontos[i, j] = new V(x, Altura(c, x, z), z);
                }

            // Keep a level base directly beneath each ground floor and feather it into the slope.
            if (c.terrenoNatural)
                foreach (var piso in c.pieces)
                {
                    if (!Terreo(piso))
                        continue;
                    int x = RoundToInt(piso.pos.x * 2) + n / 2, z = RoundToInt(piso.pos.z * 2) + n / 2;
                    int step = CeilToInt(piso.w + piso.d + Abs(piso.curve) * 2) + 6;
                    var inv = Quaternion.Inverse(piso.Rotation);
                    for (int i = Max(0, x - step); i <= Min(n, x + step); i++)
                        for (int j = Max(0, z - step); j <= Min(n, z + step); j++)
                        {
                            V p = inv * (pontos[i, j] - piso.pos);
                            float margem = Max(Abs(p.x) - piso.w * .5f, Abs(p.z + piso.curve * Clamp01(1 - 4 * p.x * p.x / (piso.w * piso.w))) - piso.d * .5f);
                            if (margem > 2 || pontos[i, j].z < -7.45f)
                                continue;
                            pontos[i, j].y = Lerp(-.058f, pontos[i, j].y, Rampa(.45f, 2, margem));
                        }
                }

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    V a = pontos[i, j];
                    bool calcada = a.z >= -9 && a.z < -7.5f, via = a.z >= -15 && a.z < -9;
                    int cor = calcada ? 0xd8bb94 : via ? 0x96867a : c.scene == 2 ? 0xe8c78a : 0x90ae60;
                    float tom = via || calcada ? .98f + .05f * Sin(i * 762 + j * 22) : .80f + .39f * PerlinNoise(35 + a.x * .26f, 10 + a.z * .26f);
                    f.Q(a, pontos[i, j + 1], pontos[i + 1, j + 1], pontos[i + 1, j], Forma.Tint(cor, tom));
                }

            return f;
        }

        public static Forma Horizonte(Casa c)
        {
            var f = new Forma();
            var rng = new System.Random(1981 + c.scene);
            float R() => (float)rng.NextDouble();
            float H(float x, float z) => Altura(c, x, z);
            for (int i = -35; i < 35; i++)
            {
                float x = i + .5f;
                f.Box(x, H(x, -9) - .038f, -9, .985f, .11f, .15f, 0xe2d2b2);
                for (int j = 0; j < 3; j++)
                {
                    float z = -7.75f - j * .5f;
                    f.Box(x, H(x, z) - .031f, z, .986f, .086f, .485f, Forma.Tint(0xd5c0a5, .88f + .18f * R()));
                }
            }

            // Distant ridges with staggered silhouettes.
            for (int ring = 0; ring < 3; ring++)
            {
                V prev = V.zero;
                for (int i = 0; i <= 160; i++)
                {
                    float a = i * PI / 80, rad = 35 + ring * 8;
                    float h = 3 + ring * 3 + PerlinNoise(9 + ring + Sin(a) * 2, 12 + Cos(a) * 2) * 11;
                    if (c.scene == 2)
                        h = Lerp(-7, h, Rampa(-.4f, .56f, Cos(a)));
                    V v = new V(rad * Sin(a), h, rad * Cos(a));
                    if (i > 0)
                        f.Q(new V(prev.x, -10, prev.z), prev, v, new V(v.x, -10, v.z), ring == 0 ? 0x78a078 : ring == 1 ? 0x72a294 : 0x89ac9f);
                    prev = v;
                }
            }

            if (c.scene == 2)
            {
                f.Box(0, -.96f, -65, 180, .1f, 97, 0x399aa9);
                for (int i = 0; i < 240; i++)
                    f.Box(62 * R() - 31, -.90f, -18 - 19 * R(), .5f + R() * 3, .012f, .041f, i % 4 == 0 ? 0xfff3d2 : 0x7bc5c0);
            }

            for (int i = 0; i < 95; i++)
            {
                float x = R() * 62 - 31, z = R() * 36 - 7;
                if (Abs(x) < 11 && z < 12)
                    continue;
                if (c.scene == 1 && z < 9 && Abs(x) < 24)
                    continue;
                float y = H(x, z), h = 2.8f + R() * 4.7f;
                V foot = new V(x, y - .42f, z), top = foot + new V(.23f, h, .2f);
                f.Rod(foot, top, .22f, 0x764e35, .095f, 7);
                for (int j = 0; j < 10; j++)
                {
                    float a = j * 2.4f;
                    V p = top + new V(Cos(a) * 1.56f, R() * 2 - .76f, Sin(a) * 1.56f);
                    f.Rod(top - V.up * 1.74f, p, .074f, 0x704326, .025f, 5);
                    if (c.scene == 2)
                    {
                        V right = new V(-Sin(a), 0, Cos(a)) * .49f, mid = top + new V(Cos(a) * 1.44f, 1, Sin(a) * 1.44f);
                        V tip = top + new V(Cos(a) * 3.05f, -.51f, Sin(a) * 3.05f);
                        foreach (int s in new[]
                        {
                            -1,
                            1
                        }

                        )
                            f.Q(top, mid + right * s, tip, mid + V.up * .19f, Forma.Tint(0x44835a, .76f + R() * .52f));
                    }
                    else
                        f.Ball(p.x, p.y, p.z, 2.64f, 1.94f, 2.95f, Forma.Tint(j % 2 == 0 ? 0x60894c : 0x377957, .81f + R() * .48f), 9);
                }
            }

            if (c.scene == 1)
                for (int s = -1; s <= 1; s += 2)
                    for (int i = 0; i < 3; i++)
                    {
                        float x = s * (13 + 8 * i), z = -.31f, y = H(x, z);
                        f.Box(x, y + .96f, z, 6.7f, 4.26f, 7, Oficina.palette[1 + i]);
                        foreach (int k in new[]
                        {
                            -1,
                            1
                        }

                        )
                        {
                            f.Bar(new V(x + k * 1.79f, y + 3.73f, z), new V(3.98f, .23f, 7.67f), Quaternion.Euler(0, 0, -k * 22), 0xb55b37);
                            f.Box(x + k * 1.96f, y + 1.56f, z - 3.53f, 1.42f, 1.39f, .12f, 0x257760);
                        }

                        f.Box(x, y + 1.06f, z - 3.54f, 1.21f, 2.2f, .12f, 0x804529);
                    }

            for (int i = 0; i < 4400; i++)
            {
                float x = R() * 42 - 21, z = R() * 26 - 7.4f;
                if (Abs(x) < 8.8f && z < 8.5f)
                    continue;
                float y = H(x, z);
                if (c.pieces.Exists(p => Terreo(p) && Abs(x - p.pos.x) < p.w * .5f + .7f && Abs(z - p.pos.z) < p.d * .5f + .7f))
                    continue;
                for (int j = 0; j < 3; j++)
                {
                    V v = new V(x, y - .036f, z), tip = v + new V(R() * .34f - .17f, .14f + R() * .29f, R() * .32f - .16f);
                    f.Q(v - V.right * .044f, tip, v + V.right * .044f, v, j == 1 ? 0xa1b953 : 0x709248);
                }
            }

            return f;
        }
    }
}
