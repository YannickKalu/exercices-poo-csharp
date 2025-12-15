using System;

public class Personnage
{
    public string Nom { get; set; }
    public string Classe { get; set; }
    public int PointsDeVie { get; set; }
    public int Niveau { get; set; }

    private int experience = 0;

    public Personnage(string nom, string classe, int pointsDeVie, int niveau)
    {
        Nom = nom;
        Classe = classe;
        PointsDeVie = pointsDeVie;
        Niveau = niveau;
    }

    public void Presenter()
    {
        Console.WriteLine($"--- {Nom} ---");
        Console.WriteLine($"Classe : {Classe}");
        Console.WriteLine($"Niveau : {Niveau}");
        Console.WriteLine($"PV : {PointsDeVie}");
        Console.WriteLine($"Expérience : {experience}");
    }

    public void PrendreExp(int exp)
    {
        experience += exp;

        while (experience >= 100)
        {
            experience -= 100;
            Niveau++;
        }
    }
}