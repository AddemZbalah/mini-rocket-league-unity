using UnityEngine;

// La caméra se place derrière la voiture, avec un peu de retard (TransformPoint + Lerp).
// Touche C : caméra ballon (elle regarde toujours le ballon, comme dans Rocket League).
public class CameraVoiture : MonoBehaviour
{
    public Transform cible;
    public Vector3 decalage = new Vector3(0f, 4f, -9f);
    public float douceur = 6f;
    public bool cameraBallon = false;
    // La caméra reste dans l'arène (sinon elle passe derrière les murs)
    public Vector3 limites = new Vector3(19f, 13f, 29.5f);

    Ballon ballon;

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
        if (ballon == null)
        {
            ballon = Object.FindAnyObjectByType<Ballon>();
        }

        Vector3 voulu;
        Vector3 regard;
        if (cameraBallon && ballon != null)
        {
            Vector3 versBallon = ballon.transform.position - cible.position;
            versBallon.y = 0f;
            if (versBallon.sqrMagnitude < 0.01f)
            {
                versBallon = cible.forward;
            }
            versBallon = versBallon.normalized;
            voulu = cible.position - versBallon * 9f + Vector3.up * 4f;
            regard = Vector3.Lerp(cible.position + Vector3.up * 1.5f, ballon.transform.position, 0.6f);
        }
        else
        {
            voulu = cible.TransformPoint(decalage);
            regard = cible.position + Vector3.up * 1.5f + cible.forward * 3f;
        }

        voulu.x = Mathf.Clamp(voulu.x, -limites.x, limites.x);
        voulu.y = Mathf.Clamp(voulu.y, 1f, limites.y);
        voulu.z = Mathf.Clamp(voulu.z, -limites.z, limites.z);
        transform.position = Vector3.Lerp(transform.position, voulu, douceur * Time.deltaTime);
        Quaternion rotationVoulue = Quaternion.LookRotation(regard - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotationVoulue, douceur * 1.5f * Time.deltaTime);
    }
}
