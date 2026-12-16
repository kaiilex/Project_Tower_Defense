namespace TowerDefense.Core;

public class Partie
{
    private readonly List<Ennemi> _ennemisVivants = new List<Ennemi>();
    private readonly List<Case> _trajet;
    private int _vieBase;
    public int VieBase => _vieBase;
    public int NombreEnnemis => _ennemisVivants.Count;
    public IReadOnlyList<Ennemi> EnnemisPresents => _ennemisVivants;

    public Partie(Carte carte, int vieBase)
    {
        _trajet = carte.ConstruireTrajet();
        _vieBase = vieBase;
    }

    public void MettreAJour(double secondesEcoulees)
    {
        for (int indiceDansLaListe = _ennemisVivants.Count - 1;
            indiceDansLaListe >= 0;
            indiceDansLaListe--)
        {
            Ennemi adversaireEnCours = _ennemisVivants[indiceDansLaListe];
            adversaireEnCours.Avancer(secondesEcoulees);

            if (EnnemiAtteintBase(adversaireEnCours))
            {
                int vieApresImpact = _vieBase - adversaireEnCours.DegatsALaBase;
                _vieBase = Math.Max(0, vieApresImpact);

                _ennemisVivants.RemoveAt(indiceDansLaListe);
            }
        }
    }

    public void AjouterEnnemi(Ennemi nouvelEnnemi)
    {
        _ennemisVivants.Add(nouvelEnnemi);
    }

    public bool EnnemiAtteintBase(Ennemi ennemi)
    {
        return ennemi.Progression >= _trajet.Count - 1;
    }

    public Case ObtenirCaseEnnemi(Ennemi adversaire)
    {
        int indiceDuTrajet = (int)adversaire.Progression;
        int indiceValide = Math.Clamp(indiceDuTrajet, 0, _trajet.Count - 1);

        return _trajet[indiceValide];
    }


}