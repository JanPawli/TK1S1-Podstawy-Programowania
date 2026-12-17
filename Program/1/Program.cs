// JAN PAWLIK
using System;
using System.ComponentModel.Design;

namespace _1
{
    class Program
    {
        static void Main(string[] args)
        {
            //6.1
            double a, b;
            Console.WriteLine("Podaj długość boku a: ");
            a = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Podaj długość boku b: ");
            b = Convert.ToDouble(Console.ReadLine());

            PoleObw(a, b);

            //6.2
            Console.WriteLine("\nIlość lat od chrztu Polski: " + IleLat());

            //6.3
            double liczba;
            int potega;
            Console.WriteLine("\nPodaj liczbę: ");
            liczba = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Podaj potęgę: ");
            potega = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Wynik potęgowania [" + liczba + "^" + potega + "]: " + Potegowanie(liczba, potega));

            //6.4
            double km;
            Console.WriteLine("\nPodaj ilość kilometrów: ");
            km = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine(km + "km = " + kmtomile(km) + " mil");

            //6.5
            double liczba5;
            int wykladnik;
            Console.WriteLine("\nPodaj liczbę: ");
            liczba5 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Podaj wykładnik: ");
            wykladnik = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Wynik potęgowania [" + liczba5 + "^" + wykladnik + "]: " + Potegowanie2(liczba5, wykladnik));

            //6.6
            int[] tablica6 = new int[20];
            Random r = new Random();
            for (int i = 0; i < tablica6.Length; i++)
            {
                tablica6[i] = r.Next();
            }
            Console.WriteLine("\nWylosowane liczby: ");
            Console.WriteLine();
            foreach(int liczby in tablica6)
            {
                Console.Write(liczby + " ");
            }
            Console.WriteLine();

            Console.WriteLine("\nWylosowane liczby parzyste: ");
            for (int i = 0; i < Parzyste(tablica6).Length; i++)
            {
                if (Parzyste(tablica6)[i] != 0)
                {
                    Console.Write(Parzyste(tablica6)[i] + " ");
                }
            }
            Console.WriteLine("\n\nWylosowane liczby nieparzyste: ");
            for (int i = 0; i < Nieparzyste(tablica6).Length; i++)
            {
                if (Nieparzyste(tablica6)[i] != 0)
                {
                    Console.Write(Nieparzyste(tablica6)[i] + " ");
                }
            }

            //6.7
            /*Napisz  program,  który  użytkownika  dane  5  osób:  imię i  nazwisko.  Następnie  utworzy  dwie  tablice  do  których
            zapisze  odpowiednio  imiona  i  nazwiska.  W  kolejnym  etapie  program  wylosuje  imię z  jednej  tablicy  i  nazwisko
            z  drugiej  tablicy  i  wyświetli  je.  Zadeklaruj  w  programie  trzy  metody*/
            string[] imiona = new string[5];
            string[] nazwiska = new string[5];
            wpiszDotablicy(imiona, nazwiska);

        }
static void PoleObw(double a, double b)
{
Console.WriteLine("Pole prostokąta wynosi: " + a * b);
Console.WriteLine("Obwód prostokąta wynosi: " + 2 * (a + b));
}
static int IleLat()
{
int rok = 966;
int obecnyRok = DateTime.Now.Year;
int lata = obecnyRok - rok;
return lata;
}
static int Potegowanie(double liczba, int potega)
{
int wynik = 1;
if(potega == 0)
{
    wynik = 1;
}
else if (potega > 0)
{
    for (int i = 0; i < potega; i++)
    {
        wynik *= (int)liczba;
    }
}
else
{
    for (int i = 0; i < -potega; i++)
    {
        wynik *= (int)liczba;
    }
    wynik = 1 / wynik;
}
return wynik;
}
static double kmtomile(double km)
{
return km / 1.60934;
}
static double Potegowanie2(double a, int b)
{
return Math.Pow(a, b);
}
static int[] Parzyste(int[] tablica)
{
int[] parzyste = new int[20];
int index = 0;

for (int i = 0; i < tablica.Length; i++)
{
if (tablica[i] % 2 == 0)
{
parzyste[index] = tablica[i];
index++;
}
}

return parzyste;
}

static int[] Nieparzyste(int[] tablica)
{
int[] nieparzyste = new int[20];
int index = 0;

for (int i = 0; i < tablica.Length; i++)
{
if (tablica[i] % 2 != 0)
{
nieparzyste[index] = tablica[i];
index++;
}
}

return nieparzyste;
}
static void wpiszDotablicy(string[] imiona, string[] nazwiska)
        {
            for(int i = 0; i < imiona.Length; i++)
            {
                Console.WriteLine("Podaj imię osoby " + (i + 1) + ": ");
                imiona[i] = Console.ReadLine();
                Console.WriteLine("Podaj nazwisko osoby " + (i + 1) + ": ");
                nazwiska[i] = Console.ReadLine();
            }
        }
}