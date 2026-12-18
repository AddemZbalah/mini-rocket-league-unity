using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// Menu Rocket League > Construire l'arène : crée Assets/Scenes/RocketLeague.unity
public static class ConstruireRocketLeague
{
    const string DossierMat = "Assets/Materials/RocketLeague";
    const string DossierPrefab = "Assets/Prefabs/RocketLeague";
    const string CheminScene = "Assets/Scenes/RocketLeague.unity";

    // Dimensions du terrain
    const float DemiLargeur = 20f;   // x de -20 à 20
    const float DemiLongueur = 30f;  // z de -30 à 30
    const float HauteurMur = 6f;
    const float DemiCage = 5f;       // la cage fait 10 m de large
    const float HauteurCage = 4f;
    const float ProfondeurCage = 4f;

    // Modèles de l'Asset Store (s'ils manquent, on garde les formes simples)
    const string CheminVoitureFbx = "Assets/PROMETEO - Car Controller/Meshes/Prometheus.fbx";
    const string CheminAtlasBleu = "Assets/PROMETEO - Car Controller/Textures/PCC_Atlas_Bleu.png";
    const string CheminAtlasOrange = "Assets/PROMETEO - Car Controller/Textures/PCC_Atlas_Orange.png";
    const string CheminBallonFbx = "Assets/Soccer Ball/Meshes/Soccer Ball Mesh.fbx";
    const string CheminNormaleBallon = "Assets/Soccer Ball/Textures/Soccer Ball Normal Map.png";

    [MenuItem("Rocket League/Construire l'arène")]
    public static void Construire()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }
        CreerDossier("Assets/Materials", "RocketLeague");
        CreerDossier("Assets/Prefabs", "RocketLeague");

        // ---------- Matériaux ----------
        Material gazonFonce = Mat("GazonFonce", new Color(0.13f, 0.5f, 0.2f));
        Material gazonClair = Mat("GazonClair", new Color(0.18f, 0.6f, 0.25f));
        Material blanc = Mat("Blanc", Color.white);
        Material noir = Mat("Noir", new Color(0.08f, 0.08f, 0.1f));
        Material murBleu = Mat("MurBleu", new Color(0.12f, 0.35f, 0.85f));
        Material murOrange = Mat("MurOrange", new Color(0.95f, 0.45f, 0.08f));
        Material bleuLumineux = MatLumineux("BleuLumineux", new Color(0.2f, 0.6f, 1f));
        Material orangeLumineux = MatLumineux("OrangeLumineux", new Color(1f, 0.5f, 0.05f));
        Material filet = Mat("Filet", new Color(0.75f, 0.78f, 0.8f));
        Material beton = Mat("Beton", new Color(0.22f, 0.24f, 0.3f));
        Material vitre = Mat("Vitre", new Color(0.1f, 0.15f, 0.25f));
        Material voitureBleue = Mat("VoitureBleue", new Color(0.1f, 0.4f, 1f));
        Material voitureOrange = Mat("VoitureOrange", new Color(1f, 0.45f, 0.05f));
        Material boostMat = MatLumineux("Boost", new Color(1f, 0.6f, 0f));
        Material flammeMat = MatLumineux("Flamme", new Color(0.3f, 0.8f, 1f));
        Material[] public_ =
        {
            Mat("Public1", new Color(0.9f, 0.3f, 0.3f)), Mat("Public2", new Color(0.3f, 0.5f, 0.95f)),
            Mat("Public3", new Color(1f, 0.85f, 0.3f)), Mat("Public4", new Color(0.95f, 0.95f, 0.95f)),
            Mat("Public5", new Color(1f, 0.55f, 0.1f))
        };
        PhysicsMaterial sansFriction = Physique("SansFriction", 0f, 0f, PhysicsMaterialCombine.Minimum, PhysicsMaterialCombine.Average);
        PhysicsMaterial rebond = Physique("Rebond", 0.3f, 0.75f, PhysicsMaterialCombine.Average, PhysicsMaterialCombine.Maximum);

        // ---------- Scène ----------
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // ---------- Prefabs ----------
        GameObject prefabBallon = CreerPrefabBallon(blanc, noir, rebond);
        GameObject prefabBoost = CreerPrefabBoost(noir, boostMat);
        GameObject prefabEffet = CreerPrefabEffetBut();

        // ---------- Match ----------
        GameObject matchObj = new GameObject("Match");
        GestionMatch match = matchObj.AddComponent<GestionMatch>();
        AudioSource hp = matchObj.AddComponent<AudioSource>();
        hp.playOnAwake = false;
        hp.spatialBlend = 0f;
        match.sonBut = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/SoundFX/SFX_PositiveSound01.ogg");
        match.prefabBallon = prefabBallon;
        match.effetBut = prefabEffet;

        GameObject pointBallon = new GameObject("PointBallon");
        pointBallon.transform.position = new Vector3(0f, 3f, 0f);
        match.pointBallon = pointBallon.transform;

        GameObject musique = new GameObject("Musique");
        AudioSource sm = musique.AddComponent<AudioSource>();
        sm.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/SoundFX/Music_Exciting.ogg");
        sm.loop = true;
        sm.volume = 0.25f;
        sm.spatialBlend = 0f;

        // ---------- Terrain ----------
        Transform arene = new GameObject("Arene").transform;
        float longueurSol = (DemiLongueur + ProfondeurCage + 1f) * 2f;
        GameObject sol = Cube("Sol", new Vector3(0f, -0.5f, 0f), new Vector3(DemiLargeur * 2f + 2f, 1f, longueurSol), gazonFonce, arene);

        // Le terrain : tout vert, sans lignes

        // ---------- Murs (moitié bleue côté sud, moitié orange côté nord) ----------
        Transform murs = new GameObject("Murs").transform;
        murs.SetParent(arene);
        float hm = HauteurMur / 2f;
        for (int cote = -1; cote <= 1; cote += 2)
        {
            float x = cote * (DemiLargeur + 0.5f);
            Mur("MurLateralSud", new Vector3(x, hm, -DemiLongueur / 2f), new Vector3(1f, HauteurMur, DemiLongueur + 1f), murBleu, murs, rebond);
            Mur("MurLateralNord", new Vector3(x, hm, DemiLongueur / 2f), new Vector3(1f, HauteurMur, DemiLongueur + 1f), murOrange, murs, rebond);
            // Bande lumineuse en haut du mur
            Visuel("Neon", new Vector3(cote * DemiLargeur, HauteurMur + 0.05f, -DemiLongueur / 2f), new Vector3(0.3f, 0.1f, DemiLongueur), bleuLumineux, murs);
            Visuel("Neon", new Vector3(cote * DemiLargeur, HauteurMur + 0.05f, DemiLongueur / 2f), new Vector3(0.3f, 0.1f, DemiLongueur), orangeLumineux, murs);
        }
        float largeurCoteCage = DemiLargeur - DemiCage;
        for (int fond = -1; fond <= 1; fond += 2)
        {
            Material m = fond > 0 ? murOrange : murBleu;
            float z = fond * (DemiLongueur + 0.5f);
            for (int cote = -1; cote <= 1; cote += 2)
            {
                float x = cote * (DemiCage + largeurCoteCage / 2f + 0.5f);
                Mur("MurFond", new Vector3(x, hm, z), new Vector3(largeurCoteCage + 1f, HauteurMur, 1f), m, murs, rebond);
            }
            float hAuDessus = HauteurMur - HauteurCage;
            Mur("MurAuDessusCage", new Vector3(0f, HauteurCage + hAuDessus / 2f, z), new Vector3(DemiCage * 2f + 1f, hAuDessus, 1f), m, murs, rebond);
        }

        // Murs et plafond invisibles pour garder le ballon dans l'arène
        Invisible("PlafondInvisible", new Vector3(0f, 15f, 0f), new Vector3(60f, 1f, 90f), arene, rebond);
        for (int cote = -1; cote <= 1; cote += 2)
        {
            Invisible("MurInvisible", new Vector3(cote * (DemiLargeur + 0.5f), 10.5f, 0f), new Vector3(1f, 9f, DemiLongueur * 2f + 2f), arene, rebond);
            Invisible("MurInvisible", new Vector3(0f, 10.5f, cote * (DemiLongueur + 0.5f)), new Vector3(DemiLargeur * 2f + 2f, 9f, 1f), arene, rebond);
        }

        // ---------- Les cages ----------
        Cage(true, murOrange, orangeLumineux, blanc, filet, match, arene, rebond);
        Cage(false, murBleu, bleuLumineux, blanc, filet, match, arene, rebond);

        // ---------- Voiture du joueur ----------
        GameObject voitureObj = new GameObject("Voiture");
        voitureObj.transform.position = new Vector3(0f, 0.45f, -18f);
        BoxCollider bcVoiture = voitureObj.AddComponent<BoxCollider>();
        bcVoiture.size = new Vector3(1.8f, 0.8f, 3.2f);
        bcVoiture.sharedMaterial = sansFriction;
        Rigidbody rbVoiture = voitureObj.AddComponent<Rigidbody>();
        rbVoiture.mass = 1f;
        rbVoiture.angularDamping = 10f;
        rbVoiture.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rbVoiture.interpolation = RigidbodyInterpolation.Interpolate;
        rbVoiture.collisionDetectionMode = CollisionDetectionMode.Continuous;
        Voiture voiture = voitureObj.AddComponent<Voiture>();
        voiture.gestion = match;
        voiture.sonBoost = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/SoundFX/SFX_Respawn.ogg");
        ModeleVoiture(voitureObj.transform, voitureBleue, vitre, noir, CheminAtlasBleu);
        AudioClip moteurClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/PROMETEO - Car Controller/Sounds/CarEngine.wav");
        if (moteurClip != null)
        {
            AudioSource moteur = voitureObj.AddComponent<AudioSource>();
            moteur.clip = moteurClip;
            moteur.loop = true;
            moteur.playOnAwake = true;
            moteur.volume = 0.25f;
            moteur.spatialBlend = 0f;
            voiture.moteur = moteur;
        }
        voiture.flamme = Flamme(voitureObj.transform, flammeMat);
        match.voiture = voiture;

        // ---------- Le bot orange ----------
        GameObject cibleBleue = new GameObject("CentreCageBleue");
        cibleBleue.transform.position = new Vector3(0f, 0f, -DemiLongueur - 1f);
        GameObject botObj = new GameObject("Adversaire");
        botObj.transform.position = new Vector3(0f, 0.45f, 18f);
        BoxCollider bcBot = botObj.AddComponent<BoxCollider>();
        bcBot.size = new Vector3(1.8f, 0.8f, 3.2f);
        bcBot.sharedMaterial = sansFriction;
        Rigidbody rbBot = botObj.AddComponent<Rigidbody>();
        rbBot.mass = 1f;
        rbBot.angularDamping = 10f;
        rbBot.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rbBot.interpolation = RigidbodyInterpolation.Interpolate;
        rbBot.collisionDetectionMode = CollisionDetectionMode.Continuous;
        Adversaire bot = botObj.AddComponent<Adversaire>();
        bot.gestion = match;
        bot.cageAAttaquer = cibleBleue.transform;
        ModeleVoiture(botObj.transform, voitureOrange, vitre, noir, CheminAtlasOrange);
        bot.flamme = Flamme(botObj.transform, MatLumineux("FlammeOrange", new Color(1f, 0.5f, 0.1f)));
        botObj.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        match.adversaire = bot;

        // ---------- Générateur de boost ----------
        GameObject gen = new GameObject("GenerateurBoost");
        GenerateurBoost generateur = gen.AddComponent<GenerateurBoost>();
        generateur.boost = prefabBoost;
        generateur.gestion = match;
        Vector3[] positions =
        {
            new Vector3(-15f, 0f, -20f), new Vector3(15f, 0f, -20f), new Vector3(-16f, 0f, 0f), new Vector3(16f, 0f, 0f),
            new Vector3(-15f, 0f, 20f), new Vector3(15f, 0f, 20f), new Vector3(0f, 0f, -10f), new Vector3(-7f, 0f, 11f), new Vector3(7f, 0f, 11f)
        };
        List<Transform> points = new List<Transform>();
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject p = new GameObject("PointBoost" + (i + 1));
            p.transform.SetParent(gen.transform);
            p.transform.position = positions[i];
            points.Add(p.transform);
        }
        generateur.points = points.ToArray();

        // ---------- Caméra et lumière ----------
        Camera cam = Camera.main;
        cam.transform.position = voitureObj.transform.position + new Vector3(0f, 4f, -9f);
        cam.transform.LookAt(voitureObj.transform.position + Vector3.up * 1.5f + Vector3.forward * 3f);
        cam.fieldOfView = 65f;
        CameraVoiture cv = cam.gameObject.AddComponent<CameraVoiture>();
        cv.cible = voitureObj.transform;
        Light lumiere = Object.FindAnyObjectByType<Light>();
        if (lumiere != null)
        {
            lumiere.transform.rotation = Quaternion.Euler(55f, -25f, 0f);
            lumiere.shadows = LightShadows.Soft;
            lumiere.intensity = 1.2f;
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
        Transform c = canvasObj.transform;

        GameObject fondScore = Panneau("FondScore", c, new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(760f, 150f), new Color(0f, 0f, 0f, 0.55f));
        match.texteScore = Texte("TexteScore", fondScore.transform, new Vector2(0.5f, 1f), new Vector2(0f, -10f), new Vector2(740f, 80f), 58, TextAlignmentOptions.Center, "BLEU 0 - 0 ORANGE");
        match.texteTemps = Texte("TexteTemps", fondScore.transform, new Vector2(0.5f, 0f), new Vector2(0f, 8f), new Vector2(400f, 60f), 48, TextAlignmentOptions.Center, "2:00");
        match.texteMessage = Texte("TexteMessage", c, new Vector2(0.5f, 0.5f), new Vector2(0f, 150f), new Vector2(1400f, 160f), 110, TextAlignmentOptions.Center, "");
        match.texteFin = Texte("TexteFin", c, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1400f, 300f), 120, TextAlignmentOptions.Center, "");

        GameObject fondBoost = Panneau("FondBoost", c, new Vector2(1f, 0f), new Vector2(-40f, 140f), new Vector2(420f, 40f), new Color(0f, 0f, 0f, 0.55f));
        GameObject remplissage = new GameObject("BarreBoost", typeof(RectTransform));
        remplissage.transform.SetParent(fondBoost.transform, false);
        RectTransform rtR = remplissage.GetComponent<RectTransform>();
        rtR.anchorMin = Vector2.zero;
        rtR.anchorMax = Vector2.one;
        rtR.offsetMin = new Vector2(4f, 4f);
        rtR.offsetMax = new Vector2(-4f, -4f);
        rtR.pivot = new Vector2(0f, 0.5f);
        remplissage.AddComponent<Image>().color = new Color(1f, 0.6f, 0f);
        match.barreBoost = rtR;
        match.texteBoost = Texte("TexteBoost", c, new Vector2(1f, 0f), new Vector2(-40f, 185f), new Vector2(420f, 60f), 44, TextAlignmentOptions.BottomRight, "BOOST 33");

        Texte("TexteRappel", c, new Vector2(0f, 0f), new Vector2(30f, 25f), new Vector2(500f, 50f), 30, TextAlignmentOptions.BottomLeft, "<color=#FFFFFFAA>H : règles</color>");

        GameObject pause = Panneau("PanneauPause", c, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 150f / 255f));
        RectTransform rtP = pause.GetComponent<RectTransform>();
        rtP.anchorMin = Vector2.zero;
        rtP.anchorMax = Vector2.one;
        rtP.offsetMin = Vector2.zero;
        rtP.offsetMax = Vector2.zero;
        Texte("TextePause", pause.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1200f, 300f), 110, TextAlignmentOptions.Center, "Pause\n<size=50>Échap pour reprendre</size>");
        match.panneauPause = pause;
        pause.SetActive(false);
        match.panneauRegles = EcranRegles(c);

        // ---------- Enregistrer ----------
        EditorSceneManager.SaveScene(scene, CheminScene);
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
        scenes.Add(new EditorBuildSettingsScene(CheminScene, true));
        foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
        {
            if (s.path != CheminScene) scenes.Add(s);
        }
        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("Arène Rocket League construite : " + CheminScene);
    }

    // ================= Aides =================

    static void Cage(bool orange, Material mur, Material neon, Material poteau, Material filet, GestionMatch match, Transform parent, PhysicsMaterial rebond)
    {
        float sens = orange ? 1f : -1f;
        Transform cage = new GameObject(orange ? "CageOrange" : "CageBleue").transform;
        cage.SetParent(parent);
        float zLigne = sens * DemiLongueur;
        float zFond = sens * (DemiLongueur + ProfondeurCage + 0.5f);
        float zMilieu = sens * (DemiLongueur + ProfondeurCage / 2f + 0.5f);
        Mur("FondCage", new Vector3(0f, HauteurCage / 2f, zFond), new Vector3(DemiCage * 2f + 1f, HauteurCage, 0.5f), filet, cage, rebond);
        Mur("CoteCage", new Vector3(-DemiCage - 0.25f, HauteurCage / 2f, zMilieu), new Vector3(0.5f, HauteurCage, ProfondeurCage + 1f), filet, cage, rebond);
        Mur("CoteCage", new Vector3(DemiCage + 0.25f, HauteurCage / 2f, zMilieu), new Vector3(0.5f, HauteurCage, ProfondeurCage + 1f), filet, cage, rebond);
        Mur("ToitCage", new Vector3(0f, HauteurCage + 0.25f, zMilieu), new Vector3(DemiCage * 2f + 1f, 0.5f, ProfondeurCage + 1f), filet, cage, rebond);
        // Poteaux et barre transversale
        for (int cote = -1; cote <= 1; cote += 2)
        {
            GameObject p = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            p.name = "Poteau";
            Object.DestroyImmediate(p.GetComponent<Collider>());
            p.transform.SetParent(cage);
            p.transform.position = new Vector3(cote * DemiCage, HauteurCage / 2f, zLigne + sens * 0.4f);
            p.transform.localScale = new Vector3(0.35f, HauteurCage / 2f, 0.35f);
            p.GetComponent<Renderer>().sharedMaterial = poteau;
        }
        Visuel("Barre", new Vector3(0f, HauteurCage, zLigne + sens * 0.4f), new Vector3(DemiCage * 2f, 0.35f, 0.35f), poteau, cage);
        Visuel("SolCage", new Vector3(0f, 0.03f, zMilieu), new Vector3(DemiCage * 2f, 0.01f, ProfondeurCage + 1f), neon, cage);

        // Le trigger du but, au fond de la cage
        GameObject zone = new GameObject("ZoneBut");
        zone.transform.SetParent(cage);
        zone.transform.position = new Vector3(0f, HauteurCage / 2f, sens * (DemiLongueur + 2.6f));
        BoxCollider bc = zone.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(DemiCage * 2f, HauteurCage, 3f);
        But but = zone.AddComponent<But>();
        but.cageOrange = orange;
        but.gestion = match;
    }

    static void ModeleVoiture(Transform racine, Material carrosserie, Material vitre, Material pneu, string cheminAtlas)
    {
        GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(CheminVoitureFbx);
        Texture2D atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(cheminAtlas);
        if (fbx != null && atlas != null)
        {
            atlas.filterMode = FilterMode.Point;
            Material peinture = Mat("Peinture_" + System.IO.Path.GetFileNameWithoutExtension(cheminAtlas), Color.white);
            peinture.SetTexture("_BaseMap", atlas);
            peinture.mainTexture = atlas;
            Material phare = MatLumineux("Phares", new Color(1f, 0.95f, 0.7f));
            GameObject modeleFbx = Object.Instantiate(fbx);
            modeleFbx.name = "Modele";
            foreach (Collider col in modeleFbx.GetComponentsInChildren<Collider>())
            {
                Object.DestroyImmediate(col);
            }
            foreach (Renderer r in modeleFbx.GetComponentsInChildren<Renderer>())
            {
                Material[] mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    bool estPhare = mats[i] != null && mats[i].name.Contains("Light");
                    mats[i] = estPhare ? phare : peinture;
                }
                r.sharedMaterials = mats;
            }
            // Le modèle est mis à la taille de la boîte de collision (3,2 m de long), roues au sol
            Ajuster(modeleFbx, racine, 3.3f, -0.45f, true);
            return;
        }

        // Le modèle provisoire : à remplacer par un modèle Sketchfab (voir LISEZMOI)
        Transform modele = new GameObject("Modele").transform;
        modele.SetParent(racine, false);
        Deco("Carrosserie", modele, PrimitiveType.Cube, new Vector3(0f, -0.05f, 0f), new Vector3(1.8f, 0.45f, 3.2f), carrosserie);
        Deco("Cabine", modele, PrimitiveType.Cube, new Vector3(0f, 0.35f, -0.35f), new Vector3(1.4f, 0.4f, 1.5f), vitre);
        Deco("Aileron", modele, PrimitiveType.Cube, new Vector3(0f, 0.45f, -1.45f), new Vector3(1.7f, 0.08f, 0.35f), carrosserie);
        Deco("Nez", modele, PrimitiveType.Cube, new Vector3(0f, -0.1f, 1.6f), new Vector3(1.6f, 0.25f, 0.3f), carrosserie);
        for (int x = -1; x <= 1; x += 2)
        {
            for (int z = -1; z <= 1; z += 2)
            {
                GameObject roue = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                roue.name = "Roue";
                Object.DestroyImmediate(roue.GetComponent<Collider>());
                roue.transform.SetParent(modele, false);
                roue.transform.localPosition = new Vector3(x * 0.95f, -0.2f, z * 1.05f);
                roue.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                roue.transform.localScale = new Vector3(0.6f, 0.15f, 0.6f);
                roue.GetComponent<Renderer>().sharedMaterial = pneu;
            }
        }
    }

    // L'écran des règles : affiché au lancement (Entrée pour jouer) et avec la touche H
    static GameObject EcranRegles(Transform canvas)
    {
        GameObject fond = Panneau("PanneauRegles", canvas, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Color(0.02f, 0.04f, 0.1f, 0.96f));
        RectTransform rt = fond.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Transform f = fond.transform;
        Texte("Titre", f, new Vector2(0.5f, 1f), new Vector2(0f, -45f), new Vector2(1600f, 130f), 96, TextAlignmentOptions.Center,
            "<color=#3AA0FF>MINI</color> ROCKET <color=#FF8A20>LEAGUE</color>");

        // Carte de gauche : le but du jeu
        GameObject carteBut = Panneau("CarteBut", f, new Vector2(0.5f, 0.5f), new Vector2(-440f, -10f), new Vector2(820f, 640f), new Color(0.12f, 0.35f, 0.85f, 0.35f));
        Texte("TitreBut", carteBut.transform, new Vector2(0.5f, 1f), new Vector2(0f, -25f), new Vector2(760f, 70f), 52, TextAlignmentOptions.Center, "BUT DU JEU");
        TMP_Text regles = Texte("TexteBut", carteBut.transform, new Vector2(0.5f, 1f), new Vector2(0f, -105f), new Vector2(740f, 520f), 34, TextAlignmentOptions.TopLeft,
            "<color=#FFD24A>●</color> Marque <b>3 buts</b> dans la cage <color=#FF8A20>ORANGE</color> avant la fin des <b>2:00</b>\n\n" +
            "<color=#FFD24A>●</color> Le bot orange attaque ta cage <color=#3AA0FF>BLEUE</color> : défends-la !\n\n" +
            "<color=#FFD24A>●</color> Un but tiré <b>en boost</b> compte <color=#FFD24A><b>DOUBLE</b></color>\n\n" +
            "<color=#FFD24A>●</color> Roule sur les pastilles <color=#FF9A20>orange</color> pour remplir ton boost\n\n" +
            "<color=#FFD24A>●</color> Égalité à la fin ? Prolongation : le prochain but gagne");
        regles.fontStyle = FontStyles.Normal;

        // Carte de droite : les touches
        GameObject carteTouches = Panneau("CarteTouches", f, new Vector2(0.5f, 0.5f), new Vector2(440f, -10f), new Vector2(820f, 640f), new Color(0.95f, 0.45f, 0.08f, 0.3f));
        Texte("TitreTouches", carteTouches.transform, new Vector2(0.5f, 1f), new Vector2(0f, -25f), new Vector2(760f, 70f), 52, TextAlignmentOptions.Center, "COMMANDES");
        string[,] touches =
        {
            { "Z / S", "avancer / reculer" },
            { "Q / D", "tourner" },
            { "ESPACE", "sauter" },
            { "ESPACE x2", "dash (+ Z / S / Q / D)" },
            { "MAJ", "boost" },
            { "C", "caméra ballon" },
            { "ÉCHAP", "pause" },
            { "H", "revoir ces règles" }
        };
        for (int i = 0; i < touches.GetLength(0); i++)
        {
            float y = -120f - i * 60f;
            GameObject touche = Panneau("Touche", carteTouches.transform, new Vector2(0f, 1f), new Vector2(40f, y), new Vector2(230f, 44f), new Color(1f, 1f, 1f, 0.9f));
            TMP_Text tt = Texte("Nom", touche.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(230f, 44f), 30, TextAlignmentOptions.Center, touches[i, 0]);
            tt.color = new Color(0.1f, 0.1f, 0.15f);
            tt.outlineWidth = 0f;
            tt.fontStyle = FontStyles.Bold;
            TMP_Text desc = Texte("Action", carteTouches.transform, new Vector2(0f, 1f), new Vector2(300f, y), new Vector2(480f, 44f), 32, TextAlignmentOptions.Left, touches[i, 1]);
            desc.fontStyle = FontStyles.Normal;
        }

        TMP_Text depart = Texte("Depart", f, new Vector2(0.5f, 0f), new Vector2(0f, 45f), new Vector2(1400f, 90f), 56, TextAlignmentOptions.Center,
            "Appuie sur <color=#FFD24A>ENTRÉE</color> pour jouer");
        depart.gameObject.AddComponent<Clignoter>();
        return fond;
    }

    static GameObject Flamme(Transform voiture, Material m)
    {
        GameObject flamme = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        flamme.name = "Flamme";
        Object.DestroyImmediate(flamme.GetComponent<Collider>());
        flamme.transform.SetParent(voiture, false);
        flamme.transform.localPosition = new Vector3(0f, 0.05f, -2f);
        flamme.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        flamme.transform.localScale = new Vector3(0.5f, 0.6f, 0.5f);
        flamme.GetComponent<Renderer>().sharedMaterial = m;
        flamme.SetActive(false);
        return flamme;
    }

    // Une explosion de particules jouée à chaque but
    static GameObject CreerPrefabEffetBut()
    {
        GameObject e = new GameObject("EffetBut");
        ParticleSystem ps = e.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.duration = 1f;
        main.loop = false;
        main.playOnAwake = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(8f, 22f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.3f, 0.9f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.55f, 0.05f), new Color(1f, 0.95f, 0.4f));
        main.gravityModifier = 0.8f;
        main.maxParticles = 400;
        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 220) });
        var forme = ps.shape;
        forme.shapeType = ParticleSystemShapeType.Sphere;
        forme.radius = 1f;
        ParticleSystemRenderer rendu = e.GetComponent<ParticleSystemRenderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        string chemin = DossierMat + "/Particule.mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(chemin);
        if (m == null && shader != null)
        {
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, chemin);
        }
        if (m != null)
        {
            rendu.sharedMaterial = m;
        }
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(e, DossierPrefab + "/EffetBut.prefab");
        Object.DestroyImmediate(e);
        return prefab;
    }

    static Bounds Bornes(GameObject go)
    {
        Renderer[] rs = go.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
        Bounds b = rs[0].bounds;
        foreach (Renderer r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    // Place un modèle sous "racine" (qui ne doit pas être tournée) : longueur voulue, bas à hautBas (local)
    static void Ajuster(GameObject modele, Transform racine, float longueur, float hautBas, bool aplatirSurZ)
    {
        modele.transform.SetParent(racine, false);
        modele.transform.localPosition = Vector3.zero;
        Bounds b = Bornes(modele);
        if (aplatirSurZ && b.size.x > b.size.z)
        {
            modele.transform.localRotation = Quaternion.Euler(0f, 90f, 0f) * modele.transform.localRotation;
            b = Bornes(modele);
        }
        float plusLong = Mathf.Max(b.size.x, b.size.z);
        if (plusLong > 0.0001f)
        {
            modele.transform.localScale = modele.transform.localScale * (longueur / plusLong);
        }
        b = Bornes(modele);
        Vector3 cible = racine.position + new Vector3(0f, hautBas + b.extents.y, 0f);
        modele.transform.position += cible - b.center;
    }

    static GameObject CreerPrefabBallon(Material blanc, Material noir, PhysicsMaterial rebond)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        b.name = "Ballon";
        b.transform.localScale = Vector3.one * 2f;
        b.GetComponent<Renderer>().sharedMaterial = blanc;
        b.GetComponent<Collider>().sharedMaterial = rebond;
        GameObject fbxBallon = AssetDatabase.LoadAssetAtPath<GameObject>(CheminBallonFbx);
        if (fbxBallon != null)
        {
            TextureImporter ti = AssetImporter.GetAtPath(CheminNormaleBallon) as TextureImporter;
            if (ti != null && ti.textureType != TextureImporterType.NormalMap)
            {
                ti.textureType = TextureImporterType.NormalMap;
                ti.SaveAndReimport();
            }
            Material cuirBlanc = Mat("BallonBlanc", new Color(0.95f, 0.95f, 0.95f));
            Material cuirNoir = Mat("BallonNoir", new Color(0.08f, 0.08f, 0.08f));
            Texture2D normale = AssetDatabase.LoadAssetAtPath<Texture2D>(CheminNormaleBallon);
            if (normale != null)
            {
                cuirBlanc.SetTexture("_BumpMap", normale);
                cuirBlanc.EnableKeyword("_NORMALMAP");
            }
            Object.DestroyImmediate(b.GetComponent<MeshRenderer>());
            Object.DestroyImmediate(b.GetComponent<MeshFilter>());
            GameObject modeleBallon = Object.Instantiate(fbxBallon);
            modeleBallon.name = "Modele";
            foreach (Collider col in modeleBallon.GetComponentsInChildren<Collider>())
            {
                Object.DestroyImmediate(col);
            }
            foreach (Renderer r in modeleBallon.GetComponentsInChildren<Renderer>())
            {
                Material[] mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    bool estNoir = mats[i] != null && mats[i].name.Contains("Black");
                    mats[i] = estNoir ? cuirNoir : cuirBlanc;
                }
                r.sharedMaterials = mats;
            }
            // Le parent a une échelle de 2 : on vise 1 en local pour un ballon de 2 m
            modeleBallon.transform.SetParent(b.transform, false);
            Bounds bb = Bornes(modeleBallon);
            float taille = Mathf.Max(bb.size.x, Mathf.Max(bb.size.y, bb.size.z));
            if (taille > 0.0001f)
            {
                modeleBallon.transform.localScale = modeleBallon.transform.localScale * (2f / taille);
            }
            bb = Bornes(modeleBallon);
            modeleBallon.transform.position += b.transform.position - bb.center;
        }
        // Des taches noires pour voir le ballon tourner
        Vector3[] taches =
        {
            Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back,
            new Vector3(1f, 1f, 1f).normalized, new Vector3(-1f, -1f, 1f).normalized, new Vector3(1f, -1f, -1f).normalized, new Vector3(-1f, 1f, -1f).normalized
        };
        foreach (Vector3 t in taches)
        {
            if (fbxBallon != null) break;
            Deco("Tache", b.transform, PrimitiveType.Sphere, t * 0.42f, Vector3.one * 0.25f, noir);
        }
        Rigidbody rb = b.AddComponent<Rigidbody>();
        rb.mass = 0.4f;
        rb.linearDamping = 0.15f;
        rb.angularDamping = 0.3f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        b.AddComponent<Ballon>();
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(b, DossierPrefab + "/Ballon.prefab");
        Object.DestroyImmediate(b);
        return prefab;
    }

    static GameObject CreerPrefabBoost(Material socle, Material lumiere)
    {
        GameObject r = new GameObject("PastilleBoost");
        SphereCollider sc = r.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 1f;
        sc.center = new Vector3(0f, 0.6f, 0f);
        r.AddComponent<Boost>();
        r.AddComponent<Tourner>().vitesseRotation = 120f;
        Deco("Socle", r.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.05f, 0f), new Vector3(1.6f, 0.05f, 1.6f), lumiere);
        Deco("Boule", r.transform, PrimitiveType.Sphere, new Vector3(0f, 0.7f, 0f), Vector3.one * 0.7f, lumiere);
        Deco("Anneau", r.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.7f, 0f), new Vector3(1.1f, 0.03f, 1.1f), socle);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(r, DossierPrefab + "/PastilleBoost.prefab");
        Object.DestroyImmediate(r);
        return prefab;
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

    static void Mur(string nom, Vector3 position, Vector3 echelle, Material m, Transform parent, PhysicsMaterial pm)
    {
        Cube(nom, position, echelle, m, parent);
    }

    static void Visuel(string nom, Vector3 position, Vector3 echelle, Material m, Transform parent)
    {
        GameObject c = Cube(nom, position, echelle, m, parent);
        Object.DestroyImmediate(c.GetComponent<Collider>());
    }

    static void Invisible(string nom, Vector3 position, Vector3 echelle, Transform parent, PhysicsMaterial pm)
    {
        GameObject c = Cube(nom, position, echelle, null, parent);
        Object.DestroyImmediate(c.GetComponent<MeshRenderer>());
        Object.DestroyImmediate(c.GetComponent<MeshFilter>());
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

    static GameObject Panneau(string nom, Transform parent, Vector2 ancre, Vector2 position, Vector2 taille, Color couleur)
    {
        GameObject p = new GameObject(nom, typeof(RectTransform));
        p.transform.SetParent(parent, false);
        RectTransform rt = p.GetComponent<RectTransform>();
        rt.anchorMin = ancre;
        rt.anchorMax = ancre;
        rt.pivot = ancre;
        rt.anchoredPosition = position;
        rt.sizeDelta = taille;
        p.AddComponent<Image>().color = couleur;
        return p;
    }

    static TMP_Text Texte(string nom, Transform parent, Vector2 ancre, Vector2 position, Vector2 taille, float tailleTexte, TextAlignmentOptions alignement, string contenu)
    {
        GameObject t = new GameObject(nom, typeof(RectTransform));
        t.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = t.AddComponent<TextMeshProUGUI>();
        TMP_FontAsset police = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/SourceFiles/Fonts/Inter-Variable SDF.asset");
        if (police != null) tmp.font = police;
        tmp.text = contenu;
        tmp.fontSize = tailleTexte;
        tmp.fontStyle = FontStyles.Bold | FontStyles.Italic;
        tmp.alignment = alignement;
        tmp.color = Color.white;
        tmp.outlineWidth = 0.2f;
        tmp.outlineColor = Color.black;
        tmp.richText = true;
        RectTransform rt = tmp.rectTransform;
        rt.anchorMin = ancre;
        rt.anchorMax = ancre;
        rt.pivot = ancre;
        rt.anchoredPosition = position;
        rt.sizeDelta = taille;
        return tmp;
    }

    static Material Mat(string nom, Color couleur)
    {
        string chemin = DossierMat + "/" + nom + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(chemin);
        if (m == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, chemin);
        }
        m.color = couleur;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", couleur);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.35f);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material MatLumineux(string nom, Color couleur)
    {
        Material m = Mat(nom, couleur);
        m.EnableKeyword("_EMISSION");
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", couleur * 1.2f);
        EditorUtility.SetDirty(m);
        return m;
    }

    static PhysicsMaterial Physique(string nom, float friction, float rebond, PhysicsMaterialCombine combineFriction, PhysicsMaterialCombine combineRebond)
    {
        string chemin = DossierMat + "/" + nom + ".physicMaterial";
        PhysicsMaterial pm = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(chemin);
        if (pm == null)
        {
            pm = new PhysicsMaterial(nom);
            AssetDatabase.CreateAsset(pm, chemin);
        }
        pm.dynamicFriction = friction;
        pm.staticFriction = friction;
        pm.bounciness = rebond;
        pm.frictionCombine = combineFriction;
        pm.bounceCombine = combineRebond;
        EditorUtility.SetDirty(pm);
        return pm;
    }

    static void CreerDossier(string parent, string nom)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + nom))
        {
            AssetDatabase.CreateFolder(parent, nom);
        }
    }
}
