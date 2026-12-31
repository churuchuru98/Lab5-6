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
        }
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
    }
}