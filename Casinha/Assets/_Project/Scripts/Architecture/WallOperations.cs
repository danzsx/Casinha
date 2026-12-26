using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Casinha.Core;
using Casinha.Catalog;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha.Architecture
{
    /// <summary>
    /// Operações puras de domínio arquitetônico que produzem IBuildCommands (Undo/Redo sem snapshots JSON).
    /// </summary>
    public static class WallOperations
    {
        public static bool TryCreateSplitCommand(Casa casa, Peca wall, out SplitWallCommand command, out Peca newHalf, out string error)
        {
            if (wall == null || wall.w < 0.7f || wall.curve != 0f)
            {
                command = null;
                newHalf = null;
                error = "Use uma parede reta com pelo menos 70 cm";
                return false;
            }

            var before = wall.Copy();
            var after = wall.Copy();
            newHalf = wall.Copy();
            newHalf.id = Guid.NewGuid().ToString("N");
            newHalf.parent = "";
            var offset = wall.Rotation * V.right * wall.w * 0.25f;
            after.pos -= offset;
            newHalf.pos += offset;
            after.w *= 0.5f;
            newHalf.w *= 0.5f;

            command = new SplitWallCommand(casa, wall, before, after, newHalf);
            error = "";
            return true;
        }

        public static bool TryCreateContourFloorCommand(Casa casa, Peca first, out AddPiecesCommand command, out Peca floor, out string error)
        {
            command = null;
            floor = null;
            if (first == null || !first.wall)
            {
                error = "Selecione uma parede para gerar o contorno";
                return false;
            }

            var list = new List<Vector2>();
            var used = new HashSet<string>();
            V origin = first.End(-1f), point = origin;
            Peca segment = first;
            int side = 1;

            while (segment != null && used.Add(segment.id))
            {
                int steps = segment.curve == 0f ? 1 : Max(6, CeilToInt(segment.w * 4f));
                for (int i = 0; i < steps; i++)
                {
                    float t = i / (float)steps;
                    V a = segment.pos + segment.Rotation * new V((t - 0.5f) * side * segment.w, 0f, -4f * segment.curve * t * (1f - t));
                    list.Add(new Vector2(a.x, a.z));
                }

                point = segment.End(side);
                if ((point - origin).magnitude < 0.07f)
                    break;

                segment = null;
                float gap = 0.07f;
                foreach (var w in casa.pieces)
                {
                    if (!w.wall || used.Contains(w.id))
                        continue;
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

            if ((point - origin).magnitude >= 0.07f)
            {
                error = "Una as pontas das paredes para fechar o ambiente";
                return false;
            }

            if (PolygonMath.Triangulate(list) == null)
            {
                error = "Confira se há cruzamentos no contorno";
                return false;
            }

            Vector2 lo = list[0], hi = lo;
            foreach (var v in list)
            {
                lo = Vector2.Min(lo, v);
                hi = Vector2.Max(hi, v);
            }

            Vector2 mid = (lo + hi) * 0.5f, size = hi - lo;
            if (size.x < 0.1f || size.y < 0.1f)
            {
                error = "Área insuficiente para o piso";
                return false;
            }

            for (int i = 0; i < list.Count; i++)
                list[i] = new Vector2((list[i].x - mid.x) / size.x, (list[i].y - mid.y) / size.y);

            floor = new Peca
            {
                k = "Piso",
                assetId = CatalogIds.Floor,
                pos = new V(mid.x, first.pos.y, mid.y),
                w = size.x,
                h = 0.14f,
                d = size.y,
                shape = list,
                finish = 13
            };
            command = new AddPiecesCommand(casa, new[] { floor }, "Piso pelo contorno");
            error = "";
            return true;
        }

        public static List<Peca> CreateRoomWalls(Peca floor)
        {
            var created = new List<Peca>(4);
            float w = floor.w, d = floor.d;

            void AddWall(string stableId, float x, float z, float length, float angle)
            {
                var pos = floor.pos + floor.Rotation * new V(x, 0f, z);
                var wall = CatalogRegistry.CreateDefaultPiece(stableId);
                wall.pos = pos;
                wall.yaw = floor.yaw + angle;
                wall.w = length;
                wall.h = Escala.Andar;
                wall.d = Escala.Parede;
                Escala.Abertura(wall);
                created.Add(wall);
            }

            AddWall(CatalogIds.Door, 0f, -d * 0.5f, w, 0f);
            AddWall(CatalogIds.Wall, w * 0.5f, 0f, d, -90f);
            AddWall(CatalogIds.Window, 0f, d * 0.5f, w, 180f);
            AddWall(CatalogIds.Wall, -w * 0.5f, 0f, d, 90f);
            return created;
        }

        public static List<(Peca target, Peca before, Peca after)> BuildLinkedDiffs(Casa casa, Peca target, Peca before, Peca after)
        {
            var diffs = new List<(Peca, Peca, Peca)> { (target, before, after) };
            var visited = new HashSet<string> { target.id };
            CollectChildren(casa, before, after, diffs, visited);
            return diffs;
        }

        static void CollectChildren(Casa casa, Peca a, Peca b, List<(Peca, Peca, Peca)> diffs, HashSet<string> visited)
        {
            var delta = b.Rotation * Quaternion.Inverse(a.Rotation);
            foreach (var child in casa.pieces.Where(x => x.parent == a.id))
            {
                if (!visited.Add(child.id))
                    continue;
                var prev = child.Copy();
                var next = child.Copy();
                next.pos = b.pos + delta * (child.pos - a.pos);
                next.yaw += b.yaw - a.yaw;
                if (child.wall || child.roof || child.k == "Sacada" || child.k == "Piso")
                {
                    if (!Approximately(a.w, b.w))
                        next.w = Clamp(child.w + b.w - a.w, 0.3f, 25f);
                    if (!Approximately(a.curve, b.curve))
                        next.curve = b.curve;
                }
                diffs.Add((child, prev, next));
                CollectChildren(casa, prev, next, diffs, visited);
            }
        }
    }
}
