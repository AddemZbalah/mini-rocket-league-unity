using UnityEngine;

// Le bot orange. Il attaque la cage bleue, vers le bas du terrain (Z négatif).
// S'il est derrière le ballon, il fonce dedans. Sinon, il fait le tour pour revenir derrière.
public class Adversaire : MonoBehaviour
{
    public float vitesse = 10f;
    public float vitesseRotation = 160f;
    public float forceSaut = 5f;
    public float forceFrappe = 1.5f;

    public GestionMatch gestion;

    Rigidbody corps;
    Vector3 depart;
    Quaternion rotationDepart;
    float dernierSaut;

    void Start()
    {
        corps = GetComponent<Rigidbody>();
        depart = transform.position;
        rotationDepart = transform.rotation;
    }

    void Update()
    {
        corps.angularVelocity = Vector3.zero;

        // Pas de match en cours, ou pas de ballon (juste après un but) : il attend
        if (gestion == null || gestion.PeutJouer() == false || gestion.ballon == null)
        {
            Vector3 arret = corps.linearVelocity;
            arret.x = 0f;
            arret.z = 0f;
            corps.linearVelocity = arret;
            return;
        }

        Vector3 ballon = gestion.ballon.transform.position;

        // Où aller ?
        Vector3 cible;
        if (transform.position.z > ballon.z + 1f)
        {
            // Derrière le ballon : il fonce dedans
            cible = ballon;
        }
        else
        {
            // Devant le ballon : il revient derrière en passant sur le côté
            cible = ballon + new Vector3(3f, 0f, 4f);
            if (transform.position.x < ballon.x)
            {
                cible.x = ballon.x - 3f;
            }
        }
        // La cible reste dans l'arène
        cible.x = Mathf.Clamp(cible.x, -18f, 18f);
        cible.z = Mathf.Clamp(cible.z, -28f, 28f);

        // Se tourner vers la cible avec LookRotation (séance 4), un peu à chaque image
        Vector3 direction = cible - transform.position;
        direction.y = 0f;
        if (direction.magnitude > 0.1f)
        {
            Quaternion voulue = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, voulue, vitesseRotation * Time.deltaTime);
        }

        // Avancer tout droit, sans toucher au Y
        Vector3 vitesseActuelle = transform.forward * vitesse;
        vitesseActuelle.y = corps.linearVelocity.y;
        corps.linearVelocity = vitesseActuelle;

        // Le ballon passe juste au-dessus : il saute (au plus une fois toutes les 1,5 s)
        bool estAuSol = Physics.Raycast(transform.position, Vector3.down, 0.6f);
        float distance = Vector3.Distance(transform.position, ballon);
        if (estAuSol && ballon.y > 2.2f && distance < 4f && Time.time > dernierSaut + 1.5f)
        {
            corps.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);
            dernierSaut = Time.time;
        }
    }

    // COLLISION : le bot frappe le ballon
    void OnCollisionEnter(Collision collision)
    {
        Ballon touche = collision.gameObject.GetComponent<Ballon>();
        if (touche == null)
        {
            return;
        }
        touche.frappeEnBoost = false;
        Vector3 direction = collision.transform.position - transform.position;
        direction.y = 0f;
        direction = direction.normalized;
        direction.y = 0.25f;
        collision.rigidbody.AddForce(direction * forceFrappe, ForceMode.Impulse);
    }

    public void Replacer()
    {
        corps.linearVelocity = Vector3.zero;
        corps.angularVelocity = Vector3.zero;
        corps.position = depart;
        corps.rotation = rotationDepart;
        transform.position = depart;
        transform.rotation = rotationDepart;
    }
}
