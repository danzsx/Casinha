using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha
{
    // One Unity unit = one metre. Finished floors sit on multiples of Andar.
    public static class Escala
    {
        public const float Andar = 3f, Laje = .15f, Parede = .18f;
        public const float Pessoa = 1.76f, Olhos = 1.63f, Raio = .245f;
        public const float Porta = 1.10f, Janela = 1.80f, Escada = 4.59f;
        public static void Abertura(Peca p)
        {
            bool door = p.k == "Porta", window = p.k == "Janela";
            p.sill = window ? .90f : 0;
            p.lintel = door ? 2.26f : window ? 2.38f : 0;
            p.rise = door ? .065f : window ? .15f : .65f;
            if (door || window)
                FixarVao(p, door ? Porta : Janela);
            else
                p.opening = .8f;
        }

        public static void FixarVao(Peca p, float metros)
        {
            p.opening = Clamp(metros * p.Modulos / p.w, .005f, .94f);
        }

        public static void Redimensionar(Peca p, float largura)
        {
            float anterior = p.Vao;
            p.w = largura;
            if (p.k == "Porta" || p.k == "Janela")
                FixarVao(p, anterior);
        }

        public static string Aviso(Peca p)
        {
            if (p.k == "Porta" || p.k == "Arco")
            {
                float flecha = Min(p.rise, p.Topo * .66f);
                float margem = Sqrt(Max(0, 1 - Pow(.65f / p.Vao, 2)));
                if (p.Vao < .90f || p.Topo - flecha * (1 - margem) < 2.04f)
                    return "Passagem estreita ou baixa para o morador";
            }

            if (p.k == "Escada" && p.d / Ceil(p.h / .18f) < .24f)
                return "Degraus curtos • aumente o fundo da escada";
            if (p.k == "Piso" && Min(p.w, p.d) < 2.4f)
                return "Faixa estreita • confira a circulação";
            return "";
        }

        public static V Alvo(Peca p)
        {
            if (!p.wall)
                return p.pos;
            float x = p.offset * (p.w - p.Vao) * .48f;
            return p.pos + p.Rotation * new V(x, 0, -p.curve * (1 - 4 * x * x / (p.w * p.w)));
        }
    }
}
