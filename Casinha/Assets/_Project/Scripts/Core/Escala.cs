using UnityEngine;
using static UnityEngine.Mathf;

namespace Casinha.Core
{
    /// <summary>
    /// 1 unidade Unity = 1 metro. Pisos acabados ficam em múltiplos de Andar (ou deslocamentos de plataforma).
    /// </summary>
    public static class Escala
    {
        public const float Andar = 3f;
        public const float Laje = 0.15f;
        public const float Parede = 0.18f;
        public const float Pessoa = 1.76f;
        public const float Olhos = 1.63f;
        public const float OlhosSentado = 1.16f;
        public const float Raio = 0.245f;
        public const float Porta = 1.10f;
        public const float Janela = 1.80f;
        public const float Escada = 4.59f;

        public static void Abertura(Peca p)
        {
            bool door = p.k == "Porta";
            bool window = p.k == "Janela";
            p.sill = window ? 0.90f : 0f;
            p.lintel = door ? 2.26f : window ? 2.38f : 0f;
            p.rise = door ? 0.065f : window ? 0.15f : 0.65f;
            if (door || window)
                FixarVao(p, door ? Porta : Janela);
            else
                p.opening = 0.8f;
        }

        public static void FixarVao(Peca p, float metros)
        {
            p.opening = Clamp(metros * p.Modulos / Max(0.01f, p.w), 0.005f, 0.94f);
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
            if (p == null)
                return "";
            if (p.k == "Porta" || p.k == "Arco")
            {
                float flecha = Min(p.rise, p.Topo * 0.66f);
                float margem = p.Vao > 0.001f ? Sqrt(Max(0f, 1f - Pow(0.65f / p.Vao, 2))) : 0f;
                if (p.Vao < 0.90f || p.Topo - flecha * (1f - margem) < 2.04f)
                    return "Passagem estreita ou baixa para o morador";
            }

            if (p.k == "Escada" && p.d / Ceil(p.h / 0.18f) < 0.24f)
                return "Degraus curtos • aumente o fundo da escada";
            if (p.k == "Piso" && Min(p.w, p.d) < 2.4f)
                return "Faixa estreita • confira a circulação";
            return "";
        }

        public static Vector3 Alvo(Peca p)
        {
            if (p == null || !p.wall)
                return p != null ? p.pos : Vector3.zero;
            float x = p.offset * (p.w - p.Vao) * 0.48f;
            return p.pos + p.Rotation * new Vector3(x, 0f, -p.curve * (1f - 4f * x * x / Max(0.0001f, p.w * p.w)));
        }
    }
}
