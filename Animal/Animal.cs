using System;

public class Animal
{
    public string Nom { get; set; }
    public int Age { get; set; }

    public Animal(string nom, int age)
    {
        Nom = nom;
        Age = age;
    }

    public virtual void FaireBruit()
    {
        Console.WriteLine($"{Nom} fait un bruit.");
    }

    public void Manger(string nourriture)
    {
        Console.WriteLine($"{Nom} mange {nourriture}.");
    }
}