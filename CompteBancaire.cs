using System;

public class CompteBancaire
{
    private decimal solde;
    private string titulaire;
    private string numeroCompte;

    public decimal Solde => solde;

    public CompteBancaire(string titulaire, string numeroCompte, decimal soldeInitial)
    {
        this.titulaire = titulaire;
        this.numeroCompte = numeroCompte;
        solde = soldeInitial >= 0 ? soldeInitial : 0;
    }

    public void Deposer(decimal montant)
    {
        if (montant > 0)
        {
            solde += montant;
            Console.WriteLine($"Dépôt de {montant} € effectué.");
        }
        else
        {
            Console.WriteLine("Montant invalide.");
        }
    }

    public bool Retirer(decimal montant)
    {
        if (montant > 0 && montant <= solde)
        {
            solde -= montant;
            Console.WriteLine($"Retrait de {montant} € effectué.");
            return true;
        }

        Console.WriteLine("Retrait refusé.");
        return false;
    }

    public void AfficherSolde()
    {
        Console.WriteLine($"Compte {numeroCompte} ({titulaire})");
        Console.WriteLine($"Solde : {solde} €");
    }
}
