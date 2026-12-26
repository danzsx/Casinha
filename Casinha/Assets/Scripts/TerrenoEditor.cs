using UnityEngine;
using System.Linq;
using V = UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace Casinha
{
    public partial class Jogo
    {
        GameObject horizonte, anel;
        bool terra, comodo, planta, visitar;
        int pisoAnterior;
        float raio = 2.5f, relevo = .25f, passo = .5f;
        float oldPitch, oldYaw, oldDist;
        V oldFocus;
        bool oldCut;
        int marcas = -1;
        void Mundo(bool iniciar = false)
        {
            if (casa.relevo == null)
                casa.relevo = new System.Collections.Generic.List<Colina>();
            int assinatura = casa.relevo.Count;
            foreach (var p in casa.pieces)
                if (Paisagem.Terreo(p))
                    assinatura = unchecked(31 * assinatura + System.HashCode.Combine(p.pos, p.w, p.d, p.yaw, p.curve));
            if (!iniciar && marcas == assinatura)
                return;
            marcas = assinatura;
            Drop(world);
            world = Show(Paisagem.Solo(casa), "Terreno");
            if (iniciar)
            {
                Drop(horizonte);
                horizonte = Show(Paisagem.Horizonte(casa), "Paisagem", false);
            }

            Physics.SyncTransforms();
        }

        void Pincel(V ponto)
        {
            if (casa.relevo.Count >= 240)
            {
                Note("Limite de 240 intervenções neste lote");
                return;
            }

            bool ocupado = casa.pieces.Any(p => (p.k == "Piso" || p.k == "Sacada" || p.k == "Laje") && p.pos.y < .5f && objects[p.id].GetComponent<Renderer>().bounds.SqrDistance(new V(ponto.x, p.pos.y, ponto.z)) < raio * raio * .9f);
            if (ocupado || ponto.z - raio < -7.5f || Abs(ponto.x) + raio > 20 || ponto.z + raio > 20)
            {
                Note("Deixe o pincel dentro do lote, longe dos pisos e da calçada");
                return;
            }

            string antes = State();
            var plantas = casa.pieces.Where(p => Oficina.Group(Oficina.Index(p)) == 2 && string.IsNullOrEmpty(p.parent) && Abs(p.pos.y - Paisagem.Altura(casa, p.pos.x, p.pos.z)) < .18f).ToList();
            casa.relevo.Add(new Colina { x = ponto.x, z = ponto.z, raio = raio, delta = relevo });
            foreach (var p in plantas)
                p.pos.y = Paisagem.Altura(casa, p.pos.x, p.pos.z);
            Remember(antes);
        }

        void DesenharTerra(Ray ray)
        {
            if (!world.GetComponent<Collider>().Raycast(ray, out var hit, 140))
                return;
            V ponto = hit.point;
            if (!anel)
            {
                var f = new Forma();
                for (int i = 0; i < 48; i++)
                {
                    V Pt(int n)
                    {
                        float a = n * PI / 24;
                        return new V(Cos(a), 0, Sin(a));
                    }

                    f.Rod(Pt(i), Pt(i + 1), .013f, 0xffb927, -1, 5);
                }

                anel = Show(f, "Raio", false);
            }

            anel.transform.position = ponto + V.up * .067f;
            anel.transform.up = hit.normal;
            anel.transform.localScale = V.one * raio;
            if (Input.GetMouseButtonDown(0))
                Pincel(ponto);
        }

        void VistaRua()
        {
            planta = false;
            cut = false;
            level = 0;
            bool alto = two;
            focus = new V(0, alto ? 3.13f : 2.06f, -3.7f);
            yaw = -12;
            pitch = alto ? 2.7f : 1;
            dist = alto ? 16.5f : lot == 2 ? 14.1f : 12.35f;
            gridObj.transform.position = V.up * .013f;
            CameraEdit();
        }

        void Planta()
        {
            if (!planta)
            {
                oldFocus = focus;
                pisoAnterior = level;
                oldPitch = pitch;
                oldYaw = yaw;
                oldDist = dist;
                oldCut = cut;
                pitch = 90;
                yaw = 0;
                dist = Max(dist, 21.5f);
                focus = new V(0, Y, 0);
                cut = true;
                planta = true;
            }
            else
            {
                focus = oldFocus;
                focus.y += Y - pisoAnterior * Escala.Andar;
                pitch = oldPitch;
                yaw = oldYaw;
                dist = oldDist;
                cut = oldCut;
                planta = false;
            }

            Sync();
            CameraEdit();
        }

        void GerarComodo(Peca p)
        {
            float w = p.w, d = p.d;
            void Incluir(string k, float x, float z, float metros, float ang)
            {
                var pos = p.pos + p.Rotation * new V(x, 0, z);
                var wall = casa.Add(k, pos.x, pos.z, pos.y, p.yaw + ang, metros, Escala.Andar, Escala.Parede);
                Escala.Abertura(wall);
            }

            Incluir("Porta", 0, -d / 2, w, 0);
            Incluir("Parede", w / 2, 0, d, -90);
            Incluir("Janela", 0, d / 2, w, 180);
            Incluir("Parede", -w / 2, 0, d, 90);
        }

        void BarraEspaco()
        {
            if (sel != null || cat >= 0 || placing || link != "")
                return;
            if (visitar)
            {
                Card(W / 2 - 289, 95, 578, 48);
                Txt("Clique em um ponto livre do piso para entrar   ·   Esc cancela", W / 2 - 285, 95, 570, 48, 16);
                return;
            }

            if (terra)
            {
                float u = W / 2 - 335;
                Card(u, 95, 670, 55);
                if (Btn("Elevar", u + 9, 103, 95, 39, relevo > 0))
                    relevo = .25f;
                if (Btn("Baixar", u + 109, 103, 95, 39, relevo < 0))
                    relevo = -.25f;
                if (Btn("Nivelar", u + 209, 103, 96, 39, relevo == 0))
                    relevo = 0;
                if (Btn("−", u + 321, 103, 39, 39))
                    raio = Max(1, raio - .5f);
                Txt("Raio " + raio.ToString("0.0") + " m", u + 364, 103, 122, 39, 16);
                if (Btn("+", u + 489, 103, 39, 39))
                    raio = Min(5, raio + .5f);
                if (Btn("Concluir", u + 543, 103, 117, 39, true))
                    ResetTool();
                return;
            }

            Card(19, 94, 572, 53);
            if (Btn("Rua", 28, 101, 60, 38))
            {
                VistaRua();
                Sync();
            }

            if (Btn("Planta", 94, 101, 76, 38, planta))
                Planta();
            if (Btn("Cômodo", 176, 101, 92, 38))
            {
                if (!planta)
                    Planta();
                Begin("Piso");
                comodo = true;
            }

            if (Btn("Relevo", 274, 101, 84, 38))
            {
                if (!planta)
                    Planta();
                dist = Max(dist, 29);
                terra = true;
            }

            if (Btn("Entrar aqui", 476, 101, 105, 38, true, "", 15))
            {
                if (!planta)
                    Planta();
                visitar = true;
            }

            if (Btn(RoundToInt(passo * 100) + " cm", 364, 101, 106, 38, grid))
            {
                passo = passo == .5f ? .25f : passo == .25f ? .1f : .5f;
                grid = true;
                Grade();
            }
        }

        bool Entrar(Ray ray)
        {
            if (!Physics.Raycast(ray, out var hit, 140) || hit.normal.y < .8f)
                return false;
            var p = casa.pieces.Find(a => a.id == hit.collider.name);
            if (hit.collider.gameObject != world && (p == null || !(p.k == "Piso" || p.k == "Sacada" || p.k == "Laje")))
                return false;
            V basePe = hit.point + V.up * .043f;
            if (Physics.CheckCapsule(basePe + V.up * Escala.Raio, basePe + V.up * (Escala.Pessoa - Escala.Raio), Escala.Raio))
                return false;
            actor.transform.position = basePe;
            look = 0;
            tilt = 3;
            Mode(1);
            return true;
        }

        void Grade()
        {
            Drop(gridObj);
            var f = new Forma();
            int n = RoundToInt(20 / passo);
            for (int i = -n; i <= n; i++)
            {
                bool metro = Abs(i * passo - Round(i * passo)) < .002f;
                float r = metro ? .015f : .004f;
                f.Box(i * passo, 0, 0, r, .003f, 40, metro ? 0xc9ce90 : 0x93ac77);
                f.Box(0, 0, i * passo, 40, .002f, r, metro ? 0xc9ce90 : 0x93ac77);
            }

            gridObj = Show(f, "Grade", false);
            gridObj.transform.position = V.up * (Y + .013f);
            gridObj.SetActive(grid);
        }

        string Medida(Peca p)
        {
            if (p == null)
                return "";
            if (p.wall)
                return p.w.ToString("0.00") + " m   ×   " + p.h.ToString("0.00") + " m" + (p.k == "Parede" ? "" : "    ·    Vão " + p.Vao.ToString("0.00") + " m");
            if (Oficina.Index(p) >= 0)
            {
                var modelo = placing ? ghost : objects[p.id];
                var a = modelo.GetComponent<MeshFilter>().sharedMesh.bounds.size * p.scale;
                return $"{a.x:0.00} × {a.z:0.00} m    ·    Altura {a.y:0.00} m";
            }

            string extra = p.k == "Piso" && (p.shape == null || p.shape.Count == 0) ? $"    ·    {p.w * p.d:0.0} m²" : "";
            return $"{p.w:0.00} × {p.d:0.00} m" + extra;
        }
    }
}
