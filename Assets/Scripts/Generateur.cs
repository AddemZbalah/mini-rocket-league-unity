using UnityEngine;

// Fait apparaître des Goombas pendant la partie, sur des points posés dans le niveau.
public class Generateur : MonoBehaviour
{
    public GameObject ennemi;
    public Transform[] points;
    public Transform joueur;
    public GestionPartie gestion;
    public float intervalle = 4f;
    public float dureeDeVie = 12f;

    // Il attend que le joueur ait dépassé ce Z (pour les boules de feu du château)
    public float activerApresZ = -1000f;
    // Pour les Goombas : pas d'apparition près du joueur ni derrière lui
    public bool evitezJoueur = true;
    // Pour les boules de feu : elles tombent près du joueur, à "dispersion" mètres au plus
    public bool viserJoueur = false;
    public float dispersion = 3f;

    float temps;

    void Update()
    {
        if (gestion != null && gestion.partieTerminee)
        {
            return;
        }

        if (joueur != null && joueur.position.z < activerApresZ)
        {
            return;
        }

        temps = temps + Time.deltaTime;
        if (temps < intervalle)
        {
            return;
        }
        temps = 0f;

        if (ennemi == null || points.Length == 0)
        {
            return;
        }

        int index = Random.Range(0, points.Length);
        Vector3 position = points[index].position;

        if (viserJoueur && joueur != null)
        {
            position.x = joueur.position.x + Random.Range(-dispersion, dispersion);
            position.z = joueur.position.z + Random.Range(-dispersion, dispersion);
        }

        if (joueur != null && evitezJoueur)
        {
            // Pas sur la tête du joueur, et pas derrière lui
            float distance = Vector3.Distance(position, joueur.position);
            if (distance < 5f || position.z < joueur.position.z)
            {
                return;
            }
        }

        GameObject objet = Instantiate(ennemi, position, Quaternion.identity);
        Destroy(objet, dureeDeVie);
    }
}
