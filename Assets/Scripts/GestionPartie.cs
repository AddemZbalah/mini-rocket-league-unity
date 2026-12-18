using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// L'objet Partie compte les points, les vies et le temps, et affiche la fin.
public class GestionPartie : MonoBehaviour
{
    public int points;
    public int vies = 3;
    public float tempsRestant = 180f;
    public bool partieTerminee;

    public TMP_Text textePoints;
    public TMP_Text texteVies;
    public TMP_Text texteTemps;
    public TMP_Text texteFin;

    public AudioClip sonPoint;
    public AudioClip sonVie;
    public AudioClip sonVictoire;
    AudioSource hautParleur;

    public GameObject panneauPause;
    bool enPause;

    void Start()
    {
        Time.timeScale = 1f;
        hautParleur = GetComponent<AudioSource>();
        if (texteFin != null)
        {
            texteFin.text = "";
        }
        if (panneauPause != null)
        {
            panneauPause.SetActive(false);
        }
        Afficher();
    }

    void Update()
    {
        // R recommence quand la partie est finie
        if (partieTerminee && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        // Échap : pause
        if (!partieTerminee && Input.GetKeyDown(KeyCode.Escape))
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
            if (panneauPause != null)
            {
                panneauPause.SetActive(enPause);
            }
        }

        if (partieTerminee)
        {
            return;
        }

        // Le chrono
        tempsRestant = tempsRestant - Time.deltaTime;
        Afficher();
        if (tempsRestant <= 0f)
        {
            tempsRestant = 0f;
            Afficher();
            Terminer("Temps écoulé");
        }
    }

    public void AjouterPoint()
    {
        if (partieTerminee)
        {
            return;
        }
        points = points + 1;
        Afficher();
        Jouer(sonPoint);
    }

    public void PerdreVie()
    {
        if (partieTerminee)
        {
            return;
        }
        vies = vies - 1;
        Afficher();
        Jouer(sonVie);
        if (vies <= 0)
        {
            Terminer("Perdu");
        }
    }

    public void Gagner()
    {
        if (partieTerminee)
        {
            return;
        }
        Jouer(sonVictoire);
        Terminer("Gagné ! Score : " + points);
    }

    public void Terminer(string message)
    {
        partieTerminee = true;
        if (texteFin != null)
        {
            texteFin.text = message + "\nAppuie sur R";
        }
    }

    void Afficher()
    {
        if (textePoints != null)
        {
            textePoints.text = "Pièces : " + points;
        }
        if (texteVies != null)
        {
            texteVies.text = "Vies : " + vies;
        }
        if (texteTemps != null)
        {
            texteTemps.text = "Temps : " + Mathf.CeilToInt(tempsRestant);
        }
    }

    void Jouer(AudioClip clip)
    {
        if (hautParleur != null && clip != null)
        {
            hautParleur.PlayOneShot(clip);
        }
    }
}
