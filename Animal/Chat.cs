using System;

public class Chat : Animal
{
    public Chat(string nom, int age) : base(nom, age) { }

    public override void FaireBruit()
    {
        Console.WriteLine($"{Nom} : Miaou !");
    }
}