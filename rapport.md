# Rapport — Tower Defense

## Introduction

Ce projet de programmation orientée objet est un jeu de Tower Defense en C# avec Avalonia. Le joueur achète et améliore des tours pour protéger sa base contre des vagues d’ennemis. Le projet suit MVVM. Les règles du jeu sont dans `TowerDefense.Core` et le `MainViewModel` expose leur résultat à la fenêtre.

## Fonctionnalité supplémentaire — Le boss

Un boss apparaît toutes les cinq vagues, deux secondes après le dernier ennemi prévu. Il possède 60 PV, avance à 0,75 case par seconde et retire 6 PV à la base s’il l’atteint. Son étoile sur la grille et ses PV affichés permettent au joueur de suivre le combat. [Vague.cs](TowerDefense.Core/Vague.cs)

## Diagrammes

### Classes principales

```mermaid
classDiagram
    direction TB

    class IStrategieCiblage {
        <<interface>>
    }

    MainViewModel --> Partie
    MainViewModel --> Classement
    Classement ..> Score
    Partie --> Carte
    Carte "1" *-- "1..*" Case
    Partie --> Vague
    Vague ..> Ennemi : fait apparaître
    Partie "1" o-- "0..*" Ennemi
    Partie "1" o-- "0..*" Tour
    Tour --> Case : occupe
    Tour <|-- TourExplosive         #<|-- hérite de
    Tour <|-- TourRalentissante
    Tour --> IStrategieCiblage
    IStrategieCiblage <|.. CiblagePlusAvance
    IStrategieCiblage <|.. CiblageMoinsDeVie
```

### Séquence — Acheter une tour

Le joueur a déjà sélectionné la case. `Partie` vérifie la case et le solde avant de prélever le prix.

```mermaid
sequenceDiagram
    actor J as Joueur
    participant F as MainWindow
    participant M as MainViewModel
    participant P as Partie

    J->>F: Choisit le type de tour
    F->>M: Demande la construction
    M->>P: EssayerConstruireTour
    alt Achat accepté
        P->>P: Ajoute la tour et déduit 25 pièces
        P-->>M: Reussie
        M-->>F: Affiche la tour et le solde
    else Achat refusé
        P-->>M: Motif du refus
        M-->>F: Affiche le message
    end
```

### Activité — Déroulement d’une partie

```mermaid
flowchart TD
    Debut((Début)) --> Lancer["Préparer et lancer la vague"]
    Lancer --> Avancer["Déplacer les ennemis et appliquer les dégâts à la base"]
    Avancer --> Base{"Base détruite ?"}
    Base -->|Oui| Defaite["Défaite"]
    Base -->|Non| Combat["Faire apparaître les ennemis, tirer et verser les primes"]
    Combat --> Vague{"Toutes les apparitions ont eu lieu et le plateau est vide ?"}
    Vague -->|Non| Avancer
    Vague -->|Oui| Derniere{"Dernière vague ?"}
    Derniere -->|Non| Lancer
    Derniere -->|Oui| Victoire["Victoire"]
    Defaite --> Score["Enregistrer le score"]
    Victoire --> Score
    Score --> Fin(((Fin)))
```

## Deux patrons de conception

- **Strategy** permet de changer le ciblage d’une tour pendant le jeu. `Partie` retient les ennemis vivants et à portée, puis utilise `IStrategieCiblage` pour comparer leur progression ou leurs PV. Les deux modes partagent la même recherche de cibles. [IStrategieCiblage.cs](TowerDefense.Core/IStrategieCiblage.cs)
- **Template Method** évite de répéter la logique de tir. `Tour.EssayerTirer` effectue les vérifications, appelle `AppliquerEffetDuTir` et lance la recharge. Les tours explosive et ralentissante redéfinissent l’effet. [Tour.cs](TowerDefense.Core/Tour.cs)

## Deux principes SOLID

- **Responsabilité unique.** `Vague` planifie les apparitions, tandis que `Classement` lit et enregistre les scores. Un changement du format du fichier de scores se fait dans `Classement`. [Vague.cs](TowerDefense.Core/Vague.cs) · [Classement.cs](TowerDefense.Core/Classement.cs)
- **Substitution de Liskov.** `Partie` range les trois variantes dans la même liste de `Tour` et appelle `EssayerTirer` sur chacune. Le contrat porte sur le déclenchement de l’effet et de la recharge, ce qui inclut un tir qui ralentit. [Partie.cs](TowerDefense.Core/Partie.cs)

## Extensibilité — Ajouter une tour

Pour ajouter une tour qui inflige 3 dégâts et a une portée de trois cases, il faudrait effectuer ces trois changements.

1. Créer `TourLonguePortee` en héritant de `Tour` et passer la portée et les dégâts au constructeur de base. Le tir existant convient à cette tour.
2. Ajouter la valeur `LonguePortee` dans `TypeTour`, puis créer cette tour dans le `switch` de `Partie.EssayerConstruireTour`.
3. Ajouter un bouton qui transmet `TypeTour.LonguePortee` au ViewModel. La portée et la recharge sont déjà gérées par `Tour`.

## Conclusion

Le jeu propose une partie complète, du placement des tours au classement final. Le scénario fourni a été terminé avec le budget initial et le boss de la cinquième vague a été éliminé.
