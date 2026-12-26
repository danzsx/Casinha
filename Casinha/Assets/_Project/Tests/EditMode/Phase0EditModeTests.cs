using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Casinha.Core;
using Casinha.Catalog;
using Casinha.Persistence;
using Casinha.Architecture;
using Casinha.World;
using Casinha.Progression;

namespace Casinha.Tests.EditMode
{
    public sealed class Phase0EditModeTests
    {
        static string WorkspaceRoot => Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".."));

        [Test]
        public void AllCatalogAndBuildEntriesHaveUniqueStableIdsAndNonEmptyMeshes()
        {
            Assert.AreEqual(137, CatalogRegistry.All.Count, "Esperados 17 itens de construção + 120 itens de catálogo.");
            var ids = new HashSet<string>();
            var names = new HashSet<string>();

            foreach (var entry in CatalogRegistry.All)
            {
                Assert.IsFalse(string.IsNullOrEmpty(entry.StableId), "StableId vazio");
                Assert.IsTrue(ids.Add(entry.StableId), "StableId duplicado: " + entry.StableId);
                Assert.IsTrue(names.Add(entry.LegacyName), "LegacyName duplicado: " + entry.LegacyName);

                var piece = CatalogRegistry.CreateDefaultPiece(entry.StableId);
                var builder = new PieceMeshBuilder();
                builder.Build(piece);
                Assert.Greater(builder.v.Count, 0, "Malha vazia para " + entry.StableId);
            }
        }

        [Test]
        public void PendantLampHangsDownwardFromCeilingMount_Bug02Regression()
        {
            var piece = CatalogRegistry.CreateDefaultPiece(CatalogIds.PendantLamp);
            piece.open = true;
            var builder = new PieceMeshBuilder();
            builder.Build(piece);
            var mesh = builder.BuildMesh("TestPendente");
            try
            {
                Assert.LessOrEqual(mesh.bounds.max.y, 0.02f, "Canopla do Pendente deve ficar no topo (y <= 0.02).");
                Assert.Less(mesh.bounds.min.y, -0.55f, "Cúpula do Pendente deve pender para baixo a partir do teto.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(mesh);
            }
        }

        [TestCase("Verificacao/Antes/Reforma.json", 63)]
        [TestCase("Verificacao/Reforma.json", 87)]
        [TestCase("Verificacao/Lote.json", 5)]
        public void LegacyV1FixturesMigrateLosslesslyToV2AndRoundTrip(string relativePath, int expectedPieceCount)
        {
            string fullPath = Path.Combine(WorkspaceRoot, relativePath);
            Assert.IsTrue(File.Exists(fullPath), "Fixture v1 ausente: " + fullPath);

            var v1 = SaveValidatorV1.ReadAndValidate(fullPath);
            Assert.AreEqual(expectedPieceCount, v1.pieces.Count);

            var v2 = SaveMigratorV1ToV2.Migrate(v1);
            Assert.AreEqual(2, v2.schemaVersion);

            int migratedCount = v2.levels.Sum(l => l.walls.Count + l.slabs.Count) + v2.roofs.Count + v2.objects.Count;
            Assert.AreEqual(v1.pieces.Count, migratedCount, "Nenhuma peça pode ser perdida na migração v1 -> v2.");

            string jsonV2 = JsonUtility.ToJson(v2);
            var reparsedV2 = SaveMigratorV1ToV2.ParseV2Validated(jsonV2);
            var roundTripped = SaveMigratorV1ToV2.ToLegacyCasa(reparsedV2);
            Assert.AreEqual(v1.pieces.Count, roundTripped.pieces.Count);
            Assert.AreEqual(v1.relevo.Count, roundTripped.relevo.Count);
            Assert.AreEqual(v1.title, roundTripped.title);
        }

        [Test]
        public void SaveRepositoryAtomicWriteBackupRecoveryAndSlotCache_Bug01Regression()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "CasinhaTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);
            try
            {
                var repo = new SaveRepository(tempDir);
                var first = Bairro.Exemplo(0);
                first.title = "Casa Teste 1";
                repo.SaveSlot(0, first, false);

                var second = Bairro.Exemplo(0);
                second.title = "Casa Teste 2";
                repo.SaveSlot(0, second, false);

                string primaryPath = repo.GetSavePath(0, false);
                Assert.IsTrue(File.Exists(primaryPath));
                Assert.IsTrue(File.Exists(primaryPath + ".bak"));

                // Corrompe o arquivo principal e confirma recuperação automática pelo .bak
                File.WriteAllText(primaryPath, "{truncado");
                Assert.IsTrue(repo.TryLoadSlot(0, true, out var recovered, out bool fromBackup));
                Assert.IsTrue(fromBackup);
                Assert.AreEqual("Casa Teste 1", recovered.title);

                // BUG-01: 100 consultas consecutivas ao cache de slots geram apenas 1 leitura em disco
                repo.InvalidateSlotCache();
                int readsBefore = repo.DiskReadsForSlotCache;
                for (int i = 0; i < 100; i++)
                {
                    var slots = repo.GetCachedSlots();
                    Assert.AreEqual(3, slots.Length);
                }
                Assert.AreEqual(readsBefore + 1, repo.DiskReadsForSlotCache, "Cache de slots não deve reler o disco a cada frame.");
            }
            finally
            {
                if (Directory.Exists(tempDir))
                    Directory.Delete(tempDir, true);
            }
        }

        [Test]
        public void CommandHistoryUndoRedoSplitAndContourFloorWorkDeterministically()
        {
            var casa = new Casa { terrenoNatural = true };
            var history = new CommandHistory(64);

            var floor = CatalogRegistry.CreateDefaultPiece(CatalogIds.Floor);
            floor.w = 5f;
            floor.d = 4f;
            var roomPieces = new List<Peca> { floor };
            roomPieces.AddRange(WallOperations.CreateRoomWalls(floor));
            history.Execute(new AddPiecesCommand(casa, roomPieces, "Criar cômodo"));
            Assert.AreEqual(5, casa.pieces.Count);

            var plainWall = casa.pieces.First(p => p.k == "Parede");
            Assert.IsTrue(WallOperations.TryCreateSplitCommand(casa, plainWall, out var splitCmd, out var half, out _));
            history.Execute(splitCmd);
            Assert.AreEqual(6, casa.pieces.Count);

            Assert.IsTrue(history.Undo(out _));
            Assert.AreEqual(5, casa.pieces.Count);
            Assert.IsTrue(history.Undo(out _));
            Assert.AreEqual(0, casa.pieces.Count);
            Assert.IsTrue(history.Redo(out _));
            Assert.AreEqual(5, casa.pieces.Count);

            // Testa piso por contorno com parede curva
            var curvedHouse = new Casa();
            var origin = curvedHouse.Add("Parede", 0, -2, 0, 0, 6, stableId: CatalogIds.Wall);
            origin.curve = 0.35f;
            curvedHouse.Add("Janela", 3, 0, 0, -90, 4, stableId: CatalogIds.Window);
            curvedHouse.Add("Parede", 0, 2, 0, 180, 6, stableId: CatalogIds.Wall);
            curvedHouse.Add("Porta", -3, 0, 0, 90, 4, stableId: CatalogIds.Door);

            Assert.IsTrue(WallOperations.TryCreateContourFloorCommand(curvedHouse, origin, out var floorCmd, out var slab, out var err), err);
            history.Execute(floorCmd);
            Assert.AreEqual(5, curvedHouse.pieces.Count);
            Assert.GreaterOrEqual(slab.shape.Count, 10);
        }

        [Test]
        public void ShowcaseHomesUseStableIdsAndSatisfyBasicScaleInvariants()
        {
            for (int lot = 0; lot < 3; lot++)
            {
                var casa = Bairro.Exemplo(lot);
                Assert.Greater(casa.pieces.Count, 50);
                foreach (var p in casa.pieces)
                {
                    Assert.IsFalse(string.IsNullOrEmpty(p.assetId), "Peça sem StableId em Bairro.Exemplo(" + lot + "): " + p.k);
                    Assert.IsTrue(CatalogRegistry.TryGetById(p.assetId, out _), "StableId desconhecido: " + p.assetId);
                }
            }

            var door = CatalogRegistry.CreateDefaultPiece(CatalogIds.Door);
            Escala.Redimensionar(door, 8f);
            Assert.AreEqual(Escala.Porta, door.Vao, 0.01f, "Largura do vão da porta deve se manter constante ao alongar parede.");
            Assert.IsTrue(CommissionSystem.IsSatisfied(Bairro.Exemplo(0), 0));
        }

        [Test]
        public void DefaultVolumeProfileHasNoOrphanTestComponents_Bug04Regression()
        {
            const string assetPath = "Assets/Settings/DefaultVolumeProfile.asset";
            string rawText = File.ReadAllText(Path.Combine(Application.dataPath, "Settings/DefaultVolumeProfile.asset"));
            Assert.IsFalse(rawText.Contains("CopyPasteTestComponent"), "DefaultVolumeProfile.asset ainda contém componente órfão de teste.");

            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(assetPath);
            Assert.IsNotNull(profile);
            foreach (var comp in profile.components)
                Assert.IsNotNull(comp, "Componente nulo encontrado em DefaultVolumeProfile.asset.");
        }
    }
}
