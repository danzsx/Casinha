using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Casinha.Core;
using Casinha.Catalog;
using static UnityEngine.Mathf;

namespace Casinha.Persistence
{
    public static class SaveValidatorV1
    {
        public static Casa ReadAndValidate(string path)
        {
            return ParseAndValidate(File.ReadAllText(path));
        }

        public static Casa ParseAndValidate(string json)
        {
            var c = JsonUtility.FromJson<Casa>(json);
            if (c == null || c.version != 1 || c.pieces == null || c.scene < 0 || c.scene > 2 || c.pieces.Count > 6000)
                throw new InvalidDataException("Cabeçalho de casa v1 inválido.");

            if (c.relevo != null && (c.relevo.Count > 240 || c.relevo.Any(m => m == null || !(m.raio >= 1f && m.raio <= 5f && Abs(m.delta) <= 0.25f && Abs(m.x) <= 20f && Abs(m.z) <= 20f))))
                throw new InvalidDataException("Dados de relevo v1 inválidos.");

            var ids = new HashSet<string>();
            foreach (var p in c.pieces)
            {
                if (p == null || string.IsNullOrEmpty(p.id) || !ids.Add(p.id) ||
                    !(p.w > 0f && p.w <= 50f && p.d > 0f && p.d <= 50f && p.h > 0f && p.h <= 20f &&
                      p.scale > 0f && p.scale <= 6f && p.pos.sqrMagnitude < 10000f && p.count >= 1 && p.count <= 12))
                    throw new InvalidDataException("Dimensões ou ID de peça inválidos.");
            }

            if (c.quest < -1 || c.quest >= 6 || c.skin < 0 || c.shirt < 0 || c.hair < 0)
                throw new InvalidDataException("Estado de avatar ou encomenda inválido.");

            var parents = c.pieces.ToDictionary(p => p.id, p => p.parent);
            foreach (var p in c.pieces)
            {
                if (!(Abs(p.offset) <= 1f && p.lintel >= 0f && p.lintel <= 20f && p.sill >= 0f && p.sill <= 10f) ||
                    (p.shape != null && p.shape.Count > 0 && PolygonMath.Triangulate(p.shape) == null))
                    throw new InvalidDataException("Abertura ou polígono de peça inválido.");

                if (p.finish < 0 || p.finish > 24 ||
                    !(Abs(p.curve) <= 5f && Abs(p.yaw) < 1e7f && p.opening >= 0f && p.opening <= 1f && p.rise >= 0f && p.rise <= 8f) ||
                    !CatalogRegistry.TryResolve(p, out var entry))
                    throw new InvalidDataException("Acabamento, curvatura ou tipo de peça desconhecido: " + p.k);

                p.assetId = entry.StableId;

                int depth = 0;
                string key = p.parent;
                while (!string.IsNullOrEmpty(key))
                {
                    if (!parents.TryGetValue(key, out key) || ++depth > 128)
                        throw new InvalidDataException("Vínculo pai-filho inválido ou circular.");
                }
            }

            return c;
        }
    }
}
