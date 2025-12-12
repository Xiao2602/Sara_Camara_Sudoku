using System;

class Program
{
    // le tableau de la grille de Sudoku 
    static int[,] grille =
    {
        {1,5,0,0,0,0,0,9,7},
        {0,0,0,6,0,0,0,0,0},
        {3,0,0,0,0,0,2,0,0},
        {0,0,0,0,8,0,0,0,6},
        {0,0,7,0,0,0,5,0,0},
        {0,4,0,0,3,0,0,0,0},
        {6,0,2,0,0,0,0,0,3},
        {0,0,0,0,0,9,0,0,0},
        {9,8,0,0,0,0,0,6,1}
    };

    static void Main()
    {
        while (true)
        {
            // Interface utilisateur 

            Console.Clear();
            Console.WriteLine("Jeu du Sudoku");
            Afficher();

            // Ici demande à l'utilisateur la ligne, la colonne et le nombre à entrer, convertis l'entrée en Int et la stocke dans des variables 

            Console.WriteLine("Tapez un chiffre pour la Ligne,un chiffre pour la colonne et un chiffre à entrer (1-9) et 0 pour quitter");
            int l = int.Parse(Console.ReadLine());
            if (l == 0) break;
             int c = int.Parse(Console.ReadLine());
            if (c==0) break;
            int n = int.Parse(Console.ReadLine());
            
            if (n==0) break;
            
            
            if (n==0) break;
        // soustrait 1 à la ligne et à la colonne pour correspondre aux index du tableau (0-8)
            l--; c--;
        // Place le nombre vers la case voulue si c'est valide
            if (EstValide(l, c, n))
                
                grille[l, c] = n;
            else
            {
                Console.WriteLine("Incorrecte");
                // Attend que l'utilisateur appuie sur une touche avant de continuer
                Console.ReadKey();
            }
        // Vérifie si la grille est complète
            if (Termine())
            {
                Console.Clear();
                Afficher();
                Console.WriteLine("Vous avez gagné");
                break;
            }
        }
    }

    static void Afficher()
    // Pour Afficher la grille de Sudoku
    {
        for (int i = 0; i < 9; i++)
        {   
            // placer des lignes pour separer les petis carrés
            if (i % 3 == 0)
                Console.WriteLine("---------------------");

            for (int j = 0; j < 9; j++)
            {
                if (j % 3 == 0) Console.Write("| ");

                if (grille[i, j] == 0)
                    Console.Write("_ ");
                else
                    Console.Write(grille[i, j] + " ");
            }
            // Pour fermer la ligne 
            Console.WriteLine("|");
        }
        Console.WriteLine("---------------------");
    }

    static bool EstValide(int l, int c, int n)
    // Pour vérifier si le nombre n peut être placé à la position voulue
    {
        //vérifie que le nombre soit entre 1 et 9
        if (n < 1 || n > 9) return false;
        //vérifie que la case soit vide
        if (grille[l, c] != 0) return false;

        for (int i = 0; i < 9; i++)
        {
            // vérifie si le chiffre entré est dans la ligne ou la colonne
            if (grille[l, i] == n) return false;
            if (grille[i, c] == n) return false;
        }
      // pour savoir si le chiffre entré est dans le petit carré 3x3   
        int x = (l / 3) * 3;
        int y = (c / 3) * 3;
        // cette boucle verifie le carré correspondant (ou parcourt)
        for (int i = x; i < x + 3; i++)
            for (int j = y; j < y + 3; j++)
                if (grille[i, j] == n)
                    return false;

        return true;
    }

    static bool Termine()
    // Pour vérifier si la grille est complète, le jeu est fini 
    {
        for (int i = 0; i < 9; i++)
            for (int j = 0; j < 9; j++)
                if (grille[i, j] == 0)
                    return false;

        return true;
    }
}