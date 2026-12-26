using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Casinha.Core;
using Casinha.Catalog;
using Casinha.Architecture;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha.World
{
    /// <summary>
    /// Gerencia instâncias visuais do terreno, horizonte, grade, seleção e peças da casa,
    /// usando revisão incremental por peça (elimina serialização JSON completa por Sync).
    /// </summary>
    public sealed class WorldSceneRenderer
    {
        public Material BarroMaterial { get; }
        public GameObject TerrainObject { get; private set; }
        public GameObject HorizonObject { get; private set; }
        public GameObject GridObject { get; private set; }
        public GameObject SelectionOutline { get; private set; }
        public Dictionary<string, GameObject> PieceObjects { get; } = new Dictionary<string, GameObject>();

        readonly Dictionary<string, int> renderedRevisions = new Dictionary<string, int>();
        readonly Vector4[] lamps = new Vector4[8];
        readonly ContactShadowMap contactShadows = new ContactShadowMap();
        int terrainSignature = -1;

        public WorldSceneRenderer(Material barroMaterial)
        {
            BarroMaterial = barroMaterial;
        }

        public GameObject CreateMeshObject(Forma forma, string name, bool solid = true)
        {
            var o = new GameObject(name);
            var mesh = forma.BuildMesh(name);
            o.AddComponent<MeshFilter>().sharedMesh = mesh;
            o.AddComponent<MeshRenderer>().sharedMaterial = BarroMaterial;
            if (solid && mesh.vertexCount > 0)
                o.AddComponent<MeshCollider>().sharedMesh = mesh;
            return o;
        }

        public static void DropObject(GameObject o)
        {
            if (!o)
                return;
            o.SetActive(false);
            var mf = o.GetComponent<MeshFilter>();
            if (mf && mf.sharedMesh)
                Object.Destroy(mf.sharedMesh);
            Object.Destroy(o);
        }

        public GameObject BuildPieceObject(Peca p, bool solid)
        {
            var builder = new PieceMeshBuilder();
            builder.Build(p);
            var o = CreateMeshObject(builder, p.id, solid);
            var props = new MaterialPropertyBlock();
            props.SetFloat("_Finish", p.finish);
            o.GetComponent<Renderer>().SetPropertyBlock(props);
            o.transform.SetPositionAndRotation(p.pos, p.Rotation);
            o.transform.localScale = V.one * p.scale;
            if (CatalogRegistry.ResolveStableId(p) == CatalogIds.Gate && p.open)
                o.transform.RotateAround(p.End(-1f), V.up, 92f);
            return o;
        }

        public void RebuildTerrain(Casa casa, bool rebuildHorizon = false)
        {
            if (casa.relevo == null)
                casa.relevo = new List<Colina>();

            int sig = casa.relevo.Count;
            foreach (var p in casa.pieces)
                if (Paisagem.Terreo(p))
                    sig = unchecked(31 * sig + System.HashCode.Combine(p.pos, p.w, p.d, p.yaw, p.curve));

            if (!rebuildHorizon && terrainSignature == sig && TerrainObject)
                return;

            terrainSignature = sig;
            DropObject(TerrainObject);
            TerrainObject = CreateMeshObject(Paisagem.Solo(casa), "Terreno", true);
            if (rebuildHorizon)
            {
                DropObject(HorizonObject);
                HorizonObject = CreateMeshObject(Paisagem.Horizonte(casa), "Paisagem", false);
            }

            Physics.SyncTransforms();
        }

        public void RebuildGrid(float step, float y, bool active)
        {
            DropObject(GridObject);
            var f = new Forma();
            int n = RoundToInt(20f / Max(0.05f, step));
            for (int i = -n; i <= n; i++)
            {
                bool metro = Abs(i * step - Round(i * step)) < 0.002f;
                float r = metro ? 0.015f : 0.004f;
                f.Box(i * step, 0, 0, r, 0.003f, 40, metro ? 0xC9CE90 : 0x93AC77);
                f.Box(0, 0, i * step, 40, 0.002f, r, metro ? 0xC9CE90 : 0x93AC77);
            }

            GridObject = CreateMeshObject(f, "Grade", false);
            GridObject.transform.position = V.up * (y + 0.013f);
            GridObject.SetActive(active);
        }

        public void SetGridTransform(float y, bool active)
        {
            if (!GridObject)
                return;
            GridObject.transform.position = V.up * (y + 0.013f);
            GridObject.SetActive(active);
        }

        public void ClearAllPieces()
        {
            foreach (var obj in PieceObjects.Values)
                DropObject(obj);
            PieceObjects.Clear();
            renderedRevisions.Clear();
            DropObject(SelectionOutline);
            SelectionOutline = null;
        }

        public void Sync(GameSession session)
        {
            var casa = session.ActiveCasa;
            RebuildTerrain(casa, false);

            int lights = 0;
            var activeKeys = new HashSet<string>();
            foreach (var p in casa.pieces)
            {
                activeKeys.Add(p.id);
                if (!renderedRevisions.TryGetValue(p.id, out int rev) || rev != p.Revision || !PieceObjects.ContainsKey(p.id))
                {
                    if (PieceObjects.TryGetValue(p.id, out var existing))
                        DropObject(existing);
                    PieceObjects[p.id] = BuildPieceObject(p, true);
                    renderedRevisions[p.id] = p.Revision;
                }

                if (lights < 8 && p.open && CatalogRegistry.IsLight(p))
                {
                    string stableId = CatalogRegistry.ResolveStableId(p);
                    float yOff = stableId == CatalogIds.PendantLamp || stableId == CatalogIds.Chandelier || stableId == CatalogIds.StrawShadeLamp ? -0.68f : 0.72f;
                    lamps[lights++] = p.pos + V.up * yOff * p.scale;
                }

                PieceObjects[p.id].SetActive(!session.Cutaway || session.Mode != InteractionMode.Edit || (p.pos.y < session.FloorY + 2.9f && !p.roof));
            }

            BarroMaterial.SetVectorArray("_Lamps", lamps);
            BarroMaterial.SetInt("_LampCount", lights);

            foreach (string id in PieceObjects.Keys.Where(id => !activeKeys.Contains(id)).ToArray())
            {
                DropObject(PieceObjects[id]);
                renderedRevisions.Remove(id);
                PieceObjects.Remove(id);
            }

            UpdateSelectionHighlight(session);
            contactShadows.Rebuild(casa, PieceObjects, BarroMaterial);
            Physics.SyncTransforms();
        }

        public void UpdateSelectionHighlight(GameSession session)
        {
            DropObject(SelectionOutline);
            SelectionOutline = null;

            var sel = session.SelectedPiece;
            if (sel == null || session.Mode != InteractionMode.Edit || !PieceObjects.TryGetValue(sel.id, out var obj) || !obj || !obj.activeSelf)
                return;

            var bounds = obj.GetComponent<MeshFilter>().sharedMesh.bounds;
            var f = new Forma();
            var lo = bounds.min - V.one * 0.021f;
            var hi = bounds.max + V.one * 0.021f;
            foreach (float x in new[] { lo.x, hi.x })
                foreach (float z in new[] { lo.z, hi.z })
                {
                    V a = new V(x, lo.y + 0.04f, z);
                    f.Rod(a, a + new V(Sign(bounds.center.x - x) * Min(0.32f, bounds.size.x / 2), 0, 0), 0.025f, Palette.IpeHex);
                    f.Rod(a, a + new V(0, 0, Sign(bounds.center.z - z) * Min(0.32f, bounds.size.z / 2)), 0.025f, Palette.IpeHex);
                    f.Rod(a, a + V.up * 0.25f, 0.025f, Palette.IpeHex);
                }

            SelectionOutline = CreateMeshObject(f, "Foco", false);
            SelectionOutline.transform.SetPositionAndRotation(sel.pos, sel.Rotation);
            SelectionOutline.transform.localScale = V.one * sel.scale;
        }

        public void Dispose()
        {
            ClearAllPieces();
            DropObject(TerrainObject);
            DropObject(HorizonObject);
            DropObject(GridObject);
            contactShadows.Dispose();
        }
    }
}
