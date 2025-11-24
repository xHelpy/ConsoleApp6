using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{


    /************************************
     * klasa: <NWD>
     * opis: Klasa zawierająca metodę do obliczania NWD (Największy Wspólny Dzielnik)
     * pola: Brak
     * autor: W.T
     *************************************/
    class NWD
    {
        public int ObliczNWD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            NWD nwd = new NWD();

            int a, b, c, d;
            Console.WriteLine("Podaj czas 1 użytkownika:");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("Podaj czas 2 użytkownika:");
            b = int.Parse(Console.ReadLine());
            Console.WriteLine("Podaj czas 3 użytkownika:");
            c = int.Parse(Console.ReadLine());
            Console.WriteLine("Podaj czas 4 użytkownika:");
            d = int.Parse(Console.ReadLine());

            int wynik;
            wynik = nwd.ObliczNWD(a, b);
            wynik = nwd.ObliczNWD(wynik, c);
            wynik = nwd.ObliczNWD(wynik, d);

            Console.WriteLine("Wynik wynosi: "+wynik);
        }
    }
}
