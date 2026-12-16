using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using TowerDefense.Core;

namespace TowerDefense.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";
    public List<CaseAffichee> CasesAffichees { get; } = new List<CaseAffichee>();
    public int NombreColonnes { get; private set; }

    public void PreparerGrille(Carte carteChargee)
    {
        NombreColonnes = carteChargee.NombreColonnes;
        CasesAffichees.Clear();

        for (int ligne = 0; ligne < carteChargee.NombreLignes; ligne++)
        {
            for (int colonne = 0; colonne < NombreColonnes; colonne++)
            {
                Case caseDuPlateau = carteChargee.ObtenirCase(ligne, colonne);
                CasesAffichees.Add(new CaseAffichee(caseDuPlateau));
            }
        }
    }

    public void AfficherEnnemis(Partie partieEnCours)
    {
        List<Case> casesOccupees = new List<Case>();

        foreach (Ennemi adversaire in partieEnCours.EnnemisPresents)
        {
            casesOccupees.Add(partieEnCours.ObtenirCaseEnnemi(adversaire));
        }

        foreach (CaseAffichee caseVisuelle in CasesAffichees)
        {
            caseVisuelle.AfficherEnnemi = casesOccupees.Contains(caseVisuelle.CaseDuPlateau);
        }
    }
}
