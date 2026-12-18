using UnityEditor;
using UnityEditor.SceneManagement;

// Script d'éditeur (pas utilisé dans le jeu) :
// ouvre automatiquement la scène RocketLeague quand on ouvre le projet dans Unity.
[InitializeOnLoad]
public static class OuvrirRocketLeague
{
    static OuvrirRocketLeague()
    {
        EditorApplication.delayCall += Ouvrir;
    }

    static void Ouvrir()
    {
        // Une seule fois par lancement de Unity
        if (SessionState.GetBool("RocketLeagueOuverte", false)) return;
        SessionState.SetBool("RocketLeagueOuverte", true);

        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        string scene = "Assets/Scenes/RocketLeague.unity";
        if (EditorSceneManager.GetActiveScene().path != scene)
        {
            EditorSceneManager.OpenScene(scene);
        }
    }
}
