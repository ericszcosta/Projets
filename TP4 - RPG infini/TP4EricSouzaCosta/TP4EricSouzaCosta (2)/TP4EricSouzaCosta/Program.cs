using System;
using System.Data;
using System.Globalization;
using System.Text;

namespace Program
{
    internal class Prog
    {

        static string nom = "";
        static int age = 0;
        static char classe;
        static int PV = 0;
        static int PVMax = 0;
        static int force = 0;
        static int intelligence = 0;
        static double vitesse = 0;

        const int VIDE = -1;
        static int[] gSacADos = { VIDE, VIDE, VIDE, VIDE, VIDE };
        static double gForce = 15;
        static double gPoids = 0;
        static int gBourse = 20;
        static string[,] gListeEquipement =
        {
            { "NOM", "           COUT"," POIDS","   EFFET" },
            { "1. Epée", "       5", "   6.5", "    Attaque +3" },
            { "2. Potion", "     4", "   0.5", "    Points de vie +6" },
            { "3. Ration", "     2", "   4.2", "    Points de vie +5" },
            { "4. Bouclier", "   6", "   7.0", "    Dégâts -2" },
            { "5. Arc court", "  7", "   2.0", "    Initiative" },
            { "6. Torche", "     1", "   0.4", "    Annule pénalité de pénombre" },
            { "7. Cape", "       3", "   1.2", "    Esquive 25%" }
        };
        static int achat;


        static bool[,] donjonVisite = new bool[3, 3];
        static string[,] donjon = new string[3, 3]
        {
            { " .", "🏝️", "🗝 " },
            { "🧙", "🚪", "  " },
            { "🥷", "🦹", "👹" }
        };

        static int positionRangee = 0;
        static int positionColonne = 0;

        static bool possedeCle = false;

        static int pvEnnemi;
        static string typeEnnemi;

        const int EPEE = 1;
        const int POTION = 2;
        const int RATION = 3;
        const int BOUCLIER = 4;
        const int ARC_COURT = 5; 
        const int TORCHE = 6;
        const int CAPE = 7;

        static void Main(string[] args)
        {

            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            InitialiserPersonnage();
            Console.WriteLine("Voici un résumé de votre personnage");
            Console.WriteLine();
            Console.WriteLine("Votre nom : " + nom);
            Console.WriteLine("Votre âge : " + age);
            Console.WriteLine("Votre classe : " + classe);
            Console.WriteLine("Vos points de vie : " + PV);
            Console.WriteLine("Votre force : " + force);
            Console.WriteLine("Votre intelligence : " + intelligence);
            Console.WriteLine("Votre vitesse : " + vitesse.ToString("F1"));
            Console.ReadKey();
            Console.Clear();
            Boutique();
        }

        static void InitialiserPersonnage()
        {
            Console.Write("Quel est le nom de votre personnage : ");
            nom = Console.ReadLine();

            if (nom == "")
            {
                nom = "Anonyme";
            }

            Console.Write("Quel est l'âge de votre personnage : ");
            bool estUnNombreValide = int.TryParse(Console.ReadLine(), out age);

            if (age < 0 || estUnNombreValide == false)
            {
                age = 18;
            }
            Console.Write("Quel est la classe de votre personnage (G pour Guerrier, M pour Magicien, V pour voleur) : ");
            bool estUnNomValide = char.TryParse(Console.ReadLine(), out classe);
            classe = char.ToUpper(classe);

            if (estUnNomValide == false)
            {
                classe = 'G';
            }

            else
            {
                if (classe != 'G' && classe != 'M' && classe != 'V')
                {
                    classe = 'G';
                }
            }

            if (classe == 'G')
            {
                PV = 20;
                PVMax = 20;
                force = 15;
                intelligence = 5;
                vitesse = 2.0;
            }
            else if (classe == 'M')
            {
                PV = 12;
                PVMax = 12;
                force = 5;
                intelligence = 18;
                vitesse = 2.5;
            }
            else if (classe == 'V')
            {
                PV = 15;
                PVMax = 15;
                force = 10;
                intelligence = 10;
                vitesse = 3.5;
            }

            if (age <= 40) //modificateurs
            {
                intelligence = intelligence - 5;
                force = force - 5;
            }
            else if (age > 40)
            {
                intelligence = intelligence + 10;
                force = force + 10;
                PV = PV - 5;
                PVMax = PVMax - 5;
            }

        }

        static void Boutique()
        {
            while (true)
            {
                Console.WriteLine("+===========================================================+");
                Console.WriteLine("Choisir article à acheter.");
                Console.WriteLine("+===========================================================+");
                for (int i = 0; i < gListeEquipement.GetLength(0); ++i)
                {
                    for (int j = 0; j < gListeEquipement.GetLength(1); ++j)
                    {
                        Console.Write(gListeEquipement[i, j]);
                    }
                    Console.WriteLine();
                }
                Console.WriteLine("8. Accéder au donjon");
                Console.WriteLine();
                Console.WriteLine("Poids : " + gPoids.ToString("F1") + " / " + gForce);
                Console.WriteLine("Bourse : " + gBourse + " / 20");
                Console.Write("Votre choix : ");
                if (int.TryParse(Console.ReadLine(), out achat) == false)
                {
                    Console.WriteLine("Choix invalide.");
                    Console.WriteLine();
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                if (achat <= 7 && achat >= 1)
                {

                    AcheterArticle();

                }

                else if (achat == 8)
                {
                    Console.Clear();
                    break;
                }

                else
                {
                    Console.WriteLine("Choix invalide.");
                    Console.WriteLine();
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                Console.Clear();
            }
            Donjon();

        }

        static void AcheterArticle()
        {

            int prix = int.Parse(gListeEquipement[achat, 1].Trim());
            double poids = double.Parse(gListeEquipement[achat, 2].Trim(), CultureInfo.InvariantCulture);

            if (gBourse >= prix && poids <= gForce - gPoids)
            {
                for (int i = 0; i < gSacADos.Length; ++i)
                {
                    if (gSacADos[i] == VIDE)
                    {
                        gSacADos[i] = achat;

                        gPoids += poids;
                        gBourse -= prix;
                        Console.WriteLine("Article acheté");
                        Console.ReadKey();
                        return;
                    }
                }

                Console.WriteLine("Votre sac à dos est plein.");
                Console.ReadKey();
            }

            else
            {
                Console.WriteLine("Vous n'avez pas assez d'argent ou de capacité.");
                Console.ReadKey();
            }
        }

        static void Donjon()
        {

            while (true)
            {
                donjonVisite[positionRangee, positionColonne] = true;

                Console.WriteLine();
                Console.WriteLine("+===========================================================+");
                Console.WriteLine("Choississez votre destination dans le donjon.");
                Console.WriteLine("+===========================================================+");

                for (int i = 0; i < donjon.GetLength(0); ++i)
                {
                    for (int j = 0; j < donjon.GetLength(1); ++j)
                    {
                        if (i == positionRangee && j == positionColonne)
                        {
                            Console.BackgroundColor = ConsoleColor.White;
                            Console.Write("🧍‍" + " ");
                            Console.ResetColor();
                        }

                        else if (donjonVisite[i, j] == true)
                        {
                            Console.BackgroundColor = ConsoleColor.Green;
                            Console.Write(donjon[i, j] + " ");
                            Console.ResetColor();
                        }

                        else
                        {
                            Console.BackgroundColor = ConsoleColor.Red;
                            Console.Write(donjon[i, j] + " ");
                            Console.ResetColor();
                        }
                    }
                    Console.WriteLine();
                }

                Console.WriteLine("+-----------------------------------------------------------+");
                if (positionRangee > 0)
                {
                    Console.WriteLine("N : Une salle au nord");
                }

                if (positionRangee < donjon.GetLength(0) - 1)
                {
                    Console.WriteLine("S : Une salle au sud");
                }

                if (positionColonne > 0)
                {
                    Console.WriteLine("O : Une salle à l'ouest");
                }

                if (positionColonne < donjon.GetLength(1) - 1)
                {
                    Console.WriteLine("E : Une salle à l'est");
                }

                Console.WriteLine("B : Voir votre condition");
                Console.WriteLine("Q : Quitter");
                Console.WriteLine();


                Console.Write("Votre choix : ");
                if (char.TryParse(Console.ReadLine(), out char choix) == false)
                {
                    Console.WriteLine("Choix invalide.");
                    Console.WriteLine();
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                choix = char.ToUpper(choix);

                if (choix == 'Q')
                {
                    return;
                }

                if (choix == 'B')
                {
                    AfficherCondition();
                }

                else if (choix == 'N' && positionRangee > 0)
                {
                    positionRangee--;
                }

                else if (choix == 'S' && positionRangee < donjon.GetLength(0) - 1)
                {
                    positionRangee++;
                }

                else if (choix == 'O' && positionColonne > 0)
                {
                    positionColonne--;
                }

                else if (choix == 'E' && positionColonne < donjon.GetLength(1) - 1)
                {
                    positionColonne++;
                }
                else
                {
                    Console.WriteLine("Choix invalide.");
                    Console.WriteLine();
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                GererEvenements();

                Console.Clear();
            }

        }

        static void AfficherCondition()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("PV du joueur : " + PV + " / " + PVMax);
            Console.WriteLine();
            Console.WriteLine("|    SAC À DOS   |");
            Console.WriteLine();

            for (int i = 0; i < gSacADos.Length; i++)
            {
                if (gSacADos[i] == VIDE)
                {
                    Console.WriteLine("Slot " + (i + 1) + ": Vide");
                }
                else
                {
                    Console.WriteLine("Slot " + (i + 1) + ": " + (gListeEquipement[gSacADos[i], 0].Substring(3)));
                }
            }

            Console.ReadKey();
            Console.Clear();
            Donjon();
        }

        static void GererEvenements()
        {

            string evenement = donjon[positionRangee, positionColonne];

            switch (evenement)
            {
                case " .":
                    break;

                case "🏝️":
                    if (donjonVisite[positionRangee, positionColonne] == false)
                    {
                        Console.WriteLine("Vous avez trouvé un oasis ! +5 PV");
                        PV += 5;

                        if (PV > PVMax)
                        {
                            PV = PVMax;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Vous avez trouvé un oasis. Ce n'est pas votre première fois ici, alors vous ne gagnez plus de vie.");
                    }
                    Console.ReadKey();
                    break;

                case "🗝 ":
                    Console.WriteLine("Vous avez trouvé la clé !");
                    possedeCle = true;
                    Console.ReadKey();
                    break;

                case "🧙":
                    if (classe == 'M')
                    {
                        Console.WriteLine("Vous êtes magicien. L'ennemi vous laisse passer.");
                        Console.ReadKey();
                        break;
                    }
                    else
                    {
                        typeEnnemi = "magicien";
                        pvEnnemi = 5;
                        Combat();
                        break;
                    }

                case "🚪":
                    if (FinDePartie() == true)
                    {
                        Environment.Exit(0);
                    }
                    break;

                case "  ":
                    bool possedeTorche = RechercherEquipementDansSac(TORCHE);
                    if (possedeTorche == false)
                    {
                        Console.WriteLine("Il fait trop sombre ici. Outch ! Vous heurtez un mur et perdez 2 points de vie.");
                        PV -= 2;
                        Console.ReadKey();
                        VerifierPV();
                    }
                    else
                    {
                        Console.WriteLine("Cette salle est sombre. Vous utilisez votre torche pour voir.");
                        Console.ReadKey();
                    }
                    break;

                case "🥷":
                    if (classe == 'V')
                    {
                        Console.WriteLine("Vous êtes voleur. L'ennemi vous laisse passer.");
                        Console.ReadKey();
                        break;
                    }
                    else
                    {
                        typeEnnemi = "voleur";
                        pvEnnemi = 10;
                        Combat();
                        break;
                    }

                case "🦹":
                    if (classe == 'G')
                    {
                        Console.WriteLine("Vous êtes guerrier. L'ennemi vous laisse passer.");
                        Console.ReadKey();
                        break;
                    }
                    else
                    {
                        typeEnnemi = "guerrier";
                        pvEnnemi = 15;
                        Combat();
                        break;
                    }

                case "👹":
                    typeEnnemi = "démon";
                    pvEnnemi = 10;
                    Combat();
                    break;


                default:
                    break;

            }

        }

        static void MenuCombat()
        {
            Console.Clear();
            char choix;
            bool possedePotion = RechercherEquipementDansSac(POTION);
            bool possedeRation = RechercherEquipementDansSac(RATION);

            Console.WriteLine("PV du joueur : " + PV);
            if (pvEnnemi < 0)
            {
                pvEnnemi = 0;
            }
            Console.WriteLine("PV de l'ennemi : " + pvEnnemi);
            Console.WriteLine("");
            Console.WriteLine("Options de combat :");

            if (pvEnnemi > 0)
            {
                Console.WriteLine("A - Attaquer");
                Console.WriteLine("F - Fuir");
            }

            if (possedePotion == true)
            {
                Console.WriteLine("P - Utiliser une potion de vie");
            }

            if (possedeRation == true)
            {
                Console.WriteLine("R - Manger une ration");
            }

            if (pvEnnemi <= 0)
            {
                Console.WriteLine("Q - Quitter");
            }

            Console.Write("Votre choix : ");
            if (char.TryParse(Console.ReadLine(), out choix) == false)
            {
                Console.WriteLine("Choix invalide.");
                Console.WriteLine();
                Console.ReadKey();
                Console.Clear();
                MenuCombat();
                return;
            }

            choix = char.ToUpper(choix);
            Random jetDeDe = new Random();

            if (choix == 'A')
            {
                int degatsJoueur = jetDeDe.Next(1, 7);

                if (RechercherEquipementDansSac(EPEE) == true)
                {
                    degatsJoueur += 3;
                }

                int modifIntelligence = intelligence / 5;
                degatsJoueur += modifIntelligence;
                pvEnnemi -= degatsJoueur;
                Console.WriteLine("Vous avez rétiré " + degatsJoueur + " points de vie du " + typeEnnemi);
                Console.ReadKey();

            }

            else if (choix == 'F')
            {
                double valeurDeFuite = jetDeDe.Next(1, 7);

                if (RechercherEquipementDansSac(CAPE) == true)
                {
                    valeurDeFuite += (valeurDeFuite / 4);
                }

                valeurDeFuite *= vitesse;
                if (valeurDeFuite >= 12)
                {
                    pvEnnemi = 0;
                    VerifierFinCombat();
                }

                else
                {
                    Console.WriteLine("Votre fuite était un échec !");
                    Console.ReadKey();
                }
            }

            else if (choix == 'P')
            {
                if (possedePotion == true)
                {
                    PV += 6;
                    if (PV > PVMax)
                    {
                        PV = PVMax;
                    }
                    Console.WriteLine("Vous utilisez une potion de vie et regagnez 6 points de vie.");
                    RetirerEquipementDansSac(POTION);
                }
                else
                {
                    Console.WriteLine("Vous n'avez pas de potion de vie.");
                }
            }

            else if (choix == 'R')
            {
                if (possedeRation == true)
                {
                    PV += 5;
                    if (PV > PVMax)
                    {
                        PV = PVMax;
                    }
                    Console.WriteLine("Vous utilisez une ration et regagnez 5 points de vie.");
                    RetirerEquipementDansSac(RATION);
                }
                else
                {
                    Console.WriteLine("Vous n'avez pas de ration.");
                }
            }

            else if (choix == 'Q')
            {
                VerifierFinCombat();
            }

            else
            {
                Console.WriteLine("Choix invalide.");
                Console.ReadKey();
                MenuCombat();
            }

            if (pvEnnemi > 0)
            {
                int degats = jetDeDe.Next(1, 5);
                if (RechercherEquipementDansSac(BOUCLIER) == true)
                {
                    int defense = jetDeDe.Next(0, 3);
                    degats -= defense;
                }
                Console.WriteLine();
                if (degats <= 0)
                {
                    Console.WriteLine("Vous avez complètement bloqué l'attaque de l'ennemi !");
                    degats = 0;
                }
                else
                {
                    if (RechercherEquipementDansSac(BOUCLIER) == true)
                    {
                        Console.WriteLine("Votre bouclier a réduit les dégâts !");
                    }

                    Console.WriteLine("L'ennemi vous attaque ! Vous avez perdu " + degats + " PV.");
                }
                Console.ReadKey();
                PV -= degats;
                VerifierPV();
            }

            MenuCombat();

        }

        static void VerifierPV()
        {

            Console.Clear();
            char choix;

            if (PV <= 0)
            {
                Console.WriteLine("GAME OVER");
                Console.WriteLine("Voulez-vous réessayer ? (O/N)");
                if (char.TryParse(Console.ReadLine(), out choix) == false)
                {
                    Console.WriteLine("Choix invalide.");
                    Console.WriteLine();
                    Console.ReadKey();
                    Console.Clear();
                    VerifierPV();
                }

                choix = char.ToUpper(choix);

                if (choix == 'O')
                {
                    RecommencerJeu();
                }

                else if (choix == 'N')
                {
                    Environment.Exit(0);
                }

                else
                {
                    Console.WriteLine("Choix invalide.");
                    Console.WriteLine();
                    Console.ReadKey();
                    Console.Clear();
                    VerifierPV();
                }
            }
        }

        static void RecommencerJeu()
        {
            Console.Clear();


            const int VIDE = -1;
            for (int i = 0; i < gSacADos.Length; i++)
            {
                gSacADos[i] = VIDE;
            }
            gForce = 15;
            gPoids = 0;
            gBourse = 20;

            positionRangee = 0;
            positionColonne = 0;

            possedeCle = false;

            donjonVisite = new bool[3, 3];


            Main(new string[] {});
        }

        static bool RechercherEquipementDansSac(int equipementRecherche)
        {

            for (int i = 0; i < gSacADos.Length; ++i)
            {
                int indexEquipement = gSacADos[i];
                if (indexEquipement == equipementRecherche)
                {
                    return true;
                }
            }
            

            return false;
        }

        static void RetirerEquipementDansSac(int equipementARetirer)
        {

            for (int i = 0; i < gSacADos.Length; ++i)
            {
                if (gSacADos[i] == equipementARetirer)
                {
                    gSacADos[i] = VIDE;
                    break;
                }
            }

        }

        static void Combat()
        {
            Console.WriteLine("Début d'un combat contre un " + typeEnnemi + " avec " + pvEnnemi + " points de vie");
            Console.ReadKey();
            MenuCombat();
        }

        static void VerifierFinCombat()
        {
            if (pvEnnemi <= 0)
            {
                Console.WriteLine("Vous avez vaincu le " + typeEnnemi + " !");
                Console.ReadKey();
                Console.Clear();
                Donjon();
            }

            else
            {
                MenuCombat();
            }
        }

        static bool FinDePartie()
        {
            if (possedeCle == false)
            {
                Console.WriteLine();
                Console.WriteLine("La porte est verrouillée. Vous avez besoin de la clé.");
                Console.ReadKey();
                return false;
            }

            else
            {
                Console.WriteLine();
                Console.WriteLine("Victoire !");
                Console.ReadKey();
                return true;
            }
        }
    }
}


