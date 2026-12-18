using UnityEngine;

// La voiture du joueur : avance, tourne, saute, boost, et frappe le ballon.
public class Voiture : MonoBehaviour
{
    public float vitesse = 12f;
    public float vitesseBoost = 21f;
    public float vitesseRotation = 140f;
    public float forceSaut = 7f;
    public float forceFrappe = 2f;
    public float boostEnLAir = 18f;
    public float forceDash = 14f;     // vitesse donnée par le dash
    public float dureeFlip = 0.5f;     // durée de la pirouette du modèle

    public float boost = 33f;
    public float consommation = 35f;
    public bool enBoost;

    public GestionMatch gestion;
    public GameObject flamme;
    public AudioClip sonBoost;
    public AudioSource moteur;

    Rigidbody rb;
    Vector3 depart;
    Quaternion rotationDepart;
    bool peutDash;
    float dernierSaut;
    // Pour la pirouette du dash (seul le modèle 3D tourne, pas la physique)
    Transform modele;
    Vector3 modelePosition;
    Quaternion modeleRotation;
    Vector3 axeFlip;
    float tempsFlip;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        depart = transform.position;
        rotationDepart = transform.rotation;
        modele = transform.Find("Modele");
        if (modele != null)
        {
            modelePosition = modele.localPosition;
            modeleRotation = modele.localRotation;
        }
    }

    void Update()
    {
        if (gestion != null && gestion.partieTerminee)
        {
            rb.linearVelocity = Vector3.zero;
            if (flamme != null)
            {
                flamme.SetActive(false);
            }
            return;
        }
        if (gestion != null && !gestion.PeutJouer())
        {
            // Compte à rebours ou pause : la voiture attend
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            if (flamme != null)
            {
                flamme.SetActive(false);
            }
            return;
        }

        // Bug corrigé : un choc (ballon, mur, gardien) donnait à la voiture une vitesse de rotation
        // qui restait. C'est le clavier qui tourne la voiture, donc on annule cette rotation.
        rb.angularVelocity = Vector3.zero;

        float avancer = Input.GetAxisRaw("Vertical");
        float tourner = Input.GetAxisRaw("Horizontal");

        // Tourner (en marche arrière, le volant est inversé comme une vraie voiture)
        float sens = 1f;
        if (avancer < 0f)
        {
            sens = -1f;
        }
        Quaternion virage = Quaternion.Euler(0f, tourner * sens * vitesseRotation * Time.deltaTime, 0f);
        rb.MoveRotation(rb.rotation * virage);

        // Boost : Maj gauche, tant que la jauge n'est pas vide
        enBoost = Input.GetKey(KeyCode.LeftShift) && boost > 0f;
        if (enBoost)
        {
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

        bool sol = AuSol() && Time.time - dernierSaut > 0.25f;
        if (sol)
        {
            peutDash = true;
        }
        if (sol)
        {
            float v = vitesse;
            if (enBoost)
            {
                v = vitesseBoost;
                if (avancer <= 0f)
                {
                    avancer = 1f; // le boost pousse toujours vers l'avant
                }
            }
            Vector3 vel = transform.forward * avancer * v;
            vel.y = rb.linearVelocity.y;
            rb.linearVelocity = vel;
        }
        else if (enBoost)
        {
            // En l'air, le boost pousse un peu vers l'avant
            rb.linearVelocity = rb.linearVelocity + transform.forward * boostEnLAir * Time.deltaTime;
        }

        // Saut, puis en l'air : dash (deuxième saut, dans la direction des touches)
        if (Input.GetButtonDown("Jump"))
        {
            if (sol)
            {
                rb.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);
                dernierSaut = Time.time;
            }
            else if (peutDash)
            {
                peutDash = false;
                Dash(Input.GetAxisRaw("Vertical"), tourner);
            }
        }

        if (gestion != null)
        {
            gestion.AfficherBoost(boost);
        }

        Pirouette();

        // Le moteur monte dans les aigus quand on va vite
        if (moteur != null)
        {
            moteur.pitch = 0.8f + rb.linearVelocity.magnitude / 15f;
        }
    }

    // DASH : deuxième saut en l'air. La direction dépend des touches tenues :
    // Z = vers l'avant, S = vers l'arrière, Q / D = sur le côté, rien = double saut vers le haut.
    public void Dash(float avant, float cote)
    {
        Vector3 direction = transform.forward * avant + transform.right * cote;
        if (direction.sqrMagnitude < 0.01f)
        {
            // Pas de direction : simple double saut
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, forceSaut * 0.9f, rb.linearVelocity.z);
            return;
        }
        direction = direction.normalized;
        rb.linearVelocity = direction * forceDash + Vector3.up * 2f;

        // La pirouette : avant / arrière autour de l'axe droit, côté autour de l'axe avant
        if (Mathf.Abs(avant) >= Mathf.Abs(cote))
        {
            axeFlip = transform.right * Mathf.Sign(avant);
        }
        else
        {
            axeFlip = -transform.forward * Mathf.Sign(cote);
        }
        tempsFlip = dureeFlip;
    }

    void Pirouette()
    {
        if (modele == null || tempsFlip <= 0f)
        {
            return;
        }
        float pas = Mathf.Min(Time.deltaTime, tempsFlip);
        tempsFlip = tempsFlip - pas;
        modele.RotateAround(transform.position + Vector3.up * 0.1f, axeFlip, 360f * pas / dureeFlip);
        if (tempsFlip <= 0f)
        {
            // Fin du tour : on remet le modèle exactement à sa place
            modele.localPosition = modelePosition;
            modele.localRotation = modeleRotation;
        }
    }

    bool AuSol()
    {
        return Physics.Raycast(transform.position, Vector3.down, 0.65f, ~0, QueryTriggerInteraction.Ignore);
    }

    // TRIGGER : les pastilles de boost
    void OnTriggerEnter(Collider autre)
    {
        Boost pastille = autre.GetComponent<Boost>();
        if (pastille == null)
        {
            return;
        }
        boost = Mathf.Min(100f, boost + pastille.quantite);
        if (gestion != null)
        {
            gestion.Jouer(sonBoost);
        }
        Destroy(autre.gameObject);
    }

    // COLLISION : on frappe le ballon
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
        float force = forceFrappe + rb.linearVelocity.magnitude * 0.25f;
        collision.rigidbody.AddForce(direction * force, ForceMode.Impulse);
    }

    // Remet la voiture à sa place (après un but)
    public void Replacer()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = depart;
        rb.rotation = rotationDepart;
        transform.position = depart;
        transform.rotation = rotationDepart;
    }
}
