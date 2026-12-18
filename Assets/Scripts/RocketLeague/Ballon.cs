using UnityEngine;

// Le ballon. Il retient si la dernière frappe était en boost (but x2).
// Sa vitesse est limitée pour qu'il ne traverse pas les murs.
public class Ballon : MonoBehaviour
{
    public bool frappeEnBoost;
    public float vitesseMax = 32f;

    Rigidbody corps;

    void Start()
    {
        corps = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (corps.linearVelocity.magnitude > vitesseMax)
        {
            corps.linearVelocity = corps.linearVelocity.normalized * vitesseMax;
        }
    }
}
