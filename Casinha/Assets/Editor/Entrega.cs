using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;

public class Entrega
{
    [MenuItem("Casinha/Gerar Windows")]
    static public void Windows()
    {
        string scene = "Assets/Scenes/Casinha.unity";
        if (!File.Exists(scene))
        {
            var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(s, scene);
        }

        PlayerSettings.SplashScreen.show = false;
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(scene, true)
        };
        PlayerSettings.productName = "Casinha";
        PlayerSettings.companyName = "Casinha";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1366;
        PlayerSettings.defaultScreenHeight = 768;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = true;
        PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { Resources.Load<Texture2D>("Icone") }, IconKind.Any);
        AssetDatabase.SaveAssets();
        string file = "../Jogar/Casinha.exe";
        Directory.CreateDirectory("../Jogar");
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { scene }, locationPathName = Path.GetFullPath(file), target = BuildTarget.StandaloneWindows64, options = BuildOptions.None });
        if (r.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Erro na compilação " + r.summary.result);
        Debug.Log("CASINHA OK " + r.summary.totalSize);
    }
}
