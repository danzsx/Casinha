using System.Collections.Generic;
using UnityEngine;
using Casinha.Catalog;
using Casinha.World;

namespace Casinha.Interaction
{
    public sealed class ThumbnailRenderer
    {
        readonly Dictionary<string, RenderTexture> thumbnails = new Dictionary<string, RenderTexture>();
        readonly Queue<string> queue = new Queue<string>();
        readonly WorldSceneRenderer renderer;
        readonly Camera mainCam;
        Camera studio;

        public ThumbnailRenderer(WorldSceneRenderer renderer, Camera mainCam)
        {
            this.renderer = renderer;
            this.mainCam = mainCam;
        }

        public RenderTexture TryGetOrEnqueue(string stableIdOrName)
        {
            if (thumbnails.TryGetValue(stableIdOrName, out var tex))
                return tex;
            if (Event.current != null && Event.current.type == EventType.Repaint && !queue.Contains(stableIdOrName))
                queue.Enqueue(stableIdOrName);
            return null;
        }

        public void ClearQueue() => queue.Clear();

        public void ProcessQueue(bool active)
        {
            if (!active)
            {
                queue.Clear();
                return;
            }

            if (!studio)
            {
                studio = new GameObject("Catálogo").AddComponent<Camera>();
                studio.enabled = false;
                studio.cullingMask = 1 << 30;
                if (mainCam)
                    mainCam.cullingMask &= ~(1 << 30);
                studio.clearFlags = CameraClearFlags.SolidColor;
                studio.backgroundColor = new Color32(249, 224, 173, 255);
                studio.orthographic = true;
                studio.nearClipPlane = 0.03f;
                studio.farClipPlane = 32f;
                studio.transform.rotation = Quaternion.Euler(23f, -32f, 0f);
            }

            for (int i = 0; i < 2 && queue.Count > 0; i++)
            {
                string key = queue.Dequeue();
                if (thumbnails.ContainsKey(key))
                    continue;
                var p = CatalogRegistry.CreateDefaultPiece(key);
                if (CatalogRegistry.ResolveStableId(p) == CatalogIds.Window)
                    p.open = true;
                var model = renderer.BuildPieceObject(p, false);
                model.layer = 30;
                model.transform.position = new Vector3(1000f, 50f, 1000f);
                Bounds box = model.GetComponent<Renderer>().bounds;
                studio.transform.position = box.center - studio.transform.forward * 10f;
                studio.orthographicSize = Mathf.Max(0.065f, box.extents.magnitude * 0.96f);
                var tex = new RenderTexture(108, 108, 24) { name = key };
                studio.targetTexture = tex;
                studio.Render();
                studio.targetTexture = null;
                thumbnails.Add(key, tex);
                WorldSceneRenderer.DropObject(model);
            }
        }

        public void Dispose()
        {
            foreach (var tex in thumbnails.Values)
            {
                if (!tex) continue;
                tex.Release();
                Object.Destroy(tex);
            }
            thumbnails.Clear();
            if (studio)
                Object.Destroy(studio.gameObject);
        }
    }
}
