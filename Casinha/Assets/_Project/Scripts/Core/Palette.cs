using UnityEngine;

namespace Casinha.Core
{
    /// <summary>
    /// Paleta oficial do Manual de Identidade Visual (Paleta.json) e paleta de acabamento de 24 tons.
    /// </summary>
    public static class Palette
    {
        // 8 cores oficiais do quintal (Casinha-Guia.pdf p. 4)
        public const int FolhaHex = 0x13483D;
        public const int TelhaHex = 0xC44929;
        public const int IpeHex = 0xFFB927;
        public const int CalHex = 0xFFF3D2;
        public const int VenezianaHex = 0x24806A;
        public const int MorroHex = 0x9DBB87;
        public const int BarroHex = 0x702D20;
        public const int CafeHex = 0x38281F;

        // Cores base de materiais arquitetônicos
        public const int CalQuente = 0xFFE5B6;
        public const int Madeira = 0x8D482B;
        public const int Ceramica = 0xBE5530;
        public const int Creme = 0xFFF1CE;
        public const int VerdeFolha = 0x207459;
        public const int VerdeEscuro = 0x234B41;
        public const int Ouro = 0xFFBC32;

        public static readonly Color Folha = FromHex(FolhaHex);
        public static readonly Color Telha = FromHex(TelhaHex);
        public static readonly Color Ipe = FromHex(IpeHex);
        public static readonly Color Cal = FromHex(CalHex);
        public static readonly Color Veneziana = FromHex(VenezianaHex);
        public static readonly Color Morro = FromHex(MorroHex);
        public static readonly Color Barro = FromHex(BarroHex);
        public static readonly Color Cafe = FromHex(CafeHex);
        public static readonly Color CremeBotao = new Color32(249, 224, 173, 255);

        public static readonly int[] BuildPalette =
        {
            CalQuente,
            Creme,
            0xFFC985,
            0xE49773,
            MorroHex,
            0x70ABA1,
            0x2682B2,
            VerdeFolha,
            FolhaHex,
            IpeHex,
            Ceramica,
            BarroHex,
            0xD4A068,
            Madeira,
            0x593529,
            0xDCD5BE,
            0x97928D,
            0x344E5A,
            0xEFD3D5,
            0xBE4949,
            0x9C6992,
            0x7FA5BE,
            0xB4CAD4,
            0xFAF8E7
        };

        public static readonly int[] SkinTones = { 0xFFC28F, 0xD68E59, 0x955032, 0x603727 };
        public static readonly int[] HairTones = { 0x40281E, 0x231C18, 0xA24C26, 0xFFD181 };

        public static Color FromHex(int hex) =>
            new Color32((byte)((hex >> 16) & 255), (byte)((hex >> 8) & 255), (byte)(hex & 255), 255);

        public static Color LinearFromHex(int hex)
        {
            var c = new Color(((hex >> 16) & 255) / 255f, ((hex >> 8) & 255) / 255f, (hex & 255) / 255f);
            return QualitySettings.activeColorSpace == ColorSpace.Linear ? c.linear : c;
        }
    }
}
