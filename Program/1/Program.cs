// JAN PAWLIK
using System;

namespace _1
{
    class Program
    {
        static void Main(string[] args)
        {
            // ZADANIE 8.1
            /*Napisz program, który poprosi użytkownika o wprowadzenie numeru pesel, a następnie sprawdzi jego 
            poprawność, wyświetli informację czy należy on do kobiety czy mężczyzny, wyświetli datę urodzenia, 
            policzy i wyświetli wiek oraz informację, ile dni zostało do jego najbliższych urodzin.
            */

            string pesel;
            Console.WriteLine("Podaj numer PESEL: ");
            pesel = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(pesel) || pesel.Length != 11)
            {
                Console.WriteLine("Niepoprawny numer PESEL. Powinien mieć dokładnie 11 znaków.");
                return;
            }

            for (int i = 0; i < 11; i++)
            {
                if (!char.IsDigit(pesel[i]))
                {
                    Console.WriteLine("Niepoprawny numer PESEL. Powinien składać się wyłącznie z cyfr.");
                    return;
                }
            }

            int[] wagi = { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };
            int sumaKontrolna = 0;
            for (int i = 0; i < 10; i++)
            {
                int cyfra = pesel[i] - '0';
                sumaKontrolna += cyfra * wagi[i];
            }

            int ostatniaCyfra = pesel[10] - '0';
            int cyfraKontrolna = (10 - (sumaKontrolna % 10)) % 10;

            if (cyfraKontrolna != ostatniaCyfra)
            {
                Console.WriteLine("Niepoprawny numer PESEL. Nieprawidłowa cyfra kontrolna.");
                return;
            }
            Console.WriteLine("Poprawny numer PESEL.");
            Console.WriteLine("\n\nIDENTYFIKACJA PODANEGO PESELU [" + pesel + "]-----------------------");

            //Płeć
            if (pesel[9] % 2 == 0)
            {
                Console.WriteLine("Płeć: Kobieta");
            }
            else
            {
                Console.WriteLine("Płeć: Mężczyzna");
            }
            //Data urodzenia
            int rok = 0;
            int miesiac = 0;
            int dzien = 0;
            int rokpesel = Convert.ToInt32(pesel[0].ToString()) * 10 + Convert.ToInt32(pesel[1].ToString());
            //rok
            if (Convert.ToInt32(pesel[0].ToString()) == 0)
            {
                rok = 2000 + rokpesel;

            }
            else
            {
                rok = 1900 + rokpesel;

            }
            //miesiac
            miesiac = Convert.ToInt32(pesel[3].ToString());
            //dzien
            dzien = Convert.ToInt32(pesel[4].ToString()) * 10 + Convert.ToInt32(pesel[5].ToString());

            Console.WriteLine("Data urodzenia: {0}-{1}-{2}", dzien, miesiac, rok);


            //Wiek
            int wiek = DateTime.Now.Year - rok;
            if (DateTime.Now.Month < miesiac || (DateTime.Now.Month == miesiac && DateTime.Now.Day < dzien))
            {
                wiek -=1;
            }
            Console.WriteLine("Wiek: {0} lat", wiek);

            //Do urodzin
            DateTime dataUrodzin = new DateTime(rok, miesiac, dzien);
            TimeSpan roznica = dataUrodzin.AddYears(wiek + 1) - DateTime.Now;
            Console.WriteLine("Do najbliższych urodzin pozostało: {0} dni", roznica.Days);

        }
    }
}