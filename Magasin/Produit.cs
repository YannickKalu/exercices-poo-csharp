using System;

public class Produit
{
    public string Nom { get; private set; }
    public decimal Prix { get; private set; }
    public int Stock { get; private set; }

    public Produit(string nom, decimal prix, int stockInitial)
    {
        Nom = nom;
        Prix = prix;
        Stock = stockInitial;
    }

    public void AjouterStock(int quantite)
    {
        if (quantite > 0)
        {
            Stock += quantite;
            Console.WriteLine($"{quantite} unités ajoutées à {Nom}.");
        }
    }

    public bool RetirerStock(int quantite)
    {
        if (quantite <= 0 || quantite > Stock)
        {
            return false;
        }

        Stock -= quantite;
        return true;
    }

    public decimal Acheter(int quantite)
    {
        if (RetirerStock(quantite))
        {
            return quantite * Prix;
        }

        return -1;
    }
}