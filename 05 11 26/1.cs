// JAN PAWLIK
using System;
using System.Linq;
namespace _1
{
    class Program
    {
        static void Main(string[] args)
        {
            // ZADANIE 4.0
            /*
            char[] tablica = new char[4];
            tablica[0] = 'k';
            tablica[1] = 'o';
            tablica[2] = 's';
            tablica[3] = 'z';

            for(int i = 0; i < 4; i++)
            {
                Console.Write(tablica[i]);
            }
            */

            //ZADANIE 4.1
            /*
            int[] tablica = new int[5];
            tablica[0] = 1;
            tablica[1] = 2;
            tablica[2] = 3;
            tablica[3] = 4;
            tablica[4] = 5;

            for (int i = 0; i < 5; i++)
            {
                Console.Write("Wartość tablicy[" + i + "] = ");
                Console.Write(tablica[i]);
                Console.WriteLine();
            }
            */

            //ZADANIE 4.2
            /*
            int[,] tablica = new int[2, 5];
            tablica[0, 0] = 0;
            tablica[0, 1] = 1;
            tablica[0, 2] = 2;
            tablica[0, 3] = 3;
            tablica[0, 4] = 4;
            tablica[1, 0] = 5;
            tablica[1, 1] = 6;
            tablica[1, 2] = 7;
            tablica[1, 3] = 8;
            tablica[1, 4] = 9;


            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.Write(tablica[i, j] + " ");
                }
                Console.WriteLine();
            }
            */

            //ZADANIE 4.3
            /*
            int[][] tablica = new int[4][];
            tablica[0] = new int[4] { 1, 2, 3, 4 };
            tablica[1] = new int[2] { 5, 6 };
            tablica[2] = new int[3] { 7, 8, 9 };
            tablica[3] = new int[1] { 10 };

            for(int i = 0; i < tablica.Length; i++) //NAUCZYĆ SIĘ !
            {
                for(int j = 0; j < tablica[i].Length; j++)
                {
                    Console.Write(tablica[i][j] + " ");
                }
                Console.WriteLine();
            }
            */

            //ZADANIE 4.4
            /*
            string[] tydzien = new string[7] {"Pn" , "Tue" , "Śr" , "Thu" , "Pt" , "Sat" , "Nd" };

            foreach(string dzien in tydzien)
            {
                Console.WriteLine(dzien);
            }
            */

            //ZADANIE 4.5
            /*
            int[] tablica = new int[10];
            Random r = new Random();
            for (int i = 0; i < tablica.Length; i++)
            {
                tablica[i] = r.Next(0, 100); 
            }
            
            int minimalna = tablica[0];
            for(int i = 0; i < tablica.Length; i++)
            {
                if(tablica[i] < minimalna)
                {
                    minimalna = tablica[i];
                }
            }

            foreach (int liczba in tablica)
            {
                Console.Write(liczba + " ");
            }
            Console.WriteLine("Minimalna wartość tablicy to " + minimalna);
            Console.WriteLine("Maksymalna wartość tablicy to " + tablica.Max()); //dodano bibliotekę (using System.Linq;)
            */

            //ZADANIE 4.6
            /*
            string[] baza_slow = new string[20]
            {
                "Komputer", "Klawiatura", "Telefon", "Samolot", "Rower",
                "Szkola", "Biblioteka", "Lodowka", "Okulary", "Gitara",
                "Kalendarz", "Poduszka", "Latarka", "Ksiezyc", "Wulkan",
                "Parasol", "Kanapka", "Zegar", "Zolw", "Tornado"
            };

            Random r = new Random();

            int indeks_szukanej = r.Next(0, baza_slow.Length);
            string haslo = baza_slow[indeks_szukanej];

            char[] hash = new char[haslo.Length];

            for (int i = 0; i < haslo.Length; i++)
            {
                hash[i] = '*';
            }

            while (true)
            {
                Console.WriteLine(hash);

                Console.Write("Podaj literę: ");
                char szukana_litera = Convert.ToChar(Console.ReadLine());

                for (int i = 0; i < haslo.Length; i++)
                {
                    if (haslo[i] == szukana_litera)
                    {
                        hash[i] = szukana_litera;
                    }
                }

                string aktualne_haslo = "";

                for (int i = 0; i < hash.Length; i++)
                {
                    aktualne_haslo += hash[i];
                }

                if (aktualne_haslo == haslo)
                {
                    break;
                }
            }
            Console.WriteLine()
            Console.WriteLine("WYGRAŁEŚ! HASŁO TO: " + haslo);
            */

            //ZADANIE 4.7
            /*
            int[] tablica = new int[6];

            Random r = new Random();

            for (int i = 0; i < tablica.Length; i++)
            {
                tablica[i] = r.Next(1, 49);
            }

            Console.WriteLine("Wylosowane liczby to : ");
            foreach(int liczba in tablica)
            {
                Console.Write(liczba + " ");
            }
            */

            //ZADANIE 4.8
            /*
            int[] tablica = new int[20];

            Random r = new Random();
            for (int i = 0; i < tablica.Length; i++)
            {
                tablica[i] = r.Next(0, 100);
            }
            Console.WriteLine("Wylosowane liczby to : ");
            foreach (int liczba in tablica)
            {
                Console.Write(liczba + " ");
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Wylosowane liczby, ale w kolejności odwróconej to : ");
            for (int i = tablica.Length - 1; i >= 0; i--)
            {
                Console.Write(tablica[i] + " ");
            }
            */

            //ZADANIE 4.9
            /*
            Poznań Główny - 05:43 
            Kościan - 06:05 
            Leszno - 06:22 
            Rawicz - 06:39 
            Żmigród - 06:49 
            Oborniki Śląskie - 07:02 
            Wrocław Mikołajów - 07:15 
            Wrocław Główny - 07:21 
            */
            /*
            string[,] halny = new string[2, 8];
            halny[0, 0] = "Poznań Główny";
            halny[1, 0] = "05:43";
            halny[0, 1] = "Kościan";
            halny[1, 1] = "06:05";
            halny[0, 2] = "Leszno";
            halny[1, 2] = "06:22";
            halny[0, 3] = "Rawicz";
            halny[1, 3] = "06:39";
            halny[0, 4] = "Żmigród";
            halny[1, 4] = "06:49";
            halny[0, 5] = "Oborniki Śląskie";
            halny[1, 5] = "07:02";
            halny[0, 6] = "Wrocław Mikołajów";
            halny[1, 6] = "07:15";
            halny[0, 7] = "Wrocław Główny";
            halny[1, 7] = "07:21";


            Console.WriteLine("ROZKŁAD JAZDY POCIĄGU IC 73150 HALNY (Poznań Gł -> Wrocław Gł)");
            Console.WriteLine();
            for(int j = 0; j < 8; j++)
            {
                for(int i = 0; i < 2; i++)
                {
                    if (i == 1)
                    {
                        Console.Write(" - " + halny[i, j] + "* ");
                    }
                    else
                    {
                        Console.Write(halny[i, j]);
                    }

                }
                Console.WriteLine();
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("* - godziny na pewno ulegną zmianie (opóźnienie)");
            */
        }
    }
}
