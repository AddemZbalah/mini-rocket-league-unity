using UnityEngine;

// Une plateforme qui fait l'aller-retour entre sa position de départ et départ + trajet.
// Elle emmène le joueur qui est posé dessus.
public class PlateformeMobile : MonoBehaviour
{
    public Vector3 trajet = new Vector3(6f, 0f, 0f);
    public float duree = 3f;

    Vector3 depart;
    Rigidbody passager;

    void Start()
    {
        depart = transform.position;
    }

    void FixedUpdate()
    {
        Vector3 avant = transform.position;

        // PingPong va de 0 à 1 puis revient à 0
        float t = Mathf.PingPong(Time.time / duree, 1f);
        transform.position = depart + trajet * Mathf.SmoothStep(0f, 1f, t);

        // Le joueur posé dessus bouge avec la plateforme
        if (passager != null)
        {
            passager.position = passager.position + (transform.position - avant);
        }
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.GetComponent<Joueur>() != null
            && collision.transform.position.y > transform.position.y)
        {
            passager = collision.rigidbody;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.rigidbody == passager)
        {
            passager = null;
        }
    }
}
