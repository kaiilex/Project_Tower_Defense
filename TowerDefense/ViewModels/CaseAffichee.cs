using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefense.Core;

namespace TowerDefense.ViewModels;

public partial class CaseAffichee : ViewModelBase
{
    public Case CaseDuPlateau { get; }

    public TypeCase TypeDeCase => CaseDuPlateau.TypeDeCase;

    [ObservableProperty]
    public partial bool AfficherEnnemi { get; set; }
    [ObservableProperty]
    public partial string SymbolesEnnemis { get; set; } = "";
    [ObservableProperty]
    public partial bool AfficherTour { get; set; }
    [ObservableProperty]
    public partial string SymboleTour { get; set; } = "";
    [ObservableProperty]
    public partial bool EstSelectionnee { get; set; }

    public CaseAffichee(Case caseAMontrer)
    {
        CaseDuPlateau = caseAMontrer;
    }
}
