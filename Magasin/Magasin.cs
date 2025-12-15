using System;
using System.Collections.Generic;

public class Magasin
{
    private List<Produit> produits = new List<Produit>();

    public void AjouterProduit(Produit produit)
    {
        produits.Add(produit);
        Console.WriteLine($"Produit ajouté : {produit.Nom}");
    }

    public void AfficherProduits()
    {
        Console.WriteLine("\n--- Produits du magasin ---");

        if (produits.Count == 0)
        {
            Console.WriteLine("Aucun produit disponible.");
            return;
        }

        foreach (Produit p in produits)
        {
            Console.WriteLine($"{p.Nom} - {p.Prix} € (Stock : {p.Stock})");
        }
    }

    public Produit? TrouverProduit(string nom)
    {
        foreach (Produit p in produits)
        {
            if (p.Nom.ToLower() == nom.ToLower())
            {
                return p;
            }
        }

        return null;
    }
}
