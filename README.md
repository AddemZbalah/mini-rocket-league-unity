# Mini Rocket League

Jeu 3D réalisé avec Unity, pour le projet de BUT3 MMI (IUT de Limoges).

## ▶ Jouer

- **Dans le navigateur :** https://addemzbalah.github.io/mini-rocket-league-unity/
- **Sur Windows :** télécharger [`Builds/MiniRocketLeague-Windows.zip`](Builds/MiniRocketLeague-Windows.zip), le dézipper puis lancer `MiniRocketLeague.exe`.
- **Dans Unity :** ouvrir le dossier du dépôt avec **Unity 6000.6.8f1**, puis la scène `Assets/Scenes/RocketLeague.unity` et appuyer sur Play.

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

## Organisation

- `Assets/Scripts/RocketLeague/` : les scripts du jeu
- `Assets/Editor/ConstruireRocketLeague.cs` : menu **Rocket League > Construire l'arène**, qui reconstruit la scène
- `Assets/Scenes/RocketLeague.unity` : la scène du jeu

## Crédits

Modèles 3D du Unity Asset Store (licence Standard Unity Asset Store EULA) :
- voiture « PROMETEO: Car Controller » par Mena (texture recolorée bleu et orange) ;
- ballon « Low Polygon Soccer Ball » par Ahmet Gencoglu.
