using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;

// Menu Rocket League > Exporter le jeu : version Web (pour GitHub Pages) et version Windows,
// dans le dossier Builds à côté du projet (en dehors de Assets).
public static class ExporterJeu
{
    [MenuItem("Rocket League/Exporter le jeu (Web + Windows)")]
    public static void Exporter()
    {
        string racine = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds"));
        string[] scenes = { "Assets/Scenes/RocketLeague.unity" };
        PlayerSettings.productName = "Mini Rocket League";

        bool web = BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL);
        bool windows = BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
        Debug.Log("Export : module Web installé = " + web + ", module Windows installé = " + windows);

        if (windows)
        {
            BuildPlayerOptions o = new BuildPlayerOptions();
            o.scenes = scenes;
            o.locationPathName = Path.Combine(racine, "Windows", "MiniRocketLeague.exe");
            o.target = BuildTarget.StandaloneWindows64;
            o.options = BuildOptions.None;
            BuildReport r = BuildPipeline.BuildPlayer(o);
            Debug.Log("Export Windows : " + r.summary.result + " (" + r.summary.totalErrors + " erreurs)");
        }

        if (web)
        {
            // GitHub Pages ne sait pas servir les fichiers compressés de Unity : on exporte sans compression
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = false;
            BuildPlayerOptions o = new BuildPlayerOptions();
            o.scenes = scenes;
            o.locationPathName = Path.Combine(racine, "Web");
            o.target = BuildTarget.WebGL;
            o.options = BuildOptions.None;
            BuildReport r = BuildPipeline.BuildPlayer(o);
            Debug.Log("Export Web : " + r.summary.result + " (" + r.summary.totalErrors + " erreurs)");
        }
        Debug.Log("Export terminé : " + racine);
    }
}
