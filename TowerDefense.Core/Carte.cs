using System.IO;
namespace TowerDefense.Core;


public class Carte 
{
    private Case[,] _cases;

    public int NombreLignes => _cases.GetLength(0);
    public int NombreColonnes => _cases.GetLength(1);

    public Carte (string[] lignesDuTxt)
    {
        if (lignesDuTxt.Length == 0)
        {
            throw new FormatException("Le fichier de la carte est vide.");
        }

        int nombreLignes = lignesDuTxt.Length;
        int nombreColonnes = lignesDuTxt[0].Length;

        _cases = new Case[nombreLignes, nombreColonnes];

        for (int ligne = 0; ligne < nombreLignes; ligne++)
        {
            for (int colonne = 0; colonne < nombreColonnes; colonne++)
            {
                char symbole = lignesDuTxt[ligne][colonne];

                TypeCase type = symbole switch
                {
                    'C' => TypeCase.Constructible,
                    'D' => TypeCase.Depart,
                    '.' => TypeCase.Chemin,
                    'B' => TypeCase.Base,
                    'R' => TypeCase.Rien,
                    _ => throw new FormatException($"Symbole inconnu dans la carte : '{symbole}'.")
                };

                _cases[ligne, colonne] = new Case(ligne, colonne, type);
            }
        }
    }
    public static Carte ChargerDepuisFichier(string chemin)
    {
        string[] lignesDuTxt = File.ReadAllLines(chemin);
        return new Carte(lignesDuTxt);
    }
    public Case ObtenirCase(int ligne, int colonne)
    {
        return _cases[ligne, colonne];
    }
    public Case TrouverDepart()
    {
        for (int ligne = 0; ligne < _cases.GetLength(0); ligne++)
        {
            for (int colonne = 0; colonne < _cases.GetLength(1); colonne++)
            {
                Case caseCourante = _cases[ligne, colonne];

                if (caseCourante.TypeDeCase == TypeCase.Depart)
                {
                    return caseCourante;
                }
            }
        }
        throw new InvalidOperationException("La carte ne contient pas de départ."); //obligatoire sinon compil imposs
    }
    public List<Case> ConstruireTrajet()
    {
        Case caseCourante = TrouverDepart();
        List<Case> trajet = new List<Case>();
        trajet.Add(caseCourante);

        (int Ligne, int Colonne)[] decalages = { (-1, 0), (1, 0), (0, -1), (0, 1) };

        while (caseCourante.TypeDeCase != TypeCase.Base)
        {
            var (ligne, colonne)=caseCourante.Position;
            Case? prochaineCase = null;         //? -> une case ou null

            foreach (var (decalageLigne,decalageColonne)in decalages)
            {
                int ligneVoisine = ligne + decalageLigne;
                int colonneVoisine = colonne + decalageColonne;

                if (ligneVoisine < 0 || ligneVoisine >= _cases.GetLength(0)
                || colonneVoisine < 0 || colonneVoisine >= _cases.GetLength(1))
                {
                    continue;       //case pas dans la carte on regarde la case autour suivante
                }

                Case voisine = ObtenirCase(ligneVoisine, colonneVoisine);

                bool estSurTrajet = voisine.TypeDeCase == TypeCase.Chemin
                || voisine.TypeDeCase == TypeCase.Base;
                
                if (!estSurTrajet || trajet.Contains(voisine))
                {
                    continue;
                }

                if (prochaineCase is not null)
                {
                    throw new InvalidOperationException(
                       $"Le trajet se divise à la case {caseCourante.Position}.");
                }

                prochaineCase = voisine;
            }

            if (prochaineCase is null)
            {
                throw new InvalidOperationException(
                    $"Le trajet s'arrête à la case {caseCourante.Position} avant d'atteindre la base.");
            }

            trajet.Add(prochaineCase);
            caseCourante = prochaineCase;
        
        }
        return trajet;
            
        
    }

}