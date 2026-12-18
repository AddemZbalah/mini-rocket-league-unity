using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// Menu Mario > Construire le niveau : crée la scène Assets/Scenes/Mario.unity
// avec le sol, les tuyaux, les blocs, les pièces, le drapeau, l'interface et la partie.
public static class ConstruireNiveauMario
{
    const string DossierMat = "Assets/Materials/Mario";
    const string DossierPrefab = "Assets/Prefabs/Mario";
    const string CheminScene = "Assets/Scenes/Mario.unity";

    [MenuItem("Mario/Construire le niveau")]
    public static void Construire()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        AjouterTag("Bonus");
        AjouterTag("Danger");
        CreerDossier("Assets/Materials", "Mario");
        CreerDossier("Assets/Prefabs", "Mario");

        // ---------- Matériaux ----------
        Material matSol = Mat("Sol", new Color(0.55f, 0.33f, 0.16f));
        Material matHerbe = Mat("Herbe", new Color(0.25f, 0.75f, 0.2f));
        Material matBrique = Mat("Brique", new Color(0.75f, 0.35f, 0.15f));
        Material matMystere = Mat("Mystere", new Color(1f, 0.8f, 0.1f));
        Material matVide = Mat("BlocVide", new Color(0.45f, 0.3f, 0.2f));
        Material matTuyau = Mat("Tuyau", new Color(0.1f, 0.65f, 0.15f));
        Material matMario = Mat("Mario", new Color(0.9f, 0.1f, 0.1f));
        Material matSalopette = Mat("Salopette", new Color(0.15f, 0.25f, 0.85f));
        Material matGoomba = Mat("Goomba", new Color(0.5f, 0.28f, 0.12f));
        Material matBlanc = Mat("Blanc", Color.white);
        Material matPiece = Mat("Piece", new Color(1f, 0.85f, 0f));
        Material matMat = Mat("Mat", new Color(0.85f, 0.85f, 0.85f));
        Material matDrapeau = Mat("Drapeau", new Color(0.1f, 0.8f, 0.2f));
        Material matPierre = Mat("Pierre", new Color(0.55f, 0.55f, 0.6f));
        Material matPierreFond = Mat("PierreFond", new Color(0.3f, 0.3f, 0.36f));
        Material matRessort = Mat("Ressort", new Color(1f, 0.35f, 0.75f));
        Material matLave = MatLumineux("Lave", new Color(0.95f, 0.22f, 0.02f));
        Material matFeu = MatLumineux("Feu", new Color(1f, 0.55f, 0.05f));

        // ---------- Nouvelle scène ----------
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;

        // ---------- Prefabs ----------
        GameObject prefabGoomba = CreerPrefabGoomba(matGoomba, matBlanc);
        GameObject prefabPieceEffet = CreerPrefabPieceEffet(matPiece);
        GameObject prefabPiece = CreerPrefabPiece(matPiece);

        // ---------- Partie ----------
        GameObject partie = new GameObject("Partie");
        GestionPartie gestion = partie.AddComponent<GestionPartie>();
        AudioSource hautParleur = partie.AddComponent<AudioSource>();
        hautParleur.playOnAwake = false;
        hautParleur.spatialBlend = 0f;
        gestion.sonPoint = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/SoundFX/SFX_PositiveSound01.ogg");
        gestion.sonVie = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/SoundFX/SFX_Respawn.ogg");
        gestion.sonVictoire = gestion.sonPoint;
        gestion.tempsRestant = 180f;

        GameObject musique = new GameObject("Musique");
        AudioSource sourceMusique = musique.AddComponent<AudioSource>();
        sourceMusique.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/SoundFX/Music_Exciting.ogg");
        sourceMusique.loop = true;
        sourceMusique.playOnAwake = true;
        sourceMusique.volume = 0.25f;
        sourceMusique.spatialBlend = 0f;

        GameObject prefabFeu = CreerPrefabBouleDeFeu(matFeu);

        // ---------- Matériaux du décor (vue du dessus) ----------
        Material matEau = Mat("Eau", new Color(0.15f, 0.5f, 0.95f));
        if (matEau.HasProperty("_Smoothness")) matEau.SetFloat("_Smoothness", 0.85f);
        Material matSable = Mat("Sable", new Color(0.93f, 0.82f, 0.55f));
        Material matBois = Mat("Bois", new Color(0.55f, 0.36f, 0.2f));
        Material matFeuillage = Mat("Feuillage", new Color(0.12f, 0.5f, 0.15f));
        Material matFeuillageClair = Mat("FeuillageClair", new Color(0.35f, 0.68f, 0.2f));
        Material matRocher = Mat("Rocher", new Color(0.5f, 0.5f, 0.52f));
        Material matDallage = Mat("Dallage", new Color(0.62f, 0.6f, 0.58f));
        Material[] matFleurs =
        {
            Mat("FleurRouge", new Color(0.95f, 0.2f, 0.25f)),
            Mat("FleurBlanche", new Color(1f, 1f, 0.95f)),
            Mat("FleurJaune", new Color(1f, 0.9f, 0.2f)),
            Mat("FleurViolette", new Color(0.6f, 0.3f, 0.9f))
        };
        System.Random hasard = new System.Random(7);

        Transform niveau = new GameObject("Niveau").transform;
        Transform decor = new GameObject("Decor").transform;
        decor.SetParent(niveau);

        // ---------- L'île et la mer ----------
        // La mer : un grand plan bleu sous l'île (décor, pas de collider)
        GameObject mer = Cube("Mer", new Vector3(0f, -1.1f, 60f), new Vector3(300f, 1f, 300f), matEau, decor);
        Object.DestroyImmediate(mer.GetComponent<Collider>());

        // Trois morceaux de terre : départ + plaine, puis le château, séparés par la rivière et les douves
        Terre("TerreDepart", -6f, 25f, matSol, matHerbe, niveau);
        Terre("TerrePlaine", 33f, 85f, matSol, matHerbe, niveau);
        Terre("TerreChateau", 90f, 128f, matSol, matDallage, niveau);

        // Les chemins de sable (décor)
        Chemin(new Vector3(0f, 0f, 10f), new Vector3(4f, 1f, 30f), matSable, decor);
        Chemin(new Vector3(0f, 0f, 59f), new Vector3(4f, 1f, 52f), matSable, decor);

        // Délimitations : murs invisibles + barrières en bois visibles
        Invisible("BordGauche", new Vector3(-14.8f, 5f, 60f), new Vector3(0.5f, 20f, 140f), niveau);
        Invisible("BordDroit", new Vector3(14.8f, 5f, 60f), new Vector3(0.5f, 20f, 140f), niveau);
        Invisible("BordSud", new Vector3(0f, 5f, -5.5f), new Vector3(30f, 20f, 0.5f), niveau);
        Invisible("BordNord", new Vector3(0f, 5f, 125.5f), new Vector3(30f, 20f, 0.5f), niveau);
        Transform barrieres = new GameObject("Barrieres").transform;
        barrieres.SetParent(decor);
        Barriere(new Vector3(-14.5f, 0f, -5f), new Vector3(14.5f, 0f, -5f), matBois, barrieres);
        Barriere(new Vector3(-14.5f, 0f, -5f), new Vector3(-14.5f, 0f, 24.5f), matBois, barrieres);
        Barriere(new Vector3(14.5f, 0f, -5f), new Vector3(14.5f, 0f, 24.5f), matBois, barrieres);
        Barriere(new Vector3(-14.5f, 0f, 33.5f), new Vector3(-14.5f, 0f, 84.5f), matBois, barrieres);
        Barriere(new Vector3(14.5f, 0f, 33.5f), new Vector3(14.5f, 0f, 84.5f), matBois, barrieres);

        // Le vide sous l'île : trigger Danger (secours)
        GameObject vide = Invisible("Vide", new Vector3(0f, -8f, 60f), new Vector3(300f, 2f, 300f), niveau);
        vide.GetComponent<BoxCollider>().isTrigger = true;
        vide.tag = "Danger";

        // ---------- Zone 1 : le départ ----------
        Transform blocs = new GameObject("Blocs").transform;
        blocs.SetParent(niveau);
        for (int i = 0; i < 7; i++)
        {
            Vector3 p = new Vector3(-3f + i, 3.2f, 12f);
            if (i % 2 == 1)
            {
                Mystere(p, matMystere, matVide, prefabPieceEffet, gestion, blocs);
            }
            else
            {
                Brique(p, matBrique, blocs);
            }
        }
        Mystere(new Vector3(8f, 3.2f, 18f), matMystere, matVide, prefabPieceEffet, gestion, blocs);
        Mystere(new Vector3(-8f, 3.2f, 6f), matMystere, matVide, prefabPieceEffet, gestion, blocs);

        // ---------- Zone 2 : la rivière ----------
        // Le pont, deux rondins qui bougent, et l'eau qui fait perdre une vie
        Cube("Pont", new Vector3(0f, -0.2f, 29f), new Vector3(3f, 0.4f, 9.2f), matBois, niveau);
        Cube("RampeGauche", new Vector3(-1.6f, 0.4f, 29f), new Vector3(0.2f, 0.8f, 9.2f), matBois, decor);
        Cube("RampeDroite", new Vector3(1.6f, 0.4f, 29f), new Vector3(0.2f, 0.8f, 9.2f), matBois, decor);
        GameObject rondin1 = Cube("Rondin", new Vector3(-12f, -0.25f, 27f), new Vector3(3f, 0.5f, 2.5f), matBois, niveau);
        PlateformeMobile pr1 = rondin1.AddComponent<PlateformeMobile>();
        pr1.trajet = new Vector3(8f, 0f, 0f);
        pr1.duree = 2.5f;
        GameObject rondin2 = Cube("Rondin", new Vector3(12f, -0.25f, 31f), new Vector3(3f, 0.5f, 2.5f), matBois, niveau);
        PlateformeMobile pr2 = rondin2.AddComponent<PlateformeMobile>();
        pr2.trajet = new Vector3(-8f, 0f, 0f);
        pr2.duree = 2.5f;
        GameObject riviere = Invisible("Riviere", new Vector3(0f, -1.5f, 29f), new Vector3(30f, 1.5f, 8f), niveau);
        riviere.GetComponent<BoxCollider>().isTrigger = true;
        riviere.tag = "Danger";

        // ---------- Zone 3 : la plaine des Goombas ----------
        Transform tuyaux = new GameObject("Tuyaux").transform;
        tuyaux.SetParent(niveau);
        Vector3[] positionsTuyaux =
        {
            new Vector3(-9f, 0f, 42f), new Vector3(9f, 0f, 50f), new Vector3(-7f, 0f, 58f), new Vector3(10f, 0f, 62f)
        };
        float[] hauteursTuyaux = { 1.5f, 2f, 2.5f, 1.5f };
        for (int i = 0; i < positionsTuyaux.Length; i++)
        {
            Tuyau(positionsTuyaux[i], hauteursTuyaux[i], matTuyau, tuyaux);
        }

        // ---------- Zone 4 : les plateaux ----------
        Plateau("PlateauBas", new Vector3(-7.5f, 0f, 68f), new Vector3(7f, 2f, 8f), matRocher, matHerbe, niveau);
        Plateau("PlateauHaut", new Vector3(7.5f, 0f, 72f), new Vector3(7f, 5f, 12f), matRocher, matHerbe, niveau);
        Ressort(new Vector3(2.5f, 0f, 70f), matRessort, niveau);
        Mystere(new Vector3(-7.5f, 5.2f, 68f), matMystere, matVide, prefabPieceEffet, gestion, blocs);
        Mystere(new Vector3(7.5f, 8.2f, 74f), matMystere, matVide, prefabPieceEffet, gestion, blocs);

        // ---------- Zone 5 : les douves de lave et le château ----------
        GameObject douves = Cube("Douves", new Vector3(0f, -0.55f, 87.5f), new Vector3(44f, 0.5f, 5f), matLave, niveau);
        douves.GetComponent<BoxCollider>().isTrigger = true;
        douves.tag = "Danger";
        Cube("PontLevis", new Vector3(0f, -0.2f, 87.5f), new Vector3(4f, 0.4f, 6.2f), matBois, niveau);

        Transform chateau = new GameObject("Chateau").transform;
        chateau.SetParent(niveau);
        float hMur = 3.5f;
        Cube("MurSudGauche", new Vector3(-8.5f, hMur / 2f, 91f), new Vector3(11f, hMur, 1f), matPierre, chateau);
        Cube("MurSudDroit", new Vector3(8.5f, hMur / 2f, 91f), new Vector3(11f, hMur, 1f), matPierre, chateau);
        Cube("MurNord", new Vector3(0f, hMur / 2f, 124f), new Vector3(29f, hMur, 1f), matPierre, chateau);
        Cube("MurOuest", new Vector3(-14f, hMur / 2f, 107.5f), new Vector3(1f, hMur, 33f), matPierre, chateau);
        Cube("MurEst", new Vector3(14f, hMur / 2f, 107.5f), new Vector3(1f, hMur, 33f), matPierre, chateau);
        Cube("Linteau", new Vector3(0f, hMur + 0.5f, 91f), new Vector3(6f, 1f, 1.2f), matPierre, chateau);
        Vector3[] coins = { new Vector3(-14f, 0f, 91f), new Vector3(14f, 0f, 91f), new Vector3(-14f, 0f, 124f), new Vector3(14f, 0f, 124f) };
        foreach (Vector3 c in coins)
        {
            Tourelle(c, 2.6f, 6f, matPierre, matBrique, chateau);
        }
        Tourelle(new Vector3(-3.2f, 0f, 91f), 1.4f, 5f, matPierre, matBrique, chateau);
        Tourelle(new Vector3(3.2f, 0f, 91f), 1.4f, 5f, matPierre, matBrique, chateau);
        for (float x = -12f; x <= 12f; x += 2f)
        {
            Cube("Creneau", new Vector3(x, hMur + 0.35f, 124f), new Vector3(0.9f, 0.7f, 1f), matPierre, chateau);
        }

        // Flaques de lave dans la cour (une barre en travers du chemin à sauter)
        Transform laves = new GameObject("FlaquesDeLave").transform;
        laves.SetParent(chateau);
        // Elles bloquent le chemin tout droit : il faut zigzaguer ou sauter
        Flaque(new Vector3(-4.75f, 0f, 97.5f), new Vector3(17.5f, 3f), matLave, laves);
        Flaque(new Vector3(4.75f, 0f, 103.5f), new Vector3(17.5f, 3f), matLave, laves);
        Flaque(new Vector3(-4.75f, 0f, 109.5f), new Vector3(17.5f, 3f), matLave, laves);
        Flaque(new Vector3(0f, 0f, 114.5f), new Vector3(27f, 2f), matLave, laves);

        // Le drapeau sur une estrade au fond de la cour
        Cube("Estrade", new Vector3(0f, 0.5f, 119.5f), new Vector3(4f, 1f, 4f), matPierre, chateau);
        CreerDrapeau(new Vector3(0f, 1f, 120f), gestion, matMat, matDrapeau, chateau);

        // ---------- Pièces ----------
        Transform pieces = new GameObject("Pieces").transform;
        pieces.SetParent(niveau);
        List<Vector3> positionsPieces = new List<Vector3>();
        for (int i = 0; i < 4; i++) positionsPieces.Add(new Vector3(0f, 1f, 2f + i * 1.5f));
        positionsPieces.Add(new Vector3(-10f, 1f, 2f));
        positionsPieces.Add(new Vector3(10f, 1f, 14f));
        positionsPieces.Add(new Vector3(-6f, 1f, 1f));
        for (int i = 0; i < 3; i++) positionsPieces.Add(new Vector3(-6f + i * 6f, 1.2f, 29f));
        positionsPieces.Add(new Vector3(-9f, 3f, 42f));
        positionsPieces.Add(new Vector3(9f, 3.5f, 50f));
        positionsPieces.Add(new Vector3(-7f, 4f, 58f));
        for (int i = 0; i < 5; i++) positionsPieces.Add(new Vector3(0f, 1f, 38f + i * 5f));
        positionsPieces.Add(new Vector3(-9f, 3f, 66f));
        positionsPieces.Add(new Vector3(-6f, 3f, 70f));
        for (int i = 0; i < 3; i++) positionsPieces.Add(new Vector3(6f + i * 1.5f, 6f, 68f));
        positionsPieces.Add(new Vector3(0f, 1f, 87.5f));
        positionsPieces.Add(new Vector3(9f, 1f, 97.5f));
        positionsPieces.Add(new Vector3(-9f, 1f, 103.5f));
        positionsPieces.Add(new Vector3(9f, 1f, 109.5f));
        positionsPieces.Add(new Vector3(0f, 2.5f, 114.5f));
        positionsPieces.Add(new Vector3(-11f, 1f, 120f));
        positionsPieces.Add(new Vector3(11f, 1f, 121f));
        foreach (Vector3 p in positionsPieces)
        {
            GameObject piece = (GameObject)PrefabUtility.InstantiatePrefab(prefabPiece, pieces);
            piece.transform.position = p;
        }

        // ---------- Décor : arbres, rochers, fleurs ----------
        Transform arbres = new GameObject("Arbres").transform;
        arbres.SetParent(decor);
        // Une rangée d'arbres de chaque côté, derrière les barrières
        for (float z = -4f; z < 85f; z += 3.2f)
        {
            if (z > 23f && z < 35f) continue;
            for (int cote = -1; cote <= 1; cote += 2)
            {
                float x = cote * (16.5f + (float)hasard.NextDouble() * 4f);
                Arbre(new Vector3(x, 0f, z + (float)hasard.NextDouble()), 0.8f + (float)hasard.NextDouble() * 0.6f,
                    matBois, hasard.Next(2) == 0 ? matFeuillage : matFeuillageClair, arbres, false);
            }
        }
        // Quelques arbres et rochers dans le passage : des obstacles
        Arbre(new Vector3(-10f, 0f, 9f), 1f, matBois, matFeuillage, arbres, true);
        Arbre(new Vector3(10f, 0f, 4f), 1.1f, matBois, matFeuillageClair, arbres, true);
        Arbre(new Vector3(-11f, 0f, 20f), 0.9f, matBois, matFeuillage, arbres, true);
        Arbre(new Vector3(11f, 0f, 40f), 1f, matBois, matFeuillage, arbres, true);
        Arbre(new Vector3(-11f, 0f, 80f), 1f, matBois, matFeuillageClair, arbres, true);
        Arbre(new Vector3(12f, 0f, 81f), 0.9f, matBois, matFeuillage, arbres, true);
        Transform rochers = new GameObject("Rochers").transform;
        rochers.SetParent(decor);
        Rocher(new Vector3(5f, 0f, 44f), 1.4f, matRocher, rochers);
        Rocher(new Vector3(-4f, 0f, 53f), 1.1f, matRocher, rochers);
        Rocher(new Vector3(4f, 0f, 60f), 1.3f, matRocher, rochers);
        Rocher(new Vector3(-12f, 0f, 47f), 1f, matRocher, rochers);
        Transform fleurs = new GameObject("Fleurs").transform;
        fleurs.SetParent(decor);
        for (int i = 0; i < 160; i++)
        {
            float z = -4f + (float)hasard.NextDouble() * 88f;
            if (z > 24f && z < 34f) continue;
            float x = -21f + (float)hasard.NextDouble() * 42f;
            if (Mathf.Abs(x) < 2.5f) continue;
            Deco("Fleur", fleurs, PrimitiveType.Sphere, new Vector3(x, 0.12f, z), Vector3.one * 0.22f, matFleurs[hasard.Next(matFleurs.Length)]);
        }

        // ---------- Joueur ----------
        GameObject joueur = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        joueur.name = "Joueur";
        joueur.transform.position = new Vector3(0f, 1f, 0f);
        joueur.transform.rotation = Quaternion.identity;
        joueur.GetComponent<Renderer>().sharedMaterial = matSalopette;
        PhysicsMaterial sansFriction = ChargerOuCreerPhysique();
        joueur.GetComponent<Collider>().sharedMaterial = sansFriction;
        Rigidbody rbJoueur = joueur.AddComponent<Rigidbody>();
        rbJoueur.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rbJoueur.interpolation = RigidbodyInterpolation.Interpolate;
        rbJoueur.collisionDetectionMode = CollisionDetectionMode.Continuous;
        Joueur scriptJoueur = joueur.AddComponent<Joueur>();
        scriptJoueur.gestion = gestion;
        scriptJoueur.pointsRetour = new Vector3[]
        {
            new Vector3(0f, 1f, 0f), new Vector3(0f, 1f, 22f), new Vector3(0f, 1f, 35f),
            new Vector3(0f, 1f, 82f), new Vector3(0f, 1f, 93f)
        };
        AjouterRobot(joueur, matMario);

        // ---------- Générateur de Goombas : ils sortent des tuyaux ----------
        GameObject generateur = new GameObject("Generateur");
        Generateur gen = generateur.AddComponent<Generateur>();
        gen.ennemi = prefabGoomba;
        gen.joueur = joueur.transform;
        gen.gestion = gestion;
        gen.intervalle = 2.5f;
        List<Transform> listePoints = new List<Transform>();
        for (int i = 0; i < positionsTuyaux.Length; i++)
        {
            GameObject point = new GameObject("Point" + (i + 1));
            point.transform.SetParent(generateur.transform);
            point.transform.position = positionsTuyaux[i] + new Vector3(0f, hauteursTuyaux[i] + 0.6f, 0f);
            listePoints.Add(point.transform);
        }
        gen.points = listePoints.ToArray();

        // ---------- Générateur de boules de feu : elles tombent du ciel sur la cour ----------
        GameObject generateurFeu = new GameObject("GenerateurFeu");
        Generateur genFeu = generateurFeu.AddComponent<Generateur>();
        genFeu.ennemi = prefabFeu;
        genFeu.joueur = joueur.transform;
        genFeu.gestion = gestion;
        genFeu.intervalle = 0.9f;
        genFeu.dureeDeVie = 7f;
        genFeu.activerApresZ = 91f;
        genFeu.evitezJoueur = false;
        genFeu.viserJoueur = true;
        genFeu.dispersion = 3f;
        List<Transform> pointsFeu = new List<Transform>();
        for (float x = -10f; x <= 10f; x += 4f)
        {
            for (float z = 96f; z <= 118f; z += 5.5f)
            {
                GameObject point = new GameObject("PointFeu");
                point.transform.SetParent(generateurFeu.transform);
                point.transform.position = new Vector3(x, 22f, z);
                pointsFeu.Add(point.transform);
            }
        }
        genFeu.points = pointsFeu.ToArray();

        // ---------- Caméra (vue du dessus) et lumière ----------
        Camera cam = Camera.main;
        cam.transform.position = new Vector3(0f, 16f, -6f);
        cam.transform.rotation = Quaternion.Euler(70f, 0f, 0f);
        cam.fieldOfView = 50f;
        SuivreJoueur suivi = cam.gameObject.AddComponent<SuivreJoueur>();
        suivi.cible = joueur.transform;
        suivi.decalage = new Vector3(0f, 16f, -6f);

        Light lumiere = Object.FindAnyObjectByType<Light>();
        if (lumiere != null)
        {
            lumiere.transform.rotation = Quaternion.Euler(55f, -35f, 0f);
            lumiere.shadows = LightShadows.Soft;
        }

        // ---------- Interface ----------
        GameObject canvasObj = new GameObject("Canvas", typeof(RectTransform));
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        gestion.textePoints = Texte("TextePoints", canvasObj.transform, new Vector2(0f, 1f), new Vector2(40f, -40f), 48, TextAlignmentOptions.TopLeft, "Pièces : 0");
        gestion.texteVies = Texte("TexteVies", canvasObj.transform, new Vector2(0f, 1f), new Vector2(40f, -100f), 48, TextAlignmentOptions.TopLeft, "Vies : 3");
        gestion.texteTemps = Texte("TexteTemps", canvasObj.transform, new Vector2(1f, 1f), new Vector2(-40f, -40f), 48, TextAlignmentOptions.TopRight, "Temps : 180");
        gestion.texteFin = Texte("TexteFin", canvasObj.transform, new Vector2(0.5f, 0.5f), Vector2.zero, 90, TextAlignmentOptions.Center, "");
        TMP_Text aide = Texte("TexteAide", canvasObj.transform, new Vector2(0.5f, 0f), new Vector2(0f, 30f), 30, TextAlignmentOptions.Bottom,
            "Q/D Z/S ou flèches : bouger   •   Espace : sauter   •   Échap : pause\nTraverse la rivière, évite les Goombas, entre dans le château et touche le drapeau !");
        aide.rectTransform.sizeDelta = new Vector2(1800f, 120f);

        GameObject pause = new GameObject("PanneauPause", typeof(RectTransform));
        pause.transform.SetParent(canvasObj.transform, false);
        RectTransform rtPause = pause.GetComponent<RectTransform>();
        rtPause.anchorMin = Vector2.zero;
        rtPause.anchorMax = Vector2.one;
        rtPause.offsetMin = Vector2.zero;
        rtPause.offsetMax = Vector2.zero;
        pause.AddComponent<Image>().color = new Color(0f, 0f, 0f, 150f / 255f);
        Texte("TextePause", pause.transform, new Vector2(0.5f, 0.5f), Vector2.zero, 110, TextAlignmentOptions.Center, "Pause\n<size=50>Échap pour reprendre</size>");
        gestion.panneauPause = pause;
        pause.SetActive(false);

        // ---------- Enregistrer ----------
        EditorSceneManager.SaveScene(scene, CheminScene);
        AjouterSceneAuBuild(CheminScene);
        AssetDatabase.SaveAssets();
        Debug.Log("Niveau Mario construit : " + CheminScene);
    }

    // ================= Aides =================

    static void Sol(string nom, float debutX, float finX, Material terre, Material herbe, Transform parent)
    {
        float longueur = finX - debutX;
        float centre = (debutX + finX) / 2f;
        GameObject sol = Cube(nom, new Vector3(centre, -1f, 0f), new Vector3(longueur, 2f, 7f), terre, parent);
        GameObject dessus = GameObject.CreatePrimitive(PrimitiveType.Cube);
        dessus.name = "Herbe";
        Object.DestroyImmediate(dessus.GetComponent<Collider>());
        dessus.transform.SetParent(sol.transform, false);
        dessus.transform.localPosition = new Vector3(0f, 0.45f, 0f);
        dessus.transform.localScale = new Vector3(1.001f, 0.12f, 1.001f);
        dessus.GetComponent<Renderer>().sharedMaterial = herbe;
    }

    static GameObject Cube(string nom, Vector3 position, Vector3 echelle, Material m, Transform parent)
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.name = nom;
        c.transform.SetParent(parent);
        c.transform.position = position;
        c.transform.localScale = echelle;
        c.GetComponent<Renderer>().sharedMaterial = m;
        return c;
    }

    static GameObject Invisible(string nom, Vector3 position, Vector3 echelle, Transform parent)
    {
        GameObject c = Cube(nom, position, echelle, null, parent);
        Object.DestroyImmediate(c.GetComponent<MeshRenderer>());
        Object.DestroyImmediate(c.GetComponent<MeshFilter>());
        return c;
    }

    static void Brique(Vector3 position, Material m, Transform parent)
    {
        Cube("Brique", position, Vector3.one, m, parent);
    }

    static void Mystere(Vector3 position, Material m, Material vide, GameObject pieceEffet, GestionPartie gestion, Transform parent)
    {
        GameObject bloc = Cube("BlocMystere", position, Vector3.one, m, parent);
        BlocMystere script = bloc.AddComponent<BlocMystere>();
        script.piece = pieceEffet;
        script.materiauVide = vide;
        script.gestion = gestion;
    }

    static GameObject Plateforme(float centreX, float dessusY, float largeur, Material m, Transform parent)
    {
        return Cube("Plateforme", new Vector3(centreX, dessusY - 0.25f, 0f), new Vector3(largeur, 0.5f, 3f), m, parent);
    }

    static void Ressort(Vector3 basePosition, Material m, Transform parent)
    {
        GameObject r = Cube("Ressort", basePosition + new Vector3(0f, 0.15f, 0f), new Vector3(1.5f, 0.3f, 1.5f), m, parent);
        r.AddComponent<SolBounce>().forceRebond = 16f;
    }

    static void CreerDrapeau(Vector3 basePosition, GestionPartie gestion, Material matMat, Material matToile, Transform parent)
    {
        GameObject drapeau = new GameObject("Drapeau");
        drapeau.transform.SetParent(parent);
        drapeau.transform.position = basePosition;
        Deco("Mat", drapeau.transform, PrimitiveType.Cylinder, new Vector3(0f, 2.5f, 0f), new Vector3(0.15f, 2.5f, 0.15f), matMat);
        Deco("Toile", drapeau.transform, PrimitiveType.Cube, new Vector3(-0.6f, 4.5f, 0f), new Vector3(1.1f, 0.7f, 0.1f), matToile);
        Deco("Boule", drapeau.transform, PrimitiveType.Sphere, new Vector3(0f, 5.1f, 0f), new Vector3(0.35f, 0.35f, 0.35f), matToile);
        BoxCollider zone = drapeau.AddComponent<BoxCollider>();
        zone.isTrigger = true;
        zone.center = new Vector3(0f, 2.5f, 0f);
        zone.size = new Vector3(1f, 5f, 7f);
        drapeau.AddComponent<Drapeau>().gestion = gestion;
    }

    static void AjouterRobot(GameObject joueur, Material secours)
    {
        GameObject modele = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SourceFiles/TimmyRobot/Models/TimmyRobot.fbx");
        GameObject prefabRobot = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerRobot.prefab");
        if (modele == null || prefabRobot == null)
        {
            // Pas de modèle : on garde la capsule
            joueur.GetComponent<Renderer>().sharedMaterial = secours;
            Debug.LogWarning("Modèle TimmyRobot introuvable, la capsule reste visible.");
            return;
        }

        joueur.GetComponent<MeshRenderer>().enabled = false;

        GameObject robot = (GameObject)PrefabUtility.InstantiatePrefab(modele);
        robot.name = "Robot";
        robot.transform.SetParent(joueur.transform, false);
        robot.transform.localPosition = new Vector3(0f, -1f, 0f);
        robot.transform.localRotation = Quaternion.identity;
        robot.transform.localScale = Vector3.one * 1.1f;

        Animator reference = prefabRobot.GetComponentInChildren<Animator>(true);
        Animator anim = robot.GetComponent<Animator>();
        if (anim == null)
        {
            anim = robot.AddComponent<Animator>();
        }
        if (reference != null)
        {
            anim.runtimeAnimatorController = reference.runtimeAnimatorController;
            anim.avatar = reference.avatar;
        }
        anim.applyRootMotion = false;

        RobotAnimation sons = robot.AddComponent<RobotAnimation>();
        List<AudioClip> pas = new List<AudioClip>();
        for (int i = 1; i <= 10; i++)
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/TimmyRobot/Sfx/Player_Footstep_" + i.ToString("00") + ".wav");
            if (clip != null)
            {
                pas.Add(clip);
            }
        }
        sons.sonsPas = pas.ToArray();
        sons.sonAtterrissage = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/TimmyRobot/Sfx/Player_Land.wav");
    }

    static GameObject CreerPrefabBouleDeFeu(Material m)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        b.name = "BouleDeFeu";
        b.transform.localScale = Vector3.one * 0.8f;
        b.GetComponent<Renderer>().sharedMaterial = m;
        b.GetComponent<SphereCollider>().isTrigger = true;
        b.AddComponent<BouleDeFeu>();
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(b, DossierPrefab + "/BouleDeFeu.prefab");
        Object.DestroyImmediate(b);
        return prefab;
    }

    static Material MatLumineux(string nom, Color couleur)
    {
        Material m = Mat(nom, couleur);
        m.EnableKeyword("_EMISSION");
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        if (m.HasProperty("_EmissionColor"))
        {
            m.SetColor("_EmissionColor", couleur * 0.7f);
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    static void Terre(string nom, float debutZ, float finZ, Material terre, Material dessus, Transform parent)
    {
        GameObject sol = Cube(nom, new Vector3(0f, -1f, (debutZ + finZ) / 2f), new Vector3(44f, 2f, finZ - debutZ), terre, parent);
        GameObject haut = GameObject.CreatePrimitive(PrimitiveType.Cube);
        haut.name = "Dessus";
        Object.DestroyImmediate(haut.GetComponent<Collider>());
        haut.transform.SetParent(sol.transform, false);
        haut.transform.localPosition = new Vector3(0f, 0.45f, 0f);
        haut.transform.localScale = new Vector3(1.001f, 0.12f, 1.001f);
        haut.GetComponent<Renderer>().sharedMaterial = dessus;
    }

    static void Chemin(Vector3 centre, Vector3 taille, Material m, Transform parent)
    {
        GameObject c = Cube("Chemin", centre + new Vector3(0f, 0.04f, 0f), new Vector3(taille.x, 0.02f, taille.z), m, parent);
        Object.DestroyImmediate(c.GetComponent<Collider>());
    }

    static void Barriere(Vector3 debut, Vector3 fin, Material m, Transform parent)
    {
        float longueur = Vector3.Distance(debut, fin);
        Vector3 milieu = (debut + fin) / 2f;
        Quaternion rotation = Quaternion.LookRotation(fin - debut);
        int nbPoteaux = Mathf.Max(2, Mathf.RoundToInt(longueur / 2f) + 1);
        for (int i = 0; i < nbPoteaux; i++)
        {
            Vector3 p = Vector3.Lerp(debut, fin, i / (float)(nbPoteaux - 1));
            GameObject poteau = Cube("Poteau", p + new Vector3(0f, 0.6f, 0f), new Vector3(0.25f, 1.2f, 0.25f), m, parent);
            Object.DestroyImmediate(poteau.GetComponent<Collider>());
        }
        for (int r = 0; r < 2; r++)
        {
            GameObject planche = Cube("Planche", milieu + new Vector3(0f, 0.45f + r * 0.45f, 0f), new Vector3(0.1f, 0.15f, longueur), m, parent);
            planche.transform.rotation = rotation;
            Object.DestroyImmediate(planche.GetComponent<Collider>());
        }
    }

    static void Plateau(string nom, Vector3 baseCentre, Vector3 taille, Material cote, Material dessus, Transform parent)
    {
        GameObject p = Cube(nom, baseCentre + new Vector3(0f, taille.y / 2f, 0f), taille, cote, parent);
        GameObject haut = GameObject.CreatePrimitive(PrimitiveType.Cube);
        haut.name = "Herbe";
        Object.DestroyImmediate(haut.GetComponent<Collider>());
        haut.transform.SetParent(p.transform, false);
        haut.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        haut.transform.localScale = new Vector3(1.002f, 0.2f / taille.y, 1.002f);
        haut.GetComponent<Renderer>().sharedMaterial = dessus;
    }

    static void Flaque(Vector3 centre, Vector2 taille, Material lave, Transform parent)
    {
        GameObject f = Cube("Lave", centre + new Vector3(0f, 0.04f, 0f), new Vector3(taille.x, 0.08f, taille.y), lave, parent);
        BoxCollider bc = f.GetComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(0.9f, 6f, 0.9f);
        bc.center = new Vector3(0f, 2.5f, 0f);
        f.tag = "Danger";
    }

    static void Tourelle(Vector3 baseCentre, float diametre, float hauteur, Material pierre, Material toit, Transform parent)
    {
        GameObject t = new GameObject("Tourelle");
        t.transform.SetParent(parent);
        t.transform.position = baseCentre;
        BoxCollider bc = t.AddComponent<BoxCollider>();
        bc.center = new Vector3(0f, hauteur / 2f, 0f);
        bc.size = new Vector3(diametre, hauteur, diametre);
        Deco("Corps", t.transform, PrimitiveType.Cylinder, new Vector3(0f, hauteur / 2f, 0f), new Vector3(diametre, hauteur / 2f, diametre), pierre);
        Deco("Toit", t.transform, PrimitiveType.Cylinder, new Vector3(0f, hauteur + 0.3f, 0f), new Vector3(diametre * 1.15f, 0.3f, diametre * 1.15f), toit);
    }

    static void Arbre(Vector3 baseCentre, float taille, Material bois, Material feuilles, Transform parent, bool obstacle)
    {
        GameObject a = new GameObject("Arbre");
        a.transform.SetParent(parent);
        a.transform.position = baseCentre;
        a.transform.localScale = Vector3.one * taille;
        Deco("Tronc", a.transform, PrimitiveType.Cylinder, new Vector3(0f, 1f, 0f), new Vector3(0.5f, 1f, 0.5f), bois);
        Deco("Feuilles", a.transform, PrimitiveType.Sphere, new Vector3(0f, 2.6f, 0f), new Vector3(2.4f, 2.2f, 2.4f), feuilles);
        Deco("FeuillesHaut", a.transform, PrimitiveType.Sphere, new Vector3(0.2f, 3.5f, 0.1f), new Vector3(1.5f, 1.4f, 1.5f), feuilles);
        if (obstacle)
        {
            CapsuleCollider cc = a.AddComponent<CapsuleCollider>();
            cc.center = new Vector3(0f, 1.5f, 0f);
            cc.height = 3f;
            cc.radius = 0.35f;
        }
    }

    static void Rocher(Vector3 baseCentre, float taille, Material m, Transform parent)
    {
        GameObject r = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        r.name = "Rocher";
        r.transform.SetParent(parent);
        r.transform.position = baseCentre + new Vector3(0f, taille * 0.35f, 0f);
        r.transform.localScale = new Vector3(taille * 1.6f, taille, taille * 1.3f);
        r.transform.rotation = Quaternion.Euler(0f, taille * 57f, 0f);
        r.GetComponent<Renderer>().sharedMaterial = m;
    }

    static void Tuyau(Vector3 basePosition, float hauteur, Material m, Transform parent)
    {
        GameObject tuyau = new GameObject("Tuyau");
        tuyau.transform.SetParent(parent);
        tuyau.transform.position = basePosition;
        BoxCollider bc = tuyau.AddComponent<BoxCollider>();
        bc.center = new Vector3(0f, hauteur / 2f, 0f);
        bc.size = new Vector3(1.6f, hauteur, 1.6f);

        GameObject corps = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        corps.name = "Corps";
        Object.DestroyImmediate(corps.GetComponent<Collider>());
        corps.transform.SetParent(tuyau.transform, false);
        corps.transform.localPosition = new Vector3(0f, hauteur / 2f, 0f);
        corps.transform.localScale = new Vector3(1.4f, hauteur / 2f, 1.4f);
        corps.GetComponent<Renderer>().sharedMaterial = m;

        GameObject bord = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        bord.name = "Bord";
        Object.DestroyImmediate(bord.GetComponent<Collider>());
        bord.transform.SetParent(tuyau.transform, false);
        bord.transform.localPosition = new Vector3(0f, hauteur - 0.2f, 0f);
        bord.transform.localScale = new Vector3(1.6f, 0.2f, 1.6f);
        bord.GetComponent<Renderer>().sharedMaterial = m;
    }

    static void Deco(string nom, Transform parent, PrimitiveType type, Vector3 pos, Vector3 echelle, Material m)
    {
        GameObject d = GameObject.CreatePrimitive(type);
        d.name = nom;
        Object.DestroyImmediate(d.GetComponent<Collider>());
        d.transform.SetParent(parent, false);
        d.transform.localPosition = pos;
        d.transform.localScale = echelle;
        d.GetComponent<Renderer>().sharedMaterial = m;
    }

    static GameObject CreerPrefabGoomba(Material corps, Material yeux)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = "Goomba";
        g.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
        g.GetComponent<Renderer>().sharedMaterial = corps;
        Deco("OeilGauche", g.transform, PrimitiveType.Cube, new Vector3(-0.3f, 0.2f, -0.45f), new Vector3(0.2f, 0.3f, 0.1f), yeux);
        Deco("OeilDroit", g.transform, PrimitiveType.Cube, new Vector3(0.3f, 0.2f, -0.45f), new Vector3(0.2f, 0.3f, 0.1f), yeux);
        Rigidbody rb = g.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
        g.GetComponent<Collider>().sharedMaterial = ChargerOuCreerPhysique();
        g.AddComponent<Ennemi>();
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(g, DossierPrefab + "/Goomba.prefab");
        Object.DestroyImmediate(g);
        return prefab;
    }

    static GameObject CreerPrefabPieceEffet(Material m)
    {
        GameObject p = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        p.name = "PieceEffet";
        Object.DestroyImmediate(p.GetComponent<Collider>());
        p.transform.localScale = new Vector3(0.6f, 0.05f, 0.6f);
        p.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        p.GetComponent<Renderer>().sharedMaterial = m;
        p.AddComponent<PieceEffet>();
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(p, DossierPrefab + "/PieceEffet.prefab");
        Object.DestroyImmediate(p);
        return prefab;
    }

    static GameObject CreerPrefabPiece(Material m)
    {
        GameObject racine = new GameObject("Piece");
        racine.tag = "Bonus";
        SphereCollider sc = racine.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 0.4f;
        racine.AddComponent<Tourner>().vitesseRotation = 150f;
        GameObject disque = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        disque.name = "Disque";
        Object.DestroyImmediate(disque.GetComponent<Collider>());
        disque.transform.SetParent(racine.transform, false);
        disque.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        disque.transform.localScale = new Vector3(0.6f, 0.05f, 0.6f);
        disque.GetComponent<Renderer>().sharedMaterial = m;
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(racine, DossierPrefab + "/Piece.prefab");
        Object.DestroyImmediate(racine);
        return prefab;
    }

    static TMP_Text Texte(string nom, Transform parent, Vector2 ancre, Vector2 position, float taille, TextAlignmentOptions alignement, string contenu)
    {
        GameObject t = new GameObject(nom, typeof(RectTransform));
        t.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = t.AddComponent<TextMeshProUGUI>();
        TMP_FontAsset police = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/SourceFiles/Fonts/Inter-Variable SDF.asset");
        if (police != null)
        {
            tmp.font = police;
        }
        tmp.text = contenu;
        tmp.fontSize = taille;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = alignement;
        tmp.color = Color.white;
        tmp.outlineWidth = 0.2f;
        tmp.outlineColor = Color.black;
        RectTransform rt = tmp.rectTransform;
        rt.anchorMin = ancre;
        rt.anchorMax = ancre;
        rt.pivot = ancre;
        rt.anchoredPosition = position;
        rt.sizeDelta = new Vector2(1200f, 300f);
        if (ancre.x == 0f || ancre.x == 1f)
        {
            rt.sizeDelta = new Vector2(600f, 70f);
        }
        return tmp;
    }

    static Material Mat(string nom, Color couleur)
    {
        string chemin = DossierMat + "/" + nom + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(chemin);
        if (m == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, chemin);
        }
        m.color = couleur;
        if (m.HasProperty("_BaseColor"))
        {
            m.SetColor("_BaseColor", couleur);
        }
        if (m.HasProperty("_Smoothness"))
        {
            m.SetFloat("_Smoothness", 0.2f);
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    static PhysicsMaterial ChargerOuCreerPhysique()
    {
        string chemin = DossierMat + "/SansFriction.physicMaterial";
        PhysicsMaterial pm = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(chemin);
        if (pm == null)
        {
            pm = new PhysicsMaterial("SansFriction");
            pm.dynamicFriction = 0f;
            pm.staticFriction = 0f;
            pm.frictionCombine = PhysicsMaterialCombine.Minimum;
            AssetDatabase.CreateAsset(pm, chemin);
        }
        return pm;
    }

    static void CreerDossier(string parent, string nom)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + nom))
        {
            AssetDatabase.CreateFolder(parent, nom);
        }
    }

    static void AjouterTag(string tag)
    {
        SerializedObject gestionTags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tags = gestionTags.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
        {
            if (tags.GetArrayElementAtIndex(i).stringValue == tag)
            {
                return;
            }
        }
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        gestionTags.ApplyModifiedProperties();
    }

    static void AjouterSceneAuBuild(string chemin)
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
        scenes.Add(new EditorBuildSettingsScene(chemin, true));
        foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
        {
            if (s.path != chemin)
            {
                scenes.Add(s);
            }
        }
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
