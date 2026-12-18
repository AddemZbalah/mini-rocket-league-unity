using UnityEngine;

// Le joueur (Mario) : se déplace en 3D, saute, ramasse les pièces,
// écrase les Goombas en leur sautant dessus et perd une vie s'il tombe dans un trou.
public class Joueur : MonoBehaviour
{
    public float vitesse = 6f;
    public float forceSaut = 8f;
    public GestionPartie gestion;

    // Points de retour après une chute (un par morceau de sol)
    public Vector3[] pointsRetour;

    Rigidbody rb;
    Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Le modèle 3D du robot est un enfant du joueur
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // Partie finie : on ne bouge plus
        if (gestion != null && gestion.partieTerminee)
        {
            rb.linearVelocity = Vector3.zero;
            if (anim != null)
            {
                anim.SetFloat("Speed", 0f);
            }
            return;
        }

        // En pause : on ne lit pas le clavier
        if (Time.timeScale == 0f)
        {
            return;
        }

        // 1. Déplacement (Q/D ou flèches gauche/droite, Z/S ou flèches haut/bas)
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(horizontal, 0f, vertical);
        if (direction.magnitude > 1f)
        {
            direction = direction.normalized;
        }

        rb.linearVelocity = new Vector3(
            direction.x * vitesse,
            rb.linearVelocity.y,
            direction.z * vitesse);

        // Le personnage regarde vers où il marche
        if (horizontal != 0f || vertical != 0f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        // 2. Saut (Espace), seulement si on touche le sol
        if (Input.GetButtonDown("Jump") && EstAuSol())
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);
            if (anim != null)
            {
                anim.SetBool("Jump", true);
            }
        }

        Animer();
    }

    // Donne à l'Animator du robot sa vitesse et s'il est au sol
    void Animer()
    {
        if (anim == null)
        {
            return;
        }
        bool sol = EstAuSol();
        Vector3 vitesseSol = rb.linearVelocity;
        vitesseSol.y = 0f;
        anim.SetFloat("Speed", vitesseSol.magnitude);
        anim.SetFloat("MotionSpeed", 1f);
        anim.SetBool("Grounded", sol);
        anim.SetBool("FreeFall", !sol && rb.linearVelocity.y < -2f);
        if (sol && rb.linearVelocity.y <= 0.1f)
        {
            anim.SetBool("Jump", false);
        }
    }

    bool EstAuSol()
    {
        // Une petite sphère lancée vers le bas, sous les pieds
        return Physics.SphereCast(
            transform.position, 0.3f, Vector3.down, out RaycastHit hit,
            0.85f, ~0, QueryTriggerInteraction.Ignore);
    }

    // TRIGGERS : pièces (Bonus) et trous (Danger)
    void OnTriggerEnter(Collider autre)
    {
        if (gestion == null || gestion.partieTerminee)
        {
            return;
        }

        // Boule de feu : une vie en moins, la boule disparaît
        if (autre.GetComponent<BouleDeFeu>() != null)
        {
            gestion.PerdreVie();
            Destroy(autre.gameObject);
            return;
        }

        if (autre.CompareTag("Bonus"))
        {
            gestion.AjouterPoint();
            Destroy(autre.gameObject);
        }

        if (autre.CompareTag("Danger"))
        {
            // On est tombé dans un trou
            gestion.PerdreVie();
            Reapparaitre();
        }
    }

    // COLLISIONS : les Goombas
    void OnCollisionEnter(Collision collision)
    {
        Ennemi ennemi = collision.gameObject.GetComponent<Ennemi>();
        if (ennemi == null || gestion == null || gestion.partieTerminee)
        {
            return;
        }

        if (transform.position.y > collision.transform.position.y + 0.9f)
        {
            // On arrive par le dessus : on écrase le Goomba et on rebondit
            gestion.AjouterPoint();
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, forceSaut * 0.8f, rb.linearVelocity.z);
        }
        else
        {
            // On le touche de côté : on perd une vie
            gestion.PerdreVie();
        }
        Destroy(collision.gameObject);
    }

    void Reapparaitre()
    {
        // On repart du dernier point de retour déjà dépassé (on avance vers le nord, en Z)
        Vector3 retour = pointsRetour.Length > 0 ? pointsRetour[0] : new Vector3(0f, 1f, 0f);
        for (int i = 0; i < pointsRetour.Length; i++)
        {
            if (pointsRetour[i].z <= transform.position.z && pointsRetour[i].z >= retour.z)
            {
                retour = pointsRetour[i];
            }
        }

        rb.linearVelocity = Vector3.zero;
        rb.position = retour;
        transform.position = retour;
    }
}
