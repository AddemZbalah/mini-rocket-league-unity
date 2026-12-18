using UnityEngine;

// La voiture du joueur.
// Z / S : avancer, reculer. Q / D : tourner. Espace : sauter, puis dash en l'air. Maj : boost.
public class Voiture : MonoBehaviour
{
    public float vitesse = 12f;
    public float vitesseBoost = 21f;
    public float vitesseRotation = 140f;
    public float forceSaut = 7f;
    public float forceDash = 14f;
    public float forceFrappe = 2f;

    public float boost = 33f;
    public float consommation = 35f;
    public bool enBoost;

    public GestionMatch gestion;
    public GameObject flamme;
    public AudioClip sonBoost;
    public AudioSource moteur;
    public Transform modele;

    Rigidbody corps;
    Vector3 depart;
    Quaternion rotationDepart;
    bool estAuSol;
    bool peutDash;
    float tempsPirouette;
    Vector3 axePirouette;
    Quaternion rotationModele;

    void Start()
    {
        corps = GetComponent<Rigidbody>();
        depart = transform.position;
        rotationDepart = transform.rotation;
        if (modele != null)
        {
            rotationModele = modele.localRotation;
        }
    }

    void Update()
    {
        // Règles affichées, pause ou match fini : la voiture attend
        if (gestion != null && gestion.PeutJouer() == false)
        {
            Vector3 arret = corps.linearVelocity;
            arret.x = 0f;
            arret.z = 0f;
            corps.linearVelocity = arret;
            if (flamme != null)
            {
                flamme.SetActive(false);
            }
            return;
        }

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Un choc (ballon, mur, bot) ne doit pas faire tourner la voiture toute seule
        corps.angularVelocity = Vector3.zero;

        // Tourner, comme le script Tourner de la séance 2. En marche arrière, le volant s'inverse.
        float sens = 1f;
        if (vertical < 0f)
        {
            sens = -1f;
        }
        transform.Rotate(0f, horizontal * sens * vitesseRotation * Time.deltaTime, 0f);

        // Boost : Maj gauche, tant que la jauge n'est pas vide
        enBoost = false;
        if (Input.GetKey(KeyCode.LeftShift) && boost > 0f)
        {
            enBoost = true;
            boost = boost - consommation * Time.deltaTime;
            if (boost < 0f)
            {
                boost = 0f;
            }
        }
        if (flamme != null)
        {
            flamme.SetActive(enBoost);
        }

        // Le sol : un rayon vers le bas (séance 3)
        estAuSol = Physics.Raycast(transform.position, Vector3.down, 0.6f);

        if (estAuSol)
        {
            peutDash = true;
            float v = vitesse;
            if (enBoost)
            {
                v = vitesseBoost;
                vertical = 1f; // le boost pousse toujours vers l'avant
            }
            // On écrit la vitesse vers l'avant de la voiture, sans toucher au Y (gravité et saut)
            Vector3 vitesseActuelle = transform.forward * vertical * v;
            vitesseActuelle.y = corps.linearVelocity.y;
            corps.linearVelocity = vitesseActuelle;
        }
        else if (enBoost)
        {
            // En l'air, le boost pousse un peu vers l'avant
            corps.linearVelocity = corps.linearVelocity + transform.forward * 18f * Time.deltaTime;
        }

        // Saut, puis dash si on rappuie en l'air
        if (Input.GetButtonDown("Jump"))
        {
            if (estAuSol)
            {
                corps.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);
            }
            else if (peutDash)
            {
                peutDash = false;
                Dash(horizontal, vertical);
            }
        }

        Pirouette();

        if (gestion != null)
        {
            gestion.AfficherBoost(boost);
        }

        // Le moteur monte dans les aigus quand on va vite
        if (moteur != null)
        {
            moteur.pitch = 0.8f + corps.linearVelocity.magnitude / 15f;
        }
    }

    // DASH : la voiture part dans la direction des touches tenues (Z, S, Q ou D).
    // Sans touche : simple double saut.
    void Dash(float horizontal, float vertical)
    {
        if (horizontal == 0f && vertical == 0f)
        {
            corps.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);
            return;
        }

        Vector3 direction = transform.forward * vertical + transform.right * horizontal;
        direction = direction.normalized;
        corps.linearVelocity = direction * forceDash + Vector3.up * 2f;

        // Le modèle fait un tour complet : salto (avant / arrière) ou tonneau (côté)
        if (Mathf.Abs(vertical) >= Mathf.Abs(horizontal))
        {
            axePirouette = new Vector3(Mathf.Sign(vertical), 0f, 0f);
        }
        else
        {
            axePirouette = new Vector3(0f, 0f, -Mathf.Sign(horizontal));
        }
        tempsPirouette = 0.5f;
    }

    void Pirouette()
    {
        if (modele == null || tempsPirouette <= 0f)
        {
            return;
        }
        tempsPirouette = tempsPirouette - Time.deltaTime;
        // 720 degrés par seconde pendant 0,5 seconde : un tour
        modele.Rotate(axePirouette * 720f * Time.deltaTime);
        if (tempsPirouette <= 0f)
        {
            modele.localRotation = rotationModele;
        }
    }

    // TRIGGER : les pastilles de boost (comme le script Valeur de la séance 5)
    void OnTriggerEnter(Collider autre)
    {
        Boost pastille = autre.GetComponent<Boost>();
        if (pastille == null)
        {
            return;
        }
        boost = boost + pastille.quantite;
        if (boost > 100f)
        {
            boost = 100f;
        }
        if (gestion != null)
        {
            gestion.Jouer(sonBoost);
        }
        Destroy(autre.gameObject);
    }

    // COLLISION : la voiture frappe le ballon
    void OnCollisionEnter(Collision collision)
    {
        Ballon ballon = collision.gameObject.GetComponent<Ballon>();
        if (ballon == null)
        {
            return;
        }
        ballon.frappeEnBoost = enBoost;

        Vector3 direction = collision.transform.position - transform.position;
        direction.y = 0f;
        direction = direction.normalized;
        direction.y = 0.25f;
        float force = forceFrappe + corps.linearVelocity.magnitude * 0.25f;
        collision.rigidbody.AddForce(direction * force, ForceMode.Impulse);
    }

    // Remet la voiture au centre après un but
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
