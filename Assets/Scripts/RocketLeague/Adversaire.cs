using UnityEngine;

// Le bot orange. Une seule idée : se placer derrière le ballon (du côté de sa propre cage),
// puis foncer dedans pour le pousser vers la cage bleue.
// S'il est du mauvais côté, il fait le tour du ballon (et du coup il défend sa cage).
public class Adversaire : MonoBehaviour
{
    public float vitesse = 10f;
    public float vitesseBoost = 16f;
    public float vitesseRotation = 160f;
    public float forceSaut = 5f;
    public float delaiEntreSauts = 1.5f;
    public float forceFrappe = 1.5f;

    public Transform cageAAttaquer;  // la cage bleue
    public GestionMatch gestion;
    public GameObject flamme;

    Rigidbody rb;
    Vector3 depart;
    Quaternion rotationDepart;
    Ballon ballon;
    Vector3 dernierePosition;
    float tempsBloque;
    float tempsRecul;
    float dernierSaut = -10f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        depart = transform.position;
        rotationDepart = transform.rotation;
        dernierePosition = transform.position;
    }

    void Update()
    {
        rb.angularVelocity = Vector3.zero;

        if (gestion != null && !gestion.PeutJouer())
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            if (flamme != null) flamme.SetActive(false);
            return;
        }

        // Le ballon est recréé après chaque but
        if (ballon == null)
        {
            ballon = Object.FindAnyObjectByType<Ballon>();
            if (ballon == null)
            {
                return;
            }
        }

        Vector3 b = ballon.transform.position;
        Vector3 versCage = cageAAttaquer.position - b;
        versCage.y = 0f;
        versCage = versCage.normalized;

        // Suis-je derrière le ballon ?
        Vector3 moiVersBallon = transform.position - b;
        moiVersBallon.y = 0f;
        bool derriere = Vector3.Dot(moiVersBallon, -versCage) > 0.5f;

        Vector3 cible;
        if (derriere)
        {
            // On fonce dans le ballon, en visant un peu derrière lui pour le pousser vers la cage
            cible = b - versCage * 0.5f;
        }
        else
        {
            // On fait le tour : un point derrière le ballon, décalé sur le côté
            float cote = Mathf.Sign(transform.position.x - b.x);
            if (cote == 0f) cote = 1f;
            cible = b - versCage * 4f + Vector3.right * cote * 3f;
        }
        cible.x = Mathf.Clamp(cible.x, -18.5f, 18.5f);
        cible.z = Mathf.Clamp(cible.z, -29f, 29f);

        // Tourner vers la cible
        Vector3 direction = cible - transform.position;
        direction.y = 0f;
        float angle = Vector3.SignedAngle(transform.forward, direction, Vector3.up);
        float pas = vitesseRotation * Time.deltaTime;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, Mathf.Clamp(angle, -pas, pas), 0f));

        bool sol = Physics.Raycast(transform.position, Vector3.down, 0.65f, ~0, QueryTriggerInteraction.Ignore);

        // Avancer (plus doucement s'il doit faire demi-tour)
        float avancer = 1f;
        if (Mathf.Abs(angle) > 100f)
        {
            avancer = 0.4f;
        }
        bool boost = derriere && Mathf.Abs(angle) < 15f && direction.magnitude > 8f;

        // Bloqué contre un mur : petite marche arrière
        if (tempsRecul > 0f)
        {
            tempsRecul = tempsRecul - Time.deltaTime;
            avancer = -1f;
            boost = false;
        }

        if (sol)
        {
            float v = boost ? vitesseBoost : vitesse;
            Vector3 vel = transform.forward * avancer * v;
            vel.y = rb.linearVelocity.y;
            rb.linearVelocity = vel;

            // Le ballon est en l'air juste au-dessus : on saute
            Vector3 aPlat = b - transform.position;
            aPlat.y = 0f;
            // Bug corrigé : juste après un saut, le bot touchait encore le sol pendant quelques
            // images et ressautait à chaque fois (les impulsions s'additionnaient).
            bool peutSauter = Time.time - dernierSaut > delaiEntreSauts && Mathf.Abs(rb.linearVelocity.y) < 0.5f;
            if (peutSauter && b.y > 2.2f && b.y < 4.5f && aPlat.magnitude < 3.5f)
            {
                rb.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);
                dernierSaut = Time.time;
            }
        }
        if (flamme != null)
        {
            flamme.SetActive(boost);
        }

        // On regarde si on avance vraiment
        float vitesseReelle = (transform.position - dernierePosition).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        dernierePosition = transform.position;
        if (sol && tempsRecul <= 0f && vitesseReelle < 1f)
        {
            tempsBloque = tempsBloque + Time.deltaTime;
            if (tempsBloque > 0.8f)
            {
                tempsRecul = 0.7f;
                tempsBloque = 0f;
            }
        }
        else
        {
            tempsBloque = 0f;
        }
    }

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
        collision.rigidbody.AddForce(direction * (forceFrappe + rb.linearVelocity.magnitude * 0.2f), ForceMode.Impulse);
    }

    public void Replacer()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = depart;
        rb.rotation = rotationDepart;
        transform.position = depart;
        transform.rotation = rotationDepart;
        dernierePosition = depart;
        tempsRecul = 0f;
        tempsBloque = 0f;
    }
}
