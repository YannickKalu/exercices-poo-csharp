# Exercices POO – C#

Ce projet regroupe une série d’exercices d’introduction à la programmation orientée objet en C#.
L’objectif est de mettre en pratique les concepts fondamentaux de la POO à travers des cas concrets
et progressifs.

Le projet est organisé en un seul programme (`Program.cs`) avec des classes séparées par domaine,
afin de garantir une bonne lisibilité et une structure claire.

---

## Contenu des exercices

### Exercice 1 – Personnage
- Création d’une classe `Personnage`.
- Gestion des attributs : nom, classe, points de vie, niveau.
- Gestion de l’expérience avec montée de niveau.
- Encapsulation de l’expérience (champ privé).

Objectifs : classes, attributs, méthodes, encapsulation.

---

### Exercice 2 – Compte Bancaire
- Classe `CompteBancaire` avec solde privé.
- Méthodes de dépôt et de retrait avec contrôles.
- Refus des opérations invalides (montant négatif, solde insuffisant).
- Affichage du solde du compte.

Objectifs : encapsulation, contrôle de l’état interne, méthodes.

---

### Exercice 3 – Validation du numéro de registre national (NRN)
- Classe `ValidateurNRN`.
- Vérification de la longueur et du format numérique.
- Vérification du mois et du jour.
- Calcul et validation du checksum (modulo 97).
- Utilisation de numéros fictifs pour les tests.

Objectifs : logique conditionnelle, validation de données, calculs.

---

### Exercice 4 – Produit / Magasin
- Classe `Produit` avec gestion du stock et du prix.
- Classe `Magasin` contenant une collection de produits.
- Ajout de produits, affichage, recherche par nom.
- Achat de produit avec mise à jour du stock.
- Gestion explicite du cas où un produit n’est pas trouvé (`null`).

Objectifs : collections (`List`), encapsulation, retour de méthodes, gestion du `null`.

---

### Exercice 5 – Animaux (Héritage)
- Classe mère `Animal`.
- Classes filles `Chien`, `Chat`, `Oiseau`.
- Redéfinition de méthodes avec `virtual` et `override`.
- Démonstration du polymorphisme via une collection d’animaux.

Objectifs : héritage, polymorphisme, surcharge de méthodes.

---

### Exercice 6 – Gestion d’étudiants
- Classe `Etudiant` avec gestion d’une liste de notes.
- Calcul de la moyenne et détermination de la réussite.
- Classe `Classe` regroupant plusieurs étudiants.
- Calcul de la moyenne de classe, du nombre de réussis et du meilleur étudiant.

Objectifs : encapsulation, collections, collaboration entre classes.

---

## Organisation du projet
- Un seul projet C#.
- Un seul point d’entrée (`Program.cs`).
- Classes séparées dans des fichiers distincts et organisées par dossier.
- Aucun code exécuté en dehors de `Program.cs`.

---

## Remarques
- Le code respecte strictement les énoncés fournis.
- Les améliorations avancées (LINQ, exceptions, frameworks externes) sont volontairement limitées
  afin de rester dans le cadre pédagogique du cours.
- Les données utilisées pour les tests sont fictives et servent uniquement à illustrer la logique.

---

## Auteur
Travail réalisé dans un cadre pédagogique – exercices de programmation orientée objet en C#.
