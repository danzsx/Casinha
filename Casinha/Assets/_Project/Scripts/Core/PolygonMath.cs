using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Casinha.Core
{
    /// <summary>
    /// Utilitários matemáticos de polígonos 2D (triangulação ear-clipping e validação de contorno simples).
    /// </summary>
    public static class PolygonMath
    {
        public static float Cross(Vector2 a, Vector2 b, Vector2 c) =>
            (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);

        public static List<int> Triangulate(List<Vector2> points)
        {
            if (points == null || points.Count < 3 || points.Count > 512)
                return null;
            int n = points.Count;
            var q = new List<int>(n);
            float area = 0f;
            for (int i = 0; i < n; i++)
            {
                Vector2 a = points[i], b = points[(i + 1) % n];
                q.Add(i);
                area += Cross(Vector2.zero, a, b);
                for (int j = i + 2; j < n; j++)
                {
                    if (i == 0 && j == n - 1)
                        continue;
                    Vector2 c = points[j], d = points[(j + 1) % n];
                    if (Cross(a, b, c) * Cross(a, b, d) < 0f && Cross(c, d, a) * Cross(c, d, b) < 0f)
                        return null;
                }
            }

            if (Abs(area) < 0.075f)
                return null;
            if (area > 0f)
                q.Reverse();
            var triangles = new List<int>((n - 2) * 3);
            while (q.Count > 2)
            {
                int size = q.Count;
                for (int i = 0; i < size; i++)
                {
                    int a = q[(i + size - 1) % size], b = q[i], c = q[(i + 1) % size];
                    Vector2 A = points[a], B = points[b], C = points[c];
                    float turn = Cross(A, B, C);
                    if (Abs(turn) < 0.00001f)
                    {
                        q.RemoveAt(i);
                        break;
                    }

                    if (turn > 0f)
                        continue;
                    bool ok = true;
                    foreach (int j in q)
                    {
                        if (j == a || j == b || j == c)
                            continue;
                        var u = points[j];
                        if (Cross(A, B, u) <= 0f && Cross(B, C, u) <= 0f && Cross(C, A, u) <= 0f)
                        {
                            ok = false;
                            break;
                        }
                    }

                    if (!ok)
                        continue;
                    triangles.Add(a);
                    triangles.Add(b);
                    triangles.Add(c);
                    q.RemoveAt(i);
                    break;
                }

                if (q.Count == size)
                    return null;
            }

            return triangles.Count > 0 ? triangles : null;
        }
    }
}
