using UnityEngine;
using Casinha.Core;
using Casinha.Catalog;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha.Architecture
{
    public partial class PieceMeshBuilder
    {
        void BuildPlant(string id, int c = 0)
        {
            int seed = (id.GetHashCode() & 0x7FFF) + 451;
            var rnd = new System.Random(seed);
            float R() => (float)rnd.NextDouble();
            int leaf = c != 0 ? c
                : id == CatalogIds.IpeTree ? 0xFFB625
                : id == CatalogIds.ManacaTree ? 0xAE6FA2
                : id == CatalogIds.Hydrangea ? 0x87A9EA
                : id == CatalogIds.Bougainvillea ? 0xE53576
                : 0x49915A;

            if (id == CatalogIds.Bougainvillea)
            {
                V last = new V(1.78f, 0, 0);
                for (int k = 0; k <= 36; k++)
                {
                    float t = k / 36f;
                    V b = t < 0.45f ? new V(1.78f - 0.12f * Sin(t * 22), 6.05f * t, 0) : new V(1.78f - 6.45f * (t - 0.45f), 2.74f + 0.072f * Sin(t * 23), 0);
                    Rod(last, b, 0.027f, 0x77412D, 0.021f, 6);
                    for (int j = 0; j < 7; j++)
                    {
                        V g = b + new V(R() * 0.36f - 0.18f, R() * 0.45f - 0.22f, -R() * 0.25f);
                        Rod(b, g, 0.009f, ink, -1, 4);
                        V dir = new V(R() - 0.5f, R() - 0.5f, -R()).normalized;
                        V across = V.Cross(V.up, dir).normalized * 0.067f;
                        int l = Tint(0x448343, 0.65f + R() * 0.7f);
                        Q(g - dir * 0.04f, g + across, g + dir * 0.19f, g - across, l);
                        if (j == 0 || (j == 3 && k > 13))
                        {
                            for (int s = 0; s < 5; s++)
                            {
                                float a = s * 1.2566f;
                                Ball(g.x + Cos(a) * 0.05f, g.y + Sin(a) * 0.05f, g.z - 0.043f, 0.095f, 0.094f, 0.081f, Tint(leaf, 0.68f + R() * 0.47f), 6);
                            }
                            Ball(g.x, g.y, g.z - 0.081f, 0.052f, 0.045f, 0.033f, cream, 5);
                        }
                    }
                    last = b;
                }
                return;
            }

            if (id == CatalogIds.IpeTree || id == CatalogIds.PitangaTree || id == CatalogIds.ManacaTree || id == CatalogIds.PalmTree)
            {
                float tall = id == CatalogIds.PitangaTree ? 2f : 3.9f;
                V top = new V(0.25f, tall, 0);
                Rod(V.zero, top, 0.18f, wood, 0.096f);
                for (int j = 0; j < 13; j++)
                {
                    float a = j * 2.4f;
                    V b = top + new V(Cos(a) * 1.27f, R() * 1.65f - 0.5f, Sin(a) * 1.28f);
                    if (id == CatalogIds.PalmTree)
                    {
                        V tip = top + new V(Cos(a) * 2.2f, 1.19f * R() - 0.98f, Sin(a) * 2.2f);
                        V mid = (top + tip) * 0.5f + V.up * 1.29f;
                        V Linha(float t) => V.Lerp(V.Lerp(top, mid, t), V.Lerp(mid, tip, t), t);
                        V side = new V(-Sin(a), 0, Cos(a));
                        for (int k = 0; k < 16; k++)
                        {
                            float t = k / 16f;
                            V o = Linha(t), e = Linha(t + 0.0625f);
                            Rod(o, e, 0.022f, 0x6E893E, 0.018f, 5);
                            foreach (int dir in new[] { -1, 1 })
                            {
                                V span = side * dir * (0.13f + 0.32f * Sin(PI * t)) + V.down * 0.16f;
                                Q(o, e, e + span + (e - o) * 0.43f, o + span + (e - o) * 0.55f, Tint(leaf, 0.74f + 0.48f * R()));
                            }
                        }
                        continue;
                    }

                    Rod(top - V.up * 1.35f, b, 0.08f, wood, 0.028f);
                    for (int m = 0; m < 12; m++)
                    {
                        float x = b.x + R() * 1.46f - 0.73f, y = b.y + R() * 0.84f - 0.42f, z = b.z + R() * 1.44f - 0.72f;
                        Ball(x, y, z, 0.94f, 0.65f, 0.95f, Tint(leaf, 0.79f + R() * 0.44f), 7);
                        for (int k = 0; k < 7; k++)
                        {
                            float t = R() * 2 * PI;
                            Ball(x + Cos(t) * 0.418f, y + R() * 0.5f - 0.24f, z + Sin(t) * 0.412f, 0.24f, 0.195f, 0.232f, Tint(leaf, 0.92f + R() * 0.45f), 5);
                        }
                    }
                }
                return;
            }

            if (id == CatalogIds.Cactus || id == CatalogIds.Mandacaru)
            {
                Rod(V.zero, V.up * 1.35f, 0.11f, leaf);
                for (int s = -1; s <= 1; s += 2)
                {
                    V b = new V(s * 0.28f, 0.5f + 0.14f * s, 0);
                    Rod(V.up * b.y, b, 0.07f, leaf);
                    Rod(b, b + V.up * 0.51f, 0.07f, leaf, 0.055f);
                }
                return;
            }

            bool potted = id == CatalogIds.FlowerPot || id == CatalogIds.Monstera || id == CatalogIds.Fern || id == CatalogIds.Heliconia;
            if (potted)
            {
                Rod(V.zero, V.up * 0.36f, 0.15f, clay, 0.24f, 20);
                Rod(V.up * 0.31f, V.up * 0.36f, 0.252f, 0xC5643A, -1, 20);
                Rod(V.up * 0.36f, V.up * 0.365f, 0.21f, 0x543221, -1, 16);
            }

            if (id == CatalogIds.Monstera || id == CatalogIds.Heliconia)
            {
                for (int j = 0; j < 12; j++)
                {
                    float a = j * 2.389f;
                    V radial = new V(Cos(a), 0, Sin(a)), side = new V(-Sin(a), 0, Cos(a));
                    V root = radial * 0.04f + V.up * 0.33f;
                    V end = radial * (0.12f + R() * 0.21f) + V.up * (0.49f + R() * 0.51f);
                    Rod(root, end, 0.013f, 0x4C8232, 0.008f, 5);
                    V tip = end + radial * (0.28f + R() * 0.16f) + V.up * (0.31f - R() * 0.47f);
                    for (int k = 0; k < 10; k++)
                    {
                        V Pt(float t) => V.Lerp(end, tip, t) + V.up * (Sin(t * PI) * 0.135f);
                        float span(float t) => (id == CatalogIds.Monstera ? 0.174f : 0.11f) * Pow(Max(0.001f, Sin(t * PI)), 0.55f);
                        float lo = k * 0.1f, hi = (k + 1) * 0.1f;
                        foreach (int sign in new[] { -1, 1 })
                        {
                            V D = side * sign - V.up * 0.36f;
                            float w = id == CatalogIds.Monstera && k % 2 == 1 ? 0.36f : 1;
                            Q(Pt(lo), Pt(lo) + D * span(lo) * w, Pt(hi) + D * span(hi), Pt(hi), Tint(leaf, 0.65f + j * 0.028f + sign * 0.094f));
                        }
                        Rod(Pt(lo), Pt(hi), 0.004f, 0x7F9E42, 0.003f, 4);
                    }

                    if (id == CatalogIds.Heliconia && j % 3 == 0)
                    {
                        V t = end + V.up * 0.29f;
                        Rod(end, t, 0.008f, 0x4F843C);
                        for (int n = 0; n < 5; n++)
                        {
                            V q = t + V.up * n * 0.058f;
                            Rod(q, q + side * (n % 2 == 0 ? 0.105f : -0.105f) + V.up * 0.135f, 0.044f, n == 4 ? gold : 0xE5541D, 0.003f, 7);
                        }
                    }
                }
                return;
            }

            if (id == CatalogIds.PlanterBox)
                Box(0, 0.14f, 0, 1.42f, 0.28f, 0.36f, clay);

            for (int j = 0; j < 20; j++)
            {
                float a = 2.4f * j;
                float H = id == CatalogIds.BananaPlant ? 1.9f : id == CatalogIds.GrassTuft ? 0.39f : 0.85f;
                var o = new V((R() - 0.5f) * (id == CatalogIds.PlanterBox ? 1.25f : 0.42f), id == CatalogIds.PlanterBox ? 0.25f : potted ? 0.326f : 0, 0);
                V q = o + new V(Cos(a) * 0.42f, H * (0.36f + R() * 0.62f), Sin(a) * 0.3f);
                Rod(o, q, 0.016f, green, -1, 4);
                int foliage = Tint(id == CatalogIds.Hydrangea ? 0x46853D : leaf, 0.65f + 0.65f * R());
                if (id == CatalogIds.Boxwood || id == CatalogIds.Hydrangea)
                    Ball(q.x, q.y, q.z, 0.32f, 0.32f, 0.29f, foliage, 7);
                else
                {
                    V dir = new V(Cos(a), id == CatalogIds.Fern ? -0.48f : 0.55f + R(), Sin(a)).normalized * (id == CatalogIds.BananaPlant ? 0.94f : 0.28f);
                    V norm = new V(-Sin(a), 0, Cos(a)) * (id == CatalogIds.GrassTuft ? 0.021f : id == CatalogIds.BananaPlant ? 0.23f : 0.095f);
                    V stalk = V.Lerp(o, q, 0.66f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        V side = stalk + dir * 0.53f + norm * s;
                        Q(stalk, side, stalk + dir, stalk + dir * 0.5f + V.up * 0.058f, Tint(foliage, s < 0 ? 0.85f : 1));
                    }
                    if (id == CatalogIds.BananaPlant)
                        Rod(stalk, stalk + dir, 0.012f, 0x83AA50, 0.003f, 5);
                }

                if (id == CatalogIds.FlowerPot || id == CatalogIds.Hydrangea || id == CatalogIds.PlanterBox)
                {
                    int petals = id == CatalogIds.Hydrangea ? leaf : j % 2 == 0 ? 0xEF6342 : 0xFFD8A9;
                    for (int s = 0; s < 5; s++)
                    {
                        float b = 1.2566f * s;
                        Ball(q.x + Cos(b) * 0.053f, q.y + 0.044f * Sin(b), q.z + 0.04f * Sin(b), 0.094f, 0.086f, 0.081f, petals, 5);
                    }
                    Ball(q.x, q.y + 0.012f, q.z - 0.037f, 0.058f, 0.053f, 0.066f, gold, 5);
                }
            }
        }

        void BuildCatalogItem(Peca p, string id)
        {
            if (!CatalogRegistry.TryGetById(id, out var entry))
                return;

            int c = p.color != 0 ? p.color
                : entry.IsSeat ? 0x448279
                : entry.Category == CatalogCategory.Textiles || entry.Category == CatalogCategory.Details ? 0xD76638
                : wood;

            void B(float x, float y, float z, float w, float h, float d, int a) => Box(x, y, z, w, h, d, a);
            void Vase(float r, float h, int color, float taper = 1, float y = 0) => Rod(V.up * y, V.up * (y + h), r, color, r * taper, 16);
            void Feet(float w, float d, float h)
            {
                for (int a = -1; a <= 1; a += 2)
                    for (int b = -1; b <= 1; b += 2)
                        Rod(new V(a * w / 2, 0, b * d / 2), new V(a * w * 0.44f, h, b * d * 0.44f), 0.034f, wood, 0.048f);
            }

            // Hero handcrafted woodwork
            switch (id)
            {
                case CatalogIds.Armchair: Poltrona(c); return;
                case CatalogIds.SideTable: MesaPalha(c); return;
                case CatalogIds.Sideboard: Aparador(c); return;
                case CatalogIds.Rug: Tapete(c); return;
                case CatalogIds.Cat: Gato(); return;
            }

            // Category dispatch (no magic integer indices)
            if (entry.IsPlant)
            {
                BuildPlant(id, p.color);
                return;
            }

            if (entry.IsLight)
            {
                BuildLightFixture(id, p, c, Vase);
                return;
            }

            if (entry.Category == CatalogCategory.Furniture)
            {
                BuildFurniture(id, p, c, B, Vase, Feet);
                return;
            }

            if (entry.Category == CatalogCategory.Objects)
            {
                BuildDailyObject(id, p, c, B, Vase);
                return;
            }

            if (entry.Category == CatalogCategory.Textiles)
            {
                BuildTextileOrFrame(id, c, B);
                return;
            }

            BuildArchitecturalDetail(id, c, B, Vase);
        }

        /// <summary>
        /// Corrige BUG-02: Pendente, Lustre e Cúpula de palha agora possuem canopla superior e cabo descendo do teto,
        /// em vez de usarem o modelo de luminária de chão invertido.
        /// </summary>
        void BuildLightFixture(string id, Peca p, int c, System.Action<float, float, int, float, float> Vase)
        {
            int bulbColor = p.open ? 0xFFFBCE : gold;

            if (id == CatalogIds.PendantLamp || id == CatalogIds.Chandelier || id == CatalogIds.StrawShadeLamp)
            {
                float drop = id == CatalogIds.Chandelier ? 0.68f : id == CatalogIds.StrawShadeLamp ? 0.78f : 0.72f;
                int shadeColor = id == CatalogIds.StrawShadeLamp ? 0xD8A25E : (p.open ? cream : c);

                // Canopla presa no topo (teto local y = +drop para compatibilidade com y colocado abaixo do teto, ou pendendo para baixo a partir do topo)
                // Convenção unificada: origem y = 0 é o ponto de fixação no teto; o pendente desce até -drop.
                Rod(V.zero, V.down * 0.045f, 0.095f, wood, 0.075f, 14);
                Rod(V.down * 0.04f, V.down * (drop - 0.12f), 0.014f, Palette.CafeHex, 0.014f, 8);

                if (id == CatalogIds.Chandelier)
                {
                    Rod(V.down * (drop - 0.14f), V.down * (drop - 0.22f), 0.06f, gold, 0.04f, 12);
                    for (int a = 0; a < 4; a++)
                    {
                        float ang = a * PI * 0.5f;
                        V armEnd = new V(Cos(ang) * 0.34f, -(drop - 0.16f), Sin(ang) * 0.34f);
                        Rod(V.down * (drop - 0.18f), armEnd, 0.016f, gold, 0.014f, 8);
                        Ball(armEnd.x, armEnd.y + 0.05f, armEnd.z, 0.12f, 0.13f, 0.12f, bulbColor, 10);
                    }
                }
                else
                {
                    // Cúpula cônica aberta para baixo + bulbo interno
                    Rod(V.down * (drop - 0.18f), V.down * drop, 0.09f, shadeColor, 0.24f, 18);
                    Ball(0, -(drop - 0.03f), 0, 0.15f, 0.15f, 0.15f, bulbColor, 12);
                }
                return;
            }

            if (id == CatalogIds.WallSconce)
            {
                Box(0, 0.14f, -0.02f, 0.12f, 0.18f, 0.04f, wood);
                Rod(new V(0, 0.14f, 0), new V(0, 0.18f, 0.14f), 0.016f, gold, 0.014f, 8);
                Ball(0, 0.22f, 0.14f, 0.18f, 0.19f, 0.18f, bulbColor, 12);
                return;
            }

            float h = id == CatalogIds.TableLamp ? 0.44f
                : id == CatalogIds.LampPost ? 2.31f
                : id == CatalogIds.Lantern ? 0.32f
                : id == CatalogIds.FloorLamp ? 1.65f
                : id == CatalogIds.BollardLight ? 0.62f
                : id == CatalogIds.OilLamp ? 0.4f
                : id == CatalogIds.Candle ? 0.19f
                : 0.34f;

            Vase(0.115f, 0.05f, c, 1, 0);
            Vase(0.029f, h, wood, 1, 0);
            Ball(0, h, 0, 0.28f, 0.29f, 0.28f, bulbColor);
            if (id == CatalogIds.TableLamp || id == CatalogIds.Lantern || id == CatalogIds.BollardLight || id == CatalogIds.OilLamp)
                Vase(0.22f, 0.18f, p.open ? cream : c, 0.56f, h - 0.06f);
        }

        void BuildFurniture(string id, Peca p, int c,
            System.Action<float, float, float, float, float, float, int> B,
            System.Action<float, float, int, float, float> Vase,
            System.Action<float, float, float> Feet)
        {
            if (id == CatalogIds.DoubleBed || id == CatalogIds.SingleBed)
            {
                float w = id == CatalogIds.DoubleBed ? 1.76f : 0.93f;
                Feet(w - 0.14f, 1.92f, 0.26f);
                Almofada(new V(0, 0.296f, 0), new V(w + 0.02f, 0.216f, 2.02f), wood);
                Almofada(new V(0, 0.508f, 0), new V(w, 0.254f, 2), cream);
                Almofada(new V(0, 0.67f, 0.984f), new V(w + 0.064f, 0.89f, 0.139f), wood);
                for (int n = 0; n < 18; n++)
                    B(w * (n - 8.5f) / 19, 0.85f, 0.907f, 0.031f, 0.39f, 0.018f, 0xB47235);
                Almofada(new V(0, 0.626f, -0.26f), new V(w + 0.04f, 0.135f, 1.54f), c);
                for (int n = 0; n < 7; n++)
                    B(0, 0.696f, 0.216f + 0.031f * n, w - 0.05f, 0.009f, 0.012f, n == 0 || n == 6 ? gold : cream);
                foreach (int s in new[] { -1, 1 })
                {
                    Almofada(new V(s * w * 0.224f, 0.728f, 0.664f), new V(0.42f * w, 0.21f, 0.402f), cream, 13);
                    Almofada(new V(s * w * 0.216f, 0.799f, 0.439f), new V(0.33f * w, 0.37f, 0.151f), s == 1 ? gold : 0xDE603A, 21);
                }
                return;
            }

            if (id == CatalogIds.Sofa)
            {
                Feet(2, 0.71f, 0.28f);
                Almofada(new V(0, 0.304f, 0), new V(2.13f, 0.26f, 0.86f), Tint(c, 0.85f));
                for (int j = -1; j <= 1; j++)
                {
                    Almofada(new V(j * 0.632f, 0.479f, -0.09f), new V(0.623f, 0.178f, 0.69f), Tint(c, 1.1f));
                    Almofada(new V(j * 0.632f, 0.766f, 0.295f), new V(0.63f, 0.629f, 0.24f), c, 9);
                }
                foreach (int side in new[] { -1, 1 })
                {
                    Almofada(new V(side * 0.986f, 0.516f, 0), new V(0.17f, 0.48f, 0.83f), c);
                    Almofada(new V(side * 0.61f, 0.75f, 0.095f), new V(0.44f, 0.426f, 0.173f), side < 0 ? 0xCB5028 : 0xF0A028, 17);
                }
                return;
            }

            if (id == CatalogIds.Counter || id == CatalogIds.KitchenSink || id == CatalogIds.Stove)
            {
                bool stove = id == CatalogIds.Stove;
                float w = id == CatalogIds.Counter ? 1.91f : 0.929f;
                int cor = p.color != 0 ? c : stove ? 0x21493F : 0x22755F;
                B(0, 0.44f, 0, w, 0.852f, 0.714f, cor);
                B(0, 0.88f, 0, w + 0.035f, 0.04f, 0.77f, stove ? 0x485756 : 0xFFE1AC);
                if (stove)
                {
                    B(0, 0.408f, -0.365f, 0.81f, 0.52f, 0.04f, 0x112F30);
                    B(0, 0.661f, -0.411f, 0.71f, 0.03f, 0.068f, 0xD9B176);
                    for (int j = -2; j <= 2; j++)
                        Rod(new V(j * 0.176f, 0.795f, -0.366f), new V(j * 0.176f, 0.795f, -0.416f), 0.038f, cream);
                    foreach (int a in new[] { -1, 1 })
                        foreach (int b in new[] { -1, 1 })
                        {
                            V center = new V(a * 0.203f, 0.9f, b * 0.175f);
                            Rod(center, center + V.up * 0.022f, 0.109f, 0x182627, -1, 16);
                            B(center.x, 0.926f, center.z, 0.031f, 0.027f, 0.266f, 0x21322E);
                            B(center.x, 0.926f, center.z, 0.258f, 0.028f, 0.031f, 0x21322E);
                        }
                }
                else
                {
                    int count = id == CatalogIds.Counter ? 4 : 2;
                    for (int j = 0; j < count; j++)
                    {
                        float x = w * ((j + 0.5f) / count - 0.5f);
                        B(x, 0.447f, -0.371f, w / count - 0.013f, 0.776f, 0.05f, Tint(cor, 1.15f));
                        B(x, 0.446f, -0.4f, w / count - 0.108f, 0.65f, 0.025f, cor);
                        B(x, 0.724f, -0.433f, 0.155f, 0.024f, 0.042f, 0xE4AE66);
                    }
                    if (id == CatalogIds.KitchenSink)
                    {
                        B(0, 0.902f, 0, 0.693f, 0.013f, 0.50f, 0x949F98);
                        B(0, 0.912f, 0, 0.61f, 0.012f, 0.436f, 0x536663);
                        ArcoMadeira(new V(0, 0.91f, 0.303f), new V(0, 1.54f, 0.31f), new V(0, 1.23f, 0.08f), 0.023f, 0xBE914B);
                        Rod(new V(0, 1.244f, 0.08f), new V(0, 1.168f, 0.08f), 0.024f, 0xC49757);
                    }
                }
                return;
            }

            if (id == CatalogIds.Fridge)
            {
                int col = p.color == 0 ? 0x9ED7BC : c;
                Almofada(new V(0, 0.92f, 0), new V(0.798f, 1.80f, 0.659f), col);
                foreach (int j in new[] { 0, 1 })
                {
                    float h = j == 0 ? 1.22f : 0.526f;
                    Almofada(new V(0, j == 0 ? 0.65f : 1.542f, -0.32f), new V(0.77f, h, 0.167f), col);
                    B(-0.275f, 1.09f + j * 0.34f, -0.41f, 0.034f, 0.208f, 0.065f, 0xEDCF95);
                }
                return;
            }

            if (id == CatalogIds.Chair || id == CatalogIds.Stool || id == CatalogIds.ParkBench || id == CatalogIds.Loveseat || id == CatalogIds.Pouf || id == CatalogIds.PorchChair)
            {
                float w = id == CatalogIds.Chair ? 0.48f
                    : id == CatalogIds.Stool ? 0.38f
                    : id == CatalogIds.ParkBench ? 1.5f
                    : id == CatalogIds.Loveseat ? 1.36f
                    : id == CatalogIds.Pouf ? 0.64f : 0.59f;
                float d = 0.52f;
                Feet(w, d, 0.4f);
                B(0, 0.35f, 0, w, 0.085f, d, wood);
                B(0, 0.46f, 0, w, 0.15f, d, c);
                if (id == CatalogIds.Pouf)
                    Ball(0, 0.28f, 0, w, 0.52f, d, c);
                if (id != CatalogIds.Stool && id != CatalogIds.Pouf)
                {
                    B(0, 0.72f, d * 0.45f, w, 0.6f, 0.12f, c);
                    for (int j = 0; j < 10; j++)
                        B((j - 4.5f) * w * 0.095f, 0.76f, d * 0.45f - 0.066f, w * 0.036f, 0.46f, 0.018f, Tint(c, 1.22f));
                    if (id != CatalogIds.Chair)
                        foreach (int s in new[] { 1, -1 })
                        {
                            B(s * w * 0.48f, 0.62f, 0, 0.085f, 0.082f, d, wood);
                            B(s * w * 0.48f, 0.44f, -d * 0.4f, 0.066f, 0.33f, 0.06f, wood);
                        }
                    if (id == CatalogIds.Loveseat)
                    {
                        Ball(-w * 0.22f, 0.68f, d * 0.18f, 0.41f, 0.39f, 0.21f, clay, 12);
                        B(0, 0.52f, -d * 0.04f, w - 0.065f, 0.106f, d * 0.81f, Tint(c, 1.13f));
                    }
                }
                return;
            }

            if (id == CatalogIds.DiningTable || id == CatalogIds.CoffeeTable || id == CatalogIds.Desk || id == CatalogIds.RoundTable || id == CatalogIds.Footstool)
            {
                float w = id == CatalogIds.DiningTable ? 1.68f
                    : id == CatalogIds.CoffeeTable ? 1.1f
                    : id == CatalogIds.Desk ? 1.36f
                    : id == CatalogIds.RoundTable ? 1.26f : 0.44f;
                float h = id == CatalogIds.CoffeeTable || id == CatalogIds.Footstool ? 0.43f : 0.76f;
                float d = id == CatalogIds.DiningTable ? 0.94f : id == CatalogIds.RoundTable ? 1f : 0.54f;
                Feet(w, d, h - 0.045f);
                if (id == CatalogIds.RoundTable)
                    Vase(w * 0.52f, 0.065f, c, 1, h - 0.065f);
                else
                    B(0, h - 0.04f, 0, w, 0.08f, d, c);
                if (id == CatalogIds.Desk)
                    B(0.26f, 0.62f, 0, 0.56f, 0.18f, d - 0.03f, c);
                return;
            }

            if (id == CatalogIds.WallShelf)
            {
                B(0, 0.04f, 0, 1.62f, 0.08f, 0.35f, c);
                return;
            }

            if (id == CatalogIds.Cabinet || id == CatalogIds.ChinaCabinet || id == CatalogIds.Dresser || id == CatalogIds.Wardrobe || id == CatalogIds.Bookshelf || id == CatalogIds.Nightstand || id == CatalogIds.MediaRack || id == CatalogIds.Chest)
            {
                float h = id == CatalogIds.Chest ? 0.46f
                    : id == CatalogIds.Wardrobe ? 2.24f
                    : id == CatalogIds.Cabinet || id == CatalogIds.ChinaCabinet || id == CatalogIds.Bookshelf ? 1.75f
                    : id == CatalogIds.Nightstand ? 0.52f
                    : id == CatalogIds.MediaRack ? 0.61f : 1f;
                float w = id == CatalogIds.Nightstand ? 0.52f : id == CatalogIds.Wardrobe ? 1.89f : 1.26f;
                B(0, h / 2, 0, w, h, 0.55f, c);
                int n = id == CatalogIds.Dresser ? 5 : id == CatalogIds.Bookshelf ? 6 : id == CatalogIds.Chest ? 1 : 3;
                for (int a = 0; a < n; a++)
                {
                    float y = h * (a + 0.5f) / n;
                    B(0, y, -0.29f, w - 0.06f, h / n - 0.04f, 0.045f, id == CatalogIds.Bookshelf || id == CatalogIds.ChinaCabinet ? ink : Tint(c, 1.16f));
                    B(0.02f, y, -0.33f, 0.13f, 0.036f, 0.05f, gold);
                    if (id == CatalogIds.Bookshelf)
                        for (int j = 0; j < 9; j++)
                            B((j - 4) * 0.11f, y, -0.36f, 0.08f, 0.18f, 0.09f, Palette.BuildPalette[(j + a) % 12]);
                }
                return;
            }

            if (id == CatalogIds.BunkBed || id == CatalogIds.Daybed || id == CatalogIds.Crib)
            {
                float w = 0.93f, d = id == CatalogIds.Crib ? 1.28f : 2f;
                Feet(w, d, 0.34f);
                for (int s = 0; s <= (id == CatalogIds.BunkBed ? 1 : 0); s++)
                {
                    float y = s * 1.28f;
                    B(0, y + 0.34f, 0, w, 0.19f, d, wood);
                    B(0, y + 0.49f, 0, w, 0.18f, d, cream);
                    B(0, y + 0.57f, -0.32f, w + 0.02f, 0.11f, d * 0.62f, c);
                    B(0, y + 0.71f, d / 2, w, 0.8f, 0.09f, wood);
                    Ball(0, y + 0.62f, d * 0.34f, w * 0.82f, 0.23f, 0.4f, cream);
                }
                if (id == CatalogIds.BunkBed || id == CatalogIds.Crib)
                    foreach (int s in new[] { 1, -1 })
                        for (int j = 0; j < 11; j++)
                            B(w * 0.49f * s, id == CatalogIds.BunkBed ? 1 : 0.61f, d * (j - 5) / 10, 0.04f, id == CatalogIds.BunkBed ? 2 : 0.8f, 0.04f, c);
                return;
            }

            if (id == CatalogIds.Toilet)
            {
                Vase(0.22f, 0.34f, cream, 1, 0);
                Ball(0, 0.38f, 0, 0.46f, 0.17f, 0.63f, cream);
                B(0, 0.55f, 0.25f, 0.43f, 0.56f, 0.18f, cream);
                return;
            }

            // LaundrySink & Bathtub
            float bw = id == CatalogIds.Bathtub ? 1.7f : 0.9f;
            float bh = id == CatalogIds.Bathtub ? 0.54f : 0.89f;
            B(0, bh / 2, 0, bw, bh, 0.72f, c);
            B(0, bh, 0, bw + 0.05f, 0.08f, 0.79f, cream);
            B(0, bh + 0.042f, 0, bw * 0.79f, 0.01f, 0.49f, 0x81ABAE);
            B(0, bh + 0.14f, 0.29f, 0.035f, 0.29f, 0.035f, ink);
        }

        void BuildDailyObject(string id, Peca p, int c,
            System.Action<float, float, float, float, float, float, int> B,
            System.Action<float, float, int, float, float> Vase)
        {
            if (p.color == 0)
            {
                int[] defaults = { cream, clay, ink, green, gold };
                c = defaults[Abs(id.GetHashCode()) % defaults.Length];
            }

            if (id == CatalogIds.Books)
            {
                for (int j = 0; j < 4; j++)
                    B(0.02f * j, 0.035f + j * 0.069f, 0, 0.32f, 0.068f, 0.21f, Palette.BuildPalette[6 + j]);
                return;
            }

            if (id == CatalogIds.Crate || id == CatalogIds.Tray || id == CatalogIds.Radio)
            {
                B(0, 0.07f, 0, 0.48f, id == CatalogIds.Tray ? 0.04f : 0.17f, 0.32f, c);
                if (id == CatalogIds.Radio)
                    Ball(0, 0.095f, -0.168f, 0.17f, 0.17f, 0.04f, ink);
                return;
            }

            if (id == CatalogIds.Clock || id == CatalogIds.Mirror)
            {
                Rod(V.back * 0.04f, V.forward * 0.04f, 0.28f, wood, -1, 20);
                Rod(V.back * 0.055f, V.back * 0.04f, 0.25f, id == CatalogIds.Clock ? cream : 0x92C9D1, -1, 20);
                if (id == CatalogIds.Clock)
                    B(0.05f, 0.05f, -0.062f, 0.015f, 0.14f, 0.02f, ink);
                return;
            }

            if (id == CatalogIds.Bread || id == CatalogIds.Watermelon || id == CatalogIds.Sculpture)
            {
                Ball(0, 0.1f, 0, 0.38f, id == CatalogIds.Sculpture ? 0.52f : 0.22f, 0.21f, c);
                return;
            }

            if (id == CatalogIds.ClayFilter)
            {
                Vase(0.148f, 0.51f, clay, 0.93f, 0);
                Vase(0.157f, 0.036f, Tint(clay, 0.77f), 1, 0.264f);
                Vase(0.158f, 0.032f, Tint(clay, 0.73f), 1, 0.513f);
                Vase(0.151f, 0.038f, Tint(clay, 0.83f), 1, 0);
                Vase(0.037f, 0.035f, wood, 1, 0.622f);
                Rod(new V(0, 0.14f, -0.191f), new V(0, 0.09f, -0.191f), 0.018f, gold);
                B(0, 0.189f, -0.173f, 0.068f, 0.027f, 0.025f, wood);
                Ball(0, 0.55f, 0, 0.34f, 0.17f, 0.34f, clay);
                B(0, 0.13f, -0.15f, 0.05f, 0.05f, 0.11f, gold);
                return;
            }

            float r = id == CatalogIds.Cup ? 0.045f : id == CatalogIds.Plate ? 0.15f : 0.115f;
            float h = id == CatalogIds.Cup ? 0.084f : id == CatalogIds.Plate ? 0.025f : 0.18f;
            Vase(r, h, c, 1.15f, 0);
            Vase(r * 1.03f, 0.015f, Tint(c, 0.74f), 1, h);

            if (id == CatalogIds.Cup || id == CatalogIds.Kettle || id == CatalogIds.Pitcher)
                Ball(r, h * 0.52f, 0, 0.102f, 0.082f, 0.043f, c);
            if (id == CatalogIds.Bottle || id == CatalogIds.Moringa || id == CatalogIds.ClayVase)
                Vase(r * 0.4f, 0.1f, c, 1, h);
            if (id == CatalogIds.CoffeeMaker)
            {
                Vase(0.08f, 0.13f, ink, 0.68f, h);
                B(0.14f, 0.14f, 0, 0.05f, 0.18f, 0.045f, wood);
            }
            if (id == CatalogIds.Pot)
            {
                foreach (int side in new[] { 1, -1 })
                    B(side * 0.165f, 0.13f, 0, 0.12f, 0.035f, 0.049f, wood);
                Vase(0.037f, 0.034f, wood, 1, h + 0.015f);
            }
            if (id == CatalogIds.Kettle)
                Rod(new V(-0.054f, 0.06f, 0), new V(-0.19f, 0.21f, 0), 0.046f, c, 0.025f);
            if (id == CatalogIds.Basket)
            {
                for (int j = 0; j < 8; j++)
                    Vase(r + 0.008f, 0.01f, wood, 1, h * j / 8);
                Ball(0, h, 0, 0.07f, 0.29f, 0.048f, wood);
            }
            if (id == CatalogIds.FruitBowl)
                for (int j = -2; j <= 2; j++)
                    Ball(j * 0.05f, h + 0.04f, 0, 0.08f, 0.08f, 0.1f, j % 2 == 0 ? gold : green);
        }

        void BuildTextileOrFrame(string id, int c, System.Action<float, float, float, float, float, float, int> B)
        {
            if (id == CatalogIds.Cushion)
            {
                Ball(0, 0.12f, 0, 0.44f, 0.24f, 0.45f, c);
                return;
            }
            if (id == CatalogIds.Hammock)
            {
                for (int j = -15; j <= 15; j++)
                    B(j * 0.1f, 0.68f + j * j * 0.004f, 0, 0.11f, 0.036f, 0.9f - Abs(j) * 0.042f, j % 4 == 0 ? cream : c);
                return;
            }
            if (id == CatalogIds.Curtain)
            {
                Rod(new V(-1.04f, 1.54f, 0), new V(1.04f, 1.54f, 0), 0.025f, wood);
                foreach (int s in new[] { -1, 1 })
                    for (int j = 0; j < 9; j++)
                    {
                        float width = 0.047f;
                        for (int l = 0; l < 10; l++)
                        {
                            float y = l * 0.15f;
                            float x = 0.92f - Abs(y - 0.54f) * 0.41f * (1 - j / 9f) - j * width;
                            Bar(new V(x * s, y + 0.075f, Sin(j * 2) * 0.04f), new V(0.081f, 0.19f, 0.042f), Quaternion.Euler(0, 0, Sign(y - 0.54f) * s * 19 * (1 - j / 9f)), Tint(c, j % 2 == 0 ? 0.86f : 1));
                        }
                    }
                return;
            }
            if (id == CatalogIds.BuntingFlags)
            {
                for (int j = -7; j <= 7; j++)
                {
                    float y = j * j * 0.009f;
                    V top = new V(j * 0.24f, y, 0);
                    Rod(top, top + new V(0.241f, 0.009f * (2 * j + 1), 0), 0.009f, wood);
                    Q(top, top + V.right * 0.2f, top + new V(0.1f, -0.26f, 0), top, Palette.BuildPalette[5 + (j + 7) % 6]);
                }
                return;
            }
            if (id == CatalogIds.FabricPanel)
            {
                B(0, 0.68f, 0, 1.1f, 1.36f, 0.04f, c);
                for (int j = -5; j <= 5; j++)
                    B(j * 0.098f, 0.68f, -0.025f, 0.028f, 1.36f, 0.018f, cream);
                return;
            }
            if (id == CatalogIds.RunnerRug || id == CatalogIds.ThrowBlanket || id == CatalogIds.Tablecloth)
            {
                float r = id == CatalogIds.RunnerRug ? 0.82f : id == CatalogIds.Tablecloth ? 1f : 1.55f;
                B(0, 0.01f, 0, r, 0.02f, 2, c);
                for (int j = -5; j <= 5; j++)
                    B(0, 0.023f, j * 0.17f, r, 0.005f, 0.04f, cream);
                return;
            }

            // Quadros botânicos / Gravura / Tela do sol
            B(0, 0.54f, 0, 0.8f, 1.08f, 0.05f, wood);
            B(0, 0.54f, -0.031f, 0.73f, 1, 0.02f, cream);
            Ball(0.132f, 0.798f, -0.055f, 0.255f, 0.255f, 0.013f, id == CatalogIds.SunCanvas ? gold : clay, 24);
            void Folha(float x, float y, float endX, float endY, float width, float z, int cor)
            {
                V a = new V(x, y, z), b = new V(endX, endY, z), n = V.Cross(V.forward, b - a).normalized * width;
                for (int k = 0; k < 12; k++)
                {
                    float lo = k / 12f, hi = (k + 1) / 12f;
                    V l = V.Lerp(a, b, lo), h = V.Lerp(a, b, hi);
                    Q(l + n * Sin(lo * PI), h + n * Sin(hi * PI), h - n * Sin(hi * PI), l - n * Sin(lo * PI), cor);
                }
            }
            for (int k = 0; k < 5; k++)
            {
                float side = k % 2 == 0 ? -1f : 1f;
                Folha(-0.074f, 0.082f + k * 0.068f, -0.06f + side * 0.25f, 0.376f + 0.12f * k, 0.06f, -0.059f - k * 0.001f, k % 2 == 1 ? green : ink);
            }
            for (int n = 0; n < 3; n++)
                for (int j = 0; j < 22; j++)
                {
                    float x0 = j / 22f, x1 = (j + 1f) / 22f;
                    V Pt(float x, float y) => new V(-0.35f + 0.7f * x, y, -0.07f - n * 0.003f);
                    float Alt(float x) => 0.34f - 0.094f * n + 0.085f * Cos(x * 4.35f + n * 1.94f);
                    Q(Pt(x0, 0.064f), Pt(x1, 0.064f), Pt(x1, Alt(x1)), Pt(x0, Alt(x0)), n == 0 ? 0xE9AA41 : n == 1 ? 0xE67F36 : clay);
                }
        }

        void BuildArchitecturalDetail(string id, int c,
            System.Action<float, float, float, float, float, float, int> B,
            System.Action<float, float, int, float, float> Vase)
        {
            if (id == CatalogIds.Pergola)
            {
                foreach (int s in new[] { -1, 1 })
                    foreach (int t in new[] { -1, 1 })
                        B(s * 1.42f, 1.3f, t * 1.2f, 0.15f, 2.6f, 0.15f, c);
                for (int a = -5; a <= 5; a++)
                    B(a * 0.317f, 2.66f, 0, 0.125f, 0.16f, 3, c);
                foreach (int s in new[] { -1, 1 })
                    B(0, 2.5f, s * 1.2f, 3.5f, 0.19f, 0.14f, c);
                return;
            }
            if (id == CatalogIds.Corbel)
            {
                B(0, 0.5f, 0, 1.1f, 0.1f, 0.15f, c);
                B(-0.49f, 0, 0, 0.12f, 1, 0.15f, c);
                Rod(new V(-0.49f, -0.41f, 0), new V(0.43f, 0.48f, 0), 0.073f, c);
                return;
            }
            if (id == CatalogIds.Shutter || id == CatalogIds.BriseSoleil || id == CatalogIds.Blind || id == CatalogIds.WicketShutter)
            {
                float width = id == CatalogIds.Shutter ? 0.73f : id == CatalogIds.WicketShutter ? 0.58f : 1.35f;
                for (int j = 0; j < 16; j++)
                    Bar(new V(0, (j + 0.5f) * 0.078f, 0), new V(width, 0.079f, 0.038f), Quaternion.Euler(id == CatalogIds.BriseSoleil ? 52 : 27, 0, 0), c);
                foreach (int s in new[] { 1, -1 })
                    B(s * width * 0.5f, 0.62f, 0, 0.06f, 1.32f, 0.09f, id == CatalogIds.Blind ? cream : c);
                if (id == CatalogIds.WicketShutter)
                    B(0, 0.62f, 0, width, 0.13f, 0.13f, wood);
                return;
            }
            if (id == CatalogIds.Guardrail)
            {
                BuildRail(2, 1, 0, c);
                return;
            }
            if (id == CatalogIds.TurnedColumn || id == CatalogIds.Baluster || id == CatalogIds.DoublePillar)
            {
                Vase(0.16f, id == CatalogIds.Baluster ? 0.84f : 2.8f, c, 0.71f, 0);
                Vase(0.23f, 0.15f, cream, 1, 0);
                if (id == CatalogIds.DoublePillar)
                    B(0.35f, 1.4f, 0, 0.22f, 2.8f, 0.22f, c);
                return;
            }
            if (id == CatalogIds.Frieze || id == CatalogIds.Sill || id == CatalogIds.WindowBench || id == CatalogIds.Canopy || id == CatalogIds.WindowBox)
            {
                B(0, 0.075f, 0, 1.73f, 0.15f, id == CatalogIds.Canopy ? 1.1f : 0.32f, c);
                if (id == CatalogIds.WindowBox)
                    BuildPlant(CatalogIds.PlanterBox);
                return;
            }
            if (id == CatalogIds.Rosette)
            {
                Rod(V.back * 0.04f, V.forward * 0.04f, 0.45f, c, -1, 16);
                return;
            }

            int n = id == CatalogIds.Portal || id == CatalogIds.Molding ? 1 : 8;
            float H = id == CatalogIds.Portal ? 2.45f : 1.22f;
            for (int j = 0; j <= n; j++)
                B((j / (float)n - 0.5f) * 1.3f, H / 2, 0, 0.071f, H, 0.078f, c);
            for (int j = 0; j <= (id == CatalogIds.Trellis ? 7 : 1); j++)
                B(0, j * H / (id == CatalogIds.Trellis ? 7 : 1), 0, 1.43f, 0.07f, 0.08f, c);
        }
    }
}
