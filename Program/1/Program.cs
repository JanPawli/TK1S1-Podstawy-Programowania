// JAN PAWLIK
using System;
using System.ComponentModel.Design;

namespace _1
{
    class Program
    {
        static void Main(string[] args)
        {
            //#1
            Console.WriteLine("________________________________________");
            Console.WriteLine("ZADANIE 1");
            Console.Write("Podaj liczbe bokow: ");

            int i_bokow = Convert.ToInt32(Console.ReadLine());

            if (i_bokow == 3)
            {
                Console.WriteLine("Podaj dlugosci 3 bokow:");
                int a = Convert.ToInt32(Console.ReadLine());
                int b = Convert.ToInt32(Console.ReadLine());
                int c = Convert.ToInt32(Console.ReadLine());

                if (a + b > c && a + c > b && b + c > a)
                {
                    if (a == b && b == c)
                    {
                        Console.WriteLine("To jest trojkat rownoboczny");
                    }
                    else if (a == b || b == c || a == c)
                    {
                        Console.WriteLine("To jest trojkat rownoramienny");
                    }
                    else
                    {
                        Console.WriteLine("To jest trojkat roznoboczny");
                    }
                }
                else
                {
                    Console.WriteLine("Z podanych bokow nie mozna zbudowac trojkata");
                }
            }
            else if (i_bokow == 4)
            {
                Console.WriteLine("Podaj dlugosci 4 bokow:");
                int a = Convert.ToInt32(Console.ReadLine());
                int b = Convert.ToInt32(Console.ReadLine());
                int c = Convert.ToInt32(Console.ReadLine());
                int d = Convert.ToInt32(Console.ReadLine());

                if (a > 0 && a == b && b == c && c == d)
                {
                    Console.WriteLine("To jest kwadrat");
                }
                else if (a > 0 && b > 0 && ((a == b && c == d) || (a == c && b == d) || (a == d && b == c)))
                {
                    Console.WriteLine("To jest prostokat");
                }
                else
                {
                    Console.WriteLine("To jest inny czworokat");
                }
            }
            else
            {
                Console.WriteLine("Niepoprawna liczba bokow");
            }

            //#2
            Console.WriteLine("________________________________________");
            Console.WriteLine("ZADANIE 2");
            Console.WriteLine("Podaj ciąg znaków (maks 100 znaków):");
            string ciag_znakow = Console.ReadLine();
            if (ciag_znakow.Length > 100)
            {
                Console.WriteLine("Ciąg znaków jest za długi");
            }
            else
            {
                Console.WriteLine("Ciąg znaków: " + ciag_znakow);
                Console.WriteLine("Długość ciągu znaków: " + ciag_znakow.Length);
            }
            
            if(ciag_znakow.Length < 20)
            {
                int dlugosc_czesci = ciag_znakow.Length / 3;
                Console.WriteLine("Ciąg znaków podzielony na 3 części: ");
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine(ciag_znakow.Substring(i * dlugosc_czesci, dlugosc_czesci));
                }
            }
            else if (ciag_znakow.Length < 50)
            {
                int dlugosc_czesci = ciag_znakow.Length / 5;
                Console.WriteLine("Ciąg znaków podzielony na 5 części: ");
                for (int i = 0; i < 5; i++)
                {
                    Console.WriteLine(ciag_znakow.Substring(i * dlugosc_czesci, dlugosc_czesci));
                }
            }
            else
            {
                int dlugosc_czesci = ciag_znakow.Length / 10;
                Console.WriteLine("Ciąg znaków podzielony na 10 części: ");
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine(ciag_znakow.Substring(i * dlugosc_czesci, dlugosc_czesci));
                }
            }

            //#3
            Console.WriteLine("________________________________________");
            Console.WriteLine("ZADANIE 3");
            Console.WriteLine("Podaj liczbe (max 7 cyfr):");
            string liczba7 = Console.ReadLine();
            if (liczba7.Length < 7){
                for (int i = (7 - liczba7.Length); i > 0; i--)
                {
                    liczba7 = liczba7 + "0";
                }
            }
            Console.WriteLine();
            Console.WriteLine("Liczba po dopelnieniu zerami: " + liczba7);
            Console.WriteLine("Liczba słownie: ");
            for(int i = 0; i < liczba7.Length; i++)
            {
                if (i != liczba7.Length - 1)
                {
                    switch (liczba7[i])
                    {
                        case '0':
                            Console.Write("zero-");
                            break;
                        case '1':
                            Console.Write("jeden-");
                            break;
                        case '2':
                            Console.Write("2-");
                            break;
                        case '3':
                            Console.Write("trzy-");
                            break;
                        case '4':
                            Console.Write("4-");
                            break;
                        case '5':
                            Console.Write("piec-");
                            break;
                        case '6':
                            Console.Write("6-");
                            break;
                        case '7':
                            Console.Write("siedem-");
                            break;
                        case '8':
                            Console.Write("8-");
                            break;
                        case '9':
                            Console.Write("dziewiec-");
                            break;
                    }
                }
                else
                {
                    switch (liczba7[i])
                    {
                        case '0':
                            Console.Write("zero");
                            break;
                        case '1':
                            Console.Write("jeden");
                            break;
                        case '2':
                            Console.Write("2");
                            break;
                        case '3':
                            Console.Write("trzy");
                            break;
                        case '4':
                            Console.Write("4");
                            break;
                        case '5':
                            Console.Write("piec");
                            break;
                        case '6':
                            Console.Write("6");
                            break;
                        case '7':
                            Console.Write("siedem");
                            break;
                        case '8':
                            Console.Write("8");
                            break;
                        case '9':
                            Console.Write("dziewiec");
                            break;
                    }
                }
            }

            //#4
            Console.WriteLine();
            Console.WriteLine("________________________________________");
            Console.WriteLine("ZADANIE 4");
            int[] tablica = new int[10];
            for(int i = 0; i < tablica.Length; i++)
            {
                Console.WriteLine("Podaj "+ (i + 1) + ". liczbe do tablicy: ");
                tablica[i] = Convert.ToInt32(Console.ReadLine());
            }

            int max = tablica[0];
            for (int i = 0; i < tablica.Length; i++)
            {
                if (tablica[i] > max)
                {
                    max = tablica[i];
                }
            }
            int min = tablica[0];
            for (int i = 0; i < tablica.Length; i++)
            {
                if (tablica[i] < min)
                {
                    min = tablica[i];
                }
            }
            int srednia = 0;
            for (int i = 0; i < tablica.Length; i++)
            {
                srednia += tablica[i];
            }
            srednia = srednia / tablica.Length;

            int[] podzielneprzez3 = new int[10];
            for(int i = 0; i < tablica.Length; i++)
            {
                if (tablica[i] % 3 == 0)
                {
                    podzielneprzez3[i] = tablica[i];
                }
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Najwieksza liczba w tablicy: " + max);
            Console.WriteLine("Najmocniejsza liczba w tablicy: " + min);
            Console.WriteLine("Srednia liczb w tablicy: " + srednia);
            Console.WriteLine("Liczby podzielne przez 3: ");
            foreach (int i in podzielneprzez3)
            {
                if (i != 0)
                {
                    Console.Write(i + ", ");
                }
            }

            //#5
            Console.WriteLine();
            Console.WriteLine("________________________________________");
            Console.WriteLine("ZADANIE 5");
            Console.WriteLine();
            Random rng = new Random();
            int[] tablica2 = new int[20];

            Console.WriteLine("Wylosowana tablica: ");
            for(int i = 0; i < tablica2.Length; i++)
            {
                tablica2[i] = rng.Next(1, 101);
                Console.Write(tablica2[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Liczby nieparzyste tablicy: ");
            for(int i = 0; i < tablica2.Length; i++)
            {
                if (i % 2 == 0)
                {
                    tablica2[i] = tablica2[i] - 1;
                }
                else
                {
                    Console.Write(tablica2[i] + ", ");
                }
            }
            //sprawdzamy które liczby są pierwsze
            Console.WriteLine();
            Console.WriteLine("Liczby pierwsze tablicy: ");
            for (int i = 0; i < tablica2.Length; i++)
            {
                int liczba1 = tablica2[i];
                int licznik = 0;
                for (int j = 1; j <= liczba1; j++)
                {
                    if (liczba1 % j == 0)
                    {
                        licznik++;
                    }
                }
                if (licznik == 2)
                {
                    Console.Write(liczba1 + ", ");
                }
            }

            int max2 = tablica2[0];
            for (int i = 0; i < tablica2.Length; i++)
            {
                if (tablica2[i] > max2)
                {
                    max2 = tablica2[i];
                }
            }
            int min2 = tablica2[0];
            for (int i = 0; i < tablica2.Length; i++)
            {
                if (tablica2[i] < min2)
                {
                    min2 = tablica2[i];
                }
            }
            Console.WriteLine();
            Console.WriteLine("Suma największej i najmniejszej liczby: " + (max2 + min2));

            Console.WriteLine("________________________________________\n\n\n\n\n");







        }
    }
}