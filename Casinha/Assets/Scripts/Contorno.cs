using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;
using P = UnityEngine.Vector2;

namespace Casinha
{
    public partial class Oficina
    {
        static float Cross(P a, P b, P c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
        public static List<int> Triangles(List<P> points)
        {
            if (points == null || points.Count < 3 || points.Count > 512)
                return null;
            int n = points.Count;
            var q = new List<int>();
            float area = 0;
            for (int i = 0; i < n; i++)
            {
                P a = points[i], b = points[(i + 1) % n];
                q.Add(i);
                area += Cross(P.zero, a, b);
                for (int j = i + 2; j < n; j++)
                {
                    if (i == 0 && j == n - 1)
                        continue;
                    P c = points[j], d = points[(j + 1) % n];
                    if (Cross(a, b, c) * Cross(a, b, d) < 0 && Cross(c, d, a) * Cross(c, d, b) < 0)
                        return null;
                }
            }

            if (Abs(area) < .075f)
                return null;
            if (area > 0)
                q.Reverse();
            var t = new List<int>();
            while (q.Count > 2)
            {
                int size = q.Count;
                for (int i = 0; i < size; i++)
                {
                    int a = q[(i + size - 1) % size], b = q[i], c = q[(i + 1) % size];
                    P A = points[a], B = points[b], C = points[c];
                    float turn = Cross(A, B, C);
                    if (Abs(turn) < .00001f)
                    {
                        q.RemoveAt(i);
                        break;
                    }

                    if (turn > 0)
                        continue;
                    bool ok = true;
                    foreach (int j in q)
                        if (j != a && j != b && j != c)
                        {
                            var u = points[j];
                            if (Cross(A, B, u) <= 0 && Cross(B, C, u) <= 0 && Cross(C, A, u) <= 0)
                            {
                                ok = false;
                                break;
                            }
                        }

                    if (!ok)
                        continue;
                    t.Add(a);
                    t.Add(b);
                    t.Add(c);
                    q.RemoveAt(i);
                    break;
                }

                if (q.Count == size)
                    return null;
            }

            return t.Count > 0 ? t : null;
        }

        void Slab(Peca p, int color)
        {
            var t = Triangles(p.shape);
            if (t == null)
                return;
            V At(int i)
            {
                P a = p.shape[i];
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
                Q(a, b, b + depth, a + depth, Tint(color, .83f));
            }
        }
    }

    public partial class Jogo
    {
        void Split(Peca wall)
        {
            if (wall.w < .7f || wall.curve != 0)
            {
                Note("Use uma parede reta com pelo menos 70 cm");
                return;
            }

            string before = State();
            var other = wall.Copy();
            other.id = System.Guid.NewGuid().ToString("N");
            other.parent = "";
            var offset = wall.Rotation * V.right * wall.w * .25f;
            wall.pos -= offset;
            other.pos += offset;
            other.w = wall.w *= .5f;
            casa.pieces.Add(other);
            Remember(before);
            Select(other);
        }

        void BuildFloor(Peca first)
        {
            var list = new List<P>();
            var used = new HashSet<string>();
            V origin = first.End(-1), point = origin;
            Peca segment = first;
            int side = 1;
            while (segment != null && used.Add(segment.id))
            {
                int steps = segment.curve == 0 ? 1 : Max(6, CeilToInt(segment.w * 4));
                for (int i = 0; i < steps; i++)
                {
                    float t = i / (float)steps;
                    V a = segment.pos + segment.Rotation * new V((t - .5f) * side * segment.w, 0, -4 * segment.curve * t * (1 - t));
                    list.Add(new P(a.x, a.z));
                }

                point = segment.End(side);
                if ((point - origin).magnitude < .07f)
                    break;
                segment = null;
                float gap = .07f;
                foreach (var w in casa.pieces)
                    if (w.wall && !used.Contains(w.id))
                    {
                        for (int k = -1; k <= 1; k += 2)
                        {
                            float d = (w.End(k) - point).magnitude;
                            if (d < gap)
                            {
                                gap = d;
                                segment = w;
                                side = -k;
                            }
                        }
                    }
            }

            if ((point - origin).magnitude >= .07f)
            {
                Note("Una as pontas das paredes para fechar o ambiente");
                return;
            }

            if (Oficina.Triangles(list) == null)
            {
                Note("Confira se há cruzamentos no contorno");
                return;
            }

            P lo = list[0], hi = lo;
            foreach (P v in list)
            {
                lo = P.Min(lo, v);
                hi = P.Max(hi, v);
            }

            P mid = (lo + hi) * .5f, size = hi - lo;
            if (size.x < .1f || size.y < .1f)
                return;
            for (int i = 0; i < list.Count; i++)
                list[i] = new P((list[i].x - mid.x) / size.x, (list[i].y - mid.y) / size.y);
            string before = State();
            var floor = casa.Add("Piso", mid.x, mid.y, first.pos.y, 0, size.x, .14f, size.y);
            floor.shape = list;
            floor.finish = 13;
            Select(floor);
            Remember(before);
            Note("Piso criado pelo contorno das paredes");
        }
    }
}
