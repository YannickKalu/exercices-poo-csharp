using System;
using System.Collections.Generic;

public class Classe
{
    public string Nom { get; set; }

    private List<Etudiant> etudiants = new List<Etudiant>();

    public Classe(string nom)
    {
        Nom = nom;
    }

    public void AjouterEtudiant(Etudiant e)
    {
        etudiants.Add(e);
    }

    public decimal MoyenneClasse()
    {
        if (etudiants.Count == 0) return 0;

        decimal somme = 0;
        foreach (Etudiant e in etudiants)
        {
            somme += e.CalculerMoyenne();
        }

        return somme / etudiants.Count;
    }

    public Etudiant? MeilleurEtudiant()
    {
        if (etudiants.Count == 0) return null;

        Etudiant meilleur = etudiants[0];
        foreach (Etudiant e in etudiants)
        {
            if (e.CalculerMoyenne() > meilleur.CalculerMoyenne())
            {
                meilleur = e;
            }
        }

        return meilleur;
    }

    public int NbReussis()
    {
        int nb = 0;
        foreach (Etudiant e in etudiants)
        {
            if (e.Reussi())
            {
                nb++;
            }
        }

        return nb;
    }

    public void AfficherTous()
    {
        Console.WriteLine($"\n📚 Classe : {Nom}");
        Console.WriteLine("=== Étudiants ===");

        foreach (Etudiant e in etudiants)
        {
            e.Afficher();
        }

        Console.WriteLine($"\nMoyenne de classe : {MoyenneClasse():F2}");
        Console.WriteLine($"Réussis : {NbReussis()}/{etudiants.Count}");

        Etudiant? meilleur = MeilleurEtudiant();
        if (meilleur != null)
        {
            Console.WriteLine($"Meilleur étudiant : {meilleur.Nom}");
        }
    }
}