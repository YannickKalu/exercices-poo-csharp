using System;

Console.WriteLine("╔══════════════════════════════════════╗");
Console.WriteLine("║   COMPLÉMENT APPLICATION – POO C#   ║");
Console.WriteLine("╚══════════════════════════════════════╝");


// ======================================
// EXERCICE 1 : Personnage
// ======================================
Console.WriteLine("\n▶ EXERCICE 1 : Personnage");
Console.WriteLine("--------------------------");

Personnage hero = new Personnage(
    "Chris_le_magnifique",
    "Guerrier",
    120,
    1
);

hero.Presenter();

hero.PrendreExp(50);
hero.PrendreExp(80);

hero.Presenter();


// ======================================
// EXERCICE 2 : Compte Bancaire
// ======================================
Console.WriteLine("\n▶ EXERCICE 2 : Compte Bancaire");
Console.WriteLine("-------------------------------");

CompteBancaire compte = new CompteBancaire(
    "Alice Dupont",
    "BE12 3456 7890",
    100
);

compte.AfficherSolde();

compte.Deposer(50);
compte.Deposer(-20);

compte.Retirer(30);
compte.Retirer(1000);

compte.AfficherSolde();


// ======================================
// EXERCICE 3 : Validation NRN
// ======================================
Console.WriteLine("\n▶ EXERCICE 3 : Validation NRN");
Console.WriteLine("------------------------------");

ValidateurNRN.Valider("94050312350"); // valide
ValidateurNRN.Valider("85131822361"); // mois invalide
ValidateurNRN.Valider("85051832361"); // checksum invalide
ValidateurNRN.Valider("8505182236");  // longueur incorrecte


// ======================================
// EXERCICE 4 : Produit / Magasin
// ======================================
Console.WriteLine("\n▶ EXERCICE 4 : Produit / Magasin");
Console.WriteLine("--------------------------------");

Magasin magasin = new Magasin();

Produit p1 = new Produit("Pomme", 0.50m, 100);
Produit p2 = new Produit("Chocolat", 2.20m, 30);

magasin.AjouterProduit(p1);
magasin.AjouterProduit(p2);

magasin.AfficherProduits();

decimal total = p1.Acheter(10);
if (total != -1)
{
    Console.WriteLine($"Achat réussi : total = {total} €");
}
else
{
    Console.WriteLine("Achat impossible.");
}

magasin.AfficherProduits();

Produit cherche = magasin.TrouverProduit("chocolat");
if (cherche != null)
{
    Console.WriteLine($"Produit trouvé : {cherche.Nom}, stock restant = {cherche.Stock}");
}


// ======================================
// EXERCICE 5 : Héritage - Animaux
// ======================================
Console.WriteLine("\n▶ EXERCICE 5 : Animaux");
Console.WriteLine("--------------------------------");

Animal[] animaux =
{
    new Chien("Rex", 5),
    new Chat("Minou", 3),
    new Oiseau("Tweety", 2, "Jaune"),
    new Chien("Rox", 7)
};

foreach (Animal animal in animaux)
{
    animal.FaireBruit();
    animal.Manger("sa nourriture");
    Console.WriteLine();
}


// ======================================
// EXERCICE 6 : Gestion Étudiants
// ======================================
Console.WriteLine("\n▶ EXERCICE 6 : Gestion Étudiants");
Console.WriteLine("--------------------------------");

Classe classe = new Classe("2e année Informatique");

Etudiant e1 = new Etudiant("Alice Martin", "001");
e1.AjouterNote(18);
e1.AjouterNote(16);
e1.AjouterNote(19);

Etudiant e2 = new Etudiant("Bob Durand", "002");
e2.AjouterNote(10);
e2.AjouterNote(11);
e2.AjouterNote(13);

Etudiant e3 = new Etudiant("Charlie Petit", "003");
e3.AjouterNote(8);
e3.AjouterNote(9);
e3.AjouterNote(7);

classe.AjouterEtudiant(e1);
classe.AjouterEtudiant(e2);
classe.AjouterEtudiant(e3);

classe.AfficherTous();


Console.WriteLine("\nFin du programme.");