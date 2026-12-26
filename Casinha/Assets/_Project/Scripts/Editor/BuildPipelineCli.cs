using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using Casinha.Catalog;

namespace Casinha.Editor
{
    public static class BuildPipelineCli
    {
        const string MainScene = "Assets/Scenes/Casinha.unity";

        [MenuItem("Casinha/Gerar Windows")]
        public static void BuildWindows()
        {
            if (!File.Exists(MainScene))
            {
                var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                EditorSceneManager.SaveScene(s, MainScene);
            }

            PlayerSettings.SplashScreen.show = false;
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MainScene, true) };
            PlayerSettings.productName = "Casinha";
            PlayerSettings.companyName = "Casinha";
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1366;
            PlayerSettings.defaultScreenHeight = 768;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;

            var icon = Resources.Load<Texture2D>("Icone");
            if (icon)
                PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);

            AssetDatabase.SaveAssets();

            string outputExe = Path.GetFullPath("../Jogar/Casinha.exe");
            Directory.CreateDirectory(Path.GetDirectoryName(outputExe));

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { MainScene },
                locationPathName = outputExe,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });

            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("Erro na compilação: " + report.summary.result);

            Debug.Log($"CASINHA BUILD OK • {report.summary.totalSize} bytes • {outputExe}");
        }

        [MenuItem("Casinha/Catálogo/Sincronizar CatalogDatabase")]
        public static void SyncCatalogDatabaseAsset()
        {
            const string folder = "Assets/_Project/Content/Catalog";
            Directory.CreateDirectory(folder);
            string dbPath = folder + "/CatalogDatabase.asset";
            var db = AssetDatabase.LoadAssetAtPath<CatalogDatabase>(dbPath);
            if (!db)
            {
                db = ScriptableObject.CreateInstance<CatalogDatabase>();
                AssetDatabase.CreateAsset(db, dbPath);
            }

            db.Items.Clear();
            string itemsFolder = folder + "/Items";
            Directory.CreateDirectory(itemsFolder);
            foreach (var entry in CatalogRegistry.All)
            {
                string itemPath = $"{itemsFolder}/{entry.StableId}.asset";
                var def = AssetDatabase.LoadAssetAtPath<CatalogItemDefinition>(itemPath);
                if (!def)
                {
                    def = ScriptableObject.CreateInstance<CatalogItemDefinition>();
                    AssetDatabase.CreateAsset(def, itemPath);
                }
                def.StableId = entry.StableId;
                def.LegacyName = entry.LegacyName;
                def.DisplayName = entry.LegacyName;
                def.Category = entry.Category;
                def.Mount = entry.Mount;
                def.IsBuildPiece = entry.IsBuildPiece;
                def.IsSeat = entry.IsSeat;
                def.IsLight = entry.IsLight;
                def.IsPlant = entry.IsPlant;
                def.CastsContactShadow = entry.CastsContactShadow;
                EditorUtility.SetDirty(def);
                db.Items.Add(def);
            }

            EditorUtility.SetDirty(db);
            AssetDatabase.SaveAssets();
            Debug.Log($"CatalogDatabase sincronizado com {db.Items.Count} definições.");
        }
    }
}
