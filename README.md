# Mini Rocket League

Jeu 3D réalisé avec Unity, pour le projet de BUT3 MMI (IUT de Limoges).

## ▶ Jouer

- **Dans le navigateur :** https://addemzbalah.github.io/mini-rocket-league-unity/
  Attendre la fin du chargement, **cliquer dans le jeu** (pour que le clavier soit pris en compte), puis appuyer sur **Entrée**.
- **Sur Windows :** télécharger [`Builds/MiniRocketLeague-Windows.zip`](Builds/MiniRocketLeague-Windows.zip), le dézipper puis lancer `MiniRocketLeague.exe`.
- **Dans Unity :** ouvrir le dossier du dépôt avec **Unity 6000.5.10f1**, puis la scène `Assets/Scenes/RocketLeague.unity` et appuyer sur Play.

## La règle

Marque **3 buts** dans la cage **orange** avant la fin des **2:00**, pendant que le bot orange attaque ta cage bleue.
Un but tiré **en boost** compte **double**. En cas d'égalité à la fin : prolongation, le prochain but gagne.
Des pastilles de boost apparaissent pendant le match : roule dessus pour remplir ta jauge.

## Les touches

| Touche | Action |
|---|---|
| Z / S | avancer / reculer |
| Q / D | tourner |
| Espace | sauter |
| Espace en l'air + Z / S / Q / D | dash (salto ou tonneau) |
| Maj gauche | boost |
| C | caméra ballon |
| Échap | pause |
| H | revoir les règles |
| Entrée | commencer |
| R | recommencer quand le match est fini |

## Barème

| Critère | Dans le jeu |
|---|---|
| Un personnage se déplace au clavier, en 3D | La voiture (`Voiture.cs`, Rigidbody) |
| Il saute | Espace, et le dash en l'air |
| Une collision ou un trigger change la partie | Trigger dans les cages (`But.cs`), trigger des pastilles de boost, collision voiture / ballon |
| Au moins un objet est créé pendant la partie | `GenerateurBoost.cs` (pastilles), le ballon après chaque but, l'explosion de but (`GestionMatch.cs`) |
| La fin, ou un changement d'état, est visible à l'écran | Score, chrono, jauge de boost, « BUT ! », prolongation, Gagné / Perdu + R |
| La règle se comprend en jouant | Écran des règles au lancement (touche H) |

## Le code (`Assets/Scripts/RocketLeague/`)

| Script | Rôle | Gestes du cours utilisés |
|---|---|---|
| `Voiture.cs` | conduite, saut, dash, boost, frappe du ballon | Rigidbody et `linearVelocity` (séance 3), `Physics.Raycast` pour le sol (3), `transform.Rotate` (2), `OnTriggerEnter` + `GetComponent` (5) |
| `Adversaire.cs` | le bot orange | `LookRotation` (4), `linearVelocity` (3), `OnCollisionEnter` |
| `CameraVoiture.cs` | caméra derrière la voiture, caméra ballon | `LateUpdate`, `TransformPoint` + `Lerp` (4) |
| `GenerateurBoost.cs` | fait apparaître les pastilles de boost | chrono en `float`, tableau de points, `Instantiate` / `Destroy` (6) |
| `Boost.cs`, `Ballon.cs` | données portées par les objets | comme `Valeur.cs` (5) |
| `But.cs` | trigger au fond des cages | `OnTriggerEnter` (5) |
| `GestionMatch.cs` | score, chrono, règles, pause, fin, R | textes de l'interface (7), `Terminer`, R + `LoadScene`, Échap + `timeScale`, son `PlayOneShot` (8) |
| `Clignoter.cs` | fait clignoter « Appuie sur Entrée » | `Mathf.Sin` (2) |

## Autres fichiers du projet

Le projet est parti du modèle de tutoriel de Unity (« Get Started »). Ces éléments ne font **pas** partie du jeu :
- la scène `Assets/Scenes/GetStarted_Scene.unity` et le dossier `Assets/Tutorials`. Du dossier `Assets/SourceFiles`, le jeu n'utilise que les réglages de rendu (`Settings`), la police (`Fonts`) et quelques sons (`SoundFX`) ;
- `Assets/Editor/OuvrirRocketLeague.cs` : petit script d'éditeur (pas utilisé dans le jeu) qui ouvre automatiquement la scène RocketLeague à l'ouverture du projet ;
- la scène `Assets/Scenes/Mario.unity` et ses scripts (`Joueur.cs`, `GestionPartie.cs`, `Generateur.cs`…) : un premier essai abandonné au profit du Rocket League.

Le jeu noté est uniquement la scène `Assets/Scenes/RocketLeague.unity` et les scripts du dossier `Assets/Scripts/RocketLeague/`.

## Crédits

Modèles 3D du Unity Asset Store (licence Standard Unity Asset Store EULA) :
- voiture « PROMETEO: Car Controller » par Mena (texture recolorée bleu et orange) ;
- ballon « Low Polygon Soccer Ball » par Ahmet Gencoglu.
