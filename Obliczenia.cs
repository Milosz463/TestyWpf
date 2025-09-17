using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Obliczenia
    {
        public static int zwroc(int n)
        {
            return n;
        }

        public static bool czyPierwsza(int n)
        {
            if (n==1)
            {
                return false;
            }
            int pierwiastek =(int)(Math.Sqrt(n));
            for(int i = 2; i <= pierwiastek; i++)
            {
                if (n % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
        public static double potega(int potega, int wykladnik)
        {
            double wynik=1;
            bool czyUjemnny = false;
            if (wykladnik < 0)
            {
                czyUjemnny = true;
                wykladnik = wykladnik * (-1);
            }
            else
            {

            }
           for(int i = 0; i < wykladnik; i++)
            {
                wynik = wynik*potega;
            }
            if (czyUjemnny)
            {
                return 1 / wynik;
            }
            return wynik;
        }
    }

}
