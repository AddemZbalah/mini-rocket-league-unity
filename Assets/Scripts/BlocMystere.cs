using UnityEngine;

// Le bloc "?" : tapé par en dessous, il fait sortir une pièce (créée pendant la partie).
public class BlocMystere : MonoBehaviour
{
    public GameObject piece;
    public Material materiauVide;
    public GestionPartie gestion;

    bool utilise;

    void OnCollisionEnter(Collision collision)
    {
        if (utilise)
        {
            return;
        }
        if (collision.gameObject.GetComponent<Joueur>() == null)
        {
            return;
        }

        // Le joueur doit être en dessous du bloc
        if (collision.transform.position.y > transform.position.y - 0.9f)
        {
            return;
        }

        utilise = true;

        if (piece != null)
        {
            GameObject objet = Instantiate(piece, transform.position + Vector3.up, Quaternion.identity);
            Destroy(objet, 0.6f);
        }
        if (gestion != null)
        {
            gestion.AjouterPoint();
        }
        if (materiauVide != null)
        {
            GetComponent<Renderer>().sharedMaterial = materiauVide;
        }
    }
}
