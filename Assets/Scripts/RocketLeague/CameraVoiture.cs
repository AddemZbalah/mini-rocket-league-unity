using UnityEngine;

// La caméra se place derrière la voiture avec un petit retard (TransformPoint + Lerp, séance 4).
// Touche C : caméra ballon, elle regarde toujours le ballon.
public class CameraVoiture : MonoBehaviour
{
    public Transform cible;
    public GestionMatch gestion;
    public Vector3 decalage = new Vector3(0f, 4f, -9f);
    public float douceur = 6f;
    public bool cameraBallon = false;

    void LateUpdate()
    {
        if (cible == null)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            cameraBallon = !cameraBallon;
        }

        Vector3 voulu = cible.TransformPoint(decalage);
        Vector3 regard = cible.position + Vector3.up * 1.5f;

        if (cameraBallon && gestion != null && gestion.ballon != null)
        {
            // Derrière la voiture, dans l'axe voiture -> ballon
            Vector3 versBallon = gestion.ballon.transform.position - cible.position;
            versBallon.y = 0f;
            voulu = cible.position - versBallon.normalized * 9f + Vector3.up * 4f;
            regard = gestion.ballon.transform.position;
        }

        // La caméra reste dans l'arène, sinon elle passe derrière les murs
        voulu.x = Mathf.Clamp(voulu.x, -19f, 19f);
        voulu.y = Mathf.Clamp(voulu.y, 1f, 13f);
        voulu.z = Mathf.Clamp(voulu.z, -29.5f, 29.5f);

        transform.position = Vector3.Lerp(transform.position, voulu, douceur * Time.deltaTime);
        transform.LookAt(regard);
    }
}
