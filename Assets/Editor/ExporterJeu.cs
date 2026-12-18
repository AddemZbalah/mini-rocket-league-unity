using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;
using UnityEngine.Rendering.Universal;

// Menu Rocket League > Exporter le jeu : version Web (pour GitHub Pages) et version Windows,
// dans le dossier Builds à côté du projet (en dehors de Assets).
public static class ExporterJeu
{
    [MenuItem("Rocket League/Exporter le jeu (Web seulement)")]
    public static void ExporterWeb()
    {
        Exporter(false);
    }

    [MenuItem("Rocket League/Exporter le jeu (Web + Windows)")]
    public static void ExporterTout()
    {
        Exporter(true);
    }

    // La version Web utilisait le niveau de qualité "Mobile" (rendu à 80 %, shaders retirés) :
    // le terrain et les voitures n'étaient pas dessinés. On lui donne le niveau "PC", comme dans l'éditeur.
    static void QualitePCPourLeWeb()
    {
        Object qualite = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0];
        SerializedObject so = new SerializedObject(qualite);
        SerializedProperty parPlateforme = so.FindProperty("m_PerPlatformDefaultQuality");
        for (int i = 0; i < parPlateforme.arraySize; i++)
        {
            SerializedProperty paire = parPlateforme.GetArrayElementAtIndex(i);
            if (paire.FindPropertyRelative("first").stringValue == "WebGL")
            {
                paire.FindPropertyRelative("second").intValue = 1;
            }
        }
        so.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();

        UniversalRenderPipelineAsset mobile = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/SourceFiles/Settings/Mobile_RPAsset.asset");
        if (mobile != null)
        {
            mobile.renderScale = 1f;
            mobile.upscalingFilter = UpscalingFilterSelection.Auto;
            EditorUtility.SetDirty(mobile);
        }
        AssetDatabase.SaveAssets();
    }

    static void Exporter(bool avecWindows)
    {
        QualitePCPourLeWeb();
        string racine = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds"));
        string[] scenes = { "Assets/Scenes/RocketLeague.unity" };
        PlayerSettings.productName = "Mini Rocket League";

        bool web = BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL);
        bool windows = BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
        Debug.Log("Export : module Web installé = " + web + ", module Windows installé = " + windows);

        if (windows && avecWindows)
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
