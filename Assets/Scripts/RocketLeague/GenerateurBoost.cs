using UnityEngine;

// Fait apparaître des pastilles de boost pendant le match, sur des points posés dans l'arène.
public class GenerateurBoost : MonoBehaviour
{
    public GameObject boost;
    public Transform[] points;
    public GestionMatch gestion;
    public float intervalle = 3f;
    public float dureeDeVie = 10f;

    float temps;

    void Update()
    {
        if (gestion != null && gestion.partieTerminee)
        {
            return;
        }

        temps = temps + Time.deltaTime;
        if (temps < intervalle)
        {
            return;
        }
        temps = 0f;

        if (boost == null || points.Length == 0)
        {
            return;
        }

        int index = Random.Range(0, points.Length);
        GameObject objet = Instantiate(boost, points[index].position, Quaternion.identity);
        Destroy(objet, dureeDeVie);
    }
}
