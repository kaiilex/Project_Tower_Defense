# Tower Defense

Projet de programmation orientée objet en C# avec Avalonia. Le joueur défend sa base contre cinq vagues d’ennemis en construisant des tours. Un boss apparaît à la cinquième vague.

## Lancer le jeu

Pour récupérer le dépôt et démarrer le jeu depuis un terminal, exécutez les commandes suivantes.

```powershell
git clone https://github.com/kaiilex/Project_Tower_Defense.git
cd Project_Tower_Defense
dotnet run --project TowerDefense/TowerDefense.csproj
```

## Jouer

1. Clique sur une case constructible libre, puis choisis une tour simple, explosive ou ralentissante.
2. Clique sur **Lancer la vague** une fois ta défense prête.
3. Sélectionne une tour posée pour l’améliorer, la revendre ou modifier son ciblage.

Chaque ennemi éliminé rapporte de l’or. Tu gagnes si la base survit à toutes les vagues. Les **Meilleurs scores** sont disponibles sous la grille.

## Configuration

- [`carte.txt`](carte.txt) définit le plateau. `D` indique le départ, `B` la base, `.` le chemin, `C` une case constructible et `R` une case inutilisable.
- [`vagues.txt`](vagues.txt) décrit une vague par ligne. `4:10:rapide` fait apparaître un ennemi rapide à 4 secondes avec 10 PV.

## Rapport

- [`rapport.md`](rapport.md) présente la conception du jeu, les diagrammes UML et les patrons utilisés.
