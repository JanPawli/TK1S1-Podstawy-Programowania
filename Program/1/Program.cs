// JAN PAWLIK
using System;
namespace _1
{
    class Program
    {
        static void Main(string[] args)
        {
            //ZADANIE 4.7
            /*Napisz program, który wyświetli litery alfabetu od a do z, następnie w odwrotnej kolejności tj. 
            z do a, a na koniec wyświetli alfabet a do z zastępując co drugą literę alfabetu zerem „0”.*/

            char litera;

            for (int i = 122; i >= 97; i--)
            {
                litera = (char)i;
                Console.Write(litera + " ");
            }
            Console.Write("\n");
            for (int i = 97; i <= 122; i++)
            {
                litera = (char)i;
                Console.Write(litera + " ");
                Console.Write("0 ");
                i++;
            }
            Console.Write("\n");

        }
    }
}