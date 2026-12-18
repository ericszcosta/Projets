using System;
using System.Data;
using System.Globalization;

namespace Program
{
    internal class Prog
    {

        static string gNomPersonnage = "";
        static int gForce = 15;
        static int gBourse = 20;

        const int INVALIDE = -1;
        const string DESC_INVALIDE = "INVALIDE";

        const int EQUIP_DESC = 0;
        const int EQUIP_PRIX = 1;
        const int EQUIP_POIDS = 2;
        const int EQUIP_EFFET = 3;

        static string[] gListeEquipement = {
                "Epée;5; 6.5 ;Attaque +3",
                "Potion de vie;4; 0.5;Points de vie +5",
                "Ration;2;4.2;Points de vie +4",
                "Bouclier en bois;6;7.0;Dégâts -2",
                "Arc court;7;2.0;Initiative",
                "Carquois;3;1.0;-",
                "Torche;1;0.4;Annule pénalité de pénombre",
                "Cape magique;3;1.2;Esquive 25%",
                "Anneau cabossé;2;0.1;Mana x 2"
            };

        const int VIDE = -1;
        const int SAC_PLEIN = -1;

        static int[] gSacADos = { VIDE, VIDE, VIDE, VIDE, VIDE };

        static void Main(string[] args)
        {

            InitialiserPersonnage();
            AcheterItem();
            Console.WriteLine("Sac à dos :");
            AfficherSacADos();

        }

        static void InitialiserPersonnage()
        {
            Console.Write("Quel est le nom de votre personnage ? ");
            gNomPersonnage = Console.ReadLine();
        }

        static void Tests()
        {
        }

        static int ObtenirPrixEquipement(int indexItem)
        {
            if (indexItem >= 0 && indexItem <= gListeEquipement.Length - 1)
            {
                string item = gListeEquipement[indexItem];
                string[] infos = item.Split(';');
                string prixTexte = infos[EQUIP_PRIX];
                int prix = int.Parse(prixTexte);
                return prix;
            }

            else
            {
                return INVALIDE;
            }
        }

        static double ObtenirPoidsEquipement(int indexItem)
        {
            if (indexItem >= 0 && indexItem <= gListeEquipement.Length - 1)
            {
                string item = gListeEquipement[indexItem];
                string[] infos = item.Split(';');
                string poidsTexte = infos[EQUIP_POIDS];
                double poids = double.Parse(poidsTexte.Trim(), CultureInfo.InvariantCulture);
                return poids;
            }

            else
            {
                return INVALIDE;
            }
        }

        static string ObtenirDescriptionEquipement(int indexItem)
        {
            if (indexItem >= 0 && indexItem <= gListeEquipement.Length - 1)
            {
                string item = gListeEquipement[indexItem];
                string[] infos = item.Split(';');
                string description = infos[EQUIP_DESC];
                return description;
            }

            else
            {
                return DESC_INVALIDE;
            }
        }

        static string ObtenirEffetEquipement(int indexItem)
        {
            if (indexItem >= 0 && indexItem <= gListeEquipement.Length - 1)
            {
                string item = gListeEquipement[indexItem];
                string[] infos = item.Split(';');
                string effet = infos[EQUIP_EFFET];
                return effet;
            }

            else
            {
                return DESC_INVALIDE;
            }

        }

        static void AfficherSacADos()
        {
            bool sacVide = true;

            Console.WriteLine();

            for (int i = 0; i < gSacADos.Length; i++)
            {
                if (gSacADos[i] != VIDE)
                {
                    Console.WriteLine("- " + ObtenirDescriptionEquipement(gSacADos[i]));
                    sacVide = false;
                }
            }

            if (sacVide == true)
            {
                Console.WriteLine();
                Console.WriteLine("Aucun item.");
            }

        }

        static int TrouverUnEspaceLibre()
        {
            for (int i = 0; i < gSacADos.Length; i++)
            {
                if (gSacADos[i] == VIDE)
                {
                    int espaceLibre = i;
                    return espaceLibre;
                }
            }

            return SAC_PLEIN;

        }

        static double CalculerPoidsSac()
        {

            double poidsTotal = 0;

            for (int i = 0; i < gSacADos.Length; i++)
            {
                if (gSacADos[i] != VIDE)
                {
                    double poidsCase = ObtenirPoidsEquipement(gSacADos[i]);
                    poidsTotal += poidsCase;
                }
            }

            return poidsTotal;
        }

        static bool AjouterItemSac(int indexItem)
        {

            int caseVide = TrouverUnEspaceLibre();

            if (caseVide == SAC_PLEIN)
            {
                Console.WriteLine("Sac plein !");
                return false;
            }

            double poidsApproprie = CalculerPoidsSac();

            if (poidsApproprie + ObtenirPoidsEquipement(indexItem) > gForce)
            {
                Console.WriteLine("Trop lourd !");
                return false;
            }

            if (ObtenirPrixEquipement(indexItem) > gBourse)
            {
                Console.WriteLine("Pas assez d'argent !");
                return false;
            }

            gSacADos[caseVide] = indexItem;
            Console.WriteLine("Item ajouté !");

            gBourse -= ObtenirPrixEquipement(indexItem);

            return true;
        }

        static void AcheterItem()
        {
            int choix;
            Console.WriteLine("==============================================");
            Console.WriteLine("Bonjour, " + gNomPersonnage);
            Console.WriteLine("Choisissez un item parmi la liste suivante:");
            Console.WriteLine("==============================================");

            for (int i = 0; i < gListeEquipement.Length; i++)
            {
                Console.WriteLine($"{i + 1}. " + $"{ObtenirDescriptionEquipement(i),-20}" +
                    $"{ObtenirPrixEquipement(i),4} po" +
                    $"{ObtenirPoidsEquipement(i),4} kg " +
                    $"{ObtenirEffetEquipement(i),-8}");
            }

            Console.WriteLine("10. Quitter");
            Console.WriteLine();

            Console.WriteLine("Bourse : " + gBourse);
            Console.WriteLine("Poids du sac : " + CalculerPoidsSac() + " kg / " + gForce + " kg");

            Console.Write("Choix : ");
            if (int.TryParse(Console.ReadLine(), out choix) == false)
            {
                Console.WriteLine("Choix invalide");
                AcheterItem();
            }

            if (choix == 10)
            {
                return;
            }

            else if (choix > 0 && choix < 10)
            {
                AjouterItemSac(choix - 1);
                AcheterItem();
            }

            else
            {
                Console.WriteLine("Choix hors liste");
                AcheterItem();
            }
        }
    }
}