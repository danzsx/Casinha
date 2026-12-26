using UnityEngine;
using V = UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace Casinha
{
    public partial class Oficina
    {
        // Rounded rails, piping and woven seats use the same metre-based local space as their supports.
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
            float FormaCurva(float a) => Sign(a) * Pow(Abs(a), .43f);
            V Pt(float t, float v)
            {
                var p = new V(FormaCurva(Cos(t) * Cos(v)), FormaCurva(Sin(v)), FormaCurva(Sin(t) * Cos(v)));
                return center + rot * V.Scale(size, p) * .5f;
            }

            for (int i = 0; i < 20; i++)
                for (int j = 0; j < 10; j++)
                {
                    float t = PI * i / 10, b = t + PI / 10, v = PI * j / 10 - PI / 2, w = v + PI / 10;
                    Q(Pt(t, v), Pt(t, w), Pt(b, w), Pt(b, v), Tint(color, .91f + .11f * Sin(PI * j / 10)));
                }
        }

        void Poltrona(int c)
        {
            foreach (int s in new[]
            {
                -1,
                1
            }

            )
            {
                float x = s * .354f;
                ArcoMadeira(new V(x, .031f, -.395f), new V(x, 1.37f, -.365f), new V(x, .025f, .417f), .039f, 0x994821);
                Rod(new V(x, .417f, -.35f), new V(x, .402f, .34f), .035f, wood);
                Rod(new V(x, .38f, .195f), new V(x, 1.01f, .419f), .033f, wood);
            }

            for (int j = 0; j < 15; j++)
            {
                float x = (j - 7) * .045f;
                int tint = Tint(c, 1 + (j % 4) * .095f);
                Box(x, .446f, -.06f, .044f, .041f, .62f, tint);
                Bar(new V(x, .71f, .313f), new V(.044f, .604f, .035f), Quaternion.Euler(20, 0, 0), tint);
            }

            for (int j = 0; j < 12; j++)
            {
                int color = Tint(c, j % 3 == 0 ? .83f : 1.17f);
                Box(0, .467f, -.343f + j * .052f, .68f, .005f, .028f, color);
                Bar(new V(0, .45f + j * .048f, .196f + j * .0175f), new V(.674f, .028f, .012f), Quaternion.Euler(20, 0, 0), color);
            }

            Rod(new V(-.357f, .997f, .42f), new V(.357f, .997f, .42f), .031f, wood);
            Almofada(new V(.061f, .66f, .134f), new V(.484f, .381f, .163f), 0xdf6136, 19);
        }

        void MesaPalha(int c)
        {
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 26; i++)
                {
                    float a = i * PI / 13;
                    V Pt(float t, float y, float r) => new V(Cos(t) * r, y, Sin(t) * r);
                    V meio = Pt(a, .34f, .155f);
                    Rod(Pt(a + s * .41f, .028f, .255f), meio, .009f, 0xba7136, -1, 5);
                    Rod(meio, Pt(a - s * .41f, .687f, .29f), .009f, 0xb77638, -1, 5);
                }

            Rod(V.up * .015f, V.up * .045f, .27f, 0xba753d, -1, 32);
            Rod(V.up * .31f, V.up * .368f, .167f, 0xd69b55, -1, 32);
            Rod(V.up * .68f, V.up * .744f, .316f, c, .334f, 32);
            Rod(V.up * .744f, V.up * .76f, .332f, 0xe1a251, -1, 32);
        }

        void Tapete(int c)
        {
            for (int i = 0; i < 68; i++)
            {
                int cor = i < 26 ? 0xecc075 : i < 31 ? 0x175a49 : i < 46 ? 0xdd8a37 : i < 53 ? 0x236d55 : i < 61 ? 0xffd37b : c;
                float a = i / 68f, b = (i + 1) / 68f;
                V Pt(float t, float r) => new V(Cos(t) * .78f * r, .012f + .001f * (i % 2), Sin(t) * r);
                for (int j = 0; j < 64; j++)
                {
                    float t = PI * j / 32, s = t + PI / 32;
                    Q(Pt(t, a), Pt(s, a), Pt(s, b), Pt(t, b), Tint(cor, .91f + .05f * ((j + i) % 3)));
                }
            }
        }

        void Aparador(int c)
        {
            foreach (int s in new[]
            {
                -1,
                1
            }

            )
                foreach (int t in new[]
                {
                    -1,
                    1
                }

                )
                    Rod(new V(s * .69f, 0, t * .214f), new V(s * .63f, .23f, t * .182f), .021f, wood, .04f);
            Almofada(new V(0, .454f, 0), new V(1.54f, .563f, .535f), c);
            Box(0, .74f, 0, 1.54f, .04f, .52f, wood);
            foreach (int s in new[]
            {
                -1,
                1
            }

            )
            {
                float x = s * .37f;
                Box(x, .447f, -.254f, .712f, .472f, .062f, Tint(wood, .93f));
                Box(x, .447f, -.29f, .656f, .419f, .02f, 0xc88a48);
                for (int i = -11; i <= 11; i++)
                    Box(x + i * .027f, .447f, -.302f, .011f, .405f, .007f, 0xe6ad63);
                for (int j = -7; j <= 7; j++)
                    Box(x, .447f + j * .026f, -.304f, .649f, .009f, .008f, 0xdf9954);
                Rod(new V(s * .081f, .446f, -.308f), new V(s * .081f, .446f, -.345f), .023f, gold);
            }
        }

        void Gato()
        {
            int fur = 0x35241d;
            Ball(.01f, .112f, .02f, .47f, .223f, .318f, fur, 14);
            Ball(.151f, .139f, -.076f, .202f, .194f, .185f, fur, 14);
            foreach (int s in new[]
            {
                -1,
                1
            }

            )
            {
                V ear = new V(.151f + s * .062f, .19f, -.069f);
                Rod(ear, ear + new V(s * .023f, .091f, 0), .051f, fur, 0, 4);
                float x = .151f + s * .044f;
                ArcoMadeira(new V(x - .021f, .153f, -.158f), new V(x, .138f, -.177f), new V(x + .021f, .153f, -.158f), .004f, 0xc39864);
                Ball(x, .059f, -.162f, .074f, .061f, .091f, fur);
            }

            Ball(.151f, .129f, -.171f, .028f, .016f, .017f, 0xe48f76);
            ArcoMadeira(new V(-.192f, .103f, .064f), new V(-.332f, .042f, -.21f), new V(.067f, .043f, -.178f), .029f, fur);
        }

        void Petala(V o, float w, float h, int color)
        {
            // Fill the regions around the almond-shaped opening in each quadrant.
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2)
                {
                    V Point(float x, float y, float z) => o + new V(x * w * sx * .5f, y * h * sy * .5f, z);
                    void Strip(float a, float b, float l0, float l1, float h0, float h1)
                    {
                        V A = Point(a, l0, -.07f), B = Point(b, l1, -.07f), C = Point(b, h1, -.07f), D = Point(a, h0, -.07f);
                        V dep = V.forward * .14f;
                        Q(A, B, C, D, color);
                        Q(D + dep, C + dep, B + dep, A + dep, color);
                        Q(A, A + dep, B + dep, B, Tint(color, .89f));
                        Q(C, C + dep, D + dep, D, Tint(color, .89f));
                    }

                    float Low(float v) => .1f + .8f * (1 - Sqrt(Max(0, 1 - v * v)));
                    float High(float v) => .1f + .8f * Sqrt(Max(0, 1 - (1 - v) * (1 - v)));
                    Strip(0, .1f, 0, 0, 1, 1);
                    Strip(.9f, 1, 0, 0, 1, 1);
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i / 8f, b = (i + 1) / 8f;
                        Strip(.1f + .8f * a, .1f + .8f * b, 0, 0, Low(a), Low(b));
                        Strip(.1f + .8f * a, .1f + .8f * b, High(a), High(b), 1, 1);
                    }
                }
        }
    }
}
