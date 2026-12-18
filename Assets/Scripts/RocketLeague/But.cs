using UnityEngine;

// Trigger au fond d'une cage. Quand le ballon entre, on marque.
public class But : MonoBehaviour
{
    // Vrai pour la cage orange (celle où le joueur bleu doit marquer)
    public bool cageOrange = true;
    public GestionMatch gestion;

    void OnTriggerEnter(Collider autre)
    {
        Ballon ballon = autre.GetComponent<Ballon>();
        if (ballon == null || gestion == null)
        {
            return;
        }

        if (cageOrange)
        {
            int valeur = 1;
            if (ballon.frappeEnBoost)
            {
                valeur = 2; // la règle perso : but en boost = 2 buts
            }
            gestion.But(true, valeur, ballon.transform.position);
        }
        else
        {
            gestion.But(false, 1, ballon.transform.position);
        }
        Destroy(ballon.gameObject);
    }
}
