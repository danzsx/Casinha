using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Casinha.Core;
using Casinha.Catalog;
using Casinha.World;
using Casinha.UI;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Casinha.Tests.PlayMode
{
    public sealed class Phase0PlayModeTests
    {
        CasinhaApp app;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            CasinhaApp.SuppressAutoBootstrap = true;
            if (CasinhaApp.Instance != null)
                Object.DestroyImmediate(CasinhaApp.Instance.gameObject);

            var go = new GameObject("CasinhaTestHost");
            app = go.AddComponent<CasinhaApp>();
            app.SuppressCursorLock = true;
            app.DisableFileSaves = true;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (app)
                Object.DestroyImmediate(app.gameObject);
            CasinhaApp.SuppressAutoBootstrap = false;
            yield return null;
        }

        [UnityTest]
        public IEnumerator ShowcaseHousesNavigateClimbStairsAndVerifyCameras()
        {
            for (int lot = 0; lot < 3; lot++)
            {
                app.OpenHouse(Bairro.Exemplo(lot));
                yield return null;

                if (lot == 0)
                {
                    app.Editor.TogglePlanView();
                    yield return null;
                    Assert.IsTrue(app.Exploration.TryEnterAtRay(new Ray(new V(-1.8f, 2.4f, -1.25f), V.down), app.Editor, true));
                    app.Exploration.UpdateCameraPose(Quaternion.identity);
                    Assert.AreEqual(Escala.Olhos, app.MainCamera.transform.position.y - app.Exploration.Actor.transform.position.y, 0.02f);

                    app.Exploration.SetMode(InteractionMode.ThirdPerson, app.Editor, true);
                    app.Exploration.UpdateCameraPose(Quaternion.identity);
                    Assert.GreaterOrEqual(app.MainCamera.transform.position.z, -2.94f, "Câmera em terceira pessoa não deve atravessar parede.");

                    app.Exploration.SetMode(InteractionMode.Edit, app.Editor, true);
                    app.Editor.TogglePlanView();
                    app.Exploration.SpawnAvatar();
                }

                var door = app.Session.ActiveCasa.pieces.First(p => p.k == "Porta");
                app.Editor.ModifyPiece(door, x => x.open = true);
                app.Exploration.SetMode(InteractionMode.FirstPerson, app.Editor, true);

                for (int k = 0; k < 79; k++)
                    app.Exploration.Controller.Move(new V(0, -0.016f, 0.095f));
                Assert.GreaterOrEqual(app.Exploration.Actor.transform.position.z, -1.8f, "Entrada bloqueada no lote " + lot);

                for (int k = 0; k < 58; k++)
                    app.Exploration.Controller.Move(new V(0, -0.014f, 0.095f));
                Assert.GreaterOrEqual(app.Exploration.Actor.transform.position.z, 3.8f, "Circulação bloqueada até cozinha no lote " + lot);

                if (lot == 1)
                {
                    app.Exploration.Controller.enabled = false;
                    app.Exploration.Actor.transform.position = new V(-4.43f, 0.05f, -1.91f);
                    app.Exploration.Controller.enabled = true;
                    for (int k = 0; k < 122; k++)
                        app.Exploration.Controller.Move(new V(0, -0.02f, 0.05f));
                    Assert.GreaterOrEqual(app.Exploration.Actor.transform.position.y, 2.9f, "Escada bloqueada no Sobrado da Rua.");
                }

                app.Exploration.SetMode(InteractionMode.Edit, app.Editor, true);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator PhotoModePitchClampsWithoutGimbalFlip_Bug03Regression()
        {
            app.OpenHouse(Bairro.Exemplo(0));
            yield return null;

            app.Exploration.SetMode(InteractionMode.Photo, app.Editor, true);
            app.Exploration.RotatePhotoCamera(45f, 500f);
            Assert.LessOrEqual(app.Exploration.PhotoPitch, 85f);
            Assert.Greater(app.MainCamera.transform.up.y, 0f, "Câmera de foto não deve inverter ao olhar para baixo.");

            app.Exploration.RotatePhotoCamera(-90f, -500f);
            Assert.GreaterOrEqual(app.Exploration.PhotoPitch, -85f);
            Assert.Greater(app.MainCamera.transform.up.y, 0f, "Câmera de foto não deve inverter ao olhar para cima.");
        }

        [UnityTest]
        public IEnumerator TwentyEditUndoRedoCyclesAndLinkedMovementStayConsistent()
        {
            app.OpenHouse(Bairro.Exemplo(0));
            yield return null;

            var table = app.Session.ActiveCasa.pieces.First(p => CatalogRegistry.ResolveStableId(p) == CatalogIds.SideTable);
            var cup = app.Session.ActiveCasa.pieces.First(p => p.parent == table.id);
            V oldCupPos = cup.pos;

            app.Editor.BeginPlacement(CatalogIds.SideTable, table);
            app.Session.PreviewPiece.pos += V.forward;
            app.Editor.MovePreview();
            Assert.Less(V.Distance(app.WorldRenderer.PieceObjects[cup.id].transform.position, oldCupPos + V.forward), 0.002f);

            app.Editor.ResetTool();
            Assert.Less(V.Distance(app.WorldRenderer.PieceObjects[cup.id].transform.position, oldCupPos), 0.002f);

            app.Editor.BeginPlacement(CatalogIds.SideTable, table);
            app.Session.PreviewPiece.pos += V.forward;
            app.Editor.ConfirmPlacement();
            Assert.Less(V.Distance(cup.pos, oldCupPos + V.forward), 0.002f);

            Assert.IsTrue(app.Editor.Undo());
            Assert.Less(V.Distance(cup.pos, oldCupPos), 0.002f);

            int pieceCount = app.Session.ActiveCasa.pieces.Count;
            var target = app.Session.ActiveCasa.pieces[0];
            for (int i = 0; i < 20; i++)
            {
                V before = target.pos;
                app.Editor.ModifyPiece(target, p => p.pos += V.right * 0.02f);
                Assert.IsTrue(app.Editor.Undo());
                Assert.Less(V.Distance(target.pos, before), 0.0001f);
                Assert.IsTrue(app.Editor.Redo());
                Assert.AreEqual(pieceCount, app.WorldRenderer.PieceObjects.Count);
            }
        }
    }
}
