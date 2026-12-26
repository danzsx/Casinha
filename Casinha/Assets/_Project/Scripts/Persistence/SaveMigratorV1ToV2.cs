using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Casinha.Core;
using Casinha.Catalog;
using static UnityEngine.Mathf;

namespace Casinha.Persistence
{
    /// <summary>
    /// Converte arquivos v1 (Casa) para Save Schema v2 (LotDocument) sem perda de peças, curvas, vínculos ou relevo,
    /// fundindo pontas de paredes (< 0.07 m) em WallNodes compartilhados e extraindo portas/janelas/arcos como WallOpening.
    /// Inclui ponte reversa (ToLegacyCasa) para manter 100% do runtime jogável durante a Fase 0 antes da Fase 1.
    /// </summary>
    public static class SaveMigratorV1ToV2
    {
        const float NodeMergeDistance = 0.07f;

        static readonly string[] BiomeIds = { "serra", "rua", "litoral" };

        public static LotDocument Migrate(Casa v1)
        {
            if (v1 == null)
                throw new ArgumentNullException(nameof(v1));

            var doc = new LotDocument
            {
                schemaVersion = 2,
                title = string.IsNullOrEmpty(v1.title) ? "Meu cantinho" : v1.title,
                biomeId = v1.scene >= 0 && v1.scene < BiomeIds.Length ? BiomeIds[v1.scene] : BiomeIds[0],
                naturalTerrain = v1.terrenoNatural,
                avatar = new AvatarProfile
                {
                    skinIndex = v1.skin,
                    hairIndex = v1.hair,
                    shirtPaletteIndex = v1.shirt
                },
                progression = new ProgressionState
                {
                    activeCommissionIndex = v1.quest,
                    completedBitmask = v1.done
                }
            };

            if (v1.relevo != null)
            {
                foreach (var stamp in v1.relevo)
                {
                    if (stamp == null) continue;
                    doc.terrain.legacyStamps.Add(new TerrainStampV2
                    {
                        x = stamp.x,
                        z = stamp.z,
                        radius = stamp.raio,
                        delta = stamp.delta
                    });
                }
            }

            var levelsByKey = new Dictionary<int, LevelData>();
            LevelData GetLevel(float y)
            {
                int idx = RoundToInt(y / Escala.Andar);
                if (!levelsByKey.TryGetValue(idx, out var lvl))
                {
                    lvl = new LevelData
                    {
                        levelIndex = idx,
                        baseElevation = idx * Escala.Andar,
                        height = Escala.Andar
                    };
                    levelsByKey[idx] = lvl;
                    doc.levels.Add(lvl);
                }
                return lvl;
            }

            WallNode FindOrCreateNode(LevelData level, Vector3 worldEnd)
            {
                foreach (var n in level.nodes)
                {
                    float dx = n.x - worldEnd.x;
                    float dz = n.z - worldEnd.z;
                    if (dx * dx + dz * dz <= NodeMergeDistance * NodeMergeDistance)
                        return n;
                }

                var created = new WallNode { x = worldEnd.x, z = worldEnd.z };
                level.nodes.Add(created);
                return created;
            }

            foreach (var p in v1.pieces)
            {
                CatalogRegistry.TryResolve(p, out var entry);
                string stableId = entry != null ? entry.StableId : p.assetId;

                if (p.wall)
                {
                    var lvl = GetLevel(p.pos.y);
                    var nodeA = FindOrCreateNode(lvl, p.End(-1f));
                    var nodeB = FindOrCreateNode(lvl, p.End(1f));
                    var seg = new WallSegment
                    {
                        id = p.id,
                        parentId = p.parent ?? "",
                        nodeAId = nodeA.id,
                        nodeBId = nodeB.id,
                        thickness = p.d,
                        heightOverride = p.h,
                        elevationOffset = p.pos.y - lvl.baseElevation,
                        curveBulge = p.curve,
                        innerFinish = new SurfaceStyle { colorHex = p.color, finishId = p.finish },
                        outerFinish = new SurfaceStyle { colorHex = p.color, finishId = p.finish }
                    };

                    if (stableId != CatalogIds.Wall)
                    {
                        seg.openings.Add(new WallOpening
                        {
                            assetId = stableId,
                            tPosition = Clamp01(0.5f + p.offset * 0.48f),
                            width = p.Vao,
                            sillHeight = p.Peitoril,
                            lintelHeight = p.Topo,
                            archRise = p.rise,
                            moduleCount = Max(1, p.count),
                            trimStyle = new SurfaceStyle { colorHex = p.trim, finishId = p.finish },
                            isOpen = p.open
                        });
                    }

                    lvl.walls.Add(seg);
                }
                else if (p.roof)
                {
                    doc.roofs.Add(new RoofVolume
                    {
                        id = p.id,
                        assetId = stableId,
                        parentId = p.parent ?? "",
                        position = p.pos,
                        yaw = p.yaw,
                        width = p.w,
                        depth = p.d,
                        height = p.h,
                        style = new SurfaceStyle { colorHex = p.color, finishId = p.finish }
                    });
                }
                else if (stableId == CatalogIds.Floor || stableId == CatalogIds.Slab || stableId == CatalogIds.Balcony)
                {
                    var lvl = GetLevel(p.pos.y);
                    lvl.slabs.Add(new FloorSlabData
                    {
                        id = p.id,
                        assetId = stableId,
                        parentId = p.parent ?? "",
                        position = p.pos,
                        yaw = p.yaw,
                        width = p.w,
                        depth = p.d,
                        thickness = p.h,
                        curveBulge = p.curve,
                        topStyle = new SurfaceStyle { colorHex = p.color, finishId = p.finish },
                        trimStyle = new SurfaceStyle { colorHex = p.trim, finishId = p.finish },
                        customPolygon = p.shape != null ? new List<Vector2>(p.shape) : new List<Vector2>()
                    });
                }
                else
                {
                    doc.objects.Add(new PlacedObject
                    {
                        id = p.id,
                        stableAssetId = stableId,
                        mount = entry != null ? entry.Mount : MountType.Floor,
                        parentId = p.parent ?? "",
                        position = p.pos,
                        yaw = p.yaw,
                        dimensions = new Vector3(p.w, p.h, p.d),
                        curveBulge = p.curve,
                        uniformScale = p.scale,
                        primaryStyle = new SurfaceStyle { colorHex = p.color, finishId = p.finish },
                        secondaryStyle = new SurfaceStyle { colorHex = p.trim, finishId = p.finish },
                        stateFlag = p.open
                    });
                }
            }

            doc.levels.Sort((a, b) => a.levelIndex.CompareTo(b.levelIndex));
            return doc;
        }

        public static Casa ToLegacyCasa(LotDocument doc)
        {
            if (doc == null)
                throw new ArgumentNullException(nameof(doc));

            int sceneIdx = Array.IndexOf(BiomeIds, doc.biomeId);
            if (sceneIdx < 0) sceneIdx = 0;

            var casa = new Casa
            {
                version = 1,
                title = string.IsNullOrEmpty(doc.title) ? "Meu cantinho" : doc.title,
                scene = sceneIdx,
                terrenoNatural = doc.naturalTerrain,
                skin = doc.avatar != null ? doc.avatar.skinIndex : 0,
                hair = doc.avatar != null ? doc.avatar.hairIndex : 0,
                shirt = doc.avatar != null ? doc.avatar.shirtPaletteIndex : 0,
                quest = doc.progression != null ? doc.progression.activeCommissionIndex : -1,
                done = doc.progression != null ? doc.progression.completedBitmask : 0
            };

            if (doc.terrain != null && doc.terrain.legacyStamps != null)
            {
                foreach (var s in doc.terrain.legacyStamps)
                    casa.relevo.Add(new Colina { x = s.x, z = s.z, raio = s.radius, delta = s.delta });
            }

            if (doc.levels != null)
            {
                foreach (var lvl in doc.levels)
                {
                    var nodeMap = lvl.nodes.ToDictionary(n => n.id, n => n);
                    foreach (var w in lvl.walls)
                    {
                        if (!nodeMap.TryGetValue(w.nodeAId, out var a) || !nodeMap.TryGetValue(w.nodeBId, out var b))
                            continue;
                        Vector3 posA = new Vector3(a.x, lvl.baseElevation + w.elevationOffset, a.z);
                        Vector3 posB = new Vector3(b.x, lvl.baseElevation + w.elevationOffset, b.z);
                        Vector3 dif = posB - posA;
                        float len = Max(0.25f, dif.magnitude);
                        float yaw = -Atan2(dif.z, dif.x) * Rad2Deg;

                        var opening = w.openings != null && w.openings.Count > 0 ? w.openings[0] : null;
                        string stableId = opening != null && !string.IsNullOrEmpty(opening.assetId) ? opening.assetId : CatalogIds.Wall;
                        string legacyName = CatalogRegistry.ResolveLegacyName(stableId);

                        var peca = new Peca
                        {
                            id = w.id,
                            k = legacyName,
                            assetId = stableId,
                            parent = w.parentId ?? "",
                            pos = (posA + posB) * 0.5f,
                            yaw = yaw,
                            w = len,
                            h = w.heightOverride > 0.05f ? w.heightOverride : lvl.height,
                            d = w.thickness > 0.01f ? w.thickness : Escala.Parede,
                            curve = w.curveBulge,
                            color = w.outerFinish.colorHex,
                            finish = w.outerFinish.finishId
                        };

                        if (opening != null)
                        {
                            peca.count = Max(1, opening.moduleCount);
                            peca.sill = opening.sillHeight;
                            peca.lintel = opening.lintelHeight;
                            peca.rise = opening.archRise;
                            peca.trim = opening.trimStyle.colorHex;
                            peca.open = opening.isOpen;
                            peca.offset = Clamp((opening.tPosition - 0.5f) / 0.48f, -1f, 1f);
                            Escala.FixarVao(peca, opening.width);
                        }
                        else
                        {
                            Escala.Abertura(peca);
                        }

                        casa.pieces.Add(peca);
                    }

                    foreach (var s in lvl.slabs)
                    {
                        string legacyName = CatalogRegistry.ResolveLegacyName(s.assetId);
                        casa.pieces.Add(new Peca
                        {
                            id = s.id,
                            k = legacyName,
                            assetId = s.assetId,
                            parent = s.parentId ?? "",
                            pos = s.position,
                            yaw = s.yaw,
                            w = s.width,
                            h = s.thickness,
                            d = s.depth,
                            curve = s.curveBulge,
                            color = s.topStyle.colorHex,
                            finish = s.topStyle.finishId,
                            trim = s.trimStyle.colorHex,
                            shape = s.customPolygon != null && s.customPolygon.Count > 0 ? new List<Vector2>(s.customPolygon) : null
                        });
                    }
                }
            }

            if (doc.roofs != null)
            {
                foreach (var r in doc.roofs)
                {
                    casa.pieces.Add(new Peca
                    {
                        id = r.id,
                        k = CatalogRegistry.ResolveLegacyName(r.assetId),
                        assetId = r.assetId,
                        parent = r.parentId ?? "",
                        pos = r.position,
                        yaw = r.yaw,
                        w = r.width,
                        h = r.height,
                        d = r.depth,
                        color = r.style.colorHex,
                        finish = r.style.finishId
                    });
                }
            }

            if (doc.objects != null)
            {
                foreach (var o in doc.objects)
                {
                    casa.pieces.Add(new Peca
                    {
                        id = o.id,
                        k = CatalogRegistry.ResolveLegacyName(o.stableAssetId),
                        assetId = o.stableAssetId,
                        parent = o.parentId ?? "",
                        pos = o.position,
                        yaw = o.yaw,
                        w = o.dimensions.x,
                        h = o.dimensions.y,
                        d = o.dimensions.z,
                        curve = o.curveBulge,
                        scale = o.uniformScale > 0f ? o.uniformScale : 1f,
                        color = o.primaryStyle.colorHex,
                        finish = o.primaryStyle.finishId,
                        trim = o.secondaryStyle.colorHex,
                        open = o.stateFlag
                    });
                }
            }

            return casa;
        }

        public static LotDocument ReadV2Validated(string path)
        {
            string json = File.ReadAllText(path);
            return ParseV2Validated(json);
        }

        public static LotDocument ParseV2Validated(string json)
        {
            var doc = JsonUtility.FromJson<LotDocument>(json);
            if (doc == null || doc.schemaVersion != 2 || doc.levels == null || doc.roofs == null || doc.objects == null)
                throw new InvalidDataException("Documento Save Schema v2 inválido.");
            return doc;
        }
    }
}
