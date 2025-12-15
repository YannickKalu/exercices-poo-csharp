using System;

public class Chien : Animal
{
    public Chien(string nom, int age) : base(nom, age) { }

    public override void FaireBruit()
    {
        Console.WriteLine($"{Nom} : Woof !");
    }
}