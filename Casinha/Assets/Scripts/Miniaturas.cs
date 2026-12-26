using UnityEngine;
using System.Collections.Generic;

namespace Casinha
{
    public partial class Jogo
    {
        readonly Dictionary<string, RenderTexture> miniaturas = new Dictionary<string, RenderTexture>();
        Camera studio;
        readonly Queue<string> pedidos = new Queue<string>();
        void Miniatura(string item, Rect r)
        {
            if (miniaturas.TryGetValue(item, out var icon))
                GUI.DrawTexture(r, icon, ScaleMode.ScaleToFit);
            else if (Event.current.type == EventType.Repaint && !pedidos.Contains(item))
                pedidos.Enqueue(item);
        }

        void LateUpdate()
        {
            if (menu || cat < 0)
            {
                pedidos.Clear();
                return;
            }

            if (!studio)
            {
                studio = new GameObject("Catálogo").AddComponent<Camera>();
                studio.enabled = false;
                studio.cullingMask = 1 << 30;
                cam.cullingMask &= ~(1 << 30);
                studio.clearFlags = CameraClearFlags.SolidColor;
                studio.backgroundColor = new Color32(249, 224, 173, 255);
                studio.orthographic = true;
                studio.nearClipPlane = .03f;
                studio.farClipPlane = 32;
                studio.transform.rotation = Quaternion.Euler(23, -32, 0);
            }

            for (int i = 0; i < 2 && pedidos.Count > 0; i++)
            {
                string item = pedidos.Dequeue();
                if (miniaturas.ContainsKey(item))
                    continue;
                var p = Oficina.Default(item);
                if (item == "Janela")
                    p.open = true;
                var model = Model(p, false);
                model.layer = 30;
                model.transform.position = new Vector3(1000, 50, 1000);
                Bounds box = model.GetComponent<Renderer>().bounds;
                studio.transform.position = box.center - studio.transform.forward * 10;
                studio.orthographicSize = Mathf.Max(.065f, box.extents.magnitude * .96f);
                var tex = new RenderTexture(108, 108, 24);
                tex.name = item;
                studio.targetTexture = tex;
                studio.Render();
                studio.targetTexture = null;
                miniaturas.Add(item, tex);
                Drop(model);
            }
        }

        void OnDestroy()
        {
            if (sombra)
                Destroy(sombra);
            foreach (var tex in miniaturas.Values)
            {
                tex.Release();
                Destroy(tex);
            }
        }
    }
}
