using UnityEngine;
using V = UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace Casinha
{
    public partial class Jogo
    {
        // Four overlapping storeys share an RGBA map. Repaint on changes to furniture, not on camera motion.
        const int Mapa = 512;
        const float Densidade = 12;
        Texture2D sombra;
        int anteriorMapa;
        Color32[] pixels;
        void Contato()
        {
            int id = 13;
            foreach (var p in casa.pieces)
                if (objects[p.id].activeSelf)
                    id = unchecked(id * 37 + cache[p.id].GetHashCode());
            if (id == anteriorMapa && sombra)
                return;
            anteriorMapa = id;
            if (!sombra)
            {
                pixels = new Color32[Mapa * Mapa];
                sombra = new Texture2D(Mapa, Mapa, TextureFormat.RGBA32, false, true);
                sombra.wrapMode = TextureWrapMode.Clamp;
                barro.SetTexture("_Contato", sombra);
            }

            System.Array.Clear(pixels, 0, pixels.Length);
            foreach (var p in casa.pieces)
            {
                if (!objects[p.id].activeSelf)
                    continue;
                int item = Oficina.Index(p);
                int piso = RoundToInt(p.pos.y / Escala.Andar);
                if (piso < 0 || piso > 3 || Abs(p.pos.y - piso * Escala.Andar) > .29f)
                    continue;
                if (item < 0 && p.k != "Pilar" && p.k != "Muro" && p.k != "Cobogó" && p.k != "Parede" && p.k != "Janela" && p.k != "Escada")
                    continue;
                if (item >= 88 && item != 100 || p.curve != 0)
                    continue;
                var b = objects[p.id].GetComponent<Renderer>().bounds;
                float x0 = b.center.x, z0 = b.center.z;
                float rx = Min(9, b.extents.x), rz = Min(9, b.extents.z);
                if (Oficina.Group(item) == 2)
                    rx = rz = .24f * p.scale;
                float alcance = item < 0 ? .42f : .63f;
                int a = Max(0, FloorToInt((x0 - rx - alcance) * Densidade + Mapa / 2)), bX = Min(Mapa - 1, CeilToInt((x0 + rx + alcance) * Densidade + Mapa / 2));
                int c = Max(0, FloorToInt((z0 - rz - alcance) * Densidade + Mapa / 2)), d = Min(Mapa - 1, CeilToInt((z0 + rz + alcance) * Densidade + Mapa / 2));
                for (int i = a; i <= bX; i++)
                    for (int j = c; j <= d; j++)
                    {
                        float x = Max(0, Abs((i + .5f - Mapa / 2) / Densidade - x0) - rx * .71f);
                        float z = Max(0, Abs((j + .5f - Mapa / 2) / Densidade - z0) - rz * .71f);
                        int k = i + j * Mapa;
                        float peso = Exp(-4 * (x * x + z * z) / (alcance * alcance));
                        pixels[k][piso] = (byte)Max(pixels[k][piso], peso * (item < 0 ? 156 : 201));
                    }
            }

            sombra.SetPixels32(pixels);
            sombra.Apply(false, false);
        }
    }
}
