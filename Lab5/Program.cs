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

            Console.WriteLine();

            //Zad3
            int[,] mapa =
            {
                { 5, 0, 12, 3 },
                { 8, 15, 2, 0 },
                { 4, 7, 20, 6 }
            };

            WypiszNaglowek("Mapa (" + mapa.GetLength(0) + " x " + mapa.GetLength(1) + "):");
            WypiszDane(mapa);
            Console.WriteLine();

            //Zad4
            WypiszNaglowek("Sortowanie bąbelkowe (zadanie 4):");
            int[] kopiaBabelkowe = KopiujTablice(zlotoWTurach);
            Console.Write("Przed sortowaniem: ");
            WypiszDane(kopiaBabelkowe);

            SortowanieBabelkowe(kopiaBabelkowe);
            Console.Write("Po sortowaniu: ");
            WypiszDane(kopiaBabelkowe);
            Console.WriteLine();

            //Zad5
            WypiszNaglowek("Sortowanie przez wybieranie (zadanie 5):");
            int[] kopiaWybieranie = KopiujTablice(zlotoWTurach);
            Console.Write("Przed sortowaniem: ");
            WypiszDane(kopiaWybieranie);

            SortowaniePrzezWybieranie(kopiaWybieranie);
            Console.Write("Po sortowaniu: ");
            WypiszDane(kopiaWybieranie);
            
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
        //Met3
        static void WypiszDane(int[,] dane)
        {
            int liczbaWierszy = dane.GetLength(0);
            int liczbaKolumn = dane.GetLength(1);

            for (int i = 0; i < liczbaWierszy; i++)
            {
                for (int j = 0; j < liczbaKolumn; j++)
                {
                    Console.Write(dane[i, j].ToString().PadRight(3));
                }
                Console.WriteLine();
            }
        }
        //Met4
        static int[] KopiujTablice(int[] dane)
        {
            int[] kopia = new int[dane.Length];
            for (int i = 0; i < dane.Length; i++)
            {
                kopia[i] = dane[i];
            }
            return kopia;
        }

        static void SortowanieBabelkowe(int[] dane)
        {
            int dlugosc = dane.Length;
            for (int i = 0; i < dlugosc - 1; i++)
            {
                bool czyZamieniono = false;
                for (int j = 0; j < dlugosc - 1 - i; j++)
                {
                    if (dane[j] > dane[j + 1])
                    {
                        int tymczasowa = dane[j];
                        dane[j] = dane[j + 1];
                        dane[j + 1] = tymczasowa;
                        czyZamieniono = true;
                    }
                }

                if (!czyZamieniono)
                {
                    break;
                }
            }
        }//Met5
        static void SortowaniePrzezWybieranie(int[] dane)
        {
            int dlugosc = dane.Length;
            for (int i = 0; i < dlugosc - 1; i++)
            {
                int indeksMinimum = i;
                for (int j = i + 1; j < dlugosc; j++)
                {
                    if (dane[j] < dane[indeksMinimum])
                    {
                        indeksMinimum = j;
                    }
                }

                if (indeksMinimum != i)
                {
                    int tymczasowa = dane[i];
                    dane[i] = dane[indeksMinimum];
                    dane[indeksMinimum] = tymczasowa;
                }
            }
        }
        } 
} 