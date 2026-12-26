using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha
{
    public class Forma
    {
        public List<V> v = new List<V>();
        List<int> t = new List<int>();
        List<Color32> colors = new List<Color32>();
        public static Color Cor(int c)
        {
            var x = new Color((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f);
            return QualitySettings.activeColorSpace == ColorSpace.Linear ? x.linear : x;
        }

        public static int Tint(int c, float k) => (Min(255, (int)((c >> 16 & 255) * k)) << 16) + (Min(255, (int)((c >> 8 & 255) * k)) << 8) + Min(255, (int)((c & 255) * k));
        public void Q(V a, V b, V c, V d, int color)
        {
            int i = v.Count;
            v.Add(a);
            v.Add(b);
            v.Add(c);
            bool triangle = d == a || d == c;
            if (!triangle)
                v.Add(d);
            Color32 col = Cor(color);
            for (int j = 0; j < (triangle ? 3 : 4); j++)
                colors.Add(col);
            t.Add(i);
            t.Add(i + 1);
            t.Add(i + 2);
            if (triangle)
                return;
            t.Add(i);
            t.Add(i + 2);
            t.Add(i + 3);
        }

        public void Box(float x, float y, float z, float w, float h, float d, int col, float angle = 0)
        {
            Bar(new V(x, y, z), new V(w, h, d), Quaternion.Euler(0, angle, 0), col);
        }

        public void Bar(V p, V size, Quaternion rot, int col)
        {
            V x = rot * V.right * size.x * .5f, y = rot * V.up * size.y * .5f, z = rot * V.forward * size.z * .5f;
            Q(p - x - y - z, p - x + y - z, p + x + y - z, p + x - y - z, col);
            Q(p + x - y + z, p + x + y + z, p - x + y + z, p - x - y + z, col);
            Q(p - x + y - z, p - x + y + z, p + x + y + z, p + x + y - z, col);
            Q(p - x - y + z, p - x - y - z, p + x - y - z, p + x - y + z, col);
            Q(p - x - y + z, p - x + y + z, p - x + y - z, p - x - y - z, col);
            Q(p + x - y - z, p + x + y - z, p + x + y + z, p + x - y + z, col);
        }

        public void Rod(V a, V b, float r, int c, float end = -1, int n = 8)
        {
            if ((a - b).sqrMagnitude < .000001f)
                return;
            Quaternion rot = Quaternion.FromToRotation(V.up, (b - a).normalized);
            if (end < 0)
                end = r;
            // Independent cap rings keep the sharp lip without duplicate centre vertices.
            int offset = v.Count;
            Color32 color = Cor(c);
            for (int i = 0; i < n; i++)
            {
                float u = i * 2 * PI / n;
                V f = rot * new V(Cos(u), 0, Sin(u));
                v.Add(a + f * r);
                v.Add(b + f * end);
                colors.Add(color);
                colors.Add(color);
            }
            for (int i = 0; i < n; i++)
            {
                int j = offset + 2 * i, k = offset + 2 * ((i + 1) % n);
                Q(v[j], v[j + 1], v[k + 1], v[k], c);
                if (i == 0 || i == n - 1)
                    continue;
                t.Add(offset); t.Add(j); t.Add(k);
                if (end > 0)
                {
                    t.Add(offset + 1); t.Add(k + 1); t.Add(j + 1);
                }
            }
        }

        public void Ball(float x, float y, float z, float w, float h, float d, int c, int n = 8)
        {
            V p = new V(x, y, z);
            int m = Max(3, n / 2);
            int offset = v.Count;
            for (int j = 0; j <= m; j++)
            {
                float l = PI * j / m - PI / 2;
                float radius = Cos(l);
                Color32 color = Cor(Tint(c, .94f + .06f * Sin(l)));
                int ring = j == 0 || j == m ? 1 : n;
                for (int i = 0; i < ring; i++)
                {
                    float u = 2 * PI * i / n;
                    v.Add(p + new V(w * Cos(u) * radius, h * Sin(l), d * Sin(u) * radius) * .5f);
                    colors.Add(color);
                }
            }
            for (int j = 0; j < m; j++)
                for (int i = 0; i < n; i++)
                {
                    int next = (i + 1) % n;
                    int a = offset + 1 + (j - 1) * n, b = a + n;
                    if (j != m - 1)
                    {
                        t.Add(j == 0 ? offset : a + i);
                        t.Add(b + i); t.Add(b + next);
                    }
                    if (j > 0)
                    {
                        t.Add(a + i);
                        t.Add(j == m - 1 ? b : b + next);
                        t.Add(a + next);
                    }
                }
        }

        public Mesh Mesh()
        {
            Mesh mesh = new Mesh()
            {
                name = "Oficina",
                indexFormat = v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16
            };
            mesh.SetVertices(v);
            mesh.SetColors(colors);
            mesh.SetTriangles(t, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
