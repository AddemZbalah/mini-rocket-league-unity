using UnityEngine;
using TMPro;

// Fait clignoter doucement un texte (le "Appuie sur ENTRÉE").
public class Clignoter : MonoBehaviour
{
    public float vitesse = 3f;
    TMP_Text texte;

    void Start()
    {
        texte = GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (texte == null) return;
        Color c = texte.color;
        c.a = 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * vitesse));
        texte.color = c;
    }
}
