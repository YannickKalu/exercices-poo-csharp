using System;

public class ValidateurNRN
{
    public static bool Valider(string nrn)
    {
        // 1. Longueur
        if (nrn == null || nrn.Length != 11)
        {
            Console.WriteLine("NRN invalide : longueur incorrecte.");
            return false;
        }

        // 2. Tous les caractères doivent être des chiffres
        foreach (char c in nrn)
        {
            if (!char.IsDigit(c))
            {
                Console.WriteLine("NRN invalide : caractères non numériques.");
                return false;
            }
        }

        // 3. Mois et jour
        int mois = int.Parse(nrn.Substring(2, 2));
        int jour = int.Parse(nrn.Substring(4, 2));

        if (mois < 1 || mois > 12)
        {
            Console.WriteLine("NRN invalide : mois incorrect.");
            return false;
        }

        if (jour < 1 || jour > 31)
        {
            Console.WriteLine("NRN invalide : jour incorrect.");
            return false;
        }

        // 4. Checksum
        long baseNumero = long.Parse(nrn.Substring(0, 9));
        int checksumCalcule = 97 - (int)(baseNumero % 97);
        int checksumFourni = int.Parse(nrn.Substring(9, 2));

        if (checksumCalcule != checksumFourni)
        {
            Console.WriteLine("NRN invalide : checksum incorrect.");
            return false;
        }

        Console.WriteLine("NRN valide.");
        return true;
    }
}