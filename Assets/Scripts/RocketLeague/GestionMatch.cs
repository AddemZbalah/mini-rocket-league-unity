using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// L'objet Match : écran des règles, buts, chrono, prolongation, remise en jeu, fin du match.
public class GestionMatch : MonoBehaviour
{
    public int butsBleu;
    public int butsOrange;
    public int butsPourGagner = 3;
    public float tempsRestant = 120f;
    public bool partieTerminee;

    public GameObject prefabBallon;
    public Transform pointBallon;
    public Voiture voiture;
    public Adversaire adversaire;
    public Ballon ballon;      // le ballon en jeu (recréé après chaque but)
    public GameObject effetBut;

    public TMP_Text texteScore;
    public TMP_Text texteTemps;
    public TMP_Text texteMessage;
    public TMP_Text texteFin;
    public TMP_Text texteBoost;
    public RectTransform barreBoost;
    public GameObject panneauPause;
    public GameObject panneauRegles;

    public AudioClip sonBut;
    AudioSource hautParleur;

    bool enPause;
    bool prolongation;
    float tempsProlongation;
    float attenteBallon;
    float dureeMessage;

    void Start()
    {
        Time.timeScale = 1f;
        hautParleur = GetComponent<AudioSource>();
        texteFin.text = "";
        texteMessage.text = "";
        panneauPause.SetActive(false);
        // Au lancement, on montre les règles : le match attend Entrée
        panneauRegles.SetActive(true);
        NouveauBallon();
        Afficher();
    }

    // Les voitures ont le droit de bouger ?
    public bool PeutJouer()
    {
        if (partieTerminee)
        {
            return false;
        }
        if (panneauRegles.activeSelf)
        {
            return false;
        }
        if (enPause)
        {
            return false;
        }
        return true;
    }

    void Update()
    {
        // R recommence quand le match est fini
        if (partieTerminee && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        // Écran des règles : Entrée pour jouer
        if (panneauRegles.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.H))
            {
                panneauRegles.SetActive(false);
            }
            return;
        }

        if (partieTerminee)
        {
            return;
        }

        // H : revoir les règles pendant le match
        if (enPause == false && Input.GetKeyDown(KeyCode.H))
        {
            panneauRegles.SetActive(true);
            return;
        }

        // Échap : pause (séance 8)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (enPause == false)
            {
                enPause = true;
                Time.timeScale = 0f;
            }
            else
            {
                enPause = false;
                Time.timeScale = 1f;
            }
            panneauPause.SetActive(enPause);
        }
        if (enPause)
        {
            return;
        }

        // Message qui s'efface
        if (dureeMessage > 0f)
        {
            dureeMessage = dureeMessage - Time.deltaTime;
            if (dureeMessage <= 0f && texteMessage != null)
            {
                texteMessage.text = "";
            }
        }

        // Après un but : on fête, puis on remet tout au centre
        if (attenteBallon > 0f)
        {
            attenteBallon = attenteBallon - Time.deltaTime;
            if (attenteBallon <= 0f)
            {
                NouveauBallon();
                voiture.Replacer();
                adversaire.Replacer();
            }
            return;
        }

        // Le chrono
        if (prolongation)
        {
            tempsProlongation = tempsProlongation + Time.deltaTime;
        }
        else
        {
            tempsRestant = tempsRestant - Time.deltaTime;
            if (tempsRestant <= 0f)
            {
                tempsRestant = 0f;
                if (butsBleu > butsOrange)
                {
                    Terminer("Gagné !");
                }
                else if (butsBleu < butsOrange)
                {
                    Terminer("Perdu");
                }
                else
                {
                    prolongation = true;
                    Message("PROLONGATION !\n<size=50%>Le prochain but gagne</size>", 2.5f);
                }
            }
        }
        Afficher();
    }

    public void But(bool pourBleu, int valeur, Vector3 position)
    {
        if (partieTerminee || attenteBallon > 0f)
        {
            return;
        }

        if (pourBleu)
        {
            butsBleu = butsBleu + valeur;
            if (valeur > 1)
            {
                Message("BUT EN BOOST ! x2", 2.5f);
            }
            else
            {
                Message("BUT !", 2.5f);
            }
        }
        else
        {
            butsOrange = butsOrange + valeur;
            Message("L'ORANGE MARQUE !", 2.5f);
        }
        Jouer(sonBut);
        if (effetBut != null)
        {
            GameObject effet = Instantiate(effetBut, position, Quaternion.identity);
            Destroy(effet, 4f);
        }
        Afficher();

        if (prolongation)
        {
            if (pourBleu)
            {
                Terminer("Gagné !");
            }
            else
            {
                Terminer("Perdu");
            }
        }
        else if (butsBleu >= butsPourGagner)
        {
            Terminer("Gagné !");
        }
        else if (butsOrange >= butsPourGagner)
        {
            Terminer("Perdu");
        }
        else
        {
            attenteBallon = 2.5f;
        }
    }

    void NouveauBallon()
    {
        if (prefabBallon != null && pointBallon != null)
        {
            GameObject objet = Instantiate(prefabBallon, pointBallon.position, Quaternion.identity);
            ballon = objet.GetComponent<Ballon>();
        }
    }

    void Message(string texte, float duree)
    {
        if (texteMessage != null)
        {
            texteMessage.text = texte;
        }
        dureeMessage = duree;
    }

    public void Terminer(string message)
    {
        partieTerminee = true;
        texteMessage.text = "";
        if (texteFin != null)
        {
            texteFin.text = message + "\n<size=40%>" + butsBleu + " - " + butsOrange + "</size>\n<size=50%>Appuie sur R</size>";
        }
    }

    public void AfficherBoost(float boost)
    {
        if (texteBoost != null)
        {
            texteBoost.text = "BOOST " + Mathf.RoundToInt(boost);
        }
        if (barreBoost != null)
        {
            barreBoost.localScale = new Vector3(boost / 100f, 1f, 1f);
        }
    }

    void Afficher()
    {
        if (texteScore != null)
        {
            texteScore.text = "<color=#3AA0FF>BLEU " + butsBleu + "</color>   -   <color=#FF8A20>" + butsOrange + " ORANGE</color>";
        }
        if (texteTemps != null)
        {
            if (prolongation)
            {
                int p = Mathf.FloorToInt(tempsProlongation);
                texteTemps.text = "+" + (p / 60) + ":" + (p % 60).ToString("00");
            }
            else
            {
                int t = Mathf.CeilToInt(tempsRestant);
                texteTemps.text = (t / 60) + ":" + (t % 60).ToString("00");
            }
        }
    }

    public void Jouer(AudioClip clip)
    {
        if (hautParleur != null && clip != null)
        {
            hautParleur.PlayOneShot(clip);
        }
    }
}
