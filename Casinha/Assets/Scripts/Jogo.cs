using UnityEngine;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using V = UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace Casinha
{
    public partial class Jogo : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartGame()
        {
            new GameObject("Casinha").AddComponent<Jogo>();
        }

        Casa casa;
        Camera cam;
        Light sol;
        Material barro;
        GameObject world, ghost, outline, gridObj;
        Dictionary<string, GameObject> objects = new Dictionary<string, GameObject>();
        Dictionary<string, string> cache = new Dictionary<string, string>();
        List<string> undo = new List<string>(), redo = new List<string>();
        Peca sel, preview, original;
        string tool = "", link = "", message = "", panel = "", search = "";
        string[] lots =
        {
            "Serra",
            "Rua",
            "Litoral"
        };
        int slot, mode, lot, level, cat = -1;
        bool menu = true, grid = true, cut, placing, dragging, dirty, paused;
        float notify, autosave, yaw = -12, pitch = 21, dist = 16, day = 45;
        V focus = new V(0, 1, -1), start;
        Vector2 scroll;
        string Folder => Application.persistentDataPath;

        string FileOf(bool auto = false) => Path.Combine(Folder, "Casa" + slot + (auto ? ".auto" : "") + ".json");
        void Note(string s)
        {
            message = s;
            notify = Time.unscaledTime + 3;
        }

        void Start()
        {
            foreach (var c in FindObjectsByType<Camera>())
                c.enabled = false;
            foreach (var l in FindObjectsByType<Light>())
                l.enabled = false;
            Physics.queriesHitBackfaces = true;
            cam = new GameObject("Olhar").AddComponent<Camera>();
            cam.nearClipPlane = .035f;
            cam.farClipPlane = 140;
            cam.clearFlags = CameraClearFlags.Skybox;
            RenderSettings.skybox = new Material(Resources.Load<Shader>("Ceu"));
            cam.backgroundColor = new Color(.48f, .79f, .91f);
            cam.gameObject.AddComponent<AudioListener>();
            sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional;
            sol.intensity = 1.18f;
            sol.color = new Color(1, .935f, .82f);
            sol.shadows = LightShadows.Soft;
            sol.shadowStrength = .87f;
            sol.shadowBias = .22f;
            sol.shadowNormalBias = .24f;
            RenderSettings.sun = sol;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(.97f, .88f, .73f);
            RenderSettings.fogStartDistance = 16;
            RenderSettings.fogEndDistance = 66;
            barro = new Material(Resources.Load<Shader>("Barro"));
            Settings();
            slot = PlayerPrefs.GetInt("slot", 0);
            InitUI();
            InitSound();
            Application.targetFrameRate = 60;
            testing = Environment.GetCommandLineArgs().Contains("-verificar");
            if (testing)
                StartCoroutine(Verificar());
        }

        GameObject Show(Forma f, string name, bool solid = true)
        {
            var o = new GameObject(name);
            var mesh = f.Mesh();
            o.AddComponent<MeshFilter>().sharedMesh = mesh;
            o.AddComponent<MeshRenderer>().sharedMaterial = barro;
            if (solid && mesh.vertexCount > 0)
                o.AddComponent<MeshCollider>().sharedMesh = mesh;
            return o;
        }

        void Drop(GameObject o)
        {
            if (!o)
                return;
            o.SetActive(false);
            var mf = o.GetComponent<MeshFilter>();
            if (mf)
                Destroy(mf.sharedMesh);
            Destroy(o);
        }

        GameObject Model(Peca p, bool solid)
        {
            var f = new Oficina();
            f.Make(p);
            var o = Show(f, p.id, solid);
            var props = new MaterialPropertyBlock();
            props.SetFloat("_Finish", p.finish);
            o.GetComponent<Renderer>().SetPropertyBlock(props);
            o.transform.SetPositionAndRotation(p.pos, p.Rotation);
            o.transform.localScale = V.one * p.scale;
            if (p.k == "Portão" && p.open)
                o.transform.RotateAround(p.End(-1), V.up, 92);
            return o;
        }

        readonly Vector4[] lamps = new Vector4[8];
        void Sync()
        {
            Mundo();
            int lights = 0;
            var keys = new HashSet<string>();
            foreach (var p in casa.pieces)
            {
                keys.Add(p.id);
                string data = JsonUtility.ToJson(p);
                if (!cache.TryGetValue(p.id, out var old) || old != data)
                {
                    if (objects.TryGetValue(p.id, out var ob))
                        Drop(ob);
                    objects[p.id] = Model(p, true);
                    cache[p.id] = data;
                }

                if (lights < 8 && p.open && Oficina.Group(Oficina.Index(p)) == 3)
                    lamps[lights++] = p.pos + V.up * .72f * p.scale;
                objects[p.id].SetActive(!cut || mode != 0 || p.pos.y < Y + 2.9f && !p.roof);
            }

            barro.SetVectorArray("_Lamps", lamps);
            barro.SetInt("_LampCount", lights);
            foreach (string id in objects.Keys.Where(id => !keys.Contains(id)).ToArray())
            {
                Drop(objects[id]);
                cache.Remove(id);
                objects.Remove(id);
            }

            Highlight();
            Contato();
            Physics.SyncTransforms();
        }

        float Y => level * Escala.Andar;

        void Highlight()
        {
            Drop(outline);
            if (sel == null || !objects.TryGetValue(sel.id, out var obj) || mode != 0 || !obj.activeSelf)
                return;
            var bounds = obj.GetComponent<MeshFilter>().sharedMesh.bounds;
            var f = new Forma();
            var lo = bounds.min - V.one * .021f;
            var hi = bounds.max + V.one * .021f;
            foreach (float x in new[]
            {
                lo.x,
                hi.x
            }

            )
                foreach (float z in new[]
                {
                    lo.z,
                    hi.z
                }

                )
                {
                    V a = new V(x, lo.y + .04f, z);
                    f.Rod(a, a + new V(Sign(bounds.center.x - x) * Min(.32f, bounds.size.x / 2), 0, 0), .025f, 0xffb927);
                    f.Rod(a, a + new V(0, 0, Sign(bounds.center.z - z) * Min(.32f, bounds.size.z / 2)), .025f, 0xffb927);
                    f.Rod(a, a + V.up * .25f, .025f, 0xffb927);
                }

            outline = Show(f, "Foco", false);
            outline.transform.SetPositionAndRotation(sel.pos, sel.Rotation);
            outline.transform.localScale = V.one * sel.scale;
        }

        void Open(Casa house)
        {
            casa = house;
            menu = false;
            lot = house.scene;
            panel = "";
            mode = level = 0;
            cut = paused = dirty = false;
            ResetTool();
            sel = null;
            undo.Clear();
            redo.Clear();
            Mundo(true);
            grid = false;
            Grade();
            VistaRua();
            notify = 0;
            if (casa.pieces.Count == 0)
            {
                focus = new V(0, 0, 0);
                pitch = 41;
                dist = 18;
            }

            Sync();
            Spawn();
            Lights();
            CameraEdit();
            Music();
        }

        bool two => casa.pieces.Any(p => p.pos.y >= Escala.Andar && p.wall);

        void Lights()
        {
            sol.transform.rotation = Quaternion.Euler(day, 34, 0);
            sol.color = Color.Lerp(new Color(1, .78f, .53f), new Color(1, .975f, .91f), InverseLerp(15, 65, day));
        }

        string State() => JsonUtility.ToJson(casa);
        void Remember(string old)
        {
            if (old == State())
                return;
            undo.Add(old);
            if (undo.Count > 64)
                undo.RemoveAt(0);
            redo.Clear();
            Changed();
        }

        void Changed()
        {
            dirty = true;
            autosave = Time.unscaledTime + 6;
            Sync();
            Sound(1);
        }

        void History(bool back)
        {
            var a = back ? undo : redo;
            var b = back ? redo : undo;
            if (a.Count == 0)
                return;
            ResetTool();
            sel = null;
            b.Add(State());
            casa = JsonUtility.FromJson<Casa>(a[a.Count - 1]);
            a.RemoveAt(a.Count - 1);
            Changed();
            Note(back ? "Ação desfeita" : "Ação refeita");
        }

        void Save(bool auto = false)
        {
            if (testing)
                return;
            try
            {
                Write(FileOf(auto), State());
                dirty = false;
                PlayerPrefs.SetInt("slot", slot);
                PlayerPrefs.Save();
                Note(auto ? "Salvo automaticamente" : "Casa salva");
                Sound(3);
            }
            catch (Exception e)
            {
                Note("Falha ao salvar. Verifique o espaço livre.");
                Debug.LogWarning(e.Message);
                autosave = Time.unscaledTime + 30;
            }
        }

        public static void Write(string path, string json)
        {
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, json);
            Read(tmp);
            if (File.Exists(path))
                File.Replace(tmp, path, path + ".bak");
            else
                File.Move(tmp, path);
        }

        public static Casa Read(string path)
        {
            var c = JsonUtility.FromJson<Casa>(File.ReadAllText(path));
            if (c == null || c.version != 1 || c.pieces == null || c.scene < 0 || c.scene > 2 || c.pieces.Count > 6000)
                throw new InvalidDataException();
            if (c.relevo != null && (c.relevo.Count > 240 || c.relevo.Any(m => m == null || !(m.raio >= 1 && m.raio <= 5 && Abs(m.delta) <= .25f && Abs(m.x) <= 20 && Abs(m.z) <= 20))))
                throw new InvalidDataException();
            var ids = new HashSet<string>();
            foreach (var p in c.pieces)
                if (p == null || string.IsNullOrEmpty(p.id) || !ids.Add(p.id) || !(p.w > 0 && p.w <= 50 && p.d > 0 && p.d <= 50 && p.h > 0 && p.h <= 20 && p.scale > 0 && p.scale <= 6 && p.pos.sqrMagnitude < 10000 && p.count >= 1 && p.count <= 12))
                    throw new InvalidDataException();
            if (c.quest < -1 || c.quest >= 6 || c.skin < 0 || c.shirt < 0 || c.hair < 0)
                throw new InvalidDataException();
            var parents = c.pieces.ToDictionary(p => p.id, p => p.parent);
            foreach (var p in c.pieces)
            {
                if (!(Abs(p.offset) <= 1 && p.lintel >= 0 && p.lintel <= 20 && p.sill >= 0 && p.sill <= 10) || p.shape != null && p.shape.Count > 0 && Oficina.Triangles(p.shape) == null)
                    throw new InvalidDataException();
                if (p.finish < 0 || p.finish > 24 || !(Abs(p.curve) <= 5 && Abs(p.yaw) < 1e7f && p.opening >= 0 && p.opening <= 1 && p.rise >= 0 && p.rise <= 8) || !Oficina.build.Contains(p.k) && Oficina.Index(p) < 0)
                    throw new InvalidDataException();
                int depth = 0;
                string key = p.parent;
                while (!string.IsNullOrEmpty(key))
                {
                    if (!parents.TryGetValue(key, out key) || ++depth > 128)
                        throw new InvalidDataException();
                }
            }

            return c;
        }

        void Load(bool manual = false)
        {
            var paths = new[]
            {
                FileOf(),
                FileOf(true)
            }.Where(x => !manual || x == FileOf()).OrderByDescending(File.GetLastWriteTimeUtc).ToList();
            foreach (var x in paths.Concat(paths.Select(p => p + ".bak")))
            {
                if (!File.Exists(x))
                    continue;
                Casa c;
                try
                {
                    c = Read(x);
                }
                catch
                {
                    continue;
                }

                Open(c);
                Note(x.EndsWith(".bak") ? "Cópia recuperada" : c.title);
                return;
            }

            Note("Nenhuma casa válida neste espaço");
        }

        void OnApplicationQuit()
        {
            if (!menu && dirty)
                Save(true);
        }

        bool copying, curving;
        readonly List<GameObject> curves = new List<GameObject>();
        void ClearCurves()
        {
            foreach (var o in curves)
                Drop(o);
            curves.Clear();
        }

        void Bend(float curve)
        {
            curve = Clamp(Round(curve * 20f) / 20f, -5, 5);
            if (preview.curve == curve && curves.Count > 0)
                return;
            preview.curve = curve;
            Redraw();
            ClearCurves();
            foreach (var child in linked)
                if (child.wall || child.k == "Sacada" || child.k == "Piso")
                {
                    var copy = child.Copy();
                    copy.curve = curve;
                    objects[child.id].GetComponent<Renderer>().enabled = false;
                    curves.Add(Model(copy, false));
                }
        }

        readonly List<Peca> linked = new List<Peca>();
        void RestorePreview()
        {
            ClearCurves();
            curving = false;
            if (original != null && objects.TryGetValue(original.id, out var root))
                root.SetActive(true);
            foreach (var p in linked)
            {
                var o = objects[p.id];
                o.transform.SetPositionAndRotation(p.pos, p.Rotation);
                o.GetComponent<Collider>().enabled = true;
                o.GetComponent<Renderer>().enabled = true;
            }

            linked.Clear();
        }

        void MovePreview()
        {
            ghost.transform.SetPositionAndRotation(preview.pos, preview.Rotation);
            if (original == null)
                return;
            var delta = preview.Rotation * Quaternion.Inverse(original.Rotation);
            foreach (var p in linked)
                objects[p.id].transform.SetPositionAndRotation(preview.pos + delta * (p.pos - original.pos), delta * p.Rotation);
        }

        void ResetTool()
        {
            RestorePreview();
            visitar = terra = comodo = false;
            Drop(anel);
            anel = null;
            copying = false;
            Drop(ghost);
            ghost = null;
            preview = original = null;
            tool = link = "";
            placing = dragging = false;
            cat = -1;
            search = "";
            scroll = Vector2.zero;
        }

        void Modify(Peca p, Action<Peca> change)
        {
            string before = State();
            var old = p.Copy();
            change(p);
            if (p.wall && p.k != "Parede" && (p.w * p.opening / (p.k == "Arco" ? p.count : 1) < .25f || p.h < .68f))
            {
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(old), p);
                Note("O vão precisa de mais espaço na parede");
                return;
            }

            Follow(old, p);
            Remember(before);
        }

        void Follow(Peca a, Peca b, HashSet<string> visited = null)
        {
            if (visited == null)
                visited = new HashSet<string>();
            if (!visited.Add(a.id))
                return;
            var delta = b.Rotation * Quaternion.Inverse(a.Rotation);
            foreach (var child in casa.pieces.Where(x => x.parent == a.id))
            {
                var prev = child.Copy();
                child.pos = b.pos + delta * (child.pos - a.pos);
                child.yaw += b.yaw - a.yaw;
                if (child.wall || child.roof || child.k == "Sacada" || child.k == "Piso")
                {
                    if (a.w != b.w)
                        child.w = Clamp(child.w + b.w - a.w, .3f, 25);
                    if (a.curve != b.curve)
                        child.curve = b.curve;
                }

                Follow(prev, child, visited);
            }
        }

        void Remove()
        {
            if (sel == null)
                return;
            link = "";
            string before = State();
            foreach (var p in casa.pieces)
                if (p.parent == sel.id)
                    p.parent = "";
            casa.pieces.Remove(sel);
            sel = null;
            Remember(before);
        }

        void Select(Peca p)
        {
            if (link != "" && p != null)
            {
                var parent = casa.pieces.Find(x => x.id == link);
                var a = parent;
                while (a != null)
                {
                    if (a == p)
                    {
                        Note("Vínculo circular");
                        return;
                    }

                    a = casa.pieces.Find(x => x.id == a.parent);
                }

                Modify(p, x => x.parent = link);
                link = "";
                Note("Vínculo criado");
            }

            sel = p;
            scroll = Vector2.zero;
            Highlight();
        }

        void Begin(string k, Peca target = null, bool duplicate = false)
        {
            ResetTool();
            tool = k;
            copying = duplicate;
            original = duplicate ? null : target;
            preview = target?.Copy() ?? Oficina.Default(k);
            if (duplicate)
            {
                preview.id = Guid.NewGuid().ToString("N");
                preview.parent = "";
            }

            if (original != null)
            {
                objects[original.id].SetActive(false);
                var ids = new HashSet<string>
                {
                    original.id
                };
                int size;
                do
                {
                    size = ids.Count;
                    foreach (var child in casa.pieces)
                        if (ids.Contains(child.parent) && ids.Add(child.id))
                        {
                            linked.Add(child);
                            objects[child.id].GetComponent<Collider>().enabled = false;
                        }
                }
                while (size < ids.Count);
                Physics.SyncTransforms();
            }

            placing = true;
            cat = -1;
            dragging = false;
            sel = null;
            Highlight();
            Redraw();
        }

        void Redraw()
        {
            Drop(ghost);
            ghost = Model(preview, false);
        }

        void Confirm()
        {
            if (preview == null)
                return;
            if (preview.wall && preview.k != "Parede" && (preview.w * preview.opening / (preview.k == "Arco" ? preview.count : 1) < .25f || preview.h < .68f))
            {
                Note("Aumente a parede para acomodar o vão");
                dragging = false;
                return;
            }

            if (comodo && (preview.w < 2.4f || preview.d < 2.4f))
            {
                Note("Cômodo • arraste pelo menos 2,40 m de cada lado");
                dragging = false;
                return;
            }

            string aviso = Escala.Aviso(preview);
            if (aviso != "")
                Note(aviso);
            if (ghost && casa.pieces.Any(p => p.k == "Escada" && p != original && objects[p.id].GetComponent<Renderer>().bounds.Intersects(ghost.GetComponent<Renderer>().bounds)))
                Note("Confira se a escada ficou livre para passagem");
            string before = State();
            RestorePreview();
            if (original == null)
                casa.pieces.Add(preview);
            else
            {
                int i = casa.pieces.IndexOf(original);
                casa.pieces[i] = preview;
                Follow(original, preview);
            }

            if (comodo)
                GerarComodo(preview);
            sel = preview;
            ResetTool();
            Remember(before);
        }

        void CameraEdit()
        {
            var r = Quaternion.Euler(pitch, yaw, 0);
            cam.transform.SetPositionAndRotation(focus - r * V.forward * dist, r);
            cam.orthographic = planta;
            cam.orthographicSize = dist * .57f;
            cam.fieldOfView = 50;
        }

        bool Ray(out RaycastHit hit) => Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out hit, 140);
        bool testing;
        void Edit()
        {
            if (Input.GetMouseButton(1) && !planta)
            {
                yaw += Input.GetAxis("Mouse X") * 4 * sense;
                pitch = Clamp(pitch - Input.GetAxis("Mouse Y") * 3 * sense, 2, 89);
            }

            var dir = Quaternion.Euler(0, yaw, 0);
            V move = dir * new V(Axis(3, 1), 0, Axis(0, 2));
            if (!Input.GetKey(KeyCode.LeftControl))
                focus += move * Time.deltaTime * dist * (gentle ? .23f : .41f);
            if (Input.GetMouseButton(2))
                focus -= dir * new V(Input.GetAxis("Mouse X"), 0, Input.GetAxis("Mouse Y")) * dist * .039f;
            focus.x = Clamp(focus.x, -22, 22);
            focus.z = Clamp(focus.z, -22, 22);
            if (!Over())
                dist = Clamp(dist * Mathf.Exp(-Input.mouseScrollDelta.y * .13f), 1, 44);
            CameraEdit();
            if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.Z))
                History(true);
            if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.Y))
                History(false);
            if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.S))
                Save();
            if (Input.GetKeyDown(KeyCode.Delete) && !placing)
                Remove();
            if (!curving && Input.GetKeyDown(bindings[5]))
            {
                if (placing)
                {
                    preview.yaw += 15;
                }
                else if (sel != null)
                    Modify(sel, x => x.yaw += 15);
            }

            if (Over())
            {
                if (dragging && Input.GetMouseButtonUp(0))
                    dragging = false;
                return;
            }

            if (visitar)
            {
                if (Input.GetMouseButtonDown(0) && !Entrar(cam.ScreenPointToRay(Input.mousePosition)))
                    Note("Escolha um piso livre, com espaço para ficar em pé");
                return;
            }

            if (terra)
            {
                DesenharTerra(cam.ScreenPointToRay(Input.mousePosition));
                return;
            }

            bool hit = Ray(out var h);
            if (!placing)
            {
                if (Input.GetMouseButtonDown(0))
                    Select(hit ? casa.pieces.Find(x => x.id == h.collider.name) : null);
                return;
            }

            var ray = cam.ScreenPointToRay(Input.mousePosition);
            if (!new Plane(V.up, V.up * Y).Raycast(ray, out float t))
                return;
            V pos = ray.GetPoint(t);
            if (curving)
            {
                Bend(-(Quaternion.Inverse(original.Rotation) * (pos - original.pos)).z);
                if (Input.GetMouseButtonDown(0))
                    Confirm();
                return;
            }

            bool prop = Oficina.Index(preview) >= 0;
            bool onSurface = prop && hit && h.normal.y > .48f && h.collider.gameObject != world && h.collider.name != preview.id && !Input.GetKey(KeyCode.LeftShift);
            if (onSurface)
            {
                pos = h.point;
                preview.parent = h.collider.name;
            }
            else if (prop)
                preview.parent = "";
            if (grid && !Input.GetKey(KeyCode.LeftShift))
            {
                pos.x = Round(pos.x / passo) * passo;
                pos.z = Round(pos.z / passo) * passo;
            }

            pos.x = Clamp(pos.x, -20, 20);
            pos.z = Clamp(pos.z, -20, 20);
            if (!onSurface && prop && level == 0 && Oficina.Group(Oficina.Index(preview)) == 2)
                pos.y = Paisagem.Altura(casa, pos.x, pos.z);
            bool line = preview.wall || tool == "Muro" || tool == "Gradil";
            if (line && !Input.GetKey(KeyCode.LeftShift))
                foreach (var a in casa.pieces)
                    if (a.wall && a != original)
                    {
                        if ((a.End(-1) - pos).magnitude < .27f)
                            pos = a.End(-1);
                        if ((a.End(1) - pos).magnitude < .27f)
                            pos = a.End(1);
                    }

            if (!dragging)
            {
                preview.pos = pos;
                if (!prop && original != null)
                    preview.pos.y = original.pos.y;
                else if (preview.roof)
                    preview.pos.y += Escala.Andar;
                else if (tool == "Abóbada")
                    preview.pos.y += 2;
                MovePreview();
                if (Input.GetMouseButtonDown(0))
                {
                    if (original == null && !copying && (line || tool == "Piso" || tool == "Laje"))
                    {
                        start = pos;
                        dragging = true;
                    }
                    else
                        Confirm();
                }
            }
            else
            {
                V dif = pos - start;
                preview.pos = (pos + start) * .5f;
                if (line)
                {
                    preview.w = Clamp(dif.magnitude, .32f, 24);
                    if (tool == "Porta" || tool == "Janela")
                        Escala.Abertura(preview);
                    preview.yaw = -Atan2(dif.z, dif.x) * Rad2Deg;
                }
                else
                {
                    preview.w = Clamp(Abs(dif.x), .2f, 24);
                    preview.d = Clamp(Abs(dif.z), .2f, 24);
                }

                Redraw();
                if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonDown(0))
                {
                    if (dif.magnitude > .31f)
                        Confirm();
                    else
                        dragging = false;
                }
            }
        }
    }
}
