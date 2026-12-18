using UnityEngine;

// Le ballon. Il retient si la dernière frappe était en boost (but x2),
// et sa vitesse est limitée pour qu'il ne traverse pas les murs.
public class Ballon : MonoBehaviour
{
    public bool frappeEnBoost;
    public float vitesseMax = 32f;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (rb.linearVelocity.magnitude > vitesseMax)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * vitesseMax;
        }
    }
}
