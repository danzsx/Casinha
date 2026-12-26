using UnityEngine;
using V = UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace Casinha
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Bairro
    {
        public static string[] Names =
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
            float half = beach ? 6.2f : two ? 5.5f : 5.2f, back = beach ? 5.5f : two ? 7.4f : 6.6f;
            float center = (back - 3) / 2, depth = back + 3;
            int wall = two ? 0xffd59e : beach ? 0xfff3d2 : 0xffe7c7, trim = two ? 0x24806a : beach ? 0x1d8388 : 0x247da4;
            Peca Item(int index, float x, float z, float y = 0, float angle = 0, int col = 0)
            {
                var p = c.Add(Oficina.items[index], x, z, y, angle, c: col);
                return p;
            }

            Peca Wall(string kind, float x, float z, float w, float angle = 0, float y = 0, float opening = 0)
            {
                var p = c.Add(kind, x, z, y, angle, w, Escala.Andar, Escala.Parede, wall);
                p.trim = trim;
                Escala.Abertura(p);
                if (opening > 0)
                    Escala.FixarVao(p, opening);
                p.open = kind == "Janela";
                return p;
            }

            Peca Floor(float x, float z, float w, float d, float y = 0, int color = 0xc27a51, int finish = 0)
            {
                var p = c.Add("Piso", x, z, y, 0, w, Escala.Laje, d, color);
                p.finish = finish;
                return p;
            }

            const float entrada = -2.2f;
            float split = half + 2 * entrada, window = half + entrada;
            Floor(0, center, half * 2, depth, 0, beach ? 0xdcb781 : 0xb6754a, beach ? 9 : 6);
            for (int j = 0; j <= (two ? 1 : 0); j++)
            {
                float y = j * Escala.Andar;
                Wall("Porta", entrada, -3, split + half, 0, y, 1.44f);
                Wall("Janela", window, -3, half - split, 0, y, 1.98f);
                Wall("Janela", 0, back, half * 2, 180, y, 2.36f);
                Wall("Janela", half, center, depth, -90, y, 2.45f).offset = -.31f;
                Wall("Janela", -half, center, depth, 90, y, 1.74f).offset = -.61f;
                if (j == 1)
                {
                    // A continuous landing on both sides of the open stairwell.
                    float edge = -3.45f;
                    Floor((half + edge) / 2, center, half - edge, depth, y, 0xb77e55, 5);
                    Floor((edge - half) / 2, -2.05f, half + edge, 1.9f, y);
                    Floor((edge - half) / 2, (back + 3.51f) / 2, half + edge, back - 3.51f, y);
                    c.Add("Gradil", edge, 1.18f, y, 90, 4.63f, 1, .07f, trim);
                    c.Add("Gradil", (edge - half) / 2, -1.1f, y, 0, half + edge, 1, .07f, trim);
                    Wall("Arco", .05f, center, depth, 90, y, 2.1f).offset = -.2f;
                    Item(20, -half + .4f, back - 1.22f, y, -90);
                    Item(1, -2.65f, back - 1.23f, y, -27, 0x24806a);
                    Item(63, -.84f, back - 1.13f, y);
                    Item(88, -2.34f, back - 2.33f, y, 0, 0xbe6636);
                    Item(24, 2.9f, back - 1.18f, y, 0, 0x24806a);
                    Item(22, 4.32f, back - 1.1f, y);
                    Item(76, 4.32f, back - 1.1f, y + .52f).open = true;
                    Item(88, 2.9f, back - 2.92f, y, 90, 0x24806a).finish = 22;
                    Item(11, 3, -2.4f, y, 180);
                    Item(0, 3, -1.56f, y, 180);
                    Item(19, .62f, -.4f, y, -90);
                    Item(93, 2.43f, back - .135f, y + 1.39f);
                    Item(95, 3.35f, back - .135f, y + 1.39f);
                    Item(22, 1.59f, back - 1.1f, y);
                    Item(48, 1.58f, back - 1.15f, y + .52f, -6).scale = .72f;
                    Item(63, half - .56f, back - .84f, y);
                    Item(92, half - .24f, center - (depth - 2.45f) * .149f, y + .92f, 90, 0xfff2da);
                    Item(7, half - .92f, back - 3.92f, y, 53);
                    Item(12, half - .41f, back - 2.55f, y, 90);
                    Item(71, half - .43f, back - 2.37f, y + .76f).scale = .61f;
                    Item(66, 4.7f, -2.27f, y);
                }
            }

            float top = two ? 6 : 3;
            c.Add("Laje", 0, center, top, 0, 2 * half, .11f, depth, 0xffefd1);
            c.Add("Telha • 4 águas", 0, center, top, 0, 2 * half + 1.06f, beach ? 1.55f : 1.96f, depth + 1.06f);
            float aw = two || beach ? half * 2 : 4.24f, ax = two || beach ? 0 : entrada;
            Floor(ax, -4.3f, aw, 2.6f, 0, 0xd28a58, 14);
            var arc = Wall("Arco", ax, -5.55f, aw);
            arc.h = two ? 2.86f : 2.73f;
            arc.count = two ? 2 : beach ? 4 : 1;
            arc.rise = .64f;
            arc.opening = beach ? .87f : .79f;
            if (two)
            {
                c.Add("Sacada", 0, -4.34f, 3, 0, aw + .32f, .14f, 2.7f).parent = arc.id;
                c.Add("Escada", -4.43f, 1.18f, 0, 0, 1.48f, 3, Escala.Escada);
                c.Add("Abóbada", 3.65f, -4.28f, 2.14f, 0, 3.46f, .69f, 2.49f);
                Item(7, 3, -4.13f, 3, -25);
                Item(71, 4.9f, -4.36f, 3);
            }
            else
            {
                c.Add("Telha • 4 águas", ax, -4.29f, 2.76f, 0, aw + .68f, .78f, 3.24f);
                foreach (int s in new[]
                {
                    -1,
                    1
                }

                )
                    Wall("Arco", ax + s * aw / 2, -4.28f, 2.55f, -90 * s).h = 2.73f;
            }

            if (lot == 0)
                Item(65, window, -3.27f);
            Item(92, window, -2.78f, .91f, 180, 0xfff6df);
            if (beach)
            {
                Item(91, 3.84f, -4.1f, 0, 0, 0xc44929);
                Item(61, 7.1f, -4.2f);
            }
            else
            {
                Item(7, ax + 1.39f, -3.84f, 0, 24);
                Item(71, two ? -4.95f : ax - 1.52f, -3.58f);
            }

            // Open living room, with a broad passage towards the kitchen.
            float divider = beach ? 2.54f : 3.05f;
            if (!beach)
            {
                if (!two)
                    Wall("Arco", (-half + 1.35f) / 2, divider, half + 1.35f, 0, 0, 3.06f).rise = .49f;
                else
                {
                    Wall("Arco", -1.05f, divider, 4.8f, 0, 0, 2.91f).offset = -.59f;
                }

                c.Add("Cobogó", (half + 1.35f) / 2, divider, 0, 0, half - 1.35f, 2.94f, .12f, 0xbc5939);
            }

            Item(2, 2.65f, 1.95f, 0, 0, beach ? 0x247a78 : 0x286354).finish = 22;
            Item(88, 2.63f, .34f, 0, 90, 0xbb5936).scale = 1.45f;
            var table = Item(9, 1.02f, 1.8f);
            Item(36, 1.02f, 1.8f, .76f, 0, 0xfff3d2).parent = table.id;
            var coffee = Item(10, 2.6f, .38f);
            Item(48, 2.84f, .35f, .43f, 22).parent = coffee.id;
            Item(1, 4.06f, -1.05f, 0, 139, 0x548043).finish = 22;
            Item(58, 4.03f, -1.04f, .465f, 67);
            Item(81, 4.3f, 2.08f).open = true;
            Item(63, half - .61f, -2.34f);
            Item(12, half - .39f, .5f, 0, 90);
            Item(37, half - .39f, .63f, .76f);
            if (!two)
                Item(20, -half + .4f, 1.24f, 0, -90);
            Item(93, half - .13f, -1.42f, 1.18f, 90);
            Item(95, half - .13f, -2.31f, 1.18f, 90);
            Item(64, half - .36f, -.04f, .76f).scale = .65f;
            Item(93, .2f, -2.85f, 1.12f, 180);
            Item(8, 1.48f, back - 1.76f, 0, 90);
            foreach (int sign in new[]
            {
                -1,
                1
            }

            )
            {
                Item(0, 1.48f + .86f * sign, back - 1.81f, 0, 90 * sign);
                Item(40, 1.48f + .24f * sign, back - 1.72f, .76f);
            }

            Item(47, 1.48f, back - 1.74f, .76f);
            Item(28, -.22f, back - .5f);
            Item(30, -1.21f, back - .5f);
            Item(13, -2.66f, back - .5f);
            Item(31, half - .63f, back - .56f);
            Item(21, -2.73f, back - .31f, 1.8f);
            Item(42, -2.89f, back - .31f, 1.88f);
            Item(71, -3.26f, back - .31f, 1.88f).scale = .5f;
            Item(37, -2.5f, back - .43f, .90f);
            Item(44, -3.39f, back - .45f, .9f);
            Item(66, half - .75f, back - 2.16f);
            Item(95, 2.62f, back - .143f, 1.19f);
            Item(93, 3.52f, back - .143f, 1.19f);
            Item(77, 1.48f, back - 1.74f, 2.07f).open = true;
            float fence = half + 2.2f;
            foreach (int sign in new[]
            {
                -1,
                1
            }

            )
            {
                float end = entrada + .79f * sign, x = (sign * fence + end) * .5f, w = Abs(sign * fence - end);
                c.Add("Muro", x, -7.42f, -.35f, 0, w, .73f, .2f);
                c.Add("Gradil", x, -7.42f, .38f, 0, w, .66f, .07f, 0xfff5d9);
                c.Add("Pilar", end, -7.42f, -.34f, 0, .27f, 1.65f, .28f);
                c.Add("Muro", fence * sign, center - 2.2f, -.22f, 90, depth + 4.4f, .98f, .2f);
                Item(beach ? 61 : 60, (half + (two ? 3.32f : 2.65f)) * sign, sign * 2.65f, -.13f).scale = sign == 1 ? 1.06f : .96f;
                Item(62, sign * (half + .64f), -5.11f, -.08f);
            }

            c.Add("Portão", entrada, -7.42f, 0, 0, 1.31f, 1, .12f, 0xfff5d9).open = true;
            Floor(entrada, -6.5f, 1.52f, 1.82f, 0, 0xce996d, 10);
            for (int i = 0; i < 18; i++)
                Item(i % 3 == 0 ? 73 : 71, i * .453f - 1.04f, -6.98f, -.08f).scale = .68f + (i % 5) * .103f;
            return c;
        }
    }
}
