using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using System;
using System.IO;
using TowerDefense.Core;

namespace TowerDefense.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private const int VieBaseDeDepart = 10;
    private const string MessageDeDebut = "Choisis une case constructible.";
    private Partie _partie;
    private readonly Classement _classementLocal;

    [ObservableProperty]
    public partial string MessageAction { get; set; } = MessageDeDebut;

    [ObservableProperty]
    public partial int VieBase { get; set; }

    [ObservableProperty]
    public partial bool PeutLancerVague { get; set; }

    [ObservableProperty]
    public partial bool PeutRelancerPartie { get; set; }

    [ObservableProperty]
    public partial string EtatVagues { get; set; } = "";

    [ObservableProperty]
    public partial int OrDuJoueur { get; set; }

    [ObservableProperty]
    public partial bool UneTourEstSelectionnee { get; set; }

    [ObservableProperty]
    public partial bool UneCaseLibreEstSelectionnee { get; set; }

    [ObservableProperty]
    public partial string DetailsTourChoisie { get; set; } = "";

    [ObservableProperty]
    public partial string NomDuCiblage { get; set; } = "";

    [ObservableProperty]
    public partial string TexteMeilleursScores { get; set; } = "";

    [ObservableProperty]
    public partial bool ClassementOuvert { get; set; }

    public int PrixConstructionTour => Partie.PrixConstructionTour;
    public int PrixReventeTour => Partie.PrixReventeTour;
    public int PrixAmeliorationTour => Partie.PrixAmeliorationTour;

    public List<CaseAffichee> CasesDeLaGrille { get; } = new List<CaseAffichee>();
    public int NombreColonnes { get; }

    public MainViewModel(Carte carteChargee, IReadOnlyList<Vague> vaguesChargees, Classement classementLocal)
    {
        _partie = new Partie(carteChargee, VieBaseDeDepart, vaguesChargees);
        _classementLocal = classementLocal;
        VieBase = _partie.VieBase;
        OrDuJoueur = _partie.OrDuJoueur;
        NombreColonnes = carteChargee.NombreColonnes;
        PreparerGrille(carteChargee);
        AfficherEtatVagues();
        AfficherMeilleursScores();
    }

    private void PreparerGrille(Carte carteChargee)
    {
        for (int ligne = 0; ligne < carteChargee.NombreLignes; ligne++)
        {
            for (int colonne = 0; colonne < NombreColonnes; colonne++)
            {
                Case caseDuPlateau = carteChargee.ObtenirCase(ligne, colonne);
                CasesDeLaGrille.Add(new CaseAffichee(caseDuPlateau));
            }
        }
    }

    // Un clic sur la grille choisit une case et indique les actions disponibles.
    public void CliquerSurCase(CaseAffichee caseCliquee)
    {
        (int ligne, int colonne) = caseCliquee.CaseDuPlateau.Position;
        _partie.SelectionnerCase(ligne, colonne);
        ActualiserCasesEtBoutons();

        if (UneTourEstSelectionnee)
        {
            MessageAction = "Tour sélectionnée.";
        }
        else if (UneCaseLibreEstSelectionnee)
        {
            MessageAction = "Case libre sélectionnée. Choisis la tour à construire.";
        }
        else
        {
            MessageAction = "Choisis une case constructible.";
        }
    }

    // Le bouton de construction indique aussi le type de tour choisi par le joueur.
    public void ConstruireTourSurCaseChoisie(TypeTour typeChoisi)
    {
        Case? caseChoisie = _partie.CaseSelectionnee;
        if (caseChoisie == null)
        {
            return;
        }

        (int ligne, int colonne) = caseChoisie.Position;
        ResultatConstruction resultat = _partie.EssayerConstruireTour(ligne, colonne, typeChoisi);
        MessageAction = resultat switch
        {
            ResultatConstruction.Reussie => "Tour construite.",
            ResultatConstruction.CaseOccupee => "Cette case est déjà occupée.",
            ResultatConstruction.OrInsuffisant => "Tu n'as pas assez d'or pour construire cette tour.",
            _ => "Choisis une case constructible."
        };

        if (resultat != ResultatConstruction.Reussie)
        {
            return;
        }

        OrDuJoueur = _partie.OrDuJoueur;
        ActualiserCasesEtBoutons();
    }

    // Demande l'amélioration à Partie et affiche le résultat.
    public void AmeliorerTourSelectionnee()
    {
        ResultatAmelioration resultat = _partie.AmeliorerTourSelectionnee();
        MessageAction = resultat switch
        {
            ResultatAmelioration.Reussie => "Tour améliorée.",
            ResultatAmelioration.NiveauMaximumAtteint => "Amélioration impossible, tour déjà au niveau max.",
            ResultatAmelioration.OrInsuffisant => $"Il faut plus de {PrixAmeliorationTour} pièces pour améliorer la tour.",
            _ => "Sélectionne une tour à améliorer."
        };

        if (resultat == ResultatAmelioration.Reussie)
        {
            OrDuJoueur = _partie.OrDuJoueur;
            ActualiserCasesEtBoutons();
        }
    }

    public void RevendreTourSelectionnee()
    {
        if (!_partie.RevendreTourSelectionnee())
        {
            return;
        }

        OrDuJoueur = _partie.OrDuJoueur;
        ActualiserCasesEtBoutons();
        MessageAction = "Tour vendue. La case est libre.";
    }

    public void ChangerCiblageTourSelectionnee()
    {
        if (_partie.ChangerCiblageTourSelectionnee())
        {
            ActualiserCasesEtBoutons();
            MessageAction = "Ciblage modifié.";
        }
    }

    // La bordure suit la case choisie. Les boutons dépendent de la présence d'une tour.
    private void ActualiserCasesEtBoutons()
    {
        Case? caseChoisie = _partie.CaseSelectionnee;
        Tour? tourChoisie = _partie.TourSelectionnee;
        UneTourEstSelectionnee = tourChoisie != null;
        UneCaseLibreEstSelectionnee = caseChoisie != null && tourChoisie == null;
        NomDuCiblage = tourChoisie?.StrategieCiblage.Nom ?? "";
        if (tourChoisie == null)
        {
            DetailsTourChoisie = "";
        }
        else if (tourChoisie is TourRalentissante tourQuiRalentit)
        {
            DetailsTourChoisie = $"{tourQuiRalentit.Nom} · Niveau {tourQuiRalentit.Niveau} · Vitesse divisée par deux pendant {tourQuiRalentit.DureeRalentissement:0.#} s";
        }
        else
        {
            DetailsTourChoisie = $"{tourChoisie.Nom} · Niveau {tourChoisie.Niveau} · {tourChoisie.DegatsParTir} dégâts par tir";
        }

        foreach (CaseAffichee caseEnCours in CasesDeLaGrille)
        {
            Tour? tourSurLaCase = _partie.TrouverTourSurCase(caseEnCours.CaseDuPlateau);
            caseEnCours.AfficherTour = tourSurLaCase != null;
            caseEnCours.SymboleTour = tourSurLaCase switch
            {
                TourExplosive => "◆",
                TourRalentissante => "■",
                null => "",
                _ => "▲"
            };
            caseEnCours.EstSelectionnee = caseEnCours.CaseDuPlateau == caseChoisie;
        }
    }

    public void LancerVague()
    {
        _partie.LancerVague();
        AfficherEtatVagues();
    }

    public void RelancerPartie()
    {
        if (!_partie.PartieTerminee)
        {
            return;
        }

        _partie = _partie.CreerNouvellePartie();
        VieBase = _partie.VieBase;
        OrDuJoueur = _partie.OrDuJoueur;
        MessageAction = MessageDeDebut;
        ClassementOuvert = false;

        ActualiserCasesEtBoutons();
        AfficherEnnemis();
        AfficherEtatVagues();
        AfficherMeilleursScores();
    }

    public void MettreAJour(double secondesEcoulees)
    {
        // Le minuteur continue pendant la vague, même entre deux apparitions.
        if (!_partie.VagueEnCours)
        {
            return;
        }

        _partie.MettreAJour(secondesEcoulees);
        VieBase = _partie.VieBase;
        OrDuJoueur = _partie.OrDuJoueur;
        AfficherEnnemis();
        AfficherEtatVagues();

        // Après la fin de partie, les prochains appels quittent la méthode avant ce bloc.
        if (_partie.PartieTerminee)
        {
            EnregistrerScoreDeFin();
        }
    }

    private void AfficherEtatVagues()
    {
        PeutLancerVague = _partie.PeutLancerVague;
        PeutRelancerPartie = _partie.PartieTerminee;
        int numeroDeVague = _partie.NumeroVague;
        int totalDeVagues = _partie.NombreVagues;

        if (_partie.VieBase <= 0)
        {
            EtatVagues = "Défaite. La base est détruite.";
        }
        else if (_partie.VagueEnCours)
        {
            string etatDeLaVague = $"Vague {numeroDeVague} sur {totalDeVagues} en cours.";
            if (Partie.EstUneVagueDeBoss(numeroDeVague))
            {
                string etatDuBoss = " Vague de boss.";
                foreach (Ennemi ennemiEnCours in _partie.Ennemis)
                {
                    if (ennemiEnCours.Type == TypeEnnemi.Boss)
                    {
                        etatDuBoss = $" Boss : {ennemiEnCours.VieActuel} PV.";
                        break;
                    }
                }

                etatDeLaVague += etatDuBoss;
            }

            EtatVagues = etatDeLaVague;
        }
        else if (_partie.PartieTerminee)
        {
            EtatVagues = $"Victoire. Les {totalDeVagues} vagues sont terminées.";
        }
        else
        {
            int prochaineVague = numeroDeVague + 1;
            EtatVagues = $"Vague {prochaineVague} sur {totalDeVagues} prête à être lancée.";
        }
    }

    private void EnregistrerScoreDeFin()
    {
        Score resultatDeLaPartie = new Score(_partie.VaguesTerminees, _partie.DegatsSubisParLaBase);
        ClassementOuvert = true;

        try
        {
            _classementLocal.Enregistrer(resultatDeLaPartie);
        }
        catch (Exception erreur) when (erreur is IOException or UnauthorizedAccessException)
        {
            TexteMeilleursScores = "Impossible d'enregistrer le résultat de cette partie.";
            return;
        }

        AfficherMeilleursScores();
    }

    private void AfficherMeilleursScores()
    {
        try
        {
            List<Score> scoresAffiches = _classementLocal.LireMeilleursScores();
            if (scoresAffiches.Count == 0)
            {
                TexteMeilleursScores = "Aucun score enregistré.";
                return;
            }

            List<string> lignesDuClassement = new List<string>();
            for (int indice = 0; indice < scoresAffiches.Count; indice++)
            {
                Score resultat = scoresAffiches[indice];
                string libelleVagues = resultat.VaguesTerminees <= 1 ? "vague terminée" : "vagues terminées";
                // Le fichier contient les PV perdus. On calcule les PV restants pour l'affichage.
                int vieRestanteDeLaBase = Math.Max(0, VieBaseDeDepart - resultat.DegatsSubisParLaBase);
                lignesDuClassement.Add($"{indice + 1}. {resultat.VaguesTerminees} {libelleVagues} · {vieRestanteDeLaBase} PV restants");
            }

            TexteMeilleursScores = string.Join(Environment.NewLine, lignesDuClassement);
        }
        catch (Exception erreur) when (erreur is IOException or UnauthorizedAccessException)
        {
            TexteMeilleursScores = "Impossible de lire le classement.";
        }
    }

    private void AfficherEnnemis()
    {
        foreach (CaseAffichee caseEnCours in CasesDeLaGrille)
        {
            // Une case peut afficher plusieurs types d'ennemis, une fois chacun.
            string symbolesSurLaCase = "";
            foreach (Ennemi ennemiEnCours in _partie.Ennemis)
            {
                if (_partie.ObtenirCaseEnnemi(ennemiEnCours) != caseEnCours.CaseDuPlateau)
                {
                    continue;
                }

                char symboleEnnemi = ennemiEnCours.Type switch
                {
                    TypeEnnemi.Rapide => '»',
                    TypeEnnemi.Resistant => '■',
                    TypeEnnemi.Boss => '★',
                    _ => '●'
                };
                if (!symbolesSurLaCase.Contains(symboleEnnemi))
                {
                    symbolesSurLaCase += symboleEnnemi;
                }
            }

            caseEnCours.SymbolesEnnemis = symbolesSurLaCase;
            caseEnCours.AfficherEnnemi = symbolesSurLaCase.Length > 0;
        }
    }
}
