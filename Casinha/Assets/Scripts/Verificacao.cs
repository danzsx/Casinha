using System.Collections;
using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;
using System.Linq;
using V = UnityEngine.Vector3;

namespace Casinha
{
    public partial class Jogo
    {
        IEnumerator Tela(string file)
        {
            yield return new WaitForEndOfFrame();
            var cap = ScreenCapture.CaptureScreenshotAsTexture();
            if (cap == null || cap.GetPixels32().All(c => c.r < 2 && c.g < 2 && c.b < 2))
            {
                if (cap)
                    Destroy(cap);
                Debug.Log("Captura fora da tela " + file);
                var target = RenderTexture.GetTemporary(Screen.width, Screen.height, 24);
                cam.targetTexture = target;
                yield return null;
                yield return new WaitForEndOfFrame();
                var saved = RenderTexture.active;
                RenderTexture.active = target;
                cap = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
                cap.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
                cap.Apply();
                RenderTexture.active = saved;
                cam.targetTexture = null;
                RenderTexture.ReleaseTemporary(target);
            }

            File.WriteAllBytes(file, cap.EncodeToPNG());
            Destroy(cap);
        }

        IEnumerator Limite()
        {
            yield return new WaitForSecondsRealtime(60);
            Debug.LogError("Ensaio interrompido");
            Application.Quit(1);
        }

        IEnumerator Verificar()
        {
            StartCoroutine(Limite());
            string path = Path.GetFullPath("Verificacao");
            Directory.CreateDirectory(path);
            yield return new WaitForSecondsRealtime(.7f);
            yield return Tela(Path.Combine(path, "Inicio.png"));
            yield return new WaitForSecondsRealtime(.55f);
            foreach (var name in Oficina.items.Concat(Oficina.build))
            {
                var f = new Oficina();
                f.Make(Oficina.Default(name));
                if (f.v.Count == 0)
                    throw new System.Exception(name);
            }

            string antigo = Path.Combine(path, "Antes", "Reforma.json");
            if (File.Exists(antigo))
            {
                var salva = Read(antigo);
                Open(salva);
                Debug.Log("Legado OK " + casa.pieces.Count + " peças");
            }

            for (int i = 0; i < 3; i++)
            {
                Open(Bairro.Exemplo(i));
                yield return new WaitForSecondsRealtime(1);
                yield return Tela(Path.Combine(path, "Casa" + i + ".png"));
                if (i == 0)
                {
                    Planta();
                    yield return null;
                    yield return Tela(Path.Combine(path, "Planta.png"));
                    if (!Entrar(new Ray(new V(-1.8f, 2.4f, -1.25f), V.down)))
                        throw new System.Exception("Ponto livre de visita");
                    Olhar(Quaternion.identity);
                    if (Abs(cam.transform.position.y - actor.transform.position.y - Escala.Olhos) > .01f)
                        throw new System.Exception("Altura dos olhos");
                    Mode(2);
                    Olhar(Quaternion.identity);
                    if (cam.transform.position.z < -2.94f)
                        throw new System.Exception("Câmera na parede");
                    Debug.Log("Visita e câmera OK");
                    Mode(0);
                    Planta();
                    Spawn();
                }

                yield return new WaitForSecondsRealtime(.55f);
                if (i == 0)
                {
                    Mode(1);
                    Walk();
                    yield return new WaitForSecondsRealtime(.6f);
                    yield return Tela(Path.Combine(path, "Rua.png"));
                    yield return new WaitForSecondsRealtime(.6f);
                    Mode(2);
                    Walk();
                    yield return new WaitForSecondsRealtime(.5f);
                    Mode(0);
                    cat = 1;
                    yield return new WaitForSecondsRealtime(.64f);
                    yield return Tela(Path.Combine(path, "Moveis.png"));
                    cat = 0;
                    yield return new WaitForSecondsRealtime(.64f);
                    yield return Tela(Path.Combine(path, "Editor.png"));
                    yield return new WaitForSecondsRealtime(.55f);
                    cat = -1;
                }

                var door = casa.pieces.First(p => p.k == "Porta");
                Modify(door, x => x.open = true);
                Mode(1);
                for (int k = 0; k < 79; k++)
                    cc.Move(new V(0, -.016f, .095f));
                var onde = actor.transform.position;
                if (onde.z < -1.8f)
                    Debug.LogError("Entrada bloqueada " + i + " " + onde);
                Debug.Log("Entrada " + i + " " + onde);
                snap = true;
                alturaSuave = float.NaN;
                Olhar(Quaternion.Euler(8, 63, 0));
                yield return null;
                yield return Tela(Path.Combine(path, i == 0 ? "Sala.png" : "Sala" + i + ".png"));
                if (i == 0)
                {
                    var ponto = actor.transform.position;
                    cc.enabled = false;
                    actor.transform.position = new V(.27f, .01f, -1.42f);
                    Olhar(Quaternion.Euler(10, 58, 0));
                    yield return null;
                    yield return Tela(Path.Combine(path, "Janela.png"));
                    actor.transform.position = ponto;
                    cc.enabled = true;
                }

                for (int k = 0; k < 58; k++)
                    cc.Move(new V(0, -.014f, .095f));
                Debug.Log("Cozinha " + i + " " + actor.transform.position);
                if (actor.transform.position.z < 3.8f)
                    Debug.LogError("Circulação bloqueada");
                Olhar(Quaternion.Euler(8, 34, 0));
                yield return null;
                yield return Tela(Path.Combine(path, "Cozinha" + i + ".png"));
                Mode(2);
                Olhar(Quaternion.Euler(11, 32, 0));
                yield return null;
                yield return Tela(Path.Combine(path, "Pessoa" + i + ".png"));
                snap = false;
                Mode(0);
                if (i == 2)
                {
                    snap = true;
                    cam.transform.SetPositionAndRotation(new V(-1.57f, 1.64f, -4.24f), Quaternion.Euler(3, 171, 0));
                    cam.fieldOfView = 65;
                    yield return null;
                    yield return Tela(Path.Combine(path, "Mar.png"));
                    snap = false;
                    CameraEdit();
                }

                if (i == 1)
                {
                    var balcony = casa.pieces.First(p => p.k == "Sacada");
                    var arch = casa.pieces.First(p => p.id == balcony.parent);
                    Begin(arch.k, arch);
                    curving = true;
                    Bend(.8f);
                    ResetTool();
                    if (balcony.curve != 0)
                        throw new System.Exception("Cancelar curva");
                    Begin(arch.k, arch);
                    curving = true;
                    Bend(.35f);
                    Confirm();
                    arch = sel;
                    if (Abs(balcony.curve - .35f) > .01f)
                        throw new System.Exception("Curvatura");
                    Modify(balcony, p => p.parent = "");
                    Modify(arch, p => p.curve = .58f);
                    if (Abs(balcony.curve - .35f) > .01f)
                        throw new System.Exception("Vínculo solto");
                    Mode(1);
                    cc.enabled = false;
                    actor.transform.position = new V(-4.43f, .05f, -1.91f);
                    cc.enabled = true;
                    for (int k = 0; k < 122; k++)
                        cc.Move(new V(0, -.02f, .05f));
                    if (actor.transform.position.y >= 2.9f)
                        Debug.Log("Chegada da escada " + actor.transform.position);
                    else
                        Debug.LogError("Escada bloqueada");
                    snap = true;
                    alturaSuave = float.NaN;
                    Olhar(Quaternion.Euler(6, 93, 0));
                    yield return null;
                    yield return Tela(Path.Combine(path, "Andar.png"));
                    snap = false;
                    Mode(0);
                    if (!Entrar(new Ray(new V(1.54f, 5.4f, .1f), V.down)))
                        throw new System.Exception("Visita no sobrado");
                    snap = true;
                    Olhar(Quaternion.Euler(9, 13, 0));
                    yield return null;
                    yield return Tela(Path.Combine(path, "Quarto.png"));
                    snap = false;
                    Mode(0);
                }

                var table = casa.pieces.First(p => p.k == "Mesa lateral");
                var cup = casa.pieces.First(p => p.parent == table.id);
                var oldCup = cup.pos;
                Begin(table.k, table);
                preview.pos += V.forward;
                MovePreview();
                if (V.Distance(objects[cup.id].transform.position, oldCup + V.forward) > .001f)
                    throw new System.Exception("Prévia");
                ResetTool();
                if (objects[cup.id].transform.position != oldCup)
                    throw new System.Exception("Cancelar");
                Begin(table.k, table);
                preview.pos += V.forward;
                Confirm();
                if (V.Distance(cup.pos, oldCup + V.forward) > .001f)
                    throw new System.Exception("Vínculos");
                History(true);
                var a = casa.pieces.First(p => p.k == "Arco");
                var current = State();
                Modify(a, b => b.pos += V.back * .5f);
                string moved = State();
                History(true);
                if (State() != current)
                    throw new System.Exception("Desfazer");
                History(false);
                if (State() != moved)
                    throw new System.Exception("Refazer");
                string file = Path.Combine(path, "teste.json");
                Write(file, current);
                Write(file, moved);
                if (JsonUtility.ToJson(Read(file)) != moved || JsonUtility.ToJson(Read(file + ".bak")) != current)
                    throw new System.Exception("Gravação");
                File.WriteAllText(file, "{");
                bool caught = false;
                try
                {
                    Read(file);
                }
                catch
                {
                    caught = true;
                }

                if (!caught)
                    throw new System.Exception("Arquivo");
                dirty = false;
                Debug.Log("TESTE OK " + i + " peças " + casa.pieces.Count);
            }

            Open(new Casa { terrenoNatural = true });
            var vazio = State();
            Pincel(new V(5, 0, 3));
            History(true);
            if (vazio != State())
                throw new System.Exception("Histórico de relevo");
            History(false);
            if (Paisagem.Altura(casa, 5, 3) < .16f)
                throw new System.Exception("Elevação");
            Begin("Piso");
            comodo = true;
            preview.w = 5;
            preview.d = 4;
            Confirm();
            snap = true;
            cam.transform.SetPositionAndRotation(new V(-2.12f, 1.18f, -6.57f), Quaternion.Euler(5, 34, 0));
            cam.fieldOfView = 63;
            yield return null;
            yield return Tela(Path.Combine(path, "Comodo.png"));
            snap = false;
            string terreno = Path.Combine(path, "Lote.json");
            Write(terreno, State());
            if (JsonUtility.ToJson(Read(terreno)) != State())
                throw new System.Exception("Gravação do relevo");
            var novaPorta = casa.pieces.First(p => p.k == "Porta");
            Escala.Redimensionar(novaPorta, 8);
            if (Abs(novaPorta.Vao - Escala.Porta) > .01f || casa.pieces.Count != 5)
                throw new System.Exception("Cômodo");
            History(true);
            if (casa.pieces.Count != 0)
                throw new System.Exception("Desfazer cômodo");
            Mode(1);
            cc.enabled = false;
            actor.transform.position = new V(5, .72f, 3);
            cc.enabled = true;
            for (int k = 0; k < 45; k++)
                cc.Move(V.down * .021f);
            if (Abs(actor.transform.position.y - .19f) > .07f)
                throw new System.Exception("Colisão do relevo");
            Debug.Log("Colisão no terreno " + actor.transform.position);
            Mode(0);
            Debug.Log("Escala, relevo, cômodo OK");
            Open(new Casa());
            var origin = casa.Add("Parede", 0, -2, 0, 0, 6);
            origin.curve = .35f;
            casa.Add("Janela", 3, 0, 0, -90, 4);
            casa.Add("Parede", 0, 2, 0, 180, 6);
            casa.Add("Porta", -3, 0, 0, 90, 4);
            Sync();
            BuildFloor(origin);
            if (casa.pieces.Count != 5 || casa.pieces.Last().shape.Count < 10)
                throw new System.Exception("Piso");
            for (int j = 0; j < 20; j++)
            {
                var before = State();
                var p = casa.pieces[0];
                Begin(p.k, p);
                preview.pos += V.right * .02f;
                MovePreview();
                Confirm();
                var after = State();
                History(true);
                if (State() != before)
                    throw new System.Exception("Histórico");
                History(false);
                if (State() != after || objects.Count != 5)
                    throw new System.Exception("Reforma");
            }

            Debug.Log("Contorno e 20 reformas OK");
            Open(Bairro.Exemplo(0));
            snap = true;
            cam.transform.SetPositionAndRotation(new V(-.36f, 1.39f, -14.65f), Quaternion.Euler(-4, 0, 0));
            cam.fieldOfView = 45;
            yield return null;
            yield return Tela(Path.Combine(path, "Fachada.png"));
            snap = false;
            var roof = casa.pieces.Last(p => p.roof);
            var houseRoof = casa.pieces.First(p => p.roof);
            float footprint = houseRoof.d;
            Modify(roof, p => p.d += .5f);
            Modify(casa.pieces.First(p => p.k == "Janela"), p => p.trim = 0x28754e);
            Modify(casa.pieces.First(p => p.k == "Arco"), p => p.w += .15f);
            string proof = Path.Combine(path, "Reforma.json");
            Write(proof, State());
            var reform = Read(proof);
            if (State() != JsonUtility.ToJson(reform) || houseRoof.d != footprint)
                throw new System.Exception("Reforma da fachada");
            Open(reform);
            Debug.Log("Reforma da fachada OK");
            while (casa.pieces.Count < 300)
            {
                int i = casa.pieces.Count;
                casa.Add(Oficina.items[i % 60], (i % 20) - 10, i / 20 - 6);
            }

            Sync();
            yield return new WaitForSecondsRealtime(.85f);
            float[] frames = new float[180];
            var meshes = objects.Values.Select(o => o.GetComponent<MeshFilter>().sharedMesh).ToArray();
            Debug.Log($"Geometria das peças: {meshes.Sum(m => (long)m.vertexCount)} vértices e {meshes.Sum(m => (long)m.GetIndexCount(0)/3)} triângulos");
            for (int i = 0; i < frames.Length; i++)
            {
                yaw += .55f;
                CameraEdit();
                yield return null;
                frames[i] = Time.unscaledDeltaTime * 1000;
            }

            Debug.Log(Screen.width + "x" + Screen.height + " " + SystemInfo.graphicsDeviceName);
            System.Array.Sort(frames);
            Debug.Log("300 objetos, 180 quadros em ms, mediana " + frames[90] + " p95 " + frames[170]);
            Debug.Log("CASINHA TESTES CONCLUÍDOS");
            Application.Quit();
        }
    }
}
