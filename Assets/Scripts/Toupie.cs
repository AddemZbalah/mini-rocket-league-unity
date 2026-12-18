using UnityEngine;

public class Toupie : MonoBehaviour
{
    public float amplitude = 0.3f;
    public float frequence = 2f;
    public float vitesseRotation = 100f;
    float baseY;

    void Start()
    {
        baseY = transform.position.y;
    }

    void Update()
    {
       transform.Rotate(0f, vitesseRotation * Time.deltaTime, 0f);
       Vector3 position = transform.position;
       position.y = baseY + amplitude * Mathf.Sin(Time.time * frequence);
        // Calcul de la nouvelle position Y en fonction du temps
      transform.position = position;
    }
}