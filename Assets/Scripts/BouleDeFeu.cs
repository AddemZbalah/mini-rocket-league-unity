using UnityEngine;

// Une boule de feu qui tombe du ciel sur la cour du château.
public class BouleDeFeu : MonoBehaviour
{
    public float vitesse = 6f;

    void Update()
    {
        transform.Translate(Vector3.down * vitesse * Time.deltaTime, Space.World);
        transform.Rotate(200f * Time.deltaTime, 300f * Time.deltaTime, 0f);
    }
}
