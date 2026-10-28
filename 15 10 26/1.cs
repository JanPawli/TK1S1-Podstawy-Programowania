// JAN PAWLIK
using System;
namespace _1
{
    class Program
    {
        private static readonly object DataTime;

        static void Main(string[] args)
        {
            // ZADANIE 1.
            /*
            Console.WriteLine("Zrobił Wilk elektrownię, lecz by prąd uzyskać");
            Console.WriteLine("Spalał w niej cały węgiel z kopalni od liska.");
            Console.WriteLine("Kopalnia z elektrowni cały prąd zżerała,");
            Console.WriteLine("Stąd brak światła i węgla. Ale system działa!");
            Console.WriteLine();
            Console.WriteLine("Andrzej Waligórski");
            Console.ReadLine();
            */


            // ZADANIE 2.
            /*
            Console.WriteLine("\"Pan Tadeusz\"");
            Console.WriteLine("\n");
            Console.WriteLine("Czesc\nTadeusz");
            */


            // ZADANIE 3.
            /*
            string imie, nazwisko;
            Console.WriteLine("Miło cię widzieć, jak masz na imię ?");
            imie = Console.ReadLine();
            Console.WriteLine("Miło mi " + imie + ". A jak masz na nazwisko ?");
            nazwisko = Console.ReadLine();
            Console.WriteLine("Przyjąłem " + imie + " " + nazwisko);
            */


            //ZADANIE 4.
            /*
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.SetWindowSize(70, 40);
            Console.Clear();
            Console.WriteLine("DZIŚ JEST CZWARTEK");
            Console.ReadLine();
            Console.BackgroundColor = ConsoleColor.Red;
            Console.Clear();
            */


            //ZADANIE 5.
            /*
            string liczba1, liczba2;
            liczba1 = Console.ReadLine();
            liczba2 = Console.ReadLine();
            double wynik = double.Parse(liczba1) + double.Parse(liczba2);
            Console.WriteLine("Wynik to: " + wynik);
            */


            //ZADANIE 6.
            /*
            string produkt;
            decimal cena, podatek;

            Console.Write("Podaj produkt: ");
            produkt = Console.ReadLine();

            Console.Write("Podaj cenę: ");
            cena = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Podaj wartość podatku: ");
            podatek = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Produkt: {0} Cena: {1:C} Podatek: {2:F2} %", produkt, cena, podatek);
            */

            //ZADANIE 7.
            /*
            int x, y, z;
            decimal wynik;

            Console.WriteLine("Podaj x: ");
            x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Podaj y: ");
            y = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Podaj z: ");
            z = Convert.ToInt32(Console.ReadLine());

            wynik = (4 * x - y) / (3 *(z ^ 2 + 1));
            Console.WriteLine("Wynik działania to: {0:F2}", wynik);
            */

            //ZADANIE 8.
            /*
            double a, b, wynik;

            Console.WriteLine("Podaj a: ");
            a = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Podaj b: ");
            b = Convert.ToDouble(Console.ReadLine());

            wynik = a + b;
            Console.WriteLine("Wynik a + b = " + wynik);
            wynik = a - b;
            Console.WriteLine("Wynik a - b = " + wynik);
            wynik = a * b;
            Console.WriteLine("Wynik a * b = " + wynik);
            wynik = a / b;
            Console.WriteLine("Wynik a / b = " + wynik);
            wynik = a % b;
            Console.WriteLine("Wynik a % b = " + wynik);
            */


            //ZADANIE DODATKOWE 1.
            //Napisz program obliczający pole i obwód koła o zadanym promieniu.
            /*
            double r;
            Console.WriteLine("Podaj promień koła: ");
            r = Convert.ToDouble(Console.ReadLine());
       
            double pole = r * r;
            double obwod = 2 * r;
            Console.OutputEncoding = System.Text.Encoding.UTF8; //linijka z kodem znaków dodana aby znaczek "pi" się wyświetlał.
            Console.WriteLine("Pole koła wynosi : " + pole + "π");
            Console.WriteLine("Obwód koła wynosi : " + obwod + "π");
            */


            //ZADANIE DODATKOWE 2.
            //Napisz program obliczający cenę brutto oraz podatek vat od podanej ceny netto. Wynik przedstaw odpowiednio sformatowany
            /*
            decimal netto, brutto, podatek;
            Console.WriteLine("Podaj cenę netto: ");
            netto = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Podaj wartość procentową VAT: ");
            podatek = Convert.ToDecimal(Console.ReadLine());

            brutto = netto + ((podatek / 100) * netto);
            Console.WriteLine("Cena brutto z ceny netto {0:C} przy VAT ({1:F2}%) wynosi: {2:C}", netto, podatek, brutto);
            */


            //--------------------CZĘŚĆ DRUGA ZAJĘĆ--------------------

            //ZADANIE 2.1
            /*
            Jeżeli liczba byłaby mniejsza bądź równa 0 wyświetliło by się 2, 3. Natomiast liczba jest stałą z wartością 0 dlatego widzimy 1.
            */

            //ZADANIE 2.2
            /*
            int wiek;
            Console.WriteLine("Wprowadź wiek osoby: ");
            wiek = Convert.ToInt32(Console.ReadLine());

            if (wiek >= 18)
                Console.WriteLine("Osoba jest osobą pełnoletnią.");
            else
                Console.WriteLine("Osoba nie jest pełnoletnia.");
            */

            //ZADANIE 2.3
            /*
            Console.WriteLine("Wprowadź liczbę którą chcesz zweryfikować :");
            double liczba;
            liczba = Convert.ToDouble(Console.ReadLine());

            if (liczba < 10)
                if (liczba > 0)
                    if (liczba % 2 == 0)
                        Console.WriteLine("Liczba (" + liczba + ") jest mniejsza niż 10 i większa niż 0 oraz jest podzielna przez 2");
            
            */


            //ZADANIE 2.4
            /*
            string imie;
            double godzina;

            Console.WriteLine("Jak masz na imię ?");
            imie = Console.ReadLine();

            if (imie[imie.Length - 1] == 'a' && DateTime.Now.Hour >= 18)
                Console.WriteLine("Dobry wieczór koleżanko");
            */


            //ZADANIE 2.5
            /*
            Console.WriteLine("Witaj !");

            if (DateTime.Now.Hour == 12)
                Console.WriteLine("Jest południe, bo wybiła " + DateTime.Now.Hour);
            else if (DateTime.Now.Hour >= 5 && DateTime.Now.Hour < 12)
                Console.WriteLine("Dzień dobry, jest godzina " + DateTime.Now.Hour);
            else if (DateTime.Now.Hour > 12 && DateTime.Now.Hour < 22)
                Console.WriteLine("No cóż... już po 12:00, a dokładniej " + DateTime.Now.Hour);
            else if (DateTime.Now.Hour >= 22)
                Console.WriteLine("Oj... to prawie środek nocy, bo jest " + DateTime.Now.Hour);
            */
            
            
            //ZADANIE 2.6
            /*
            int liczba;

            Console.WriteLine("Podaj liczbę 1 lub 2:");
            liczba = Convert.ToInt32(Console.ReadLine());

            if (liczba != 1 && liczba != 2)
            {
                Console.WriteLine("Błąd! Podaj ponownie 1 lub 2:");
                liczba = Convert.ToInt32(Console.ReadLine());
            }

            if (liczba == 1)
            {
                Console.WriteLine("Wybrałeś liczbę 1");
            }

            if (liczba == 2)
            {
                Console.WriteLine("Wybrałeś liczbę 2");
            }
            */


            //ZADANIE 2.7
            /*
            int wybor;
            double pole;
            Console.WriteLine("Wybierz opcję z której chcesz policzyć wartość pola trapezu równoramiennego :");
            Console.WriteLine("1 - policz wykorzystując wartości boków oraz wysokości,");
            Console.WriteLine("2 - policz wykorzystując wartości kąta pomiędzy przekątnymi trapezu oraz długości przekątnej trapezu.");
            wybor = Convert.ToInt32(Console.ReadLine());

            switch (wybor)
            {
                case 1:
                    //a, b i h
                    double a, b, h;
                    Console.WriteLine("Podaj bok a:");
                    a = Convert.ToDouble(Console.ReadLine());
                    
                    Console.WriteLine("Podaj bok b:");
                    b = Convert.ToDouble(Console.ReadLine());
                    
                    Console.WriteLine("Podaj wysokość h:");
                    h = Convert.ToDouble(Console.ReadLine());
                    
                    pole = ((a + b) * h) / (2);
                    Console.WriteLine("Pole trapeza równoramiennego wynosi : " + pole);
                    break;

                case 2:
                    //g, kąt pomiędzy przekątnymi trapezu
                    double g, kat;
                    Console.WriteLine("Podaj długość przekątnej trapezu : ");
                    g = Convert.ToDouble(Console.ReadLine());
                    
                    Console.WriteLine("Podaj kąt pomiędzy przekątnymi trapezu : ");
                    kat = Convert.ToDouble(Console.ReadLine());

                    pole = (g * g) / (2) * Math.Sin(kat);
                    Console.WriteLine("Pole trapeza równoramiennego wynosi : " + pole);
                    break;

                default:
                    Console.WriteLine("Błąd przy wyborze !");
                    break
            }
            */


            //ZADANIE 2.8
            /*
            double a, b, c, check;
            Console.WriteLine("Podaj wartość a dla której chcesz sprawdzić trójkę pitagorejską : ");
            a = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Podaj wartość b : ");
            b = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Podaj wartość c : ");
            c = Convert.ToDouble(Console.ReadLine());

            check = (a * a) + (b * b);

            if (check  == c * c)
                Console.WriteLine("Trójka liczb {0}, {1}, {2} jest trójką pitagorejską.", a, b, c);
            else
                Console.WriteLine("Trójka liczb {0}, {1}, {2} nie jest trójką pitagorejską.", a, b, c);
            */
        }
    }
}
