using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha
{
    public partial class Oficina
    {
        public static string[] items = ("Cadeira|Poltrona|Sofá|Banqueta|Banco de praça|Namoradeira|Pufe|Cadeira de varanda|Mesa de jantar|Mesa lateral|Mesa de centro|Escrivaninha|Aparador|Bancada|Mesa redonda|Banquinho|Armário|Cristaleira|Cômoda|Guarda-roupa|Estante|Prateleira|Criado-mudo|Rack|Cama de casal|Cama de solteiro|Beliche|Divã|Pia|Tanque|Fogão|Geladeira|Vaso sanitário|Banheira|Berço|Baú|" + "Xícara|Filtro de barro|Cafeteira|Garrafa|Prato|Tigela|Panela|Chaleira|Vaso de barro|Jarra|Moringa|Fruteira|Livros|Caixote|Bandeja|Rádio|Relógio|Espelho|Cesta|Pão|Melancia|Escultura|Gato|Pote de vidro|" + "Ipê|Palmeira|Bananeira|Costela-de-adão|Helicônia|Primavera|Samambaia|Cacto|Jardineira|Buxinho|Pitangueira|Vaso de flores|Capim|Hortênsia|Mandacaru|Manacá|" + "Abajur|Pendente|Arandela|Poste|Lanterna|Luminária de chão|Balizador|Lustre|Lampião|Vela|Cúpula de palha|Globo|" + "Tapete|Passadeira|Almofada|Rede|Cortina|Quadro botânico|Gravura|Tela do sol|Manta|Toalha|Bandeirola|Painel tecido|" + "Veneziana|Friso|Peitoril|Brise|Guarda-corpo|Portal|Treliça|Coluna torneada|Mão francesa|Moldura|Floreira de janela|Pérgola|Balaústre|Persiana|Pilar duplo|Banco de janela|Marquise|Ripado|Rosácea|Postigo").Split('|');
        public static int Index(Peca p) => System.Array.IndexOf(items, p.k);
        public static int Group(int i) => i < 36 ? 0 : i < 60 ? 1 : i < 76 ? 2 : i < 88 ? 3 : i < 100 ? 4 : 5;
        public void Plant(int i, int c = 0)
        {
            var rnd = new System.Random(i * 451);
            float R() => (float)rnd.NextDouble();
            int leaf = c != 0 ? c : i == 60 ? 0xffb625 : i == 75 ? 0xae6fa2 : i == 73 ? 0x87a9ea : i == 65 ? 0xe53576 : 0x49915a;
            if (i == 65)
            {
                V last = new V(1.78f, 0, 0);
                for (int k = 0; k <= 36; k++)
                {
                    float t = k / 36f;
                    V b = t < .45f ? new V(1.78f - .12f * Sin(t * 22), 6.05f * t, 0) : new V(1.78f - 6.45f * (t - .45f), 2.74f + .072f * Sin(t * 23), 0);
                    Rod(last, b, .027f, 0x77412d, .021f, 6);
                    for (int j = 0; j < 7; j++)
                    {
                        V g = b + new V(R() * .36f - .18f, R() * .45f - .22f, -R() * .25f);
                        Rod(b, g, .009f, ink, -1, 4);
                        V dir = new V(R() - .5f, R() - .5f, -R()).normalized;
                        V across = V.Cross(V.up, dir).normalized * .067f;
                        int l = Tint(0x448343, .65f + R() * .7f);
                        Q(g - dir * .04f, g + across, g + dir * .19f, g - across, l);
                        if (j == 0 || j == 3 && k > 13)
                        {
                            for (int s = 0; s < 5; s++)
                            {
                                float a = s * 1.2566f;
                                Ball(g.x + Cos(a) * .05f, g.y + Sin(a) * .05f, g.z - .043f, .095f, .094f, .081f, Tint(leaf, .68f + R() * .47f), 6);
                            }

                            Ball(g.x, g.y, g.z - .081f, .052f, .045f, .033f, cream, 5);
                        }
                    }

                    last = b;
                }

                return;
            }

            if (i == 60 || i == 70 || i == 75 || i == 61)
            {
                float tall = i == 70 ? 2 : 3.9f;
                V top = new V(.25f, tall, 0);
                Rod(V.zero, top, .18f, wood, .096f);
                for (int j = 0; j < 13; j++)
                {
                    float a = j * 2.4f;
                    V b = top + new V(Cos(a) * 1.27f, R() * 1.65f - .5f, Sin(a) * 1.28f);
                    if (i == 61)
                    {
                        V tip = top + new V(Cos(a) * 2.2f, 1.19f * R() - .98f, Sin(a) * 2.2f);
                        V mid = (top + tip) * .5f + V.up * 1.29f;
                        V Linha(float t) => V.Lerp(V.Lerp(top, mid, t), V.Lerp(mid, tip, t), t);
                        V side = new V(-Sin(a), 0, Cos(a));
                        for (int k = 0; k < 16; k++)
                        {
                            float t = k / 16f;
                            V o = Linha(t), e = Linha(t + .0625f);
                            Rod(o, e, .022f, 0x6e893e, .018f, 5);
                            foreach (int dir in new[]
                            {
                                -1,
                                1
                            }

                            )
                            {
                                V span = side * dir * (.13f + .32f * Sin(PI * t)) + V.down * .16f;
                                Q(o, e, e + span + (e - o) * .43f, o + span + (e - o) * .55f, Tint(leaf, .74f + .48f * R()));
                            }
                        }

                        continue;
                    }

                    Rod(top - V.up * 1.35f, b, .08f, wood, .028f);
                    for (int m = 0; m < 12; m++)
                    {
                        float x = b.x + R() * 1.46f - .73f, y = b.y + R() * .84f - .42f, z = b.z + R() * 1.44f - .72f;
                        Ball(x, y, z, .94f, .65f, .95f, Tint(leaf, .79f + R() * .44f), 7);
                        for (int k = 0; k < 7; k++)
                        {
                            float t = R() * 2 * PI;
                            Ball(x + Cos(t) * .418f, y + R() * .5f - .24f, z + Sin(t) * .412f, .24f, .195f, .232f, Tint(leaf, .92f + R() * .45f), 5);
                        }
                    }
                }

                return;
            }

            if (i == 67 || i == 74)
            {
                Rod(V.zero, V.up * 1.35f, .11f, leaf);
                for (int s = -1; s <= 1; s += 2)
                {
                    V b = new V(s * .28f, .5f + .14f * s, 0);
                    Rod(V.up * b.y, b, .07f, leaf);
                    Rod(b, b + V.up * .51f, .07f, leaf, .055f);
                }

                return;
            }

            if (i == 71 || i == 63 || i == 66 || i == 64)
            {
                Rod(V.zero, V.up * .36f, .15f, clay, .24f, 20);
                Rod(V.up * .31f, V.up * .36f, .252f, 0xc5643a, -1, 20);
                Rod(V.up * .36f, V.up * .365f, .21f, 0x543221, -1, 16);
            }

            if (i == 63 || i == 64)
            {
                for (int j = 0; j < 12; j++)
                {
                    float a = j * 2.389f;
                    V radial = new V(Cos(a), 0, Sin(a)), side = new V(-Sin(a), 0, Cos(a));
                    V root = radial * .04f + V.up * .33f, end = radial * (.12f + R() * .21f) + V.up * (.49f + R() * .51f);
                    Rod(root, end, .013f, 0x4c8232, .008f, 5);
                    V tip = end + radial * (.28f + R() * .16f) + V.up * (.31f - R() * .47f);
                    for (int k = 0; k < 10; k++)
                    {
                        V Pt(float t) => V.Lerp(end, tip, t) + V.up * (Sin(t * PI) * .135f);
                        float span(float t) => (i == 63 ? .174f : .11f) * Pow(Max(.001f, Sin(t * PI)), .55f);
                        float lo = k * .1f, hi = (k + 1) * .1f;
                        foreach (int sign in new[]
                        {
                            -1,
                            1
                        }

                        )
                        {
                            V D = side * sign - V.up * .36f;
                            float w = i == 63 && k % 2 == 1 ? .36f : 1;
                            Q(Pt(lo), Pt(lo) + D * span(lo) * w, Pt(hi) + D * span(hi), Pt(hi), Tint(leaf, .65f + j * .028f + sign * .094f));
                        }

                        Rod(Pt(lo), Pt(hi), .004f, 0x7f9e42, .003f, 4);
                    }

                    if (i == 64 && j % 3 == 0)
                    {
                        V t = end + V.up * .29f;
                        Rod(end, t, .008f, 0x4f843c);
                        for (int n = 0; n < 5; n++)
                        {
                            V q = t + V.up * n * .058f;
                            Rod(q, q + side * (n % 2 == 0 ? .105f : -.105f) + V.up * .135f, .044f, n == 4 ? gold : 0xe5541d, .003f, 7);
                        }
                    }
                }

                return;
            }

            if (i == 68)
                Box(0, .14f, 0, 1.42f, .28f, .36f, clay);
            for (int j = 0; j < (i == 65 ? 50 : 20); j++)
            {
                float a = 2.4f * j, H = i == 62 ? 1.9f : i == 65 ? 1 : i == 72 ? .39f : .85f;
                var o = new V((R() - .5f) * (i == 65 ? 2.8f : i == 68 ? 1.25f : .42f), i == 65 ? R() * .4f : i == 68 ? .25f : (i == 63 || i == 71 || i == 66 ? .326f : 0), 0);
                V q = o + new V(Cos(a) * .42f, H * (.36f + R() * .62f), Sin(a) * .3f);
                Rod(o, q, .016f, green, -1, 4);
                int foliage = Tint(i == 73 ? 0x46853d : leaf, .65f + .65f * R());
                if (i == 69 || i == 73)
                    Ball(q.x, q.y, q.z, .32f, .32f, .29f, foliage, 7);
                else
                {
                    V dir = new V(Cos(a), i == 66 ? -.48f : .55f + R(), Sin(a)).normalized * (i == 62 ? .94f : i == 63 ? .55f : .28f);
                    V norm = new V(-Sin(a), 0, Cos(a)) * (i == 72 ? .021f : i == 62 ? .23f : i == 63 ? .19f : .095f);
                    V stalk = V.Lerp(o, q, .66f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        V side = stalk + dir * .53f + norm * s;
                        Q(stalk, side, stalk + dir, stalk + dir * .5f + V.up * .058f, Tint(foliage, s < 0 ? .85f : 1));
                    }

                    if (i == 62 || i == 63)
                        Rod(stalk, stalk + dir, .012f, 0x83aa50, .003f, 5);
                }

                if (i == 64 || i == 71 || i == 73 || i == 68)
                {
                    int petals = i == 73 ? leaf : i == 64 ? clay : j % 2 == 0 ? 0xef6342 : 0xffd8a9;
                    for (int s = 0; s < 5; s++)
                    {
                        float b = 1.2566f * s;
                        Ball(q.x + Cos(b) * .053f, q.y + .044f * Sin(b), q.z + .04f * Sin(b), .094f, i == 64 ? .23f : .086f, .081f, petals, 5);
                    }

                    Ball(q.x, q.y + .012f, q.z - .037f, .058f, .053f, .066f, gold, 5);
                }
            }
        }

        void Item(Peca p)
        {
            int i = Index(p), c = p.color != 0 ? p.color : i < 8 ? 0x448279 : i >= 88 ? 0xd76638 : wood;
            if (i < 0)
                return;
            void B(float x, float y, float z, float w, float h, float d, int a) => Box(x, y, z, w, h, d, a);
            void Vase(float r, float h, int color, float taper = 1, float y = 0) => Rod(V.up * y, V.up * (y + h), r, color, r * taper, 16);
            void Feet(float w, float d, float h)
            {
                for (int a = -1; a <= 1; a += 2)
                    for (int b = -1; b <= 1; b += 2)
                        Rod(new V(a * w / 2, 0, b * d / 2), new V(a * w * .44f, h, b * d * .44f), .034f, wood, .048f);
            }

            if (i == 1)
            {
                Poltrona(c);
                return;
            }

            if (i == 24 || i == 25)
            {
                float w = i == 24 ? 1.76f : .93f;
                Feet(w - .14f, 1.92f, .26f);
                Almofada(new V(0, .296f, 0), new V(w + .02f, .216f, 2.02f), wood);
                Almofada(new V(0, .508f, 0), new V(w, .254f, 2), cream);
                Almofada(new V(0, .67f, .984f), new V(w + .064f, .89f, .139f), wood);
                for (int n = 0; n < 18; n++)
                    B(w * (n - 8.5f) / 19, .85f, .907f, .031f, .39f, .018f, 0xb47235);
                Almofada(new V(0, .626f, -.26f), new V(w + .04f, .135f, 1.54f), c);
                for (int n = 0; n < 7; n++)
                    B(0, .696f, .216f + .031f * n, w - .05f, .009f, .012f, n == 0 || n == 6 ? gold : cream);
                foreach (int s in new[]
                {
                    -1,
                    1
                }

                )
                {
                    Almofada(new V(s * w * .224f, .728f, .664f), new V(.42f * w, .21f, .402f), cream, 13);
                    Almofada(new V(s * w * .216f, .799f, .439f), new V(.33f * w, .37f, .151f), s == 1 ? gold : 0xde603a, 21);
                }

                return;
            }

            if (i == 9)
            {
                MesaPalha(c);
                return;
            }

            if (i == 12)
            {
                Aparador(c);
                return;
            }

            if (i == 88)
            {
                Tapete(c);
                return;
            }

            if (i == 2)
            {
                Feet(2, .71f, .28f);
                Almofada(new V(0, .304f, 0), new V(2.13f, .26f, .86f), Tint(c, .85f));
                for (int j = -1; j <= 1; j++)
                {
                    Almofada(new V(j * .632f, .479f, -.09f), new V(.623f, .178f, .69f), Tint(c, 1.1f));
                    Almofada(new V(j * .632f, .766f, .295f), new V(.63f, .629f, .24f), c, 9);
                }

                foreach (int side in new[]
                {
                    -1,
                    1
                }

                )
                {
                    Almofada(new V(side * .986f, .516f, 0), new V(.17f, .48f, .83f), c);
                    Almofada(new V(side * .61f, .75f, .095f), new V(.44f, .426f, .173f), side < 0 ? 0xcb5028 : 0xf0a028, 17);
                }

                return;
            }

            if (i == 13 || i == 28 || i == 30)
            {
                bool stove = i == 30;
                float w = i == 13 ? 1.91f : .929f;
                int cor = p.color != 0 ? c : stove ? 0x21493f : 0x22755f;
                B(0, .44f, 0, w, .852f, .714f, cor);
                B(0, .88f, 0, w + .035f, .04f, .77f, stove ? 0x485756 : 0xffe1ac);
                if (stove)
                {
                    B(0, .408f, -.365f, .81f, .52f, .04f, 0x112f30);
                    B(0, .661f, -.411f, .71f, .03f, .068f, 0xd9b176);
                    for (int j = -2; j <= 2; j++)
                        Rod(new V(j * .176f, .795f, -.366f), new V(j * .176f, .795f, -.416f), .038f, cream);
                    foreach (int a in new[]
                    {
                        -1,
                        1
                    }

                    )
                        foreach (int b in new[]
                        {
                            -1,
                            1
                        }

                        )
                        {
                            V center = new V(a * .203f, .9f, b * .175f);
                            Rod(center, center + V.up * .022f, .109f, 0x182627, -1, 16);
                            B(center.x, .926f, center.z, .031f, .027f, .266f, 0x21322e);
                            B(center.x, .926f, center.z, .258f, .028f, .031f, 0x21322e);
                        }
                }
                else
                {
                    int count = i == 13 ? 4 : 2;
                    for (int j = 0; j < count; j++)
                    {
                        float x = w * ((j + .5f) / count - .5f);
                        B(x, .447f, -.371f, w / count - .013f, .776f, .05f, Tint(cor, 1.15f));
                        B(x, .446f, -.4f, w / count - .108f, .65f, .025f, cor);
                        B(x, .724f, -.433f, .155f, .024f, .042f, 0xe4ae66);
                    }

                    if (i == 28)
                    {
                        B(0, .902f, 0, .693f, .013f, .50f, 0x949f98);
                        B(0, .912f, 0, .61f, .012f, .436f, 0x536663);
                        ArcoMadeira(new V(0, .91f, .303f), new V(0, 1.54f, .31f), new V(0, 1.23f, .08f), .023f, 0xbe914b);
                        Rod(new V(0, 1.244f, .08f), new V(0, 1.168f, .08f), .024f, 0xc49757);
                    }
                }

                return;
            }

            if (i == 31)
            {
                int col = p.color == 0 ? 0x9ed7bc : c;
                Almofada(new V(0, .92f, 0), new V(.798f, 1.80f, .659f), col);
                foreach (int j in new[]
                {
                    0,
                    1
                }

                )
                {
                    float h = j == 0 ? 1.22f : .526f;
                    Almofada(new V(0, j == 0 ? .65f : 1.542f, -.32f), new V(.77f, h, .167f), col);
                    B(-.275f, 1.09f + j * .34f, -.41f, .034f, .208f, .065f, 0xedcf95);
                }

                return;
            }

            if (i < 8)
            {
                float w = new[]
                {
                    .48f,
                    .88f,
                    2.1f,
                    .38f,
                    1.5f,
                    1.36f,
                    .64f,
                    .59f
                }[i], d = i == 1 || i == 2 ? .78f : .52f;
                Feet(w, d, .4f);
                B(0, .35f, 0, w, .085f, d, wood);
                B(0, .46f, 0, w, .15f, d, c);
                if (i == 6)
                    Ball(0, .28f, 0, w, .52f, d, c);
                if (i != 3 && i != 6)
                {
                    B(0, .72f, d * .45f, w, .6f, .12f, c);
                    for (int j = 0; j < 10; j++)
                        B((j - 4.5f) * w * .095f, .76f, d * .45f - .066f, w * .036f, .46f, .018f, Tint(c, 1.22f));
                    if (i != 0)
                        foreach (int s in new[]
                        {
                            1,
                            -1
                        }

                        )
                        {
                            B(s * w * .48f, .62f, 0, .085f, .082f, d, wood);
                            B(s * w * .48f, .44f, -d * .4f, .066f, .33f, .06f, wood);
                        }

                    if (i == 2 || i == 1 || i == 5)
                    {
                        Ball(-w * .22f, .68f, d * .18f, .41f, .39f, .21f, clay, 12);
                        if (i == 2)
                        {
                            Ball(w * .3f, .7f, d * .19f, .48f, .42f, .24f, gold, 12);
                            for (int j = -2; j <= 2; j++)
                                Ball(w * .3f + .052f * j, .7f, .023f, .023f, .27f - Abs(j) * .05f, .039f, cream);
                        }

                        for (int j = 0; j < (i == 2 ? 3 : 1); j++)
                        {
                            float len = i == 2 ? w / 3 : w;
                            B((j - (i == 2 ? 1 : 0)) * len, .52f, -d * .04f, len - .065f, .106f, d * .81f, Tint(c, 1.13f));
                        }
                    }
                }
            }
            else if (i < 16)
            {
                float w = new[]
                {
                    1.68f,
                    .63f,
                    1.1f,
                    1.36f,
                    1.53f,
                    1.91f,
                    1.26f,
                    .44f
                }[i - 8], h = i == 10 || i == 15 ? .43f : i == 13 ? .9f : .76f, d = i == 8 ? .94f : i == 14 ? 1 : .54f;
                Feet(w, d, h - .045f);
                if (i == 14 || i == 9)
                    Vase(w * .52f, .065f, c, 1, h - .065f);
                else
                    B(0, h - .04f, 0, w, .08f, d, c);
                if (i == 11 || i == 12)
                    B(.26f, .62f, 0, .56f, .18f, d - .03f, c);
            }
            else if (i < 24 || i == 31 || i == 35)
            {
                float h = i == 31 ? 1.78f : i == 35 ? .46f : i == 19 ? 2.24f : i == 16 || i == 17 || i == 20 ? 1.75f : i == 22 ? .52f : i == 23 ? .61f : 1, w = i == 22 ? .52f : i == 19 ? 1.89f : i == 31 ? .75f : 1.26f;
                if (i == 21)
                {
                    B(0, .04f, 0, 1.62f, .08f, .35f, c);
                    return;
                }

                B(0, h / 2, 0, w, h, .55f, i == 31 && p.color == 0 ? cream : c);
                int n = i == 18 ? 5 : i == 20 ? 6 : i == 31 ? 2 : i == 35 ? 1 : 3;
                for (int a = 0; a < n; a++)
                {
                    float y = h * (a + .5f) / n;
                    B(0, y, -.29f, w - .06f, h / n - .04f, .045f, i == 20 || i == 17 ? ink : Tint(c, 1.16f));
                    B(.02f, y, -.33f, .13f, .036f, .05f, gold);
                    if (i == 20)
                        for (int j = 0; j < 9; j++)
                            B((j - 4) * .11f, y, -.36f, .08f, .18f, .09f, palette[(j + a) % 12]);
                }
            }
            else if (i < 28 || i == 34)
            {
                float w = i == 24 ? 1.76f : .93f, d = i == 34 ? 1.28f : 2;
                Feet(w, d, .34f);
                for (int s = 0; s <= (i == 26 ? 1 : 0); s++)
                {
                    float y = s * 1.28f;
                    B(0, y + .34f, 0, w, .19f, d, wood);
                    B(0, y + .49f, 0, w, .18f, d, cream);
                    B(0, y + .57f, -.32f, w + .02f, .11f, d * .62f, c);
                    B(0, y + .71f, d / 2, w, .8f, .09f, wood);
                    Ball(0, y + .62f, d * .34f, w * .82f, .23f, .4f, cream);
                }

                if (i == 26 || i == 34)
                    foreach (int s in new[]
                    {
                        1,
                        -1
                    }

                    )
                        for (int j = 0; j < 11; j++)
                            B(w * .49f * s, i == 26 ? 1 : .61f, d * (j - 5) / 10, .04f, i == 26 ? 2 : .8f, .04f, c);
            }
            else if (i < 36)
            {
                if (i == 32)
                {
                    Vase(.22f, .34f, cream);
                    Ball(0, .38f, 0, .46f, .17f, .63f, cream);
                    B(0, .55f, .25f, .43f, .56f, .18f, cream);
                    return;
                }

                float w = i == 33 ? 1.7f : .9f, h = i == 33 ? .54f : .89f;
                B(0, h / 2, 0, w, h, .72f, i == 30 ? ink : c);
                B(0, h, 0, w + .05f, .08f, .79f, cream);
                B(0, h + .042f, 0, w * .79f, .01f, .49f, 0x81abae);
                if (i == 30)
                {
                    for (int a = -1; a <= 1; a += 2)
                        for (int b = -1; b <= 1; b += 2)
                            Rod(new V(a * .2f, h, b * .2f), new V(a * .2f, h + .06f, b * .2f), .135f, ink);
                }
                else
                    B(0, h + .14f, .29f, .035f, .29f, .035f, ink);
            }
            else if (i < 60)
            {
                if (p.color == 0)
                    c = new[]
                    {
                        cream,
                        clay,
                        ink,
                        green,
                        gold
                    }[i % 5];
                if (i == 58)
                {
                    Gato();
                    return;
                }

                if (i == 48)
                {
                    for (int j = 0; j < 4; j++)
                        B(.02f * j, .035f + j * .069f, 0, .32f, .068f, .21f, palette[6 + j]);
                    return;
                }

                if (i == 49 || i == 50 || i == 51)
                {
                    B(0, .07f, 0, .48f, i == 50 ? .04f : .17f, .32f, c);
                    if (i == 51)
                        Ball(0, .095f, -.168f, .17f, .17f, .04f, ink);
                    return;
                }

                if (i == 52 || i == 53)
                {
                    Rod(V.back * .04f, V.forward * .04f, .28f, wood, -1, 20);
                    Rod(V.back * .055f, V.back * .04f, .25f, i == 52 ? cream : 0x92c9d1, -1, 20);
                    if (i == 52)
                        B(.05f, .05f, -.062f, .015f, .14f, .02f, ink);
                    return;
                }

                if (i == 55 || i == 56 || i == 57)
                {
                    Ball(0, .1f, 0, .38f, i == 57 ? .52f : .22f, .21f, c);
                    return;
                }

                float r = i == 36 ? .045f : i == 40 ? .15f : i == 37 ? .14f : .097f + (i % 3) * .018f, h = i == 36 ? .084f : i == 40 ? .025f : i == 37 ? .52f : .13f + (i % 4) * .067f;
                Vase(r, h, c, i % 2 == 0 ? 1.25f : .83f);
                Vase(r * 1.03f, .015f, Tint(c, .74f), 1, h);
                if (i == 36 || i == 43 || i == 45)
                    Ball(r, h * .52f, 0, .102f, .082f, .043f, c);
                if (i == 39 || i == 46 || i == 44)
                    Vase(r * .4f, .1f, c, 1, h);
                if (i == 38)
                {
                    Vase(.08f, .13f, ink, .68f, h);
                    B(.14f, .14f, 0, .05f, .18f, .045f, wood);
                }

                if (i == 42)
                {
                    foreach (int side in new[]
                    {
                        1,
                        -1
                    }

                    )
                        B(side * .165f, .13f, 0, .12f, .035f, .049f, wood);
                    Vase(.037f, .034f, wood, 1, h + .015f);
                }

                if (i == 43)
                    Rod(new V(-.054f, .06f, 0), new V(-.19f, .21f, 0), .046f, c, .025f);
                if (i == 54)
                {
                    for (int j = 0; j < 8; j++)
                        Vase(r + .008f, .01f, wood, 1, h * j / 8);
                    Ball(0, h, 0, .07f, .29f, .048f, wood);
                }

                if (i == 37)
                {
                    Vase(.148f, .51f, clay, .93f);
                    Vase(.157f, .036f, Tint(clay, .77f), 1, .264f);
                    Vase(.158f, .032f, Tint(clay, .73f), 1, .513f);
                    Vase(.151f, .038f, Tint(clay, .83f));
                    Vase(.037f, .035f, wood, 1, .622f);
                    Rod(new V(0, .14f, -.191f), new V(0, .09f, -.191f), .018f, gold);
                    B(0, .189f, -.173f, .068f, .027f, .025f, wood);
                    Ball(0, .55f, 0, .34f, .17f, .34f, clay);
                    B(0, .13f, -.15f, .05f, .05f, .11f, gold);
                }

                if (i == 47)
                    for (int j = -2; j <= 2; j++)
                        Ball(j * .05f, h + .04f, 0, .08f, .08f, .1f, j % 2 == 0 ? gold : green);
            }
            else if (i < 76)
                Plant(i, p.color);
            else if (i < 88)
            {
                float h = new[]
                {
                    .44f,
                    .7f,
                    .27f,
                    2.31f,
                    .32f,
                    1.65f,
                    .62f,
                    .94f,
                    .4f,
                    .19f,
                    1.1f,
                    .34f
                }[i - 76];
                Vase(.115f, .05f, c);
                Vase(.029f, h, wood);
                Ball(0, h, 0, .28f, .29f, .28f, p.open ? 0xfffbce : gold);
                if (i % 2 == 0)
                    Vase(.22f, .18f, p.open ? cream : c, .56f, h - .06f);
            }
            else if (i < 100)
            {
                if (i == 90)
                {
                    Ball(0, .12f, 0, .44f, .24f, .45f, c);
                    return;
                }

                if (i == 91)
                {
                    for (int j = -15; j <= 15; j++)
                        B(j * .1f, .68f + j * j * .004f, 0, .11f, .036f, .9f - Abs(j) * .042f, j % 4 == 0 ? cream : c);
                    return;
                }

                if (i == 92)
                {
                    Rod(new V(-1.04f, 1.54f, 0), new V(1.04f, 1.54f, 0), .025f, wood);
                    foreach (int s in new[]
                    {
                        -1,
                        1
                    }

                    )
                        for (int j = 0; j < 9; j++)
                        {
                            float width = .047f;
                            for (int l = 0; l < 10; l++)
                            {
                                float y = l * .15f;
                                float x = .92f - Abs(y - .54f) * .41f * (1 - j / 9f) - j * width;
                                Bar(new V(x * s, y + .075f, Sin(j * 2) * .04f), new V(.081f, .19f, .042f), Quaternion.Euler(0, 0, Sign(y - .54f) * s * 19 * (1 - j / 9f)), Tint(c, j % 2 == 0 ? .86f : 1));
                            }
                        }

                    return;
                }

                if (i == 98)
                {
                    for (int j = -7; j <= 7; j++)
                    {
                        float y = j * j * .009f;
                        V top = new V(j * .24f, y, 0);
                        Rod(top, top + new V(.241f, .009f * (2 * j + 1), 0), .009f, wood);
                        Q(top, top + V.right * .2f, top + new V(.1f, -.26f, 0), top, palette[5 + (j + 7) % 6]);
                    }

                    return;
                }

                if (i == 99)
                {
                    B(0, .68f, 0, 1.1f, 1.36f, .04f, c);
                    for (int j = -5; j <= 5; j++)
                        B(j * .098f, .68f, -.025f, .028f, 1.36f, .018f, cream);
                    return;
                }

                if (i == 89 || i == 96 || i == 97)
                {
                    float r = i == 89 ? .82f : i == 97 ? 1 : 1.55f;
                    B(0, .01f, 0, r, .02f, 2, c);
                    for (int j = -5; j <= 5; j++)
                        B(0, .023f, j * .17f, r, .005f, .04f, cream);
                    return;
                }

                B(0, .54f, 0, .8f, 1.08f, .05f, wood);
                B(0, .54f, -.031f, .73f, 1, .02f, cream);
                Ball(.132f, .798f, -.055f, .255f, .255f, .013f, i == 95 ? gold : clay, 24);
                void Folha(float x, float y, float endX, float endY, float width, float z, int cor)
                {
                    V a = new V(x, y, z), b = new V(endX, endY, z), n = V.Cross(V.forward, b - a).normalized * width;
                    for (int k = 0; k < 12; k++)
                    {
                        float lo = k / 12f, hi = (k + 1) / 12f;
                        V l = V.Lerp(a, b, lo), h = V.Lerp(a, b, hi);
                        Q(l + n * Sin(lo * PI), h + n * Sin(hi * PI), h - n * Sin(hi * PI), l - n * Sin(lo * PI), cor);
                    }
                }

                for (int k = 0; k < 5; k++)
                {
                    float side = k % 2 == 0 ? -1f : 1f;
                    Folha(-.074f, .082f + k * .068f, -.06f + side * .25f, .376f + .12f * k, .06f, -.059f - k * .001f, k % 2 == 1 ? green : ink);
                }

                for (int n = 0; n < 3; n++)
                    for (int j = 0; j < 22; j++)
                    {
                        float x0 = j / 22f, x1 = (j + 1f) / 22;
                        V Pt(float x, float y) => new V(-.35f + .7f * x, y, -.07f - n * .003f);
                        float Alt(float x) => .34f - .094f * n + .085f * Cos(x * 4.35f + n * 1.94f);
                        Q(Pt(x0, .064f), Pt(x1, .064f), Pt(x1, Alt(x1)), Pt(x0, Alt(x0)), n == 0 ? 0xe9aa41 : n == 1 ? 0xe67f36 : clay);
                    }
            }
            else
            {
                if (i == 111)
                {
                    foreach (int s in new[]
                    {
                        -1,
                        1
                    }

                    )
                        foreach (int t in new[]
                        {
                            -1,
                            1
                        }

                        )
                            B(s * 1.42f, 1.3f, t * 1.2f, .15f, 2.6f, .15f, c);
                    for (int a = -5; a <= 5; a++)
                        B(a * .317f, 2.66f, 0, .125f, .16f, 3, c);
                    foreach (int s in new[]
                    {
                        -1,
                        1
                    }

                    )
                        B(0, 2.5f, s * 1.2f, 3.5f, .19f, .14f, c);
                    return;
                }

                if (i == 108)
                {
                    B(0, .5f, 0, 1.1f, .1f, .15f, c);
                    B(-.49f, 0, 0, .12f, 1, .15f, c);
                    Rod(new V(-.49f, -.41f, 0), new V(.43f, .48f, 0), .073f, c);
                    return;
                }

                if (i == 100 || i == 103 || i == 113 || i == 119)
                {
                    float width = i == 100 ? .73f : i == 119 ? .58f : 1.35f;
                    for (int j = 0; j < 16; j++)
                        Bar(new V(0, (j + .5f) * .078f, 0), new V(width, .079f, .038f), Quaternion.Euler(i == 103 ? 52 : 27, 0, 0), c);
                    foreach (int s in new[]
                    {
                        1,
                        -1
                    }

                    )
                        B(s * width * .5f, .62f, 0, .06f, 1.32f, .09f, i == 113 ? cream : c);
                    if (i == 119)
                        B(0, .62f, 0, width, .13f, .13f, wood);
                    return;
                }

                if (i == 104)
                    Rail(2, 1, 0, c);
                else if (i == 107 || i == 112 || i == 114)
                {
                    Vase(.16f, i == 112 ? .84f : 2.8f, c, .71f);
                    Vase(.23f, .15f, cream);
                    if (i == 114)
                        B(.35f, 1.4f, 0, .22f, 2.8f, .22f, c);
                }
                else if (i == 101 || i == 102 || i == 115 || i == 116 || i == 110)
                {
                    B(0, .075f, 0, 1.73f, .15f, i == 116 ? 1.1f : .32f, c);
                    if (i == 110)
                        Plant(68);
                }
                else if (i == 118)
                    Rod(V.back * .04f, V.forward * .04f, .45f, c, -1, 16);
                else
                {
                    int n = i == 105 || i == 109 ? 1 : 8;
                    float H = i == 105 || i == 111 ? 2.45f : 1.22f;
                    for (int j = 0; j <= n; j++)
                        B((j / (float)n - .5f) * 1.3f, H / 2, 0, .071f, H, .078f, c);
                    for (int j = 0; j <= (i == 106 ? 7 : 1); j++)
                        B(0, j * H / (i == 106 ? 7 : 1), 0, 1.43f, .07f, .08f, c);
                }
            }
        }
    }
}
