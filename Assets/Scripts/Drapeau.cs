using UnityEngine;

// Le drapeau de fin : le toucher fait gagner la partie.
public class Drapeau : MonoBehaviour
{
    public GestionPartie gestion;

    void OnTriggerEnter(Collider autre)
    {
        if (gestion == null)
        {
            return;
        }
        if (autre.GetComponent<Joueur>() != null)
        {
            gestion.Gagner();
        }
    }
}
