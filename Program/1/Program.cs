// JAN PAWLIK
using System;

namespace _1
{
    class Program
    {
        static void Main(string[] args)
        {
            /* Zadanie 7_6 - dodatkowe (treść zadania)
                Napisz program zawierający dwuwymiarową tablicę o wymiarach 10x10 wypełnioną liczbami losowymi z zakresu od 1 do 200 (każdy wiersz tablicy to osobne losowanie). 
                Program powinien wyświetlić zawartość całej tablicy a następnie znaleźć liczby występujące w tablicy tylko jeden raz. Dla każdej liczby należy wypisać to ile razy 
                wystąpi oraz indeks miejsca w którym występuje w tablicy Następnie program ma znaleźć wiersz o największej i najmniejszej liczbie elementów oraz wskazać wiersz którego 
                średnia jest najbliższa średniej całej tablicy,
            */
            //ZADANIE 6
            Random rand = new Random();
            int[,] tab = new int[10, 10];

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    tab[i, j] = rand.Next(1, 201);
                }
            }

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    Console.Write(tab[i, j] + "\t");
                }
                Console.WriteLine();
            }

            Console.WriteLine("-------------------------------------------------------------");
            int min = tab[0, 0];
            foreach (int i in tab)
            {
                if (i < min)
                {
                    min = i;
                }
            }
            Console.WriteLine("Najmniejsza liczba w tablicy: " + min);

            Console.WriteLine("-------------------------------------------------------------");
            int max = tab[0, 0];
            foreach (int i in tab)
            {
                if (i > max)
                {
                    max = i;
                }
            }
            Console.WriteLine("Największa liczba w tablicy: " + max);

            Console.WriteLine("-------------------------------------------------------------");
            int[] ile = new int[201];
            int[,] indeks = new int[201, 2];
            int suma = 0;

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    int liczba = tab[i, j];
                    ile[liczba]++;
                    suma += liczba;

                    if (ile[liczba] == 1)
                    {
                        indeks[liczba, 0] = i;
                        indeks[liczba, 1] = j;
                    }
                }
            }

            
            Console.WriteLine("Liczby występujące tylko jeden raz:");
            for (int liczba = 1; liczba < 201; liczba++)
            {
                if (ile[liczba] == 1)
                {
                    Console.WriteLine($"Liczba {liczba}: wystąpienia = 1, indeks = " +
                        $"[{indeks[liczba, 0]}, {indeks[liczba, 1]}]");
                }
            }

            Console.WriteLine("-------------------------------------------------------------");
            double srednia = (double)suma / (10 * 10);
            int minRozne = int.MaxValue;
            int maxRozne = int.MinValue;
            int wierszMin = 0;
            int wierszMax = 0;
            double minRoznica = double.MaxValue;
            int wierszSrednia = 0;

            for (int i = 0; i < 10; i++)
            {
                bool[] jest = new bool[201];
                int rozne = 0;
                int sumaW = 0;

                for (int j = 0; j < 10; j++)
                {
                    int liczba = tab[i, j];
                    sumaW += liczba;

                    if (!jest[liczba])
                    {
                        jest[liczba] = true;
                        rozne++;
                    }
                }

                if (rozne < minRozne)
                {
                    minRozne = rozne;
                    wierszMin = i;
                }

                if (rozne > maxRozne)
                {
                    maxRozne = rozne;
                    wierszMax = i;
                }

                double srW = (double)sumaW / 10;
                double roznica = Math.Abs(srW - srednia);

                if (roznica < minRoznica)
                {
                    minRoznica = roznica;
                    wierszSrednia = i;
                }
            }
            
            Console.WriteLine($"Wiersz z najmniejszą liczbą różnych elementów: {wierszMin} " + $"({minRozne})");
            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine($"Wiersz z największą liczbą różnych elementów: {wierszMax} " + $"({maxRozne})");
            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine($"Średnia całej tablicy: {srednia:F2}");
            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine($"Wiersz ze średnią najbliższą średniej całej tablicy: {wierszSrednia}");
            Console.WriteLine("-------------------------------------------------------------");

        }
    }
}