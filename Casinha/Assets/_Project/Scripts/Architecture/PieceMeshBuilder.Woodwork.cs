using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha.Architecture
{
    public partial class PieceMeshBuilder
    {
        void ArcoMadeira(V a, V b, V c, float raio, int cor)
        {
            V prev = a;
            for (int j = 1; j <= 16; j++)
            {
                float t = j / 16f;
                V next = V.Lerp(V.Lerp(a, b, t), V.Lerp(b, c, t), t);
                Rod(prev, next, raio, cor, -1, 8);
                prev = next;
            }
        }

        void Almofada(V center, V size, int color, float lean = 0)
        {
            var rot = Quaternion.Euler(lean, 0, 0);
            float FormaCurva(float a) => Sign(a) * Pow(Abs(a), 0.43f);
            V Pt(float t, float v)
            {
                var p = new V(FormaCurva(Cos(t) * Cos(v)), FormaCurva(Sin(v)), FormaCurva(Sin(t) * Cos(v)));
                return center + rot * V.Scale(size, p) * 0.5f;
            }

            for (int i = 0; i < 20; i++)
                for (int j = 0; j < 10; j++)
                {
                    float t = PI * i / 10, b = t + PI / 10, v = PI * j / 10 - PI / 2, w = v + PI / 10;
                    Q(Pt(t, v), Pt(t, w), Pt(b, w), Pt(b, v), Tint(color, 0.91f + 0.11f * Sin(PI * j / 10)));
                }
        }

        void Poltrona(int c)
        {
            foreach (int s in new[] { -1, 1 })
            {
                float x = s * 0.354f;
                ArcoMadeira(new V(x, 0.031f, -0.395f), new V(x, 1.37f, -0.365f), new V(x, 0.025f, 0.417f), 0.039f, 0x994821);
                Rod(new V(x, 0.417f, -0.35f), new V(x, 0.402f, 0.34f), 0.035f, wood);
                Rod(new V(x, 0.38f, 0.195f), new V(x, 1.01f, 0.419f), 0.033f, wood);
            }

            for (int j = 0; j < 15; j++)
            {
                float x = (j - 7) * 0.045f;
                int tint = Tint(c, 1 + (j % 4) * 0.095f);
                Box(x, 0.446f, -0.06f, 0.044f, 0.041f, 0.62f, tint);
                Bar(new V(x, 0.71f, 0.313f), new V(0.044f, 0.604f, 0.035f), Quaternion.Euler(20, 0, 0), tint);
            }

            for (int j = 0; j < 12; j++)
            {
                int color = Tint(c, j % 3 == 0 ? 0.83f : 1.17f);
                Box(0, 0.467f, -0.343f + j * 0.052f, 0.68f, 0.005f, 0.028f, color);
                Bar(new V(0, 0.45f + j * 0.048f, 0.196f + j * 0.0175f), new V(0.674f, 0.028f, 0.012f), Quaternion.Euler(20, 0, 0), color);
            }

            Rod(new V(-0.357f, 0.997f, 0.42f), new V(0.357f, 0.997f, 0.42f), 0.031f, wood);
            Almofada(new V(0.061f, 0.66f, 0.134f), new V(0.484f, 0.381f, 0.163f), 0xDF6136, 19);
        }

        void MesaPalha(int c)
        {
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 26; i++)
                {
                    float a = i * PI / 13;
                    V Pt(float t, float y, float r) => new V(Cos(t) * r, y, Sin(t) * r);
                    V meio = Pt(a, 0.34f, 0.155f);
                    Rod(Pt(a + s * 0.41f, 0.028f, 0.255f), meio, 0.009f, 0xBA7136, -1, 5);
                    Rod(meio, Pt(a - s * 0.41f, 0.687f, 0.29f), 0.009f, 0xB77638, -1, 5);
                }

            Rod(V.up * 0.015f, V.up * 0.045f, 0.27f, 0xBA753D, -1, 32);
            Rod(V.up * 0.31f, V.up * 0.368f, 0.167f, 0xD69B55, -1, 32);
            Rod(V.up * 0.68f, V.up * 0.744f, 0.316f, c, 0.334f, 32);
            Rod(V.up * 0.744f, V.up * 0.76f, 0.332f, 0xE1A251, -1, 32);
        }

        void Tapete(int c)
        {
            for (int i = 0; i < 68; i++)
            {
                int cor = i < 26 ? 0xECC075 : i < 31 ? 0x175A49 : i < 46 ? 0xDD8A37 : i < 53 ? 0x236D55 : i < 61 ? 0xFFD37B : c;
                float a = i / 68f, b = (i + 1) / 68f;
                V Pt(float t, float r) => new V(Cos(t) * 0.78f * r, 0.012f + 0.001f * (i % 2), Sin(t) * r);
                for (int j = 0; j < 64; j++)
                {
                    float t = PI * j / 32, s = t + PI / 32;
                    Q(Pt(t, a), Pt(s, a), Pt(s, b), Pt(t, b), Tint(cor, 0.91f + 0.05f * ((j + i) % 3)));
                }
            }
        }

        void Aparador(int c)
        {
            foreach (int s in new[] { -1, 1 })
                foreach (int t in new[] { -1, 1 })
                    Rod(new V(s * 0.69f, 0, t * 0.214f), new V(s * 0.63f, 0.23f, t * 0.182f), 0.021f, wood, 0.04f);

            Almofada(new V(0, 0.454f, 0), new V(1.54f, 0.563f, 0.535f), c);
            Box(0, 0.74f, 0, 1.54f, 0.04f, 0.52f, wood);
            foreach (int s in new[] { -1, 1 })
            {
                float x = s * 0.37f;
                Box(x, 0.447f, -0.254f, 0.712f, 0.472f, 0.062f, Tint(wood, 0.93f));
                Box(x, 0.447f, -0.29f, 0.656f, 0.419f, 0.02f, 0xC88A48);
                for (int i = -11; i <= 11; i++)
                    Box(x + i * 0.027f, 0.447f, -0.302f, 0.011f, 0.405f, 0.007f, 0xE6AD63);
                for (int j = -7; j <= 7; j++)
                    Box(x, 0.447f + j * 0.026f, -0.304f, 0.649f, 0.009f, 0.008f, 0xDF9954);
                Rod(new V(s * 0.081f, 0.446f, -0.308f), new V(s * 0.081f, 0.446f, -0.345f), 0.023f, gold);
            }
        }

        void Gato()
        {
            int fur = 0x35241D;
            Ball(0.01f, 0.112f, 0.02f, 0.47f, 0.223f, 0.318f, fur, 14);
            Ball(0.151f, 0.139f, -0.076f, 0.202f, 0.194f, 0.185f, fur, 14);
            foreach (int s in new[] { -1, 1 })
            {
                V ear = new V(0.151f + s * 0.062f, 0.19f, -0.069f);
                Rod(ear, ear + new V(s * 0.023f, 0.091f, 0), 0.051f, fur, 0, 4);
                float x = 0.151f + s * 0.044f;
                ArcoMadeira(new V(x - 0.021f, 0.153f, -0.158f), new V(x, 0.138f, -0.177f), new V(x + 0.021f, 0.153f, -0.158f), 0.004f, 0xC39864);
                Ball(x, 0.059f, -0.162f, 0.074f, 0.061f, 0.091f, fur);
            }

            Ball(0.151f, 0.129f, -0.171f, 0.028f, 0.016f, 0.017f, 0xE48F76);
            ArcoMadeira(new V(-0.192f, 0.103f, 0.064f), new V(-0.332f, 0.042f, -0.21f), new V(0.067f, 0.043f, -0.178f), 0.029f, fur);
        }

        void Petala(V o, float w, float h, int color)
        {
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2)
                {
                    V Point(float x, float y, float z) => o + new V(x * w * sx * 0.5f, y * h * sy * 0.5f, z);
                    void Strip(float a, float b, float l0, float l1, float h0, float h1)
                    {
                        V A = Point(a, l0, -0.07f), B = Point(b, l1, -0.07f), C = Point(b, h1, -0.07f), D = Point(a, h0, -0.07f);
                        V dep = V.forward * 0.14f;
                        Q(A, B, C, D, color);
                        Q(D + dep, C + dep, B + dep, A + dep, color);
                        Q(A, A + dep, B + dep, B, Tint(color, 0.89f));
                        Q(C, C + dep, D + dep, D, Tint(color, 0.89f));
                    }

                    float Low(float v) => 0.1f + 0.8f * (1 - Sqrt(Max(0, 1 - v * v)));
                    float High(float v) => 0.1f + 0.8f * Sqrt(Max(0, 1 - (1 - v) * (1 - v)));
                    Strip(0, 0.1f, 0, 0, 1, 1);
                    Strip(0.9f, 1, 0, 0, 1, 1);
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i / 8f, b = (i + 1) / 8f;
                        Strip(0.1f + 0.8f * a, 0.1f + 0.8f * b, 0, 0, Low(a), Low(b));
                        Strip(0.1f + 0.8f * a, 0.1f + 0.8f * b, High(a), High(b), 1, 1);
                    }
                }
        }
    }
}
