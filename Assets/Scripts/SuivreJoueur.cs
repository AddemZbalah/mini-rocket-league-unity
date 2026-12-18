using UnityEngine;

// La caméra suit le joueur de côté, comme dans Mario.
public class SuivreJoueur : MonoBehaviour
{
    public Transform cible;
    public Vector3 decalage = new Vector3(0f, 4f, -12f);
    public float douceur = 5f;

    void LateUpdate()
    {
        if (cible == null)
        {
            return;
        }

        Vector3 voulu = cible.position + decalage;
        transform.position = Vector3.Lerp(transform.position, voulu, douceur * Time.deltaTime);
        transform.LookAt(cible.position + Vector3.up * 1.5f);
    }
}
