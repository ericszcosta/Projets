using System;
using System.Data;
using System.IO;
using System.Text;

namespace Program
{
    internal class Prog
    {

        static string[,] donjon = ChargerDonjonCSV();

        static bool[,] donjonVisite = new bool[3, 3];
        static int positionRangee = 0;
        static int positionColonne = 0;
        static bool possedeCle = false;

        

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            MenuNavigation();

        }
        
        static void AfficherDonjon()
        {

            for (int i = 0; i < donjon.GetLength(0); ++i)
            {
                for (int j = 0; j < donjon.GetLength(1); ++j)
                {
                    if(i == positionRangee && j == positionColonne)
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
        }

        static void AfficherOptionsDeplacement()
        {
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
        }

        static void MenuNavigation()
        {
            donjonVisite[positionRangee, positionColonne] = true;

            Console.WriteLine("+===========================================================+");
            Console.WriteLine("Choississez votre destination dans le donjon.");
            Console.WriteLine("+===========================================================+");

            while (true)
            {

                Console.WriteLine();
                AfficherDonjon();
                if (FinDePartie() == true)
                {
                    return;
                }
                AfficherOptionsDeplacement();


                Console.WriteLine("Q : Quitter");
                Console.WriteLine();
                Console.Write("Votre choix : ");
                if (char.TryParse(Console.ReadLine(), out char choix) == false)
                {
                    Console.WriteLine("Choix invalide.");
                    Console.WriteLine();
                    continue;
                }

                choix = char.ToUpper(choix);
                
                if (choix == 'Q')
                {
                    return;
                }

                else
                {
                    DeplacerJoueur(choix);
                }
            }
        }

        static void DeplacerJoueur(char choix)
        {
            if (choix == 'N' && positionRangee > 0)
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
            }

            donjonVisite[positionRangee, positionColonne] = true;

            if (positionRangee == 1 && positionColonne == 2)
            {
                possedeCle = true;
            }

        }

        static bool FinDePartie()
        {
            
            if (positionRangee != 2 || positionColonne != 0)
            {
                return false;
            }

                if (possedeCle == false)
                {
                    Console.WriteLine();
                    Console.WriteLine("La porte est verrouillée. Vous avez besoin de la clé.");
                    Console.WriteLine();
                    return false;
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("Victoire !");
                    Console.WriteLine();
                    return true;
                }
        }

        static string[,] ChargerDonjonCSV()
        {

            string chemin = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "donjon.csv");
            List<string> lignes = new List<string>();

            StreamReader reader = new StreamReader(chemin);

            string ligne;
            while (!reader.EndOfStream)
            {
                ligne = reader.ReadLine();
                lignes.Add(ligne);
            }

            int nbLignes = lignes.Count;
            int nbColonnes = lignes[0].Split(';').Length;

            string[,] donjon = new string[nbLignes, nbColonnes];

            for (int i = 0; i < nbLignes; i++)
            {
                string[] cases = lignes[i].Split(';');
                for (int j = 0; j < nbColonnes; j++)
                {
                    donjon[i, j] = cases[j];
                }
            }

            reader.Close();
            return donjon;
        }
    }
}
