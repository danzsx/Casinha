using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Casinha.Core;
using Casinha.Catalog;
using Casinha.Architecture;
using Casinha.World;
using Casinha.Audio;
using Casinha.Platform;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha.Interaction
{
    /// <summary>
    /// Controla edição, câmera orbital/planta, posicionamento, vínculos, curvatura e relevo,
    /// registrando mutações no CommandHistory (Command Pattern).
    /// </summary>
    public sealed class BuildEditorController
    {
        readonly GameSession session;
        readonly WorldSceneRenderer renderer;
        readonly SoundscapeController sound;
        readonly UserPreferences prefs;
        readonly Camera cam;

        public float Yaw { get; set; } = -12f;
        public float Pitch { get; set; } = 21f;
        public float Dist { get; set; } = 16f;
        public V Focus { get; set; } = new V(0, 1, -1);

        V dragStart;
        GameObject ghost;
        GameObject terrainRing;
        readonly List<GameObject> curvePreviews = new List<GameObject>();
        readonly List<Peca> linkedChildren = new List<Peca>();

        float savedPitch, savedYaw, savedDist;
        V savedFocus;
        int savedLevel;
        bool savedCut;

        public int LinkedCount => linkedChildren.Count;

        public BuildEditorController(GameSession session, WorldSceneRenderer renderer, SoundscapeController sound, UserPreferences prefs, Camera cam)
        {
            this.session = session;
            this.renderer = renderer;
            this.sound = sound;
            this.prefs = prefs;
            this.cam = cam;
        }

        public bool HasUpperFloor => session.ActiveCasa.pieces.Any(p => p.pos.y >= Escala.Andar && p.wall);

        public void ApplyCamera()
        {
            var r = Quaternion.Euler(Pitch, Yaw, 0);
            cam.transform.SetPositionAndRotation(Focus - r * V.forward * Dist, r);
            cam.orthographic = session.IsPlanView;
            cam.orthographicSize = Dist * 0.57f;
            cam.fieldOfView = 50f;
        }

        public void ResetToEmptyLotView()
        {
            Focus = V.zero;
            Pitch = 41f;
            Dist = 18f;
            ApplyCamera();
        }

        public void ViewStreet()
        {
            session.IsPlanView = false;
            session.Cutaway = false;
            session.Level = 0;
            bool alto = HasUpperFloor;
            Focus = new V(0, alto ? 3.13f : 2.06f, -3.7f);
            Yaw = -12f;
            Pitch = alto ? 2.7f : 1f;
            Dist = alto ? 16.5f : session.Lot == 2 ? 14.1f : 12.35f;
            renderer.SetGridTransform(0f, session.ShowGrid);
            ApplyCamera();
        }

        public void TogglePlanView()
        {
            if (!session.IsPlanView)
            {
                savedFocus = Focus;
                savedLevel = session.Level;
                savedPitch = Pitch;
                savedYaw = Yaw;
                savedDist = Dist;
                savedCut = session.Cutaway;
                Pitch = 90f;
                Yaw = 0f;
                Dist = Max(Dist, 21.5f);
                Focus = new V(0, session.FloorY, 0);
                session.Cutaway = true;
                session.IsPlanView = true;
            }
            else
            {
                Focus = savedFocus + V.up * (session.FloorY - savedLevel * Escala.Andar);
                Pitch = savedPitch;
                Yaw = savedYaw;
                Dist = savedDist;
                session.Cutaway = savedCut;
                session.IsPlanView = false;
            }

            renderer.Sync(session);
            ApplyCamera();
        }

        public void ChangeLevel(int delta)
        {
            int old = session.Level;
            session.Level = Clamp(session.Level + delta, 0, 6);
            Focus += V.up * ((session.Level - old) * Escala.Andar);
            renderer.SetGridTransform(session.FloorY, session.ShowGrid);
            Select(null);
            renderer.Sync(session);
        }

        void ClearCurvePreviews()
        {
            foreach (var o in curvePreviews)
                WorldSceneRenderer.DropObject(o);
            curvePreviews.Clear();
        }

        public void BendPreview(float curve)
        {
            if (session.PreviewPiece == null)
                return;
            curve = Clamp(Round(curve * 20f) / 20f, -5f, 5f);
            if (Approximately(session.PreviewPiece.curve, curve) && curvePreviews.Count > 0)
                return;

            session.PreviewPiece.curve = curve;
            RedrawGhost();
            ClearCurvePreviews();
            foreach (var child in linkedChildren)
            {
                if (child.wall || child.k == "Sacada" || child.k == "Piso")
                {
                    var copy = child.Copy();
                    copy.curve = curve;
                    if (renderer.PieceObjects.TryGetValue(child.id, out var go) && go)
                        go.GetComponent<Renderer>().enabled = false;
                    curvePreviews.Add(renderer.BuildPieceObject(copy, false));
                }
            }
        }

        void RestorePreviewState()
        {
            ClearCurvePreviews();
            session.IsCurving = false;
            if (session.OriginalPiece != null && renderer.PieceObjects.TryGetValue(session.OriginalPiece.id, out var root) && root)
                root.SetActive(true);

            foreach (var p in linkedChildren)
            {
                if (!renderer.PieceObjects.TryGetValue(p.id, out var o) || !o)
                    continue;
                o.transform.SetPositionAndRotation(p.pos, p.Rotation);
                var col = o.GetComponent<Collider>();
                if (col) col.enabled = true;
                var ren = o.GetComponent<Renderer>();
                if (ren) ren.enabled = true;
            }
            linkedChildren.Clear();
        }

        public void MovePreview()
        {
            if (!ghost || session.PreviewPiece == null)
                return;
            ghost.transform.SetPositionAndRotation(session.PreviewPiece.pos, session.PreviewPiece.Rotation);
            if (session.OriginalPiece == null)
                return;
            var delta = session.PreviewPiece.Rotation * Quaternion.Inverse(session.OriginalPiece.Rotation);
            foreach (var p in linkedChildren)
                if (renderer.PieceObjects.TryGetValue(p.id, out var o) && o)
                    o.transform.SetPositionAndRotation(session.PreviewPiece.pos + delta * (p.pos - session.OriginalPiece.pos), delta * p.Rotation);
        }

        public void ResetTool()
        {
            RestorePreviewState();
            session.IsPickEntryMode = false;
            session.IsTerrainTool = false;
            session.IsRoomTool = false;
            WorldSceneRenderer.DropObject(terrainRing);
            terrainRing = null;
            session.IsCopying = false;
            WorldSceneRenderer.DropObject(ghost);
            ghost = null;
            session.PreviewPiece = null;
            session.OriginalPiece = null;
            session.ActiveTool = "";
            session.PendingLinkParentId = "";
            session.IsPlacing = false;
            session.IsDragging = false;
        }

        public void RedrawGhost()
        {
            WorldSceneRenderer.DropObject(ghost);
            ghost = session.PreviewPiece != null ? renderer.BuildPieceObject(session.PreviewPiece, false) : null;
        }

        public void BeginPlacement(string keyOrStableId, Peca target = null, bool duplicate = false)
        {
            ResetTool();
            session.ActiveTool = CatalogRegistry.ResolveLegacyName(keyOrStableId);
            session.IsCopying = duplicate;
            session.OriginalPiece = duplicate ? null : target;
            session.PreviewPiece = target != null ? target.Copy() : CatalogRegistry.CreateDefaultPiece(keyOrStableId);
            if (duplicate)
            {
                session.PreviewPiece.id = Guid.NewGuid().ToString("N");
                session.PreviewPiece.parent = "";
            }

            if (session.OriginalPiece != null && renderer.PieceObjects.TryGetValue(session.OriginalPiece.id, out var origObj))
            {
                origObj.SetActive(false);
                var ids = new HashSet<string> { session.OriginalPiece.id };
                int size;
                do
                {
                    size = ids.Count;
                    foreach (var child in session.ActiveCasa.pieces)
                    {
                        if (ids.Contains(child.parent) && ids.Add(child.id))
                        {
                            linkedChildren.Add(child);
                            if (renderer.PieceObjects.TryGetValue(child.id, out var childObj) && childObj)
                            {
                                var col = childObj.GetComponent<Collider>();
                                if (col) col.enabled = false;
                            }
                        }
                    }
                }
                while (size < ids.Count);
                Physics.SyncTransforms();
            }

            session.IsPlacing = true;
            session.IsDragging = false;
            session.SelectedPiece = null;
            renderer.UpdateSelectionHighlight(session);
            RedrawGhost();
        }

        public bool ModifyPiece(Peca target, Action<Peca> mutate, string label = "Alterar peça")
        {
            if (target == null)
                return false;

            var before = target.Copy();
            var candidate = target.Copy();
            mutate(candidate);
            if (candidate.wall && candidate.k != "Parede" &&
                (candidate.w * candidate.opening / (candidate.k == "Arco" ? candidate.count : 1) < 0.25f || candidate.h < 0.68f))
            {
                session.Notify("O vão precisa de mais espaço na parede");
                return false;
            }

            var diffs = WallOperations.BuildLinkedDiffs(session.ActiveCasa, target, before, candidate);
            session.History.Execute(new ModifyPiecesCommand(session.ActiveCasa, diffs, label));
            CommitChange();
            return true;
        }

        public void ConfirmPlacement()
        {
            var preview = session.PreviewPiece;
            if (preview == null)
                return;

            if (preview.wall && preview.k != "Parede" &&
                (preview.w * preview.opening / (preview.k == "Arco" ? preview.count : 1) < 0.25f || preview.h < 0.68f))
            {
                session.Notify("Aumente a parede para acomodar o vão");
                session.IsDragging = false;
                return;
            }

            if (session.IsRoomTool && (preview.w < 2.4f || preview.d < 2.4f))
            {
                session.Notify("Cômodo • arraste pelo menos 2,40 m de cada lado");
                session.IsDragging = false;
                return;
            }

            string aviso = Escala.Aviso(preview);
            if (!string.IsNullOrEmpty(aviso))
                session.Notify(aviso);

            if (ghost && session.ActiveCasa.pieces.Any(p => p.k == "Escada" && p != session.OriginalPiece &&
                renderer.PieceObjects.TryGetValue(p.id, out var st) && st &&
                st.GetComponent<Renderer>().bounds.Intersects(ghost.GetComponent<Renderer>().bounds)))
            {
                session.Notify("Confira se a escada ficou livre para passagem");
            }

            var original = session.OriginalPiece;
            bool isRoom = session.IsRoomTool;
            RestorePreviewState();

            if (original == null)
            {
                var added = new List<Peca> { preview };
                if (isRoom)
                    added.AddRange(WallOperations.CreateRoomWalls(preview));
                session.History.Execute(new AddPiecesCommand(session.ActiveCasa, added, isRoom ? "Criar cômodo" : "Colocar " + preview.k));
                session.SelectedPiece = preview;
            }
            else
            {
                var before = original.Copy();
                var diffs = WallOperations.BuildLinkedDiffs(session.ActiveCasa, original, before, preview);
                session.History.Execute(new ModifyPiecesCommand(session.ActiveCasa, diffs, "Mover " + original.k));
                session.SelectedPiece = original;
            }

            ResetTool();
            CommitChange();
        }

        public void RemoveSelected()
        {
            if (session.SelectedPiece == null)
                return;
            session.PendingLinkParentId = "";
            var cmd = new RemovePieceCommand(session.ActiveCasa, session.SelectedPiece);
            session.SelectedPiece = null;
            session.History.Execute(cmd);
            CommitChange();
        }

        public void Select(Peca p)
        {
            if (!string.IsNullOrEmpty(session.PendingLinkParentId) && p != null)
            {
                var parent = session.ActiveCasa.pieces.Find(x => x.id == session.PendingLinkParentId);
                var cursor = parent;
                while (cursor != null)
                {
                    if (cursor == p)
                    {
                        session.Notify("Vínculo circular");
                        return;
                    }
                    cursor = session.ActiveCasa.pieces.Find(x => x.id == cursor.parent);
                }

                string parentId = session.PendingLinkParentId;
                ModifyPiece(p, x => x.parent = parentId, "Vincular peça");
                session.PendingLinkParentId = "";
                session.Notify("Vínculo criado");
            }

            session.SelectedPiece = p;
            renderer.UpdateSelectionHighlight(session);
            session.RaiseSelectionChanged();
        }

        public void SplitWall(Peca wall)
        {
            if (!WallOperations.TryCreateSplitCommand(session.ActiveCasa, wall, out var cmd, out var newHalf, out var err))
            {
                session.Notify(err);
                return;
            }

            session.History.Execute(cmd);
            CommitChange();
            Select(newHalf);
        }

        public void BuildFloorFromContour(Peca wall)
        {
            if (!WallOperations.TryCreateContourFloorCommand(session.ActiveCasa, wall, out var cmd, out var floor, out var err))
            {
                session.Notify(err);
                return;
            }

            session.History.Execute(cmd);
            Select(floor);
            CommitChange();
            session.Notify("Piso criado pelo contorno das paredes");
        }

        public bool ApplyTerrainStamp(V point)
        {
            var casa = session.ActiveCasa;
            if (casa.relevo.Count >= 240)
            {
                session.Notify("Limite de 240 intervenções neste lote");
                return false;
            }

            float r = session.BrushRadius;
            bool ocupado = casa.pieces.Any(p =>
                (p.k == "Piso" || p.k == "Sacada" || p.k == "Laje") && p.pos.y < 0.5f &&
                renderer.PieceObjects.TryGetValue(p.id, out var go) && go &&
                go.GetComponent<Renderer>().bounds.SqrDistance(new V(point.x, p.pos.y, point.z)) < r * r * 0.9f);

            if (ocupado || point.z - r < -7.5f || Abs(point.x) + r > 20f || point.z + r > 20f)
            {
                session.Notify("Deixe o pincel dentro do lote, longe dos pisos e da calçada");
                return false;
            }

            var plants = casa.pieces
                .Where(p => CatalogRegistry.IsPlant(p) && string.IsNullOrEmpty(p.parent) &&
                            Abs(p.pos.y - Paisagem.Altura(casa, p.pos.x, p.pos.z)) < 0.18f)
                .ToList();

            var stamp = new Colina { x = point.x, z = point.z, raio = r, delta = session.BrushDelta };
            var tempList = new List<(Peca plant, float oldY, float newY)>();

            // Calcular nova altura para cada planta após o carimbo
            casa.relevo.Add(stamp);
            foreach (var pl in plants)
            {
                float oldY = pl.pos.y;
                float newY = Paisagem.Altura(casa, pl.pos.x, pl.pos.z);
                tempList.Add((pl, oldY, newY));
            }
            casa.relevo.RemoveAt(casa.relevo.Count - 1);

            session.History.Execute(new AddTerrainStampCommand(casa, stamp, tempList));
            CommitChange();
            return true;
        }

        public bool Undo()
        {
            ResetTool();
            session.SelectedPiece = null;
            if (!session.History.Undo(out _))
                return false;
            CommitChange();
            session.Notify("Ação desfeita");
            return true;
        }

        public bool Redo()
        {
            ResetTool();
            session.SelectedPiece = null;
            if (!session.History.Redo(out _))
                return false;
            CommitChange();
            session.Notify("Ação refeita");
            return true;
        }

        void CommitChange()
        {
            session.MarkDirty();
            renderer.Sync(session);
            sound.PlayTap(1);
        }

        public void Tick(bool pointerOverUi, Func<Ray, bool> onPickEntry, Action onQuickSave)
        {
            if (Input.GetMouseButton(1) && !session.IsPlanView)
            {
                Yaw += Input.GetAxis("Mouse X") * 4f * prefs.MouseSensitivity;
                Pitch = Clamp(Pitch - Input.GetAxis("Mouse Y") * 3f * prefs.MouseSensitivity, 2f, 89f);
            }

            var dir = Quaternion.Euler(0, Yaw, 0);
            V move = dir * new V(prefs.Axis(3, 1), 0, prefs.Axis(0, 2));
            if (!Input.GetKey(KeyCode.LeftControl))
                Focus += move * Time.deltaTime * Dist * (prefs.GentleMovement ? 0.23f : 0.41f);
            if (Input.GetMouseButton(2))
                Focus -= dir * new V(Input.GetAxis("Mouse X"), 0, Input.GetAxis("Mouse Y")) * Dist * 0.039f;

            Focus = new V(Clamp(Focus.x, -22f, 22f), Focus.y, Clamp(Focus.z, -22f, 22f));
            if (!pointerOverUi)
                Dist = Clamp(Dist * Exp(-Input.mouseScrollDelta.y * 0.13f), 1f, 44f);
            ApplyCamera();

            if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.Z))
                Undo();
            if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.Y))
                Redo();
            if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.S))
                onQuickSave?.Invoke();
            if (Input.GetKeyDown(KeyCode.Delete) && !session.IsPlacing)
                RemoveSelected();

            if (!session.IsCurving && Input.GetKeyDown(prefs.Bindings[5]))
            {
                if (session.IsPlacing && session.PreviewPiece != null)
                    session.PreviewPiece.yaw += 15f;
                else if (session.SelectedPiece != null)
                    ModifyPiece(session.SelectedPiece, x => x.yaw += 15f, "Girar peça");
            }

            if (pointerOverUi)
            {
                if (session.IsDragging && Input.GetMouseButtonUp(0))
                    session.IsDragging = false;
                return;
            }

            if (session.IsPickEntryMode)
            {
                if (Input.GetMouseButtonDown(0) && (onPickEntry == null || !onPickEntry(cam.ScreenPointToRay(Input.mousePosition))))
                    session.Notify("Escolha um piso livre, com espaço para ficar em pé");
                return;
            }

            if (session.IsTerrainTool)
            {
                TickTerrainBrush(cam.ScreenPointToRay(Input.mousePosition));
                return;
            }

            bool hit = Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out var h, 140f);
            if (!session.IsPlacing)
            {
                if (Input.GetMouseButtonDown(0))
                    Select(hit ? session.ActiveCasa.pieces.Find(x => x.id == h.collider.name) : null);
                return;
            }

            var ray = cam.ScreenPointToRay(Input.mousePosition);
            if (!new Plane(V.up, V.up * session.FloorY).Raycast(ray, out float t))
                return;
            V pos = ray.GetPoint(t);

            if (session.IsCurving && session.OriginalPiece != null)
            {
                BendPreview(-(Quaternion.Inverse(session.OriginalPiece.Rotation) * (pos - session.OriginalPiece.pos)).z);
                if (Input.GetMouseButtonDown(0))
                    ConfirmPlacement();
                return;
            }

            var preview = session.PreviewPiece;
            bool prop = CatalogRegistry.IsCatalogProp(preview);
            bool onSurface = prop && hit && h.normal.y > 0.48f && h.collider.gameObject != renderer.TerrainObject &&
                             h.collider.name != preview.id && !Input.GetKey(KeyCode.LeftShift);
            if (onSurface)
            {
                pos = h.point;
                preview.parent = h.collider.name;
            }
            else if (prop)
            {
                preview.parent = "";
            }

            if (session.ShowGrid && !Input.GetKey(KeyCode.LeftShift))
            {
                pos.x = Round(pos.x / session.GridStep) * session.GridStep;
                pos.z = Round(pos.z / session.GridStep) * session.GridStep;
            }

            pos.x = Clamp(pos.x, -20f, 20f);
            pos.z = Clamp(pos.z, -20f, 20f);

            if (!onSurface && prop && session.Level == 0 && CatalogRegistry.IsPlant(preview))
                pos.y = Paisagem.Altura(session.ActiveCasa, pos.x, pos.z);

            bool line = preview.wall || session.ActiveTool == "Muro" || session.ActiveTool == "Gradil";
            if (line && !Input.GetKey(KeyCode.LeftShift))
            {
                foreach (var a in session.ActiveCasa.pieces)
                {
                    if (a.wall && a != session.OriginalPiece)
                    {
                        if ((a.End(-1f) - pos).magnitude < 0.27f)
                            pos = a.End(-1f);
                        if ((a.End(1f) - pos).magnitude < 0.27f)
                            pos = a.End(1f);
                    }
                }
            }

            if (!session.IsDragging)
            {
                preview.pos = pos;
                if (!prop && session.OriginalPiece != null)
                    preview.pos.y = session.OriginalPiece.pos.y;
                else if (preview.roof)
                    preview.pos.y += Escala.Andar;
                else if (session.ActiveTool == "Abóbada")
                    preview.pos.y += 2f;
                else if (CatalogRegistry.TryResolve(preview, out var entry) && entry.Mount == MountType.Ceiling && !onSurface)
                    preview.pos.y = session.FloorY + Escala.Andar - Escala.Laje;

                MovePreview();
                if (Input.GetMouseButtonDown(0))
                {
                    if (session.OriginalPiece == null && !session.IsCopying && (line || session.ActiveTool == "Piso" || session.ActiveTool == "Laje"))
                    {
                        dragStart = pos;
                        session.IsDragging = true;
                    }
                    else
                    {
                        ConfirmPlacement();
                    }
                }
            }
            else
            {
                V dif = pos - dragStart;
                preview.pos = (pos + dragStart) * 0.5f;
                if (line)
                {
                    preview.w = Clamp(dif.magnitude, 0.32f, 24f);
                    if (session.ActiveTool == "Porta" || session.ActiveTool == "Janela")
                        Escala.Abertura(preview);
                    preview.yaw = -Atan2(dif.z, dif.x) * Rad2Deg;
                }
                else
                {
                    preview.w = Clamp(Abs(dif.x), 0.2f, 24f);
                    preview.d = Clamp(Abs(dif.z), 0.2f, 24f);
                }

                RedrawGhost();
                if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonDown(0))
                {
                    if (dif.magnitude > 0.31f)
                        ConfirmPlacement();
                    else
                        session.IsDragging = false;
                }
            }
        }

        void TickTerrainBrush(Ray ray)
        {
            if (!renderer.TerrainObject)
                return;
            var col = renderer.TerrainObject.GetComponent<Collider>();
            if (!col || !col.Raycast(ray, out var hit, 140f))
                return;

            V point = hit.point;
            if (!terrainRing)
            {
                var f = new Forma();
                for (int i = 0; i < 48; i++)
                {
                    V Pt(int n)
                    {
                        float a = n * PI / 24f;
                        return new V(Cos(a), 0, Sin(a));
                    }
                    f.Rod(Pt(i), Pt(i + 1), 0.013f, Palette.IpeHex, -1, 5);
                }
                terrainRing = renderer.CreateMeshObject(f, "Raio", false);
            }

            terrainRing.transform.position = point + V.up * 0.067f;
            terrainRing.transform.up = hit.normal;
            terrainRing.transform.localScale = V.one * session.BrushRadius;
            if (Input.GetMouseButtonDown(0))
                ApplyTerrainStamp(point);
        }

        public string FormatMeasurement(Peca p)
        {
            if (p == null)
                return "";
            if (p.wall)
                return p.w.ToString("0.00") + " m   ×   " + p.h.ToString("0.00") + " m" +
                       (p.k == "Parede" ? "" : "    ·    Vão " + p.Vao.ToString("0.00") + " m");
            if (CatalogRegistry.IsCatalogProp(p))
            {
                GameObject modelo = session.IsPlacing ? ghost : (renderer.PieceObjects.TryGetValue(p.id, out var go) ? go : null);
                if (modelo)
                {
                    var mf = modelo.GetComponent<MeshFilter>();
                    if (mf && mf.sharedMesh)
                    {
                        var a = mf.sharedMesh.bounds.size * p.scale;
                        return $"{a.x:0.00} × {a.z:0.00} m    ·    Altura {a.y:0.00} m";
                    }
                }
            }

            string extra = p.k == "Piso" && (p.shape == null || p.shape.Count == 0) ? $"    ·    {p.w * p.d:0.0} m²" : "";
            return $"{p.w:0.00} × {p.d:0.00} m" + extra;
        }
    }
}
