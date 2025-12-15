using System;

public class Oiseau : Animal
{
    public string Couleur { get; set; }

    public Oiseau(string nom, int age, string couleur) : base(nom, age)
    {
        Couleur = couleur;
    }

    public override void FaireBruit()
    {
        Console.WriteLine($"{Nom} ({Couleur}) : Piou piou !");
    }
}