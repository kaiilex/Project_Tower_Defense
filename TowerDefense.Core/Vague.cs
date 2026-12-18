using System.Globalization;

namespace TowerDefense.Core;

public class Vague
{
    private const int VieDuBoss = 60;
    private const double DelaiAvantLeBoss = 2.0;

    private readonly IReadOnlyList<(double Seconde, int Vie, TypeEnnemi Type)> _apparitions;
    private double _secondesDepuisLeDebut;
    private int _indiceProchaineApparition;

    private Vague(IReadOnlyList<(double Seconde, int Vie, TypeEnnemi Type)> apparitions)
    {
        _apparitions = apparitions;
    }

    public bool TousLesEnnemisSontApparus => _indiceProchaineApparition == _apparitions.Count;

    // Chaque ligne utile du fichier donne une vague, dans l'ordre où elles seront jouées.
    public static List<Vague> ChargerDepuisFichier(string cheminFichier)
    {
        List<Vague> vagues = new List<Vague>();
        string[] lignes = File.ReadAllLines(cheminFichier);
        for (int indiceLigne = 0; indiceLigne < lignes.Length; indiceLigne++)
        {
            string ligne = lignes[indiceLigne].Trim();
            if (ligne.Length == 0 || ligne.StartsWith('#'))
            {
                continue;
            }

            vagues.Add(LireVague(ligne, indiceLigne + 1));
        }

        if (vagues.Count == 0)
        {
            throw new FormatException("Le fichier des vagues doit contenir au moins une vague.");
        }

        return vagues;
    }

    private static Vague LireVague(string ligne, int numeroLigne)
    {
        List<(double Seconde, int Vie, TypeEnnemi Type)> apparitions = new List<(double Seconde, int Vie, TypeEnnemi Type)>();
        string[] apparitionsEcrites = ligne.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        double secondePrecedente = 0.0;

        foreach (string apparitionEcrite in apparitionsEcrites)
        {
            string[] valeurs = apparitionEcrite.Split(':');
            if (valeurs.Length < 2 || valeurs.Length > 3 ||
                !double.TryParse(valeurs[0].Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double seconde) ||
                !double.IsFinite(seconde) || seconde < 0 ||
                !int.TryParse(valeurs[1], out int vie) || vie <= 0)
            {
                throw new FormatException($"Apparition « {apparitionEcrite} » invalide à la ligne {numeroLigne}. Utilise seconde:PV ou seconde:PV:type, avec un temps positif ou nul et des PV supérieurs à zéro.");
            }

            if (seconde < secondePrecedente)
            {
                throw new FormatException($"Les apparitions doivent être dans l'ordre chronologique à la ligne {numeroLigne}.");
            }

            // Une apparition sans type indiqué utilise un ennemi normal.
            TypeEnnemi typeChoisi = TypeEnnemi.Normal;
            if (valeurs.Length == 3)
            {
                typeChoisi = LireTypeEnnemi(valeurs[2], numeroLigne);
            }

            apparitions.Add((seconde, vie, typeChoisi));
            secondePrecedente = seconde;
        }

        return new Vague(apparitions);
    }

    private static TypeEnnemi LireTypeEnnemi(string nomDuType, int numeroLigne)
    {
        return nomDuType.ToLowerInvariant() switch
        {
            "normal" => TypeEnnemi.Normal,
            "rapide" => TypeEnnemi.Rapide,
            "resistant" or "résistant" => TypeEnnemi.Resistant,
            _ => throw new FormatException($"Type « {nomDuType} » inconnu à la ligne {numeroLigne}. Utilise normal, rapide ou resistant.")
        };
    }

    // Copie les apparitions d'une vague de boss pour garder la configuration du fichier intacte.
    internal Vague CreerVagueNeuve(bool avecBoss)
    {
        if (!avecBoss)
        {
            return new Vague(_apparitions);
        }

        List<(double Seconde, int Vie, TypeEnnemi Type)> apparitionsAvecBoss = new List<(double Seconde, int Vie, TypeEnnemi Type)>(_apparitions);
        double secondeDuDernierEnnemi = _apparitions[_apparitions.Count - 1].Seconde;
        apparitionsAvecBoss.Add((secondeDuDernierEnnemi + DelaiAvantLeBoss, VieDuBoss, TypeEnnemi.Boss));

        return new Vague(apparitionsAvecBoss);
    }

    // Utilise la liste de Partie pour y ajouter les ennemis dont l'heure d'arrivée est passée.
    public void FaireApparaitreEnnemis(double secondesEcoulees, List<Ennemi> ennemisDeLaPartie)
    {
        _secondesDepuisLeDebut += secondesEcoulees;

        while (!TousLesEnnemisSontApparus &&
               _secondesDepuisLeDebut >= _apparitions[_indiceProchaineApparition].Seconde)
        {
            var apparition = _apparitions[_indiceProchaineApparition];
            ennemisDeLaPartie.Add(new Ennemi(apparition.Type, apparition.Vie));
            _indiceProchaineApparition++;
        }
    }
}
