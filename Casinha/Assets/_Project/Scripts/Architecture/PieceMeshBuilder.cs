using UnityEngine;
using Casinha.Core;
using Casinha.Catalog;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha.Architecture
{
    public partial class PieceMeshBuilder : Forma
    {
        const int cal = Palette.CalQuente;
        const int wood = Palette.Madeira;
        const int clay = Palette.Ceramica;
        const int cream = Palette.Creme;
        const int green = Palette.VerdeFolha;
        const int ink = Palette.VerdeEscuro;
        const int gold = Palette.Ouro;

        public void Build(Peca p)
        {
            string stableId = CatalogRegistry.ResolveStableId(p);
            int c = p.color == 0 ? cal : p.color;
            float w = p.w, h = p.h, d = p.d;

            if (p.wall)
            {
                BuildWall(p, c);
                return;
            }

            if (p.roof)
            {
                BuildRoof(p, p.color == 0 ? clay : c);
                return;
            }

            switch (stableId)
            {
                case CatalogIds.Floor:
                case CatalogIds.Balcony:
                case CatalogIds.Slab:
                    BuildFloorOrBalcony(p, stableId, p.color == 0 ? 0xC8784B : c);
                    break;
                case CatalogIds.Railing:
                case CatalogIds.Gate:
                    BuildRail(w, h, 0, p.color == 0 ? ink : c);
                    break;
                case CatalogIds.FenceWall:
                case CatalogIds.Pillar:
                    Box(0, h / 2, 0, w, h, d, c);
                    Box(0, h - 0.04f, 0, w + 0.09f, 0.1f, d + 0.09f, cream);
                    Box(0, 0.075f, 0, w + 0.06f, 0.15f, d + 0.06f, Tint(c, 0.87f));
                    break;
                case CatalogIds.Stairs:
                    BuildStairs(w, h, d, c);
                    break;
                case CatalogIds.Vault:
                    for (int i = 0; i < 32; i++)
                    {
                        float a = i * PI / 32, b = (i + 1) * PI / 32;
                        V A = new V(w * 0.5f * Cos(a), h * Sin(a), 0);
                        V B = new V(w * 0.5f * Cos(b), h * Sin(b), 0);
                        Bar((A + B) / 2, new V((B - A).magnitude + 0.009f, 0.12f, d), Quaternion.FromToRotation(V.right, B - A), c);
                    }
                    break;
                case CatalogIds.Cobogo:
                    int mx = CeilToInt(w / 0.45f), my = CeilToInt(h / 0.45f);
                    float u = w / mx, l = h / my;
                    for (int x = 0; x < mx; x++)
                        for (int y = 0; y < my; y++)
                            Petala(new V((x + 0.5f) * u - w / 2, (y + 0.5f) * l, 0), u, l, p.color == 0 ? clay : c);
                    break;
                default:
                    BuildCatalogItem(p, stableId);
                    break;
            }
        }

        void BuildFloorOrBalcony(Peca p, string stableId, int tile)
        {
            float w = p.w, h = p.h, d = p.d;
            if (p.shape != null && p.shape.Count >= 3)
            {
                BuildPolygonSlab(p, tile);
                return;
            }

            int strips = p.curve == 0 ? 1 : CeilToInt(w * 6);
            for (int i = 0; i < strips; i++)
                Box(w * ((i + 0.5f) / strips - 0.5f), -h * 0.5f - 0.008f, 0, w / strips, h, d, Tint(tile, 0.73f));

            bool madeira = p.finish >= 5 && p.finish <= 8;
            int nx = CeilToInt(w / (madeira ? 2.1f : 0.51f));
            int nz = CeilToInt(d / (madeira ? 0.19f : 0.51f));
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++)
                {
                    float a = w / nx, b = d / nz;
                    Box((i + 0.5f) * a - w / 2, -0.01f, (j + 0.5f) * b - d / 2, a - 0.004f, 0.02f, b - 0.005f, Tint(tile, 0.96f + 0.02f * ((i * 3 + j * 7) % 5)));
                }

            if (stableId == CatalogIds.Balcony)
            {
                BuildRail(w, 1, -d / 2, p.trim, strips);
                for (int s = -1; s <= 1; s += 2)
                    Box(s * w / 2, 0.95f, 0, 0.08f, 0.08f, d, p.trim);
            }

            if (p.curve != 0)
            {
                for (int i = 0; i < v.Count; i++)
                {
                    var vertex = v[i];
                    vertex.z -= p.curve * Clamp01(1 - 4 * vertex.x * vertex.x / (w * w));
                    v[i] = vertex;
                }
            }
        }

        void BuildPolygonSlab(Peca p, int color)
        {
            var t = PolygonMath.Triangulate(p.shape);
            if (t == null)
                return;
            V At(int i)
            {
                Vector2 a = p.shape[i];
                return new V(a.x * p.w, 0, a.y * p.d);
            }

            V depth = V.down * p.h;
            for (int i = 0; i < t.Count; i += 3)
            {
                V a = At(t[i]), b = At(t[i + 1]), c = At(t[i + 2]);
                Q(a, b, c, c, color);
                Q(c + depth, b + depth, a + depth, a + depth, color);
            }

            for (int i = 0; i < p.shape.Count; i++)
            {
                V a = At(i), b = At((i + 1) % p.shape.Count);
                Q(a, b, b + depth, a + depth, Tint(color, 0.83f));
            }
        }

        void BuildStairs(float w, float h, float d, int c)
        {
            int steps = CeilToInt(h / 0.18f);
            for (int i = 0; i < steps; i++)
            {
                float a = h * (i + 1) / steps;
                float z = d * ((i + 0.5f) / steps - 0.5f);
                Box(0, a / 2, z, w, a, d / steps, c);
                Box(0, a - 0.014f, z - 0.02f, w + 0.04f, 0.03f, d / steps + 0.04f, wood);
                if (i % 2 == 0)
                    Rod(new V(w / 2, a, z), new V(w / 2, a + 0.8f, z), 0.028f, wood);
            }

            Rod(new V(w / 2, 0.9f, -d / 2), new V(w / 2, h + 0.9f, d / 2), 0.048f, wood);
        }

        void BuildRail(float w, float h, float z, int c, int strips = 1)
        {
            int n = CeilToInt(w / 0.14f);
            for (int i = 0; i <= n; i++)
            {
                V a = new V(w * i / n - w / 2, 0, z);
                Rod(a, a + V.up * h, 0.016f, c, -1, 5);
                Rod(a + V.up * h, a + V.up * (h + 0.09f), 0.035f, c, 0, 5);
            }

            foreach (float f in new[] { 0.12f, 0.88f })
                for (int j = 0; j < strips; j++)
                    Box(w * ((j + 0.5f) / strips - 0.5f), f * h, z, w / strips, 0.035f, 0.04f, c);
        }

        void BuildWall(Peca p, int c)
        {
            float w = p.w, h = p.h - 0.008f, d = p.d;
            int n = p.k == "Arco" ? p.count : 1;
            float Z(float x) => -p.curve * (1 - 4 * x * x / (w * w));

            void Strip(float a, float b, float y, float top, int col, float thickness = 0)
            {
                if (top - y < 0.002f || b - a < 0.001f)
                    return;
                int m = p.curve == 0 ? 1 : Max(1, CeilToInt((b - a) * 6));
                for (int i = 0; i < m; i++)
                {
                    float A = Lerp(a, b, i / (float)m);
                    float B = Lerp(a, b, (i + 1f) / m);
                    float dz = Z(B) - Z(A);
                    Box((A + B) / 2, (top + y) / 2, (Z(A) + Z(B)) / 2, Sqrt((B - A) * (B - A) + dz * dz) + 0.006f, top - y, d + thickness, col, -Atan2(dz, B - A) * Rad2Deg);
                }
            }

            if (p.k == "Parede")
            {
                Strip(-w / 2, w / 2, 0, h, c);
                Strip(-w / 2, w / 2, 0, 0.102f, Tint(c, 0.72f), 0.04f);
            }
            else
            {
                for (int j = 0; j < n; j++)
                {
                    float span = w / n, x = span * (j + 0.5f) - w / 2;
                    bool win = p.k == "Janela", door = p.k == "Porta";
                    float r = span * p.opening / 2, baseY = p.Peitoril, peak = p.Topo, rise = Min(p.rise, (peak - baseY) * 0.66f);
                    float center = x;
                    x += p.offset * (span / 2 - r) * 0.96f;
                    Strip(center - span / 2, x - r, 0, h, c);
                    Strip(x + r, center + span / 2, 0, h, c);
                    Strip(x - r, x + r, 0, baseY, c);

                    if (win)
                        Strip(center - span / 2, center + span / 2, 0, 0.102f, Tint(c, 0.71f), 0.04f);
                    else
                    {
                        Strip(center - span / 2, x - r, 0, 0.102f, Tint(c, 0.71f), 0.04f);
                        Strip(x + r, center + span / 2, 0, 0.102f, Tint(c, 0.71f), 0.04f);
                    }

                    for (int i = 0; i < 32; i++)
                    {
                        float a = PI * i / 32, b = PI * (i + 1) / 32;
                        float left = x - r * Cos(a), right = x - r * Cos(b);
                        float ya = peak - rise * (1 - Sin(a)), yb = peak - rise * (1 - Sin(b));
                        V la = new V(left, ya, Z(left)), rb = new V(right, yb, Z(right)), dep = V.forward * (d / 2);
                        V ta = new V(left, h, Z(left)), tb = new V(right, h, Z(right));
                        Q(la - dep, ta - dep, tb - dep, rb - dep, c);
                        Q(rb + dep, tb + dep, ta + dep, la + dep, c);
                        Q(la - dep, rb - dep, rb + dep, la + dep, Tint(c, 0.94f));
                        Q(ta + dep, tb + dep, tb - dep, ta - dep, c);
                        Rod(la + dep, rb + dep, 0.042f, win || door ? p.trim : cream, -1, 7);
                        Rod(new V(left, ya, Z(left) - d / 2), new V(right, yb, Z(right) - d / 2), 0.055f, win || door ? p.trim : cream, -1, 6);
                    }

                    foreach (int sign in new[] { -1, 1 })
                    {
                        float X = x + sign * r;
                        Box(X, (peak - rise + baseY) / 2, Z(X) - d / 2, 0.095f, peak - rise - baseY, 0.09f, win || door ? p.trim : cream);
                        Box(X, (peak - rise + baseY) / 2, Z(X) + d / 2, 0.08f, peak - rise - baseY, 0.065f, win || door ? p.trim : cream);
                        if (!win && !door)
                        {
                            Box(X + sign * 0.08f, peak - rise, Z(X), 0.27f, 0.09f, d + 0.16f, cream);
                            Box(X + sign * 0.08f, 0.12f, Z(X), 0.25f, 0.24f, d + 0.1f, cream);
                        }
                    }

                    if (win || door)
                    {
                        if (win)
                            Box(x, baseY, Z(x), r * 2 + 0.22f, 0.095f, d + 0.23f, cream);
                        for (int side = -1; side <= 1; side += 2)
                        {
                            float X = x + side * r;
                            Quaternion rot = Quaternion.Euler(0, p.open ? -side * (win ? 148 : 98) : 0, 0);
                            V hinge = new V(X, baseY, Z(X) - d * 0.53f);
                            float H = peak - baseY - rise * 0.42f;
                            void Panel(float dx, float dy, float dz, float W, float Y, float D, int col) =>
                                Bar(hinge + rot * new V(-side * dx, dy, dz), new V(W, Y, D), rot, col);

                            Panel(r / 2, H / 2, 0, r, H, 0.046f, p.trim);
                            int slats = win ? 18 : 5;
                            if (win)
                            {
                                for (int rib = 0; rib < slats; rib++)
                                    Panel(r / 2, H * (rib + 0.5f) / slats, 0.034f, r - 0.08f, H / slats * 0.70f, 0.045f, Tint(p.trim, 1.24f));
                                foreach (float dx in new[] { 0.04f, 0.96f })
                                    Panel(r * dx, H / 2, 0.052f, 0.058f, H, 0.055f, p.trim);
                                foreach (float y in new[] { 0.03f, 0.51f, 0.97f })
                                    Panel(r / 2, H * y, 0.051f, r, 0.078f, 0.055f, p.trim);
                            }

                            for (int i = 0; i < slats; i++)
                                Panel(r / 2, H * (i + 0.5f) / slats, -0.035f, r - 0.08f, H / slats * 0.78f, 0.038f, Tint(p.trim, 1.18f));
                            foreach (float f in new[] { 0.04f, 0.96f })
                                Panel(r * f, H / 2, -0.05f, 0.055f, H, 0.055f, p.trim);
                            if (door)
                                Panel(0.88f * r, 1, -0.09f, 0.08f, 0.08f, 0.08f, gold);
                        }
                    }
                }
            }

            Strip(-w / 2, w / 2, h - 0.11f, h, cream, 0.115f);
            Strip(-w / 2, w / 2, h - 0.17f, h - 0.12f, Tint(c, 0.92f), 0.06f);
            if (h > 2.8f)
                Strip(-w / 2, w / 2, h - 0.21f, h - 0.17f, cream, 0.086f);
        }

        void BuildRoof(Peca p, int col)
        {
            float x = p.w / 2, z = p.d / 2, h = p.h;
            bool hip = p.k.Contains("4"), single = p.k.Contains("1");
            float X = hip ? Max(0, x - z) : x, Z = hip ? Max(0, z - x) : 0;

            void Face(V a, V b, V l, V r)
            {
                Q(a, b, r, l, Tint(col, 0.84f));
                Q(a - V.up * 0.12f, b - V.up * 0.12f, b, a, wood);
                var edge = b - a;
                int caibros = CeilToInt(edge.magnitude / 0.54f);
                for (int i = 0; i < caibros; i++)
                {
                    V tip = a + edge * ((i + 0.5f) / caibros);
                    V dir = V.Cross(edge.normalized, V.up);
                    Bar(tip + dir * 0.235f - V.up * 0.094f, new V(0.084f, 0.07f, 0.445f), Quaternion.LookRotation(dir), wood);
                }

                int n = CeilToInt((a - b).magnitude / 0.176f), m = CeilToInt((a - l).magnitude / 0.42f);
                for (int i = 0; i < n; i++)
                {
                    float f = (float)i / n;
                    V s = V.Lerp(a, b, f), e = V.Lerp(l, r, f);
                    for (int j = 0; j < m; j++)
                    {
                        V A = V.Lerp(s, e, j / (float)m), B = V.Lerp(s, e, (j + 1f) / m);
                        if ((B - A).sqrMagnitude > 0.0001f)
                            Rod(A, B, 0.078f, Tint(col, 0.91f + 0.042f * ((i * 17 + j * 5) % 6)), 0.059f, 7);
                    }
                }

                Rod(a, l, 0.095f, col);
                Rod(b, r, 0.095f, col);
            }

            V A = new V(-x, 0, -z), B = new V(x, 0, -z), C = new V(x, 0, z), D = new V(-x, 0, z);
            V E = new V(-X, h, -Z), F = new V(X, h, -Z), G = new V(X, h, Z), H = new V(-X, h, Z);
            if (single)
            {
                Face(A, B, D + V.up * h, C + V.up * h);
                return;
            }

            Face(A, B, E, F);
            Face(C, D, G, H);
            if (hip)
            {
                Face(B, C, F, G);
                Face(D, A, H, E);
            }
            else
            {
                Q(B, C, F, F, cal);
                Q(D, A, E, E, cal);
            }

            Rod(E, G, 0.11f, col);
        }
    }
}
