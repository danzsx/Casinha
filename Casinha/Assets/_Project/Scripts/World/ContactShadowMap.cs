using System.Collections.Generic;
using UnityEngine;
using Casinha.Core;
using Casinha.Catalog;
using static UnityEngine.Mathf;

namespace Casinha.World
{
    public sealed class ContactShadowMap
    {
        const int Mapa = 512;
        const float Densidade = 12f;

        Texture2D sombra;
        Color32[] pixels;
        int lastSignature;

        public void Rebuild(Casa casa, Dictionary<string, GameObject> objects, Material barro)
        {
            if (casa == null || barro == null)
                return;

            int sig = 13;
            foreach (var p in casa.pieces)
            {
                if (objects.TryGetValue(p.id, out var go) && go && go.activeSelf)
                    sig = unchecked(sig * 37 + p.Revision + p.id.GetHashCode());
            }

            if (sig == lastSignature && sombra)
                return;
            lastSignature = sig;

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
                if (!objects.TryGetValue(p.id, out var go) || !go || !go.activeSelf)
                    continue;
                if (p.curve != 0f || !CatalogRegistry.CastsContactShadow(p))
                    continue;

                int piso = RoundToInt(p.pos.y / Escala.Andar);
                if (piso < 0 || piso > 3 || Abs(p.pos.y - piso * Escala.Andar) > 0.29f)
                    continue;

                var renderer = go.GetComponent<Renderer>();
                if (!renderer)
                    continue;

                var b = renderer.bounds;
                float x0 = b.center.x, z0 = b.center.z;
                float rx = Min(9f, b.extents.x), rz = Min(9f, b.extents.z);
                if (CatalogRegistry.IsPlant(p))
                    rx = rz = 0.24f * p.scale;

                bool isBuild = CatalogRegistry.IsBuildPiece(p);
                float alcance = isBuild ? 0.42f : 0.63f;
                int a = Max(0, FloorToInt((x0 - rx - alcance) * Densidade + Mapa / 2));
                int bX = Min(Mapa - 1, CeilToInt((x0 + rx + alcance) * Densidade + Mapa / 2));
                int c = Max(0, FloorToInt((z0 - rz - alcance) * Densidade + Mapa / 2));
                int d = Min(Mapa - 1, CeilToInt((z0 + rz + alcance) * Densidade + Mapa / 2));
                for (int i = a; i <= bX; i++)
                    for (int j = c; j <= d; j++)
                    {
                        float x = Max(0, Abs((i + 0.5f - Mapa / 2) / Densidade - x0) - rx * 0.71f);
                        float z = Max(0, Abs((j + 0.5f - Mapa / 2) / Densidade - z0) - rz * 0.71f);
                        int k = i + j * Mapa;
                        float peso = Exp(-4f * (x * x + z * z) / (alcance * alcance));
                        pixels[k][piso] = (byte)Max(pixels[k][piso], peso * (isBuild ? 156 : 201));
                    }
            }

            sombra.SetPixels32(pixels);
            sombra.Apply(false, false);
        }

        public void Dispose()
        {
            if (sombra)
                Object.Destroy(sombra);
            sombra = null;
        }
    }
}
