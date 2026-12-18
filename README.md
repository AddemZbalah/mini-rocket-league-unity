# Mini Rocket League

Jeu 3D réalisé avec Unity, pour le projet de BUT3 MMI (IUT de Limoges).

## Le projet

Je voulais refaire en très simple **Rocket League** : du football avec des voitures. On conduit une petite voiture dans une arène fermée et on doit pousser un gros ballon dans la cage adverse, contre un bot. J'ai repris ce qui fait l'identité du vrai jeu (le boost, le saut, le dash en l'air, les buts qui explosent) en le ramenant aux gestes vus en cours : un Rigidbody, des triggers, un générateur d'objets, une interface et une fin de partie.

La règle en une phrase : **marquer 3 buts dans la cage orange avant la fin des 2 minutes.**

## ▶ Jouer

- **Dans le navigateur :** https://addemzbalah.github.io/mini-rocket-league-unity/
  Attendre la fin du chargement, **cliquer dans le jeu** (pour que le clavier soit pris en compte), puis appuyer sur **Entrée**.
- **Sur Windows :** télécharger [`Builds/MiniRocketLeague-Windows.zip`](Builds/MiniRocketLeague-Windows.zip), le dézipper puis lancer `MiniRocketLeague.exe`.
- **Dans Unity :** cloner le dépôt (ou le télécharger en ZIP), puis l'ajouter dans Unity Hub et l'ouvrir avec **Unity 6000.5.10f1**. Le premier chargement prend quelques minutes. La scène du jeu (`Assets/Scenes/RocketLeague.unity`) s'ouvre automatiquement : il suffit d'appuyer sur **Play**, puis sur **Entrée**.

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

## Ce que j'ai réussi

- Une voiture qui se conduit au clavier (ZQSD), avec un **saut**, un **double saut qui fait un dash** comme dans Rocket League, et un **boost** qui se vide et se recharge.
- Un **bot adversaire** qui attaque le ballon et défend sa cage, réglé pour être un minimum difficile sans être imbattable.
- Des **pastilles de boost** qui apparaissent pendant le match, à des points fixes du terrain.
- Les **buts** : détection par trigger, score, explosion, ballon remis au centre, et but en boost qui compte double.
- L'**interface** : score, chrono, jauge de boost, écran des règles, pause, prolongation en cas d'égalité, écran Gagné / Perdu et R pour recommencer.
- Des modèles 3D de l'Asset Store pour la voiture (recolorée en bleu et orange) et le ballon.
- Une **version jouable dans le navigateur** (GitHub Pages) et une version Windows.

## Ce que je n'ai pas réussi ou pas eu le temps de faire

- **Rouler sur les murs et le plafond** comme dans le vrai jeu : la voiture reste collée au sol. Il aurait fallu changer la gravité selon la surface touchée, ce qui dépassait ce qu'on a vu en cours.
- **Voler avec le boost (les « aerials »)** : le boost pousse seulement vers l'avant de la voiture, on ne peut pas s'en servir pour monter dans les airs et contrôler la voiture en vol.
- **Les démolitions** : dans Rocket League, foncer sur une voiture à pleine vitesse la détruit. Ici, les voitures se poussent juste.
- **Le multijoueur** : pas de 2 contre 2, ni d'écran partagé, ni de jeu en ligne. On joue seul contre un seul bot.
- **Le replay du but** : je voulais revoir le but au ralenti après chaque but, mais je n'ai pas réussi à enregistrer les positions des objets pour les rejouer.
- **Le menu de personnalisation** (choisir sa voiture, ses couleurs, ses roues) : la voiture est toujours la même, seule la couleur change entre le joueur et le bot.
- **Le compte à rebours de l'engagement** : je l'avais fait, puis je l'ai retiré parce qu'il ralentissait trop les relances après chaque but.

Difficultés rencontrées en route :
- J'ai d'abord commencé un **Mario** en vue du dessus, que j'ai abandonné parce que le gameplay n'était pas assez amusant (la scène `Mario.unity` est restée dans le projet).
- Au début, la voiture **tournait parfois toute seule sur elle-même** et le bot **sautait beaucoup trop haut** : j'ai dû revoir la physique (remettre la rotation du Rigidbody à zéro à chaque image et baisser la force de saut du bot).
- La première **version web n'affichait que le ciel** : le terrain et les voitures étaient invisibles. Le problème venait des réglages de qualité utilisés pour le Web, qu'il a fallu corriger.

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
