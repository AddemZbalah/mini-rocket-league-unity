using UnityEngine;

// Posé sur le modèle du robot. Les animations appellent OnFootstep et OnLand :
// sans ces deux fonctions, Unity affiche une erreur à chaque pas.
public class RobotAnimation : MonoBehaviour
{
    public AudioClip[] sonsPas;
    public AudioClip sonAtterrissage;

    void OnFootstep(AnimationEvent evenement)
    {
        if (evenement.animatorClipInfo.weight < 0.5f || sonsPas == null || sonsPas.Length == 0)
        {
            return;
        }
        int index = Random.Range(0, sonsPas.Length);
        AudioSource.PlayClipAtPoint(sonsPas[index], transform.position, 0.4f);
    }

    void OnLand(AnimationEvent evenement)
    {
        if (evenement.animatorClipInfo.weight < 0.5f || sonAtterrissage == null)
        {
            return;
        }
        AudioSource.PlayClipAtPoint(sonAtterrissage, transform.position, 0.4f);
    }
}
