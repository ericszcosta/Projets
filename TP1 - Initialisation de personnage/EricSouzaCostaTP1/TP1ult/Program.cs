       using System;
using System.Data;


namespace Prog
{
    internal class Program
    {

        static string nom;
        static int age;
        static char classe;
        static int PV;
        static int force;
        static int intelligence;
        static double vitesse;

        static void Main(string[] args)
        {

            Console.WriteLine("Construisons votre personnage !");
            Console.WriteLine();

            nom = LireNom();
            age = LireAge();
            classe = LireClasse();
            InitialiserStats(); 
            vitesse = ObtenirVitesseParClasse(classe);

            Console.WriteLine();

            AfficherPersonnage(nom, age, classe, PV, force, intelligence, vitesse);

        }

        static string LireNom()
        {
            Console.Write("Quel est le nom de votre personnage : ");
            nom = Console.ReadLine();

            if (nom == "") //si aucun nom n'est mis
            {
                nom = "Anonyme";
                return nom;
            }

            else
            {
                return nom;
            }
            
        }

        static int LireAge()
        {
            Console.Write("Quel est l'âge de votre personnage : ");
            bool estUnNombreValide = int.TryParse(Console.ReadLine(), out age);

            if (age < 0 || estUnNombreValide == false) //si l'age mise est invalide
            {
                age = 18;
                return age;
            }

            else
            {
                return age;
            }

        }

        static char LireClasse()
        {
            Console.Write("Quel est la classe de votre personnage (G pour Guerrier, M pour Magicien, V pour voleur) : ");
            bool estUnNombreValide = char.TryParse(Console.ReadLine(), out classe); //s'il y a plus qu'une lettre, ça ne va pas parse.
            classe = char.ToUpper(classe); //convertir les lettres minuscules en majuscule

            if (estUnNombreValide = false)
            {
                classe = 'G';
                return classe;
            }

            else
            {
                if (classe == 'G')
                {
                    return classe;
                }
                else if (classe == 'M')
                {
                    return classe;
                }
                else if (classe == 'V')
                {
                    return classe;
                }
                else //si la lettre est invalide
                {
                    classe = 'G';
                    return classe;
                }
            }

        }

        static void InitialiserStats()
        {
            if (classe == 'G')
            {
                PV = 20;
                force = 15;
                intelligence = 5;
            }
            else if (classe == 'M')
            {
                PV = 12;
                force = 5;
                intelligence = 18;
            }
            else if (classe == 'V')
            {
                PV = 15;
                force = 10;
                intelligence = 10;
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
                PV = PV - 10;
            }
            
        }

        static double ObtenirVitesseParClasse(char classe)
        {
            if (classe == 'G')
            {
                vitesse = 2.0;
            }
            else if (classe == 'M')
            {
                vitesse = 2.5;
            }
            else if (classe == 'V')
            {
                vitesse = 3.5;
            }

            return vitesse;
        }

        static void AfficherPersonnage(string nom, int age, char classe, int PV, int force, int intelligence, double vitesse)
        {
            Console.WriteLine("Voici un résumé de votre personnage");
            Console.WriteLine();
            Console.WriteLine("Votre nom : " + nom);
            Console.WriteLine("Votre âge : " + age);
            Console.WriteLine("Votre classe : " + classe);
            Console.WriteLine("Vos points de vie : " + PV);
            Console.WriteLine("Votre force : " + force);
            Console.WriteLine("Votre intelligence : " + intelligence);
            Console.WriteLine("Votre vitesse : " + vitesse.ToString("F1"));
        }
    }
}