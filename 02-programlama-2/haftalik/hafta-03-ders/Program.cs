using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_3_Proglamlama_2
{
    internal class Program
    {

        #region


        /* static float birim_fiyat(float cap_par, float fiyat_par)
         {
             float yaricap = cap_par / 2;
             float alan = (float)(Math.PI * yaricap * yaricap);
             return fiyat_par / alan;
         }

         static void Main() 
         {

             Console.Write("Küçük pizzanın çapını gir: ");
             float cap_kucuk = float.Parse(Console.ReadLine());
             Console.Write("Küçük pizzanın fiyatını gir: ");
             float fiyat_kucuk = float.Parse(Console.ReadLine());


             Console.Write("Büyük pizzanın çapını gir: ");
             float cap_buyuk = float.Parse(Console.ReadLine());
             Console.Write("Büyük pizzanın fiyatını gir: ");
             float fiyat_buyuk = float.Parse(Console.ReadLine());

             float bf_kucuk = birim_fiyat(cap_kucuk, fiyat_kucuk);
             float bf_buyuk = birim_fiyat(cap_buyuk, fiyat_buyuk);

             if (bf_kucuk < bf_buyuk)
                 Console.WriteLine("Küçük pizza daha ekonomik.");
             else if (bf_buyuk < bf_kucuk)
                 Console.WriteLine("Büyük pizza daha ekonomik.");
             else
                 Console.WriteLine("İki pizza da aynı ekonomik değerde.");
         }*/

        #endregion

        #region
        //klavyeden girilen iki yarrıçap arasındaki değerler için çevre ve alan hesabını yapınız 
        // ** Çevre ve alan isminde iki ayrı metot oluşturunuz. **
        // ** Örneğin girdiğimiz değerler 10 - 15 ise aşağıdaki ekran görüntüsünü elde ediniz. **
        // yarıçap 10 için çevre = ..... , alan = .....
        // yarıçap 10,5 için çevre = ..... , alan = .....
        // yarıçap 11 için çevre = ..... , alan = .....
        // ...
        // yarıçap 15 için çevre = ..... , alan = .....
        // return kullan 


        //static float cevre(float yaricap)
        //{
        //    return 2 * (float)Math.PI * yaricap;
        //}

        //static float alan(float yaricap)
        //{
        //    return (float)Math.PI * (float)Math.Pow(yaricap, 2);
        //}

        //static void Main(string[] args)
        //{
        //    Console.WriteLine("1. yarıçapı girin : ");
        //    float yaricap1 = Convert.ToSingle(Console.ReadLine());
        //    Console.WriteLine("2.yarıçapı girin : ");
        //    float yaricap2 = Convert.ToSingle(Console.ReadLine());

        //    for (float i = yaricap1; i <= yaricap2; i = i+0.5f)
        //    {
        //        Console.WriteLine("Yarıçap {0} için çevre = {1} , alan = {2} ", i, cevre(i), alan(i));
        //    }


        //}




        #endregion


        #region

        //static void DiziYaz(int[] dizi)
        //{
        //    foreach (int i in dizi)
        //        Console.WriteLine(i);
        //}
        //static void Main(string[] args)
        //{
        //    int[] dizi1 = { 1, 2, 3, 4, 5 };
        //    int[] dizi2 = { 10, 20, 30, 40, 50 };
        //    Console.WriteLine("İlk dizi : ");
        //    DiziYaz(dizi1);
        //    Console.WriteLine("İkinci dizi : ");
        //    DiziYaz(dizi2);
        //    Console.Read();
        //}

        // *********------SINAV SORUSU------*********
        static void Main(string[] args)
        {
            int boyut, maks, tercih;
            Console.Write("Oluşturmak istediğiniz dizinin boyutunu giriniz: ");
            boyut = Convert.ToInt32(Console.ReadLine());
            int[] dizi = new int[boyut];
            Random rnd = new Random();
            for (int i = 0; i < dizi.Length; i++)
                dizi[i] = rnd.Next(0, 100);

            Console.Write("Oluşturulan diziyi yanyana yazmak için 1\nAlt alta yazmak için 2 giriniz: ");
            tercih = Convert.ToInt32(Console.ReadLine());
            DiziYaz(dizi, tercih);

            Console.WriteLine();

            Console.WriteLine("Tek sayıların maksı için T");
            Console.WriteLine("Çift sayıların maksı için C");
            Console.WriteLine("Bütün sayıların maksı için B");

            string tcbTercih = Console.ReadLine();

            Console.WriteLine("Dizinin maks değeri: {0}", DiziMaks(dizi, tcbTercih));
        }

        static void DiziYaz(int[] dizi, int secim)
        {
            if (secim == 1)
            {
                foreach (int i in dizi)
                    Console.Write(i + " ");
            }
            else
            {
                foreach (int i in dizi)
                    Console.WriteLine(i);
            }
        }

        static int DiziMaks(int[] dizi, string tercih)
        {
            int max = 0;
            foreach (int i in dizi)
            {
                if (i < max)
                    continue;

                if (tercih.ToLower() == "t" && i % 2 == 1)
                    max = i;

                if (tercih.ToLower() == "c" && i % 2 == 0)
                    max = i;

                if (tercih.ToLower() == "b")
                    max = i;
            }

            return max;
        }
        #endregion













    }
}
