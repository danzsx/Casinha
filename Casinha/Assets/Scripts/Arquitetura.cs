using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha
{
    [System.Serializable]
    public class Casa
    {
        public bool terrenoNatural;
        public List<Colina> relevo = new List<Colina>();
        public int version = 1, scene, skin, hair, shirt, quest = -1, done;
        public string title = "Meu cantinho";
        public List<Peca> pieces = new List<Peca>();
        public Peca Add(string type, float x, float z, float y = 0, float yaw = 0, float w = 3, float h = 3, float d = .2f, int c = 0)
        {
            var p = new Peca
            {
                k = type,
                pos = new V(x, y, z),
                yaw = yaw,
                w = w,
                h = h,
                d = d,
                color = c
            };
            pieces.Add(p);
            return p;
        }
    }

    [System.Serializable]
    public class Peca
    {
        public string k, id = System.Guid.NewGuid().ToString("N"), parent = "";
        public V pos;
        public int color, trim = 0x217c97, count = 1;
        public float yaw, w = 3, h = 3, d = .2f, curve, rise = .72f, scale = 1, opening = .77f;
        public bool open;
        public float lintel, sill;
        public int Modulos => k == "Arco" ? count : 1;
        public float Vao => w * opening / Modulos;
        public float Peitoril => k == "Janela" ? Mathf.Min(h * .65f, sill > 0 ? sill : h * .31f) : 0;
        public float Topo => Mathf.Min(h - .14f, lintel > 0 ? lintel : k == "Janela" ? h * .8f : k == "Porta" ? 2.32f : h - .24f);

        public int finish;
        public float offset;
        public List<Vector2> shape;
        public Peca Copy() => (Peca)MemberwiseClone();
        public Quaternion Rotation => Quaternion.Euler(0, yaw, 0);

        public V End(float side) => pos + Rotation * V.right * (w * .5f * side);
        public bool roof => k.StartsWith("Telha");
        public bool wall => k == "Parede" || k == "Arco" || k == "Porta" || k == "Janela";
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public partial class Oficina : Forma
    {
        const int cal = 0xffe5b6, wood = 0x8d482b, clay = 0xbe5530, cream = 0xfff1ce, green = 0x207459, ink = 0x234b41, gold = 0xffbc32;
        public static string[] build =
        {
            "Parede",
            "Piso",
            "Arco",
            "Porta",
            "Janela",
            "Abóbada",
            "Telha • 4 águas",
            "Telha • 2 águas",
            "Telha • 1 água",
            "Escada",
            "Sacada",
            "Cobogó",
            "Gradil",
            "Portão",
            "Pilar",
            "Laje",
            "Muro"
        };
        public static int[] palette =
        {
            cal,
            cream,
            0xffc985,
            0xe49773,
            0x9dbb87,
            0x70aba1,
            0x2682b2,
            green,
            0x13483d,
            0xffb927,
            clay,
            0x702d20,
            0xd4a068,
            wood,
            0x593529,
            0xdcd5be,
            0x97928d,
            0x344e5a,
            0xefd3d5,
            0xbe4949,
            0x9c6992,
            0x7fa5be,
            0xb4cad4,
            0xfaf8e7
        };
        public static Peca Default(string k)
        {
            var p = new Peca
            {
                k = k
            };
            if (p.roof)
            {
                p.w = 6;
                p.d = 5;
                p.h = 1.35f;
            }

            if (k == "Piso" || k == "Laje" || k == "Sacada")
            {
                p.d = 3;
                p.h = Escala.Laje;
                p.w = 4;
            }

            if (k == "Escada")
            {
                p.d = Escala.Escada;
                p.w = 1.25f;
            }

            if (k == "Abóbada")
            {
                p.d = 3;
                p.h = 1.1f;
            }

            if (k == "Muro" || k == "Gradil" || k == "Portão")
            {
                p.h = 1;
                p.d = .13f;
            }

            if (k == "Pilar")
            {
                p.w = p.d = .28f;
            }

            if (p.wall)
            {
                p.h = Escala.Andar;
                p.d = Escala.Parede;
                Escala.Abertura(p);
            }

            if (k == "Portão")
                p.w = 1.35f;
            return p;
        }

        public void Make(Peca p)
        {
            var c = p.color == 0 ? cal : p.color;
            float w = p.w, h = p.h, d = p.d;
            if (p.wall)
            {
                Wall(p, c);
                return;
            }

            if (p.roof)
            {
                Roof(p, p.color == 0 ? clay : c);
                return;
            }

            switch (p.k)
            {
                case "Piso":
                case "Sacada":
                case "Laje":
                    int tile = p.color == 0 ? 0xc8784b : c;
                    if (p.shape != null && p.shape.Count >= 3)
                    {
                        Slab(p, tile);
                        break;
                    }

                    int strips = p.curve == 0 ? 1 : CeilToInt(w * 6);
                    for (int i = 0; i < strips; i++)
                        Box(w * ((i + .5f) / strips - .5f), -h * .5f - .008f, 0, w / strips, h, d, Tint(tile, .73f));
                    bool madeira = p.finish >= 5 && p.finish <= 8;
                    int nx = CeilToInt(w / (madeira ? 2.1f : .51f)), nz = CeilToInt(d / (madeira ? .19f : .51f));
                    for (int i = 0; i < nx; i++)
                        for (int j = 0; j < nz; j++)
                        {
                            float a = w / nx, b = d / nz;
                            Box((i + .5f) * a - w / 2, -.01f, (j + .5f) * b - d / 2, a - .004f, .02f, b - .005f, Tint(tile, .96f + .02f * ((i * 3 + j * 7) % 5)));
                        }

                    if (p.k == "Sacada")
                    {
                        Rail(w, 1, -d / 2, p.trim, strips);
                        for (int s = -1; s <= 1; s += 2)
                            Box(s * w / 2, .95f, 0, .08f, .08f, d, p.trim);
                    }

                    if (p.curve != 0)
                        for (int i = 0; i < v.Count; i++)
                        {
                            var vertex = v[i];
                            vertex.z -= p.curve * Clamp01(1 - 4 * vertex.x * vertex.x / (w * w));
                            v[i] = vertex;
                        }

                    break;
                case "Gradil":
                case "Portão":
                    Rail(w, h, 0, p.color == 0 ? ink : c);
                    break;
                case "Muro":
                case "Pilar":
                    Box(0, h / 2, 0, w, h, d, c);
                    Box(0, h - .04f, 0, w + .09f, .1f, d + .09f, cream);
                    Box(0, .075f, 0, w + .06f, .15f, d + .06f, Tint(c, .87f));
                    break;
                case "Escada":
                    int steps = CeilToInt(h / .18f);
                    for (int i = 0; i < steps; i++)
                    {
                        float a = h * (i + 1) / steps, z = d * ((i + .5f) / steps - .5f);
                        Box(0, a / 2, z, w, a, d / steps, c);
                        Box(0, a - .014f, z - .02f, w + .04f, .03f, d / steps + .04f, wood);
                        if (i % 2 == 0)
                            Rod(new V(w / 2, a, z), new V(w / 2, a + .8f, z), .028f, wood);
                    }

                    Rod(new V(w / 2, .9f, -d / 2), new V(w / 2, h + .9f, d / 2), .048f, wood);
                    break;
                case "Abóbada":
                    for (int i = 0; i < 32; i++)
                    {
                        float a = i * PI / 32, b = (i + 1) * PI / 32;
                        V A = new V(w * .5f * Cos(a), h * Sin(a), 0), B = new V(w * .5f * Cos(b), h * Sin(b), 0);
                        Bar((A + B) / 2, new V((B - A).magnitude + .009f, .12f, d), Quaternion.FromToRotation(V.right, B - A), c);
                    }

                    break;
                case "Cobogó":
                    int mx = CeilToInt(w / .45f), my = CeilToInt(h / .45f);
                    float u = w / mx, l = h / my;
                    for (int x = 0; x < mx; x++)
                        for (int y = 0; y < my; y++)
                        {
                            var center = new V((x + .5f) * u - w / 2, (y + .5f) * l, 0);
                            int col = p.color == 0 ? clay : c;
                            Petala(center, u, l, col);
                        }

                    break;
                default:
                    Item(p);
                    break;
            }
        }

        void Rail(float w, float h, float z, int c, int strips = 1)
        {
            int n = CeilToInt(w / .14f);
            for (int i = 0; i <= n; i++)
            {
                V a = new V(w * i / n - w / 2, 0, z);
                Rod(a, a + V.up * h, .016f, c, -1, 5);
                Rod(a + V.up * h, a + V.up * (h + .09f), .035f, c, 0, 5);
            }

            foreach (float f in new[]
            {
                .12f,
                .88f
            }

            )
                for (int j = 0; j < strips; j++)
                    Box(w * ((j + .5f) / strips - .5f), f * h, z, w / strips, .035f, .04f, c);
        }

        void Wall(Peca p, int c)
        {
            float w = p.w, h = p.h - .008f, d = p.d;
            int n = p.k == "Arco" ? p.count : 1;
            float Z(float x) => -p.curve * (1 - 4 * x * x / (w * w));
            void Strip(float a, float b, float y, float top, int col, float thickness = 0)
            {
                if (top - y < .002f || b - a < .001f)
                    return;
                int m = p.curve == 0 ? 1 : Max(1, CeilToInt((b - a) * 6));
                for (int i = 0; i < m; i++)
                {
                    var A = Lerp(a, b, i / (float)m);
                    var B = Lerp(a, b, (i + 1f) / m);
                    var dz = Z(B) - Z(A);
                    Box((A + B) / 2, (top + y) / 2, (Z(A) + Z(B)) / 2, Sqrt((B - A) * (B - A) + dz * dz) + .006f, top - y, d + thickness, col, -Atan2(dz, B - A) * Rad2Deg);
                }
            }

            if (p.k == "Parede")
            {
                Strip(-w / 2, w / 2, 0, h, c);
                Strip(-w / 2, w / 2, 0, .102f, Tint(c, .72f), .04f);
            }
            else
                for (int j = 0; j < n; j++)
                {
                    float span = w / n, x = span * (j + .5f) - w / 2;
                    bool win = p.k == "Janela", door = p.k == "Porta";
                    float r = span * p.opening / 2, baseY = p.Peitoril, peak = p.Topo, rise = Min(p.rise, (peak - baseY) * .66f);
                    float center = x;
                    x += p.offset * (span / 2 - r) * .96f;
                    Strip(center - span / 2, x - r, 0, h, c);
                    Strip(x + r, center + span / 2, 0, h, c);
                    Strip(x - r, x + r, 0, baseY, c);
                    if (win)
                        Strip(center - span / 2, center + span / 2, 0, .102f, Tint(c, .71f), .04f);
                    else
                    {
                        Strip(center - span / 2, x - r, 0, .102f, Tint(c, .71f), .04f);
                        Strip(x + r, center + span / 2, 0, .102f, Tint(c, .71f), .04f);
                    }

                    for (int i = 0; i < 32; i++)
                    {
                        float a = PI * i / 32, b = PI * (i + 1) / 32;
                        float left = x - r * Cos(a), right = x - r * Cos(b), ya = peak - rise * (1 - Sin(a)), yb = peak - rise * (1 - Sin(b));
                        V la = new V(left, ya, Z(left)), rb = new V(right, yb, Z(right)), dep = V.forward * (d / 2);
                        V ta = new V(left, h, Z(left)), tb = new V(right, h, Z(right));
                        Q(la - dep, ta - dep, tb - dep, rb - dep, c);
                        Q(rb + dep, tb + dep, ta + dep, la + dep, c);
                        Q(la - dep, rb - dep, rb + dep, la + dep, Tint(c, .94f));
                        Q(ta + dep, tb + dep, tb - dep, ta - dep, c);
                        Rod(la + dep, rb + dep, .042f, win || door ? p.trim : cream, -1, 7);
                        Rod(new V(left, ya, Z(left) - d / 2), new V(right, yb, Z(right) - d / 2), .055f, win || door ? p.trim : cream, -1, 6);
                    }

                    foreach (int sign in new[]
                    {
                        -1,
                        1
                    }

                    )
                    {
                        float X = x + sign * r;
                        Box(X, (peak - rise + baseY) / 2, Z(X) - d / 2, .095f, peak - rise - baseY, .09f, win || door ? p.trim : cream);
                        Box(X, (peak - rise + baseY) / 2, Z(X) + d / 2, .08f, peak - rise - baseY, .065f, win || door ? p.trim : cream);
                        if (!win && !door)
                        {
                            Box(X + sign * .08f, peak - rise, Z(X), .27f, .09f, d + .16f, cream);
                            Box(X + sign * .08f, .12f, Z(X), .25f, .24f, d + .1f, cream);
                        }
                    }

                    if (win || door)
                    {
                        if (win)
                            Box(x, baseY, Z(x), r * 2 + .22f, .095f, d + .23f, cream);
                        for (int side = -1; side <= 1; side += 2)
                        {
                            float X = x + side * r;
                            Quaternion rot = Quaternion.Euler(0, p.open ? -side * (win ? 148 : 98) : 0, 0);
                            V hinge = new V(X, baseY, Z(X) - d * .53f);
                            float H = peak - baseY - rise * .42f;
                            void Panel(float dx, float dy, float dz, float W, float Y, float D, int col) => Bar(hinge + rot * new V(-side * dx, dy, dz), new V(W, Y, D), rot, col);
                            Panel(r / 2, H / 2, 0, r, H, .046f, p.trim);
                            int slats = win ? 18 : 5;
                            if (win)
                            {
                                for (int rib = 0; rib < slats; rib++)
                                    Panel(r / 2, H * (rib + .5f) / slats, .034f, r - .08f, H / slats * .70f, .045f, Tint(p.trim, 1.24f));
                                foreach (float dx in new[]
                                {
                                    .04f,
                                    .96f
                                }

                                )
                                    Panel(r * dx, H / 2, .052f, .058f, H, .055f, p.trim);
                                foreach (float y in new[]
                                {
                                    .03f,
                                    .51f,
                                    .97f
                                }

                                )
                                    Panel(r / 2, H * y, .051f, r, .078f, .055f, p.trim);
                            }

                            for (int i = 0; i < slats; i++)
                                Panel(r / 2, H * (i + .5f) / slats, -.035f, r - .08f, H / slats * .78f, .038f, Tint(p.trim, 1.18f));
                            foreach (float f in new[]
                            {
                                .04f,
                                .96f
                            }

                            )
                                Panel(r * f, H / 2, -.05f, .055f, H, .055f, p.trim);
                            if (door)
                                Panel(.88f * r, 1, -.09f, .08f, .08f, .08f, gold);
                        }
                    }
                }

            Strip(-w / 2, w / 2, h - .11f, h, cream, .115f);
            Strip(-w / 2, w / 2, h - .17f, h - .12f, Tint(c, .92f), .06f);
            if (h > 2.8f)
                Strip(-w / 2, w / 2, h - .21f, h - .17f, cream, .086f);
        }

        void Roof(Peca p, int col)
        {
            float x = p.w / 2, z = p.d / 2, h = p.h;
            bool hip = p.k.Contains("4"), single = p.k.Contains("1");
            float X = hip ? Max(0, x - z) : x, Z = hip ? Max(0, z - x) : 0;
            void Face(V a, V b, V l, V r)
            {
                Q(a, b, r, l, Tint(col, .84f));
                Q(a - V.up * .12f, b - V.up * .12f, b, a, wood);
                var edge = b - a;
                int caibros = CeilToInt(edge.magnitude / .54f);
                for (int i = 0; i < caibros; i++)
                {
                    V tip = a + edge * ((i + .5f) / caibros);
                    V v = V.Cross(edge.normalized, V.up);
                    Bar(tip + v * .235f - V.up * .094f, new V(.084f, .07f, .445f), Quaternion.LookRotation(v), wood);
                }

                int n = CeilToInt((a - b).magnitude / .176f), m = CeilToInt((a - l).magnitude / .42f);
                for (int i = 0; i < n; i++)
                {
                    float f = (float)i / n;
                    V s = V.Lerp(a, b, f), e = V.Lerp(l, r, f);
                    for (int j = 0; j < m; j++)
                    {
                        V A = V.Lerp(s, e, j / (float)m), B = V.Lerp(s, e, (j + 1f) / m);
                        if ((B - A).sqrMagnitude > .0001f)
                            Rod(A, B, .078f, Tint(col, .91f + .042f * ((i * 17 + j * 5) % 6)), .059f, 7);
                    }
                }

                Rod(a, l, .095f, col);
                Rod(b, r, .095f, col);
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

            Rod(E, G, .11f, col);
        }
    }
}
