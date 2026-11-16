// JAN PAWLIK
using System;

namespace _1
{
    class Program
    {
        static void Main(string[] args)
        {
            //ZADANIE 5.1
            /*  Napisz program, który wypełni tablicę 10 wylosowanymi liczbami [1,37]:
                    1) wyświetli wszystkie wylosowane elementy tablicy
                    2) poprosi użytkownika o zaakceptowanie wylosowanych wartości, a w przypadku odmowy''powtórzy losowanie
                    3) wyświetli elementy tablicy w odwrotnej kolejności do wylosowanej
                    4) wyświetli elementy tablicy posortowane od najmniejszej do największej
                    5) wyświetli sumę elementów tablicy
                    6) wyświetli najmniejszą wylosowaną wartość – el.tablicy
                    7) wyświetli największą wylosowaną wartość – el.tablicy
                    8) wyświetli tylko parzyste elementy tablicy
            */

            Random r = new Random();
            int[] tab = new int[10];
            char akceptacja;

            do
            {
                for (int i = 0; i < tab.Length; i++)
                {
                    tab[i] = r.Next(1, 38);
                }

                Console.WriteLine("1) Wylosowane elementy tablicy:");
                foreach (int x in tab)
                {
                    Console.Write(x + " ");
                }
                Console.WriteLine();

                Console.WriteLine("2) Czy akceptujesz wylosowane wartości? (t/n):");
                akceptacja = Console.ReadKey().KeyChar;
                Console.WriteLine();
            } while (akceptacja != 't' && akceptacja != 'T');

            // 3) wyświetli elementy tablicy w odwrotnej kolejności do wylosowanej
            Console.WriteLine("\n3) Elementy w odwrotnej kolejności:");
            for (int i = tab.Length - 1; i >= 0; i--)
            {
                Console.Write(tab[i] + " ");
            }
            Console.WriteLine();

            // 4) wyświetli elementy tablicy posortowane od najmniejszej do największej
            int[] tabKopia = (int[])tab.Clone();
            Array.Sort(tabKopia);
            Console.WriteLine("4) Elementy posortowane rosnąco:");
            foreach (int x in tabKopia)
            {
                Console.Write(x + " ");
            }
            Console.WriteLine();

            // 5) wyświetli sumę elementów tablicy
            int suma = 0;
            foreach (int x in tab)
            {
                suma += x;
            }
            Console.WriteLine("5) Suma elementów: " + suma);

            // 6) wyświetli najmniejszą wylosowaną wartość
            int min = tab[0];
            foreach (int x in tab)
            {
                if (x < min) min = x;
            }
            Console.WriteLine("6) Najmniejsza wartość: " + min);

            // 7) wyświetli największą wylosowaną wartość
            int max = tab[0];
            foreach (int x in tab)
            {
                if (x > max) max = x;
            }
            Console.WriteLine("7) Największa wartość: " + max);

            // 8) wyświetli tylko parzyste elementy tablicy
            Console.WriteLine("Parzyste elementy tablicy:");
            foreach (int x in tab)
            {
                if (x % 2 == 0)
                {
                    Console.Write(x + " ");
                }
            }
            Console.WriteLine();
        }
    }
}