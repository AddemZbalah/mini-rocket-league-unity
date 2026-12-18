using UnityEngine;

public class Tourner : MonoBehaviour
{

    public float vitesseRotation = 100f;

    void Update()
    {

        // Application de la rotation autour de l'axe Y
        transform.Rotate(0f, vitesseRotation * Time.deltaTime, 0f);
    }
}