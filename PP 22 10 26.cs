// JAN PAWLIK
using System;
namespace _1
{
    class Program
    {
        static void Main(string[] args)
        {
            //ZADANIE 3.1
            /*
            int x = 0;

            while (x < 10)
            {
                x = x + 1;
                Console.WriteLine("Teraz: " + x );
            }
            */

            //ZADANIE 3.2
            /*
            bool kobiece = false;
            string imie;

            while(kobiece == false)
            {
                Console.WriteLine("Imię: ");
                imie = Console.ReadLine();

                if (imie[imie.Length - 1] == 'a')
                {
                    Console.WriteLine("Imie " + imie + " jest żeńskim imieniem.");
                    kobiece = true;
                }
                else
                {
                    Console.WriteLine("Imie " + imie + " nie jest żeńskim imieniem, czyli jest męskie :D.");
                }
            }
            */

            //ZADANIE 3.3
            /*
            string poprawne = "tajne";
            string haslo;
            bool czypoprawne = false;

            while(czypoprawne == false)
            {
                Console.WriteLine("Podaj hasło: ");
                haslo = Console.ReadLine();

                if(haslo == poprawne)
                {
                    Console.WriteLine("Brawo! Hasło jest poprawne");
                    czypoprawne = true;
                }
                else
                {
                    Console.WriteLine("Podano błędne hasło!!!");
                    czypoprawne = false;
                }
            }
            */


            //ZADANIE 3.4
            /*
            string poprawne = "tajne";
            string haslo;

            do
            {
                Console.WriteLine("Podaj hasło: ");
                haslo = Console.ReadLine();
            }
            while (haslo != poprawne);
            
            Console.WriteLine("Brawo! Hasło jest poprawne");
            */

            //ZADANIE 3.5
            /*
            double a, b;
            double wynik;

            do
            {
                Console.WriteLine("Podaj liczbę a: ");
                a = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Podaj liczbę b: ");
                b = Convert.ToDouble(Console.ReadLine());

                wynik = a + b;
                Console.WriteLine("Suma wynosi " + wynik);

                wynik = a - b;
                Console.WriteLine("Różnica wynosi " + wynik);

                wynik = a * b;
                Console.WriteLine("Wynik mnożenia wynosi " + wynik);

                if (b != 0)
                {
                    wynik = a / b;
                    Console.WriteLine("Wynik dzielenia wynosi " + wynik);
                }
                else
                {
                    Console.WriteLine("Nie dziel przez 0!");
                }

                wynik = Math.Pow(a, b);
                Console.WriteLine("Potęga tych liczb wynosi " + wynik);

                for(double i = a - 1; i > 0; i--)
                {
                    wynik = wynik * i;
                }
                Console.WriteLine("Silnia liczby a (" + a + ") wynosi " + wynik);

            } while (a != 'k' || b != 'k');
            */

            //ZADANIE 3.6
            /*
            Console.WriteLine("Liczby od 10 do 1: ");
            for (int i = 10; i > 0; i--)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("Liczby od 0 do 9: ");
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(i);
            }
            */

            //ZADANIE 3.7
            /*
            int liczba;
            double wynik = 1;

            Console.WriteLine("Podaj liczbę z której chcesz policzyć silnię:");
            liczba = Convert.ToInt32(Console.ReadLine());

            for (double i = liczba; i > 0; i--)
            {
                wynik = wynik * i;
            }
            Console.WriteLine("Silnia liczby a (" + liczba + ") wynosi " + wynik);
            */

            //ZADANIE 3.8
            /*
            for(int i = 0; i < 10; i++)
            {
                for(int j = 0; j < 10; j++)
                {
                    double wynik = i * j;
                    Console.WriteLine(i + " * " + j + " = " + wynik);
                }
            }
            */


            //ZADANIE 3.9
            /*
            int a, b;
            Console.WriteLine("Podaj początek zakresu: ");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Podaj koniec zakresu: ");
            b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Liczby parzyste z zakresu od "+ a + " do " + b + ": ");
            if (a % 2 != 0)
            {
                a += 1;
            }
            for (int i = a; i < b; i += 2)
            {
                Console.WriteLine(i);
            }
            */


            //ZADANIE 3.3.1
            /*
            string tekst;
            int ilosc = 0;

            Console.WriteLine("Wpisz tekst w którym chcesz policzyć a:");
            tekst = Console.ReadLine();

            for (int i = 0; i < tekst.Length; i++)
            {
                if(tekst[i] == 'a')
                {
                    ilosc++;
                }
            }

            Console.WriteLine(ilosc);
            */

            //ZADANIE 3.3.2
            /*
            string tekst;
            string odwrocony = "";

            Console.WriteLine("Wpisz tekst który chcesz odwrócić: ");
            tekst = Console.ReadLine();

            Console.WriteLine("Odwrócony tekst: ");
            for (int i = tekst.Length - 1; i >= 0; i--)
            {
                odwrocony = odwrocony + tekst[i];
            }
            Console.WriteLine(odwrocony);
            */

            //ZADANIE 3.3.3
            /*
            int liczba;
            bool pierwsza = true;
            liczba = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Dzielniki to: ");
            for (int b = 2; b < liczba; b++)
            {
                if(liczba % b == 0)
                {
                    Console.WriteLine(liczba + "/" + b);
                    pierwsza = false;
                }
            }
            if (liczba == 1)
            {
                Console.WriteLine(liczba + "/" + liczba);
            }
            else
            {
                Console.WriteLine(liczba + "/" + "1 \n" + liczba + "/" + liczba);
            }


            if (pierwsza)
            {
                Console.WriteLine("Liczba " + liczba + " jest liczbą pierwszą.");
            }
            else
            {
                Console.WriteLine("Liczba " + liczba + " nie jest liczbą pierwszą.");
            }
            */

            //ZADANIE 3.3.4
            /*
            int wiersze, kolumny;

            Console.WriteLine("Podaj ilość wierszy:");
            wiersze = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Podaj ilość kolumn:");
            kolumny = Convert.ToInt32(Console.ReadLine());

            for(int i = 0; i < wiersze; i++)
            {
                for(int j = 0; j <kolumny; j++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }
            */

            //ZADANIE 3.3.5
            /*
            string haslo = "Haslo";
       

            string hash = "";
            char szukana;
            string znaleziona = "";
            bool wygrana = false;

            for (int i = 0; i < haslo.Length; i++)
            {
                znaleziona += "0";
                hash += "*";
            }

            Console.WriteLine(hash);

            do
            {
                Console.WriteLine("Wprowadź literę:");
                szukana = Convert.ToChar(Console.ReadLine());

                hash = "";

                for (int i = 0; i < haslo.Length; i++)
                {
                    if (haslo[i] == szukana)
                    {
                        znaleziona = znaleziona.Remove(i, 1);
                        znaleziona = znaleziona.Insert(i, "1");
                    }

                    if (znaleziona[i] == '1')
                    {
                        hash += haslo[i];
                    }
                    else
                    {
                        hash += "*";
                    }
                }

                Console.WriteLine(hash);

                if (hash == haslo)
                {
                    wygrana = true;
                }

            } while (wygrana == false);

            Console.WriteLine("BRAWO WYGRAŁEŚ!");

            */
            }
    }
}
