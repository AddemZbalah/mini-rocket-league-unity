using UnityEngine;

// Un Goomba : il marche tout droit et fait demi-tour quand il touche un obstacle.
public class Ennemi : MonoBehaviour
{
    public float vitesse = 1.5f;
    public float direction = -1f;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(direction * vitesse, rb.linearVelocity.y, 0f);

        // Tombé dans un trou
        if (transform.position.y < -5f)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<Joueur>() != null)
        {
            return;
        }

        // Un mur ou un tuyau devant : demi-tour
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (Mathf.Abs(collision.GetContact(i).normal.x) > 0.7f)
            {
                direction = -direction;
                return;
            }
        }
    }
}
