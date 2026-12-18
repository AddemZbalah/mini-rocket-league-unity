using UnityEngine;

public class SolBounce : MonoBehaviour
{
    public float forceRebond = 10f;

    // Se déclenche automatiquement dès qu'un objet touche ce sol
    void OnCollisionEnter(Collision collision)
    {
        // On vérifie si l'objet qui touche le sol possède un Rigidbody
        Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();

        if (rb != null)
        {
            // On réinitialise la vitesse verticale pour que le rebond soit toujours net
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            
            // On propulse l'objet vers le haut
            rb.AddForce(Vector3.up * forceRebond, ForceMode.Impulse);
        }
    }
}