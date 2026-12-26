using Casinha.Core;
using Casinha.Catalog;
using static UnityEngine.Mathf;

namespace Casinha.World
{
    /// <summary>
    /// Casas-vitrine geradas exclusivamente por StableId (CatalogIds) — zero índices mágicos.
    /// </summary>
    public static class Bairro
    {
        public static readonly string[] Names =
        {
            "Casa do Ipê",
            "Sobrado da Rua",
            "Casa da Restinga"
        };

        public static Casa Exemplo(int lot)
        {
            var c = new Casa
            {
                scene = lot,
                title = Names[lot],
                terrenoNatural = true
            };

            bool two = lot == 1, beach = lot == 2;
            float half = beach ? 6.2f : two ? 5.5f : 5.2f;
            float back = beach ? 5.5f : two ? 7.4f : 6.6f;
            float center = (back - 3) / 2;
            float depth = back + 3;
            int wall = two ? 0xFFD59E : beach ? Palette.CalHex : 0xFFE7C7;
            int trim = two ? Palette.VenezianaHex : beach ? 0x1D8388 : 0x247DA4;

            Peca Item(string stableId, float x, float z, float y = 0, float angle = 0, int col = 0)
            {
                string legacyName = CatalogRegistry.ResolveLegacyName(stableId);
                return c.Add(legacyName, x, z, y, angle, c: col, stableId: stableId);
            }

            Peca Build(string stableId, float x, float z, float y, float yaw, float w, float h, float d, int col = 0)
            {
                string legacyName = CatalogRegistry.ResolveLegacyName(stableId);
                return c.Add(legacyName, x, z, y, yaw, w, h, d, col, stableId);
            }

            Peca Wall(string stableId, float x, float z, float w, float angle = 0, float y = 0, float opening = 0)
            {
                var p = Build(stableId, x, z, y, angle, w, Escala.Andar, Escala.Parede, wall);
                p.trim = trim;
                Escala.Abertura(p);
                if (opening > 0)
                    Escala.FixarVao(p, opening);
                p.open = stableId == CatalogIds.Window;
                return p;
            }

            Peca Floor(float x, float z, float w, float d, float y = 0, int color = 0xC27A51, int finish = 0)
            {
                var p = Build(CatalogIds.Floor, x, z, y, 0, w, Escala.Laje, d, color);
                p.finish = finish;
                return p;
            }

            const float entrada = -2.2f;
            float split = half + 2 * entrada, window = half + entrada;
            Floor(0, center, half * 2, depth, 0, beach ? 0xDCB781 : 0xB6754A, beach ? 9 : 6);

            for (int j = 0; j <= (two ? 1 : 0); j++)
            {
                float y = j * Escala.Andar;
                Wall(CatalogIds.Door, entrada, -3, split + half, 0, y, 1.44f);
                Wall(CatalogIds.Window, window, -3, half - split, 0, y, 1.98f);
                Wall(CatalogIds.Window, 0, back, half * 2, 180, y, 2.36f);
                Wall(CatalogIds.Window, half, center, depth, -90, y, 2.45f).offset = -0.31f;
                Wall(CatalogIds.Window, -half, center, depth, 90, y, 1.74f).offset = -0.61f;

                if (j == 1)
                {
                    float edge = -3.45f;
                    Floor((half + edge) / 2, center, half - edge, depth, y, 0xB77E55, 5);
                    Floor((edge - half) / 2, -2.05f, half + edge, 1.9f, y);
                    Floor((edge - half) / 2, (back + 3.51f) / 2, half + edge, back - 3.51f, y);
                    Build(CatalogIds.Railing, edge, 1.18f, y, 90, 4.63f, 1, 0.07f, trim);
                    Build(CatalogIds.Railing, (edge - half) / 2, -1.1f, y, 0, half + edge, 1, 0.07f, trim);
                    Wall(CatalogIds.Arch, 0.05f, center, depth, 90, y, 2.1f).offset = -0.2f;
                    Item(CatalogIds.Bookshelf, -half + 0.4f, back - 1.22f, y, -90);
                    Item(CatalogIds.Armchair, -2.65f, back - 1.23f, y, -27, Palette.VenezianaHex);
                    Item(CatalogIds.Monstera, -0.84f, back - 1.13f, y);
                    Item(CatalogIds.Rug, -2.34f, back - 2.33f, y, 0, 0xBE6636);
                    Item(CatalogIds.DoubleBed, 2.9f, back - 1.18f, y, 0, Palette.VenezianaHex);
                    Item(CatalogIds.Nightstand, 4.32f, back - 1.1f, y);
                    Item(CatalogIds.TableLamp, 4.32f, back - 1.1f, y + 0.52f).open = true;
                    Item(CatalogIds.Rug, 2.9f, back - 2.92f, y, 90, Palette.VenezianaHex).finish = 22;
                    Item(CatalogIds.Desk, 3, -2.4f, y, 180);
                    Item(CatalogIds.Chair, 3, -1.56f, y, 180);
                    Item(CatalogIds.Wardrobe, 0.62f, -0.4f, y, -90);
                    Item(CatalogIds.BotanicalFrame, 2.43f, back - 0.135f, y + 1.39f);
                    Item(CatalogIds.SunCanvas, 3.35f, back - 0.135f, y + 1.39f);
                    Item(CatalogIds.Nightstand, 1.59f, back - 1.1f, y);
                    Item(CatalogIds.Books, 1.58f, back - 1.15f, y + 0.52f, -6).scale = 0.72f;
                    Item(CatalogIds.Monstera, half - 0.56f, back - 0.84f, y);
                    Item(CatalogIds.Curtain, half - 0.24f, center - (depth - 2.45f) * 0.149f, y + 0.92f, 90, 0xFFF2DA);
                    Item(CatalogIds.PorchChair, half - 0.92f, back - 3.92f, y, 53);
                    Item(CatalogIds.Sideboard, half - 0.41f, back - 2.55f, y, 90);
                    Item(CatalogIds.FlowerPot, half - 0.43f, back - 2.37f, y + 0.76f).scale = 0.61f;
                    Item(CatalogIds.Fern, 4.7f, -2.27f, y);
                }
            }

            float top = two ? 6 : 3;
            Build(CatalogIds.Slab, 0, center, top, 0, 2 * half, 0.11f, depth, 0xFFEFD1);
            Build(CatalogIds.RoofHip, 0, center, top, 0, 2 * half + 1.06f, beach ? 1.55f : 1.96f, depth + 1.06f);
            float aw = two || beach ? half * 2 : 4.24f, ax = two || beach ? 0 : entrada;
            Floor(ax, -4.3f, aw, 2.6f, 0, 0xD28A58, 14);
            var arc = Wall(CatalogIds.Arch, ax, -5.55f, aw);
            arc.h = two ? 2.86f : 2.73f;
            arc.count = two ? 2 : beach ? 4 : 1;
            arc.rise = 0.64f;
            arc.opening = beach ? 0.87f : 0.79f;

            if (two)
            {
                Build(CatalogIds.Balcony, 0, -4.34f, 3, 0, aw + 0.32f, 0.14f, 2.7f).parent = arc.id;
                Build(CatalogIds.Stairs, -4.43f, 1.18f, 0, 0, 1.48f, 3, Escala.Escada);
                Build(CatalogIds.Vault, 3.65f, -4.28f, 2.14f, 0, 3.46f, 0.69f, 2.49f);
                Item(CatalogIds.PorchChair, 3, -4.13f, 3, -25);
                Item(CatalogIds.FlowerPot, 4.9f, -4.36f, 3);
            }
            else
            {
                Build(CatalogIds.RoofHip, ax, -4.29f, 2.76f, 0, aw + 0.68f, 0.78f, 3.24f);
                foreach (int s in new[] { -1, 1 })
                    Wall(CatalogIds.Arch, ax + s * aw / 2, -4.28f, 2.55f, -90 * s).h = 2.73f;
            }

            if (lot == 0)
                Item(CatalogIds.Bougainvillea, window, -3.27f);
            Item(CatalogIds.Curtain, window, -2.78f, 0.91f, 180, 0xFFF6DF);

            if (beach)
            {
                Item(CatalogIds.Hammock, 3.84f, -4.1f, 0, 0, Palette.TelhaHex);
                Item(CatalogIds.PalmTree, 7.1f, -4.2f);
            }
            else
            {
                Item(CatalogIds.PorchChair, ax + 1.39f, -3.84f, 0, 24);
                Item(CatalogIds.FlowerPot, two ? -4.95f : ax - 1.52f, -3.58f);
            }

            float divider = beach ? 2.54f : 3.05f;
            if (!beach)
            {
                if (!two)
                    Wall(CatalogIds.Arch, (-half + 1.35f) / 2, divider, half + 1.35f, 0, 0, 3.06f).rise = 0.49f;
                else
                    Wall(CatalogIds.Arch, -1.05f, divider, 4.8f, 0, 0, 2.91f).offset = -0.59f;

                Build(CatalogIds.Cobogo, (half + 1.35f) / 2, divider, 0, 0, half - 1.35f, 2.94f, 0.12f, 0xBC5939);
            }

            Item(CatalogIds.Sofa, 2.65f, 1.95f, 0, 0, beach ? 0x247A78 : 0x286354).finish = 22;
            Item(CatalogIds.Rug, 2.63f, 0.34f, 0, 90, 0xBB5936).scale = 1.45f;
            var table = Item(CatalogIds.SideTable, 1.02f, 1.8f);
            Item(CatalogIds.Cup, 1.02f, 1.8f, 0.76f, 0, Palette.CalHex).parent = table.id;
            var coffee = Item(CatalogIds.CoffeeTable, 2.6f, 0.38f);
            Item(CatalogIds.Books, 2.84f, 0.35f, 0.43f, 22).parent = coffee.id;
            Item(CatalogIds.Armchair, 4.06f, -1.05f, 0, 139, 0x548043).finish = 22;
            Item(CatalogIds.Cat, 4.03f, -1.04f, 0.465f, 67);
            Item(CatalogIds.FloorLamp, 4.3f, 2.08f).open = true;
            Item(CatalogIds.Monstera, half - 0.61f, -2.34f);
            Item(CatalogIds.Sideboard, half - 0.39f, 0.5f, 0, 90);
            Item(CatalogIds.ClayFilter, half - 0.39f, 0.63f, 0.76f);
            if (!two)
                Item(CatalogIds.Bookshelf, -half + 0.4f, 1.24f, 0, -90);
            Item(CatalogIds.BotanicalFrame, half - 0.13f, -1.42f, 1.18f, 90);
            Item(CatalogIds.SunCanvas, half - 0.13f, -2.31f, 1.18f, 90);
            Item(CatalogIds.Heliconia, half - 0.36f, -0.04f, 0.76f).scale = 0.65f;
            Item(CatalogIds.BotanicalFrame, 0.2f, -2.85f, 1.12f, 180);

            Item(CatalogIds.DiningTable, 1.48f, back - 1.76f, 0, 90);
            foreach (int sign in new[] { -1, 1 })
            {
                Item(CatalogIds.Chair, 1.48f + 0.86f * sign, back - 1.81f, 0, 90 * sign);
                Item(CatalogIds.Plate, 1.48f + 0.24f * sign, back - 1.72f, 0.76f);
            }
            Item(CatalogIds.FruitBowl, 1.48f, back - 1.74f, 0.76f);
            Item(CatalogIds.KitchenSink, -0.22f, back - 0.5f);
            Item(CatalogIds.Stove, -1.21f, back - 0.5f);
            Item(CatalogIds.Counter, -2.66f, back - 0.5f);
            Item(CatalogIds.Fridge, half - 0.63f, back - 0.56f);
            Item(CatalogIds.WallShelf, -2.73f, back - 0.31f, 1.8f);
            Item(CatalogIds.Pot, -2.89f, back - 0.31f, 1.88f);
            Item(CatalogIds.FlowerPot, -3.26f, back - 0.31f, 1.88f).scale = 0.5f;
            Item(CatalogIds.ClayFilter, -2.5f, back - 0.43f, 0.90f);
            Item(CatalogIds.ClayVase, -3.39f, back - 0.45f, 0.9f);
            Item(CatalogIds.Fern, half - 0.75f, back - 2.16f);
            Item(CatalogIds.SunCanvas, 2.62f, back - 0.143f, 1.19f);
            Item(CatalogIds.BotanicalFrame, 3.52f, back - 0.143f, 1.19f);

            // BUG-02 corrigido: Pendente montado no teto (y = 2.86f) pendendo para baixo sobre a mesa de jantar
            Item(CatalogIds.PendantLamp, 1.48f, back - 1.74f, 2.86f).open = true;

            float fence = half + 2.2f;
            foreach (int sign in new[] { -1, 1 })
            {
                float end = entrada + 0.79f * sign, x = (sign * fence + end) * 0.5f, w = Abs(sign * fence - end);
                Build(CatalogIds.FenceWall, x, -7.42f, -0.35f, 0, w, 0.73f, 0.2f);
                Build(CatalogIds.Railing, x, -7.42f, 0.38f, 0, w, 0.66f, 0.07f, 0xFFF5D9);
                Build(CatalogIds.Pillar, end, -7.42f, -0.34f, 0, 0.27f, 1.65f, 0.28f);
                Build(CatalogIds.FenceWall, fence * sign, center - 2.2f, -0.22f, 90, depth + 4.4f, 0.98f, 0.2f);
                Item(beach ? CatalogIds.PalmTree : CatalogIds.IpeTree, (half + (two ? 3.32f : 2.65f)) * sign, sign * 2.65f, -0.13f).scale = sign == 1 ? 1.06f : 0.96f;
                Item(CatalogIds.BananaPlant, sign * (half + 0.64f), -5.11f, -0.08f);
            }

            Build(CatalogIds.Gate, entrada, -7.42f, 0, 0, 1.31f, 1, 0.12f, 0xFFF5D9).open = true;
            Floor(entrada, -6.5f, 1.52f, 1.82f, 0, 0xCE996D, 10);
            for (int i = 0; i < 18; i++)
                Item(i % 3 == 0 ? CatalogIds.Hydrangea : CatalogIds.FlowerPot, i * 0.453f - 1.04f, -6.98f, -0.08f).scale = 0.68f + (i % 5) * 0.103f;

            return c;
        }
    }
}
