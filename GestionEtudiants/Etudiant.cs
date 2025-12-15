using System;
using System.Collections.Generic;

public class Etudiant
{
    public string Nom { get; set; }
    public string Matricule { get; set; }

    private List<decimal> notes = new List<decimal>();

    public Etudiant(string nom, string matricule)
    {
        Nom = nom;
        Matricule = matricule;
    }

    public void AjouterNote(decimal note)
    {
        if (note >= 0 && note <= 20)
        {
            notes.Add(note);
            Console.WriteLine($"Note {note} ajoutée à {Nom}.");
        }
        else
        {
            Console.WriteLine("Erreur : la note doit être entre 0 et 20.");
        }
    }

    public decimal CalculerMoyenne()
    {
        if (notes.Count == 0) return 0;

        decimal somme = 0;
        foreach (decimal n in notes)
        {
            somme += n;
        }

        return somme / notes.Count;
    }

    public bool Reussi()
    {
        return CalculerMoyenne() >= 12;
    }

    public void Afficher()
    {
        decimal moyenne = CalculerMoyenne();
        string statut = Reussi() ? "Réussi" : "Échoué";
        Console.WriteLine($"{Nom} ({Matricule}) - Moyenne : {moyenne:F2} - {statut}");
    }
}