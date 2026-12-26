using System;
using System.Collections.Generic;
using UnityEngine;

namespace Casinha.Core
{
    [Serializable]
    public class Colina
    {
        public float x, z, raio, delta;

        public Colina Copy() => new Colina { x = x, z = z, raio = raio, delta = delta };
    }

    /// <summary>
    /// Modelo de casa compatível com v1 (JsonUtility) usado no runtime atual durante a transição para o grafo v2.
    /// </summary>
    [Serializable]
    public class Casa
    {
        public bool terrenoNatural;
        public List<Colina> relevo = new List<Colina>();
        public int version = 1, scene, skin, hair, shirt, quest = -1, done;
        public string title = "Meu cantinho";
        public List<Peca> pieces = new List<Peca>();

        public Peca Add(string type, float x, float z, float y = 0, float yaw = 0, float w = 3, float h = 3, float d = 0.2f, int c = 0, string stableId = "")
        {
            var p = new Peca
            {
                k = type,
                assetId = stableId,
                pos = new Vector3(x, y, z),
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

    [Serializable]
    public class Peca
    {
        public string k, id = Guid.NewGuid().ToString("N"), parent = "";
        public string assetId = "";
        public Vector3 pos;
        public int color, trim = 0x217C97, count = 1;
        public float yaw, w = 3, h = 3, d = 0.2f, curve, rise = 0.72f, scale = 1, opening = 0.77f;
        public bool open;
        public float lintel, sill;
        public int finish;
        public float offset;
        public List<Vector2> shape;

        [NonSerialized]
        public int Revision = 1;

        public int Modulos => k == "Arco" ? count : 1;
        public float Vao => w * opening / Mathf.Max(1, Modulos);
        public float Peitoril => k == "Janela" ? Mathf.Min(h * 0.65f, sill > 0 ? sill : h * 0.31f) : 0f;
        public float Topo => Mathf.Min(h - 0.14f, lintel > 0 ? lintel : k == "Janela" ? h * 0.8f : k == "Porta" ? 2.32f : h - 0.24f);

        public Quaternion Rotation => Quaternion.Euler(0f, yaw, 0f);
        public Vector3 End(float side) => pos + Rotation * Vector3.right * (w * 0.5f * side);
        public bool roof => k != null && k.StartsWith("Telha");
        public bool wall => k == "Parede" || k == "Arco" || k == "Porta" || k == "Janela";

        public void Touch() => Revision++;

        public Peca Copy()
        {
            var clone = (Peca)MemberwiseClone();
            if (shape != null)
                clone.shape = new List<Vector2>(shape);
            clone.Revision = Revision;
            return clone;
        }

        public void CopyFrom(Peca src)
        {
            k = src.k;
            id = src.id;
            parent = src.parent;
            assetId = src.assetId;
            pos = src.pos;
            color = src.color;
            trim = src.trim;
            count = src.count;
            yaw = src.yaw;
            w = src.w;
            h = src.h;
            d = src.d;
            curve = src.curve;
            rise = src.rise;
            scale = src.scale;
            opening = src.opening;
            open = src.open;
            lintel = src.lintel;
            sill = src.sill;
            finish = src.finish;
            offset = src.offset;
            shape = src.shape != null ? new List<Vector2>(src.shape) : null;
            Touch();
        }
    }
}
