using UnityEngine;

// La pièce qui sort du bloc "?" : elle monte en tournant puis disparaît.
public class PieceEffet : MonoBehaviour
{
    public float vitesseMontee = 4f;
    public float vitesseRotation = 720f;

    void Update()
    {
        transform.Translate(Vector3.up * vitesseMontee * Time.deltaTime, Space.World);
        transform.Rotate(0f, vitesseRotation * Time.deltaTime, 0f, Space.World);
    }
}
