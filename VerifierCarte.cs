#:project TowerDefense.Core/TowerDefense.Core.csproj
using TowerDefense.Core;

Carte carte = Carte.ChargerDepuisFichier("carte.txt");

Console.WriteLine(carte.ObtenirCase(0, 0).TypeDeCase);
Console.WriteLine(carte.ObtenirCase(1, 0).TypeDeCase);
Console.WriteLine(carte.ObtenirCase(1, 7).TypeDeCase);