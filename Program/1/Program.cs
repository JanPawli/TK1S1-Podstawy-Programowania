// JAN PAWLIK
using System;
namespace _1
{
    class Program
    {
        static void Main(string[] args)
        {
            //ZADANIE 4.4
            /*Napisz program, który obliczy sumę wyrażenia: 1/1+1/2+1/3+...+1/n, gdzie n jest podane 
            przez użytkownika.*/

            int n;
            n = Convert.ToInt32(Console.ReadLine());    
            double wynik = 0;

            for (int i = 1; i <= n; i++)
            {
                wynik += 1.0 / i;
            }

            Console.WriteLine("Suma wyrażenia: " + wynik);

        }
    }
}