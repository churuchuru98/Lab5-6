using System;

namespace Lab5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Zad1
            int[] zlotoWTurach = { 34, 12, 78, 5, 91, 23, 45, 67, 10, 56 };

            WypiszNaglowek("Raport zadania 1:");
            WypiszDane(zlotoWTurach);

            Console.WriteLine();

            //Zad2
            WypiszNaglowek("Statystyki (zadanie 2):");
            int suma = ObliczSume(zlotoWTurach);
            double srednia = ObliczSrednia(zlotoWTurach);
            int maksimum = ZnajdzMaksimum(zlotoWTurach);

            Console.WriteLine("Suma: " + suma);
            Console.WriteLine("Średnia: " + srednia);
            Console.WriteLine("Maksimum: " + maksimum);
        }

        //Met1
        static void WypiszNaglowek(string tekst)
        {
            Console.WriteLine(tekst);
        }

        static void WypiszDane(int[] dane)
        {
            for (int i = 0; i < dane.Length; i++)
            {
                Console.Write(dane[i]);
                if (i < dane.Length - 1)
                {
                    Console.Write(" ");
                }
            }
            Console.WriteLine();
        }

        //Met2
        static int ObliczSume(int[] dane)
        {
            if (dane == null || dane.Length == 0)
            {
                return 0;
            }

            int suma = 0;
            for (int i = 0; i < dane.Length; i++)
            {
                suma += dane[i];
            }
            return suma;
        }

        static double ObliczSrednia(int[] dane)
        {
            if (dane == null || dane.Length == 0)
            {
                return 0.0;
            }

            int suma = ObliczSume(dane);
            return (double)suma / dane.Length;
        }

        static int ZnajdzMaksimum(int[] dane)
        {
            if (dane == null || dane.Length == 0)
            {
                throw new ArgumentException("Tablica nie może być pusta.");
            }

            int maksimum = dane[0];
            for (int i = 1; i < dane.Length; i++)
            {
                if (dane[i] > maksimum)
                {
                    maksimum = dane[i];
                }
            }
            return maksimum;
        }
    }
} 