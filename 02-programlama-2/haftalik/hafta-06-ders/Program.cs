using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week6proglamlama2
{
    internal class Program
    {
        #region kendini çağıran metotlar
        //static int fakroriyel(int a)
        // {
        //     if (a == 0)
        //         return 1;
        //     return a * fakroriyel(a - 1);
        // }
        // static void Main(string[] args)
        // {
        //     Console.WriteLine(fakroriyel(2));
        //     Console.WriteLine(fakroriyel(4));
        //     Console.WriteLine(fakroriyel(6));
        //     Console.ReadLine();
        // }


        #endregion

        #region kendini çağıran metotlar

        //static int Main(string[] args)
        //{
        //    int len = args.Length;
        //    if (len < 3)
        //    {
        //        Console.WriteLine("Eksik parametre");
        //        return 0;
        //    }
        //    if (len > 3)
        //    {
        //        Console.WriteLine("Fazla parametre");
        //        return 0;
        //    }
        //    string i = args[0];
        //    if (!(i == "t" || i == "ç" || i == "m" || i == "b"))
        //    {
        //        Console.WriteLine("Yanlış işlem");
        //        return 0;
        //    }
        //    int sayi1 = Convert.ToInt32(args[1]);
        //    int sayi2 = Convert.ToInt32(args[2]);
        //    switch (i)
        //    {
        //        case "t":
        //            Console.WriteLine("Sonuç : {0}", sayi1 + sayi2);
        //            break;
        //        case "ç":
        //            Console.WriteLine("Sonuç : {0}", sayi1 - sayi2);
        //            break;
        //        case "m":
        //            Console.WriteLine("Sonuç : {0}", sayi1 * sayi2);
        //            break;
        //        case "b":
        //            switch (sayi2)
        //            {
        //                case 0:
        //                    Console.WriteLine("Bölen 0 olamaz");
        //                    break;
        //                default:
        //                    Console.WriteLine("Sonuç : {0}", (float)sayi1 / sayi2);
        //                    break;
        //            }
        //            break;
        //    }
        //    return 0;
        //}
        #endregion

        #region kendini çağıran metotlar

        static float Fonksiyon(float x)
        {
            return 2 * x + 5;
        }


        static float TersFonksiyon(float x)
        {
            return (x - 5) / 2;
        }


        static void Main()
        {
            float x = 10;
            Console.WriteLine(Fonksiyon(x));
            Console.WriteLine(TersFonksiyon(x));
            Console.WriteLine(Fonksiyon(TersFonksiyon(x)));
        }

        #endregion

        #region kendini çağıran metotlar
        //static void BitYaz(int sayi)
        //{

        //    if (sayi == 0)
        //        return;
        //    BitYaz(sayi >> 1);
        //    Console.Write(sayi & 1);
        //}
        //static int Main(string[] args)
        //{
        //    int k, sifir_say = 0;
        //    float sonuc;
        //    int len = args.Length;
        //    if (len < 3)
        //    {
        //        Console.WriteLine("Eksik parametre");
        //        return 0;
        //    }

        //    string i = args[0];
        //    if (!(i == "t" || i == "ç" || i == "m" || i == "b"))
        //    {
        //        Console.WriteLine("Yanlış işlem");
        //        return 0;
        //    }
        //    int[] sayilar = new int[len - 1];
        //    for(k = 0; k < (len - 1); k++)
        //      sayilar[k] = Convert.ToInt32(args[k + 1]);
        //    sonuc = sayilar[0];

        //    switch (i)
        //    {
        //        case "t":
        //            for(k = 1 ; k < (len - 1); k++)
        //                sonuc += sayilar[k];
        //            Console.WriteLine("Sonuç : {0}", sonuc);
        //            break;
        //        case "ç":
        //            for (k = 1; k < (len - 1); k++)
        //                sonuc -= sayilar[k];
        //            Console.WriteLine("Sonuç : {0}", sonuc);
        //            break;
        //        case "m":
        //            for (k = 1; k < (len - 1); k++)
        //                sonuc *= sayilar[k];
        //            Console.WriteLine("Sonuç : {0}", sonuc);
        //            break;
        //        case "b":
        //            for (k = 1; k < (len - 1); k++)
        //                if(sayilar[k] == 0)
        //                    sifir_say++;
        //            switch (sifir_say)
        //            {
        //                case 0:
        //                    for (k = 1; k < (len - 1); k++)
        //                        sonuc /= sayilar[k];
        //                    Console.WriteLine("Bölme sonucu : {0}", sonuc);
        //                    break;
        //                default:

        //                    Console.WriteLine("Bölenlerden biri sıfır olamaz.");
        //                    break;
        //            }
        //            break;
        //    }
        //    return 0;
        //}
        #endregion
    }
}
