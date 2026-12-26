using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha
{
    public partial class Jogo
    {
        readonly Color folha = new Color32(19, 72, 61, 255), cal = new Color32(255, 243, 210, 255), ipe = new Color32(255, 185, 39, 255), telha = new Color32(196, 73, 41, 255), barroUi = new Color32(112, 45, 32, 255), pale = new Color32(249, 224, 173, 255);
        Font dm, titleFont;
        Dictionary<string, Texture2D> pics = new Dictionary<string, Texture2D>();
        string[] groups =
        {
            "Construir",
            "Móveis",
            "Objetos",
            "Jardim",
            "Luzes",
            "Tecidos",
            "Detalhes",
            "Favoritos"
        };
        string[] icons =
        {
            "Parede",
            "Moveis",
            "Criar",
            "Jardim",
            "Flor",
            "Pintura",
            "Janela",
            "Cobogo"
        };
        string[] quests =
        {
            "Varanda para o café",
            "Sala de leitura",
            "Cozinha com quintal",
            "Jardim na entrada",
            "Sobrado com sacada",
            "Casa que filtra a luz"
        };
        string[] needs =
        {
            "Arco, assento e xícara sobre mesa",
            "Poltrona, livros e luminária",
            "Pia, fogão e planta",
            "Portão e três plantas",
            "Escada, andar superior e sacada",
            "Janela, cobogó e luz"
        };
        float U => Min(Screen.width / 1366f, Screen.height / 768f);

        float W => Screen.width / U;

        float H => Screen.height / U;

        bool Over()
        {
            var p = Input.mousePosition / U;
            return p.y > H - 156 && (visitar || terra || p.x < 597 && cat < 0 && sel == null && !placing) || p.y > H - 148 && p.x > W - (casa.quest >= 0 ? 562 : 195) || p.y < 119 || p.y > H - 92 || p.x < 333 && (cat >= 0 || sel != null);
        }

        void InitUI()
        {
            dm = Resources.Load<Font>("DMSans_700Bold");
            titleFont = Resources.Load<Font>("Fraunces_700Bold");
            foreach (var file in new[]
            {
                "Varanda",
                "Casinha",
                "Joao",
                "UIAjustes",
                "UICobogo",
                "UIContinuar",
                "UICriar",
                "UIDesfazer",
                "UIFlor",
                "UIFoto",
                "UIJanela",
                "UIJardim",
                "UIMoveis",
                "UIParede",
                "UIPintura",
                "UIPorta",
                "UISair",
                "UISalvo"
            }

            )
                pics[file] = Resources.Load<Texture2D>(file);
        }

        void Pic(string key, float x, float y, float w, float h)
        {
            GUI.DrawTexture(new Rect(x, y, w, h), pics[key], ScaleMode.ScaleToFit, true);
        }

        void Fill(Rect r, Color color, float radius = 14)
        {
            GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, radius);
        }

        void Card(float x, float y, float w, float h)
        {
            Fill(new Rect(x, y + 4, w, h), new Color(.21f, .105f, .06f, .44f), 22);
            Fill(new Rect(x, y, w, h), cal, 22);
        }

        void Txt(string text, float x, float y, float w, float h, int size = 18, bool title = false, bool left = false, Color? col = null)
        {
            var style = new GUIStyle
            {
                font = title ? titleFont : dm,
                fontSize = RoundToInt(size * typeSize),
                alignment = left ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter,
                wordWrap = true,
                clipping = TextClipping.Clip
            };
            style.normal.textColor = col ?? folha;
            GUI.Label(new Rect(x, y, w, h), text, style);
        }

        bool Btn(string s, float x, float y, float w, float h = 40, bool active = false, string icon = "", int size = 17)
        {
            var r = new Rect(x, y, w, h);
            bool hover = r.Contains(Event.current.mousePosition);
            Fill(r, hover ? ipe : active ? folha : pale, Min(h / 2, 14));
            bool click = GUI.Button(r, "", GUIStyle.none);
            if (icon != "")
            {
                if (active && !hover && icon != "Flor")
                    GUI.color = ipe;
                Pic("UI" + icon, x + 10, y + (h - 24) / 2, 24, 24);
                GUI.color = Color.white;
                x += 23;
                w -= 23;
            }

            Txt(s, x, y, w, h, size, false, false, active && !hover ? cal : folha);
            if (click)
                Sound(0);
            return click;
        }

        void OnGUI()
        {
            if (!dm || snap)
                return;
            GUI.matrix = Matrix4x4.Scale(new V(U, U, 1));
            GUI.depth = 0;
            if (menu)
            {
                GUI.DrawTexture(new Rect(0, 0, W, H), pics["Varanda"], ScaleMode.ScaleAndCrop);
                if (panel == "")
                    Home();
                else
                    Modal();
            }
            else if (paused)
            {
                Fill(new Rect(0, 0, W, H), new Color(.03f, .13f, .12f, .5f), 0);
                Modal();
            }
            else if (mode == 0)
                EditorUI();
            else if (mode == 3)
            {
                Card(W / 2 - 342, H - 75, 684, 52);
                Txt("Botão direito • olhar     WASD + Q/E • mover     Espaço • foto     Esc • voltar", W / 2 - 330, H - 75, 660, 52, 16);
            }
            else
            {
                Card(W / 2 - 262, H - 72, 524, 48);
                Txt(string.Concat(bindings.Take(4)) + "   Caminhar       " + bindings[7] + "   Câmera       " + bindings[6] + "   Foto       Esc   Construir", W / 2 - 258, H - 72, 516, 48, 15);
                if (hint != "")
                {
                    Card(W / 2 - 98, H * .64f, 196, 44);
                    Txt(bindings[4] + "    " + hint, W / 2 - 98, H * .64f, 196, 44);
                }
            }

            if (Time.unscaledTime < notify)
            {
                float w = Min(W - 60, Max(245, message.Length * 10 + 80));
                float yAviso = H - (placing || sel != null ? 222 : 177);
                Card((W - w) / 2, yAviso, w, 52);
                Pic("Joao", (W - w) / 2 + 14, yAviso + 5, 40, 40);
                Txt(message, (W - w) / 2 + 60, yAviso, w - 68, 52, 16);
            }
        }

        void Home()
        {
            float x = W * .213f, y = H * .39f;
            Pic("Casinha", x - 258, y - 189, 516, 166);
            var labels = new[]
            {
                "Continuar",
                "Nova casa",
                "Opções",
                "Sair"
            };
            bool saved = File.Exists(FileOf()) || File.Exists(FileOf(true));
            for (int j = 0; j < 4; j++)
            {
                var r = new Rect(x - 119, y + j * 67, 238, 53);
                bool hi = r.Contains(Event.current.mousePosition) || j == (saved ? 0 : 1);
                Fill(new Rect(r.x - 2, r.y + 1, 242, 56), barroUi, 29);
                Fill(new Rect(r.x - 3, r.y - 3, 244, 59), hi ? ipe : barroUi, 30);
                Fill(r, hi ? folha : cal, 27);
                if (hi)
                    Pic("UIFlor", r.x + 20, r.y + 16, 21, 21);
                Txt(labels[j], r.x, r.y, 238, 53, 23, false, false, hi ? cal : folha);
                if (GUI.Button(r, "", GUIStyle.none))
                {
                    Sound(0);
                    if (j == 3)
                        Application.Quit();
                    else
                        panel = labels[j];
                }
            }
        }

        float Slider(string label, float value, float min, float max, float x, float y, float width)
        {
            Txt(label, x, y, width, 26, 16, false, true);
            return GUI.HorizontalSlider(new Rect(x, y + 28, width, 23), value, min, max);
        }

        void Modal()
        {
            float x = W / 2 - 275, y = H / 2 - 288;
            Card(x, y, 550, 576);
            x += 32;
            y += 23;
            Txt(panel == "" ? "Uma pausa" : panel, x, y, 414, 50, 34, true, true);
            if (Btn("×", x + 438, y + 3, 46, 42, false, "", 26))
            {
                rebind = -1;
                if (panel == "")
                {
                    paused = false;
                }
                else
                    panel = "";
                return;
            }

            y += 71;
            if (panel == "Continuar" || panel == "Nova casa")
            {
                for (int i = 0; i < 3; i++)
                {
                    string saved = "Vazio";
                    int old = slot;
                    slot = i;
                    var paths = new[]
                    {
                        FileOf(),
                        FileOf(true)
                    }.OrderByDescending(File.GetLastWriteTimeUtc);
                    foreach (var path in paths)
                        if (File.Exists(path))
                        {
                            try
                            {
                                saved = Read(path).title;
                            }
                            catch
                            {
                                saved = "Recuperar";
                            }

                            break;
                        }

                    slot = old;
                    if (Btn("Espaço " + (i + 1) + "    ·    " + saved, x, y + i * 50, 486, 43, i == slot))
                        slot = i;
                }

                y += 178;
                if (panel == "Nova casa")
                {
                    Txt("Escolha a paisagem", x, y, 460, 38, 23, true, true);
                    for (int j = 0; j < 3; j++)
                        if (Btn(lots[j], x + 164 * j, y + 48, 157, 42, j == lot))
                            lot = j;
                    Txt("Começar neste espaço substitui o progresso automático ao salvar.", x, y + 102, 485, 50, 16);
                    if (Btn("Terreno vazio", x, y + 177, 211, 56))
                        New(false);
                    if (Btn(Bairro.Names[lot], x + 222, y + 177, 264, 56, true))
                        New(true);
                }
                else
                {
                    if (Btn("Última gravação", x, y, 486, 58, true))
                        Load();
                    if (Btn("Último salvamento manual", x, y + 74, 486, 51))
                        Load(true);
                }
            }
            else if (panel == "Controles")
            {
                Controls(x, y);
            }
            else if (panel == "Opções")
            {
                volume = Slider("Música", volume, 0, 1, x, y, 482);
                ambient = Slider("Natureza", ambient, 0, 1, x, y + 56, 482);
                effects = Slider("Efeitos e interface", effects, 0, 1, x, y + 112, 482);
                sense = Slider("Sensibilidade", sense, .3f, 2, x, y + 168, 482);
                day = Slider("Altura do sol", day, 18, 78, x, y + 224, 482);
                Lights();
                Volumes();
                if (Btn(Screen.fullScreen ? "Modo janela" : "Tela cheia", x, y + 285, 236))
                    Screen.fullScreen = !Screen.fullScreen;
                if (Btn("Pasta de fotos", x + 248, y + 285, 236))
                {
                    Directory.CreateDirectory(Path.Combine(Folder, "Fotos"));
                    Application.OpenURL(new System.Uri(Path.Combine(Folder, "Fotos")).AbsoluteUri);
                }

                if (Btn("Controles, texto e volumes", x, y + 332, 485, 40))
                {
                    panel = "Controles";
                }

                if (Btn("Salvar opções", x, y + 383, 485, 53, true))
                {
                    Persist();
                    PlayerPrefs.SetFloat("music", volume);
                    PlayerPrefs.SetFloat("nature", ambient);
                    PlayerPrefs.SetFloat("fx", effects);
                    PlayerPrefs.SetFloat("sense", sense);
                    PlayerPrefs.Save();
                    panel = "";
                }
            }
            else if (panel == "Encomendas")
            {
                for (int j = 0; j < 6; j++)
                {
                    bool done = (casa.done & (1 << j)) != 0;
                    if (Btn((done ? "Feita   " : "") + quests[j], x, y + 65 * j, 485, 36, casa.quest == j))
                    {
                        casa.quest = casa.quest == j ? -1 : j;
                        Changed();
                    }

                    Txt(needs[j], x, y + 65 * j + 36, 485, 25, 15);
                }

                if (Btn("Voltar à casa", x, y + 405, 485, 43, true))
                {
                    paused = false;
                    panel = "";
                }
            }
            else if (panel == "Personagem")
            {
                Txt("Tom de pele", x, y, 480, 40, 23, true, true);
                for (int i = 0; i < 4; i++)
                {
                    if (Btn((i + 1).ToString(), x + i * 122, y + 46, 110, 44, casa.skin == i))
                    {
                        casa.skin = i;
                        Dress();
                        Changed();
                    }

                    Fill(new Rect(x + i * 122 + 9, y + 57, 22, 22), Swatch(new[] { 0xffc28f, 0xd68e59, 0x955032, 0x603727 }[i]));
                }

                if (Btn("Cabelo   ·   " + (casa.hair + 1), x, y + 112, 480))
                {
                    casa.hair = (casa.hair + 1) % 4;
                    Dress();
                    Changed();
                }

                Txt("Cor da roupa", x, y + 178, 480, 40, 23, true, true);
                for (int i = 0; i < 24; i++)
                    if (Paint(i, x + i % 8 * 58, y + 226 + i / 8 * 42, 38))
                    {
                        casa.shirt = i;
                        Dress();
                        Changed();
                    }

                if (Btn("Passear", x, y + 381, 482, 50, true))
                    Mode(2);
            }
            else
            {
                if (Btn("Voltar à casa", x, y, 485, 48, true))
                    paused = false;
                if (Btn("Salvar", x, y + 61, 485, 48))
                {
                    Save();
                    paused = false;
                }

                if (Btn("Personagem", x, y + 122, 485, 48))
                    panel = "Personagem";
                if (Btn("Encomendas", x, y + 183, 485, 48))
                    panel = "Encomendas";
                if (Btn("Opções", x, y + 244, 485, 48))
                    panel = "Opções";
                if (Btn("Ir ao início", x, y + 305, 485, 48))
                {
                    if (dirty)
                        Save(true);
                    if (!dirty)
                    {
                        menu = true;
                        actor.SetActive(false);
                        Music();
                    }
                }

                Txt("WASD move a câmera. Gire com o botão direito e use a roda para aproximar. Shift libera o encaixe.", x, y + 372, 484, 77, 17);
            }
        }

        void New(bool sample)
        {
            Open(sample ? Bairro.Exemplo(lot) : new Casa { terrenoNatural = true, scene = lot, title = "Meu canto • " + lots[lot] });
            Note("Botão direito para girar • WASD para mover");
        }

        static Color Swatch(int n) => new Color32((byte)(n >> 16), (byte)(n >> 8), (byte)n, 255);
        bool Paint(int i, float x, float y, float size)
        {
            var r = new Rect(x, y, size, size);
            Fill(r, Swatch(Oficina.palette[i]), size / 2);
            return GUI.Button(r, "", GUIStyle.none);
        }

        void EditorUI()
        {
            Card(19, 17, 299, 63);
            Pic("Joao", 29, 24, 48, 48);
            Txt(casa.title, 85, 18, 218, 38, 22, true, true);
            Txt(dirty ? "Alterações recentes" : "Espaço " + (slot + 1), 86, 50, 208, 23, 14, false, true, telha);
            float x = W - 1018;
            Card(x, 17, 999, 63);
            if (Btn("−", x + 11, 28, 37))
                Level(-1);
            Txt(level == 0 ? "Térreo" : (level + 1) + "º andar", x + 50, 28, 93, 40, 16);
            if (Btn("+", x + 145, 28, 37))
                Level(1);
            if (Btn("Corte", x + 191, 28, 74, 40, cut))
            {
                cut = !cut;
                Sync();
            }

            if (Btn("Grade", x + 272, 28, 76, 40, grid))
            {
                grid = !grid;
                gridObj.SetActive(grid);
                gridObj.transform.position = V.up * (Y + .013f);
            }

            if (Btn("Desfazer", x + 355, 28, 117, 40, false, "Desfazer"))
                History(true);
            if (Btn("Refazer", x + 479, 28, 90))
                History(false);
            if (Btn("Salvar", x + 576, 28, 97, 40, false, "Salvo"))
                Save();
            if (Btn("Foto", x + 680, 28, 89, 40, false, "Foto"))
                Mode(3);
            if (Btn("Passear", x + 776, 28, 124, 40, true))
                Mode(1);
            if (Btn("Menu", x + 908, 28, 80))
                paused = true;
            float bar = W / 2 - 539;
            Card(bar, H - 105, 1078, 84);
            for (int i = 0; i < 8; i++)
            {
                var r = new Rect(bar + 9 + 132.5f * i, H - 98, 129, 70);
                bool on = cat == i || r.Contains(Event.current.mousePosition);
                if (on)
                    Fill(r, ipe, 16);
                Pic("UI" + icons[i], r.center.x - 15, r.y + 7, 30, 30);
                Txt(groups[i], r.x, r.y + 37, r.width, 27, 16);
                if (GUI.Button(r, "", GUIStyle.none))
                {
                    bool close = cat == i;
                    ResetTool();
                    Select(null);
                    cat = close ? -1 : i;
                    GUI.FocusControl(null);
                    Sound(0);
                }
            }

            BarraEspaco();
            if (terra || visitar)
                return;
            if (curving)
            {
                Card(W / 2 - 334, 95, 668, 45);
                Txt("Curvatura   " + preview.curve.ToString("0.00") + " m   ·   " + linked.Count + " vínculos   ·   Clique para aplicar   ·   Esc cancela", W / 2 - 329, 95, 658, 45, 16);
            }
            else if (placing || link != "")
            {
                Card(W / 2 - 334, 95, 668, 45);
                Txt(link != "" ? "Clique na peça que deve acompanhar a seleção   ·   Esc cancela" : (comodo ? "Cômodo" : tool) + "    ·    " + (dragging ? "Solte para terminar" : original != null || copying ? "Clique para colocar" : preview.wall || tool == "Piso" || tool == "Laje" || tool == "Muro" || tool == "Gradil" ? "Arraste para desenhar" : "Clique para colocar") + "    ·    R gira    ·    Esc cancela", W / 2 - 329, 95, 658, 45, 17);
            }
            else if (cat >= 0)
                Catalog();
            else if (sel != null)
                Inspector();
            if ((placing || sel != null) && link == "")
            {
                var p = placing ? preview : sel;
                var aviso = Escala.Aviso(p);
                float bx = W / 2 - 248;
                Card(bx, H - 163, 496, 47);
                Txt((comodo ? "Cômodo    ·    " : "") + Medida(p), bx + 5, H - 163, 486, 47, 16);
                if (aviso != "" && !placing && Time.unscaledTime >= notify)
                {
                    Card(bx, H - 214, 496, 42);
                    Txt(aviso, bx, H - 214, 496, 42, 16, false, false, telha);
                }
            }

            if (placing || link != "")
                return;
            if (casa.quest >= 0)
            {
                int j = casa.quest;
                bool done = Check(j);
                if (done && (casa.done & (1 << j)) == 0)
                {
                    casa.done |= 1 << j;
                    dirty = true;
                    Sound(3);
                    Note("Encomenda completa! Registre uma foto.");
                }

                if (Btn((done ? "Feita  " : "") + quests[j] + "   ·   " + needs[j], W - 550, 96, 530, 48, false, "Flor", 14))
                {
                    panel = "Encomendas";
                    paused = true;
                }
            }
            else if (Btn("Encomendas", W - 190, 96, 170, 40, false, "Flor"))
            {
                paused = true;
                panel = "Encomendas";
            }
        }

        bool Check(int j)
        {
            var ps = casa.pieces;
            bool Has(string k) => ps.Any(p => p.k == k);
            bool group(int g) => ps.Any(p => Oficina.Index(p) >= 0 && Oficina.Group(Oficina.Index(p)) == g);
            switch (j)
            {
                case 0:
                    return Has("Arco") && ps.Any(p => Oficina.Index(p) >= 0 && Oficina.Index(p) < 8) && ps.Any(p => p.k == "Xícara" && ps.Any(t => t.id == p.parent && t.k.Contains("Mesa")));
                case 1:
                    return Has("Poltrona") && Has("Livros") && group(3);
                case 2:
                    return Has("Pia") && Has("Fogão") && group(2);
                case 3:
                    return Has("Portão") && ps.Count(p => Oficina.Group(Oficina.Index(p)) == 2) >= 3;
                case 4:
                    return Has("Escada") && ps.Any(p => p.k == "Sacada" && p.pos.y >= 3);
                default:
                    return Has("Cobogó") && Has("Janela") && group(3);
            }
        }

        void Level(int inc)
        {
            int old = level;
            level = Clamp(level + inc, 0, 6);
            focus.y += (level - old) * Escala.Andar;
            gridObj.transform.position = V.up * (Y + .013f);
            Select(null);
            Sync();
        }

        void Catalog()
        {
            Card(19, 93, 304, H - 217);
            Txt(groups[cat], 37, 103, 220, 39, 26, true, true);
            if (Btn("×", 264, 103, 40, 36))
            {
                ResetTool();
                return;
            }

            var st = new GUIStyle(GUI.skin.textField)
            {
                font = dm,
                fontSize = 17,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(9, 5, 2, 2)
            };
            search = GUI.TextField(new Rect(35, 151, 271, 38), search, 32, st);
            if (search == "")
                Txt("Buscar…", 48, 151, 194, 38, 16, false, true, Color.white);
            var names = (cat == 0 ? Oficina.build : Oficina.items).Where(k => (cat == 0 || cat == 7 && PlayerPrefs.GetInt("fav" + k) == 1 || cat < 7 && Oficina.Group(System.Array.IndexOf(Oficina.items, k)) == cat - 1) && k.ToLowerInvariant().Contains(search.ToLowerInvariant())).ToList();
            scroll = GUI.BeginScrollView(new Rect(32, 199, 281, H - 337), scroll, new Rect(0, 0, 254, Max(80, ((names.Count + 1) / 2) * 121)));
            string chosen = null;
            for (int i = 0; i < names.Count; i++)
            {
                var k = names[i];
                float y = (i / 2) * 121, x = i % 2 * 128;
                if (y + 121 < scroll.y || y > scroll.y + H - 336)
                    continue;
                var r = new Rect(x, y, 122, 115);
                bool hover = r.Contains(Event.current.mousePosition);
                Fill(r, hover ? ipe : pale);
                Miniatura(k, new Rect(x + 22, y + 3, 78, 78));
                Txt(k, x + 3, y + 77, 116, 36, 14);
                if (cat != 0)
                {
                    string id = "fav" + k;
                    bool fav = PlayerPrefs.GetInt(id) == 1;
                    if (Btn(fav ? "♥" : "+", x + 94, y + 4, 25, 25, fav, "", 16))
                        PlayerPrefs.SetInt(id, fav ? 0 : 1);
                }

                if (GUI.Button(r, "", GUIStyle.none))
                {
                    chosen = k;
                    Sound(0);
                }
            }

            if (names.Count == 0)
                Txt("Nenhuma peça aqui", 0, 4, 250, 45);
            GUI.EndScrollView();
            if (chosen != null)
            {
                GUI.FocusControl(null);
                Begin(chosen);
            }
        }

        void Inspector()
        {
            var p = sel;
            Card(19, 93, 304, H - 217);
            Txt(p.k, 34, 103, 226, 41, 23, true, true);
            if (Btn("×", 264, 103, 40, 36))
            {
                Select(null);
                return;
            }

            scroll = GUI.BeginScrollView(new Rect(30, 150, 283, H - 285), scroll, new Rect(0, 0, 259, 1230));
            float y = 0;
            if (Btn("Mover", 2, y, 123, 39, true))
            {
                Begin(p.k, p);
                GUI.EndScrollView();
                return;
            }

            if (Btn("Duplicar", 131, y, 123, 39))
            {
                Begin(p.k, p, true);
                GUI.EndScrollView();
                return;
            }

            y += 45;
            if (Btn("Girar 15°", 2, y, 123, 37))
                Modify(p, a => a.yaw += 15);
            if (Btn("Excluir", 131, y, 123, 37))
            {
                Remove();
                GUI.EndScrollView();
                return;
            }

            y += 43;
            if (Btn(p.parent != "" ? "Soltar vínculo" : "Vincular outra peça", 2, y, 252, 38))
            {
                if (p.parent != "")
                    Modify(p, a => a.parent = "");
                else
                    link = p.id;
            }

            y += 49;
            void Row(string label, float value, float step, float min, float max, System.Action<Peca, float> set)
            {
                Txt(label, 4, y, 116, 33, 16, false, true);
                if (Btn("−", 115, y, 32, 32))
                    Modify(p, a => set(a, Clamp(value - step, min, max)));
                Txt(value.ToString("0.##"), 149, y, 68, 32, 15);
                if (Btn("+", 219, y, 32, 32))
                    Modify(p, a => set(a, Clamp(value + step, min, max)));
                y += 38;
            }

            Row("Elevação", p.pos.y, .1f, -.5f, 21, (a, v) => a.pos.y = v);
            if (Oficina.Index(p) < 0)
            {
                Row("Largura", p.w, .25f, .25f, 22, (a, v) => Escala.Redimensionar(a, v));
                Row("Altura", p.h, .1f, .1f, 8, (a, v) => a.h = v);
                Row("Fundo", p.d, p.wall ? .05f : .25f, .08f, 20, (a, v) => a.d = v);
                if (p.wall)
                {
                    string[] choices =
                    {
                        "Parede",
                        "Arco",
                        "Porta",
                        "Janela"
                    };
                    for (int i = 0; i < 4; i++)
                    {
                        var kind = choices[i];
                        if (Btn(kind, 2 + i % 2 * 129, y + i / 2 * 39, 123, 34, p.k == kind))
                            Modify(p, a =>
                            {
                                a.k = kind;
                                a.open = false;
                                Escala.Abertura(a);
                                a.count = 1;
                            });
                    }

                    y += 81;
                    if (Btn("Curvar com o mouse", 2, y, 251, 37))
                    {
                        Begin(p.k, p);
                        curving = true;
                        GUI.EndScrollView();
                        return;
                    }

                    y += 42;
                    if (Btn("Piso pelo contorno", 2, y, p.k == "Parede" ? 167 : 251, 36, false, "", 15))
                    {
                        BuildFloor(p);
                        GUI.EndScrollView();
                        return;
                    }

                    if (p.k == "Parede" && Btn("Dividir", 173, y, 80, 36))
                    {
                        Split(p);
                        GUI.EndScrollView();
                        return;
                    }

                    y += 43;
                }

                if (p.wall || p.k == "Sacada" || p.k == "Piso" && (p.shape == null || p.shape.Count == 0))
                    Row("Curvatura", p.curve, .2f, -5, 5, (a, v) => a.curve = v);
                if (p.wall && p.k != "Parede")
                {
                    Row("Vão (m)", p.Vao, .05f, .28f, p.w * .94f / p.Modulos, Escala.FixarVao);
                    Row("Topo (m)", p.Topo, .05f, p.Peitoril + .4f, p.h - .14f, (a, v) => a.lintel = v);
                    if (p.k == "Janela")
                        Row("Peitoril", p.Peitoril, .05f, .15f, p.Topo - .38f, (a, v) => a.sill = v);
                    Row("Posição", p.offset, .1f, -1, 1, (a, v) => a.offset = v);
                    Row("Flecha", p.rise, .1f, 0, 4, (a, v) => a.rise = v);
                }

                if (p.k == "Arco")
                    Row("Arcos", p.count, 1, 1, 8, (a, v) => a.count = (int)v);
            }
            else
                Row("Escala", p.scale, .1f, .2f, 4, (a, v) => a.scale = v);
            if (p.k == "Porta" || p.k == "Janela" || p.k == "Portão" || Oficina.Group(Oficina.Index(p)) == 3)
            {
                if (Btn(p.open ? "Fechar / apagar" : "Abrir / acender", 2, y, 251, 36))
                    Modify(p, a => a.open = !a.open);
                y += 43;
            }

            string[] families =
            {
                "Reboco",
                "Madeira",
                "Cerâmica",
                "Ladrilho",
                "Pedra",
                "Tecido"
            };
            string mat = p.finish == 0 ? "Natural" : families[(p.finish - 1) / 4] + " " + ((p.finish - 1) % 4 + 1);
            if (Btn("‹", 2, y, 36, 36))
                Modify(p, a => a.finish = (a.finish + 24) % 25);
            Txt(mat, 42, y, 168, 36, 16);
            if (Btn("›", 216, y, 36, 36))
                Modify(p, a => a.finish = (a.finish + 1) % 25);
            y += 43;
            Txt("Cor da peça", 4, y, 240, 29, 17, false, true);
            y += 34;
            for (int i = 0; i < 24; i++)
                if (Paint(i, 3 + i % 8 * 31, y + (i / 8) * 32, 27))
                    Modify(p, a => a.color = Oficina.palette[i]);
            if (p.k == "Janela" || p.k == "Porta")
            {
                y += 103;
                Txt("Esquadria", 4, y, 240, 29, 17, false, true);
                y += 33;
                for (int i = 0; i < 24; i++)
                    if (Paint(i, 3 + i % 8 * 31, y + (i / 8) * 32, 27))
                        Modify(p, a => a.trim = Oficina.palette[i]);
            }

            GUI.EndScrollView();
        }
    }
}
