using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace week_2_proglamlama_2
{
    internal class Program
    {


        #region
        //****************************************************************

        /*  static int EnBuyuk2(int a, int b)
          {
              if (a > b)
                  return a;
              else
              {
                  return b;
              }
          }
          static int EnBuyuk4(int a, int b, int c,int d)
          {
              return EnBuyuk2(EnBuyuk2(a,d), EnBuyuk2(b, c));
          }
          static void Main(string[] args)
          {
              int sayi1, sayi2, sayi3,sayi4;
              Console.Write("Lütfen ilk sayıyı giriniz : ");
              sayi1 = Convert.ToInt32(Console.ReadLine());
              Console.Write("Lütfen ikinci sayıyı giriniz : ");
              sayi2 = Convert.ToInt32(Console.ReadLine());
              Console.Write("Lütfen üçüncü sayıyı giriniz : ");
              sayi3 = Convert.ToInt32(Console.ReadLine());
              Console.Write("Lütfen dördüncü sayıyı giriniz : ");
              sayi4 = Convert.ToInt32(Console.ReadLine());
              int max = EnBuyuk4(sayi1, sayi2, sayi3,sayi4);
              Console.WriteLine("En büyük sayı: " + max);
              Console.ReadLine();
          }*/

        //****************************************************************
        #endregion


        #region void ile kendin yap !!!!!!
        //****************************************************************

        /* static void Main(string[] args)
         {
            Console.WriteLine("yarıçapı girin : ");
            float r = Convert.ToSingle(Console.ReadLine());
        
           double cevre  = Cevre(r);
            double alan = Alan(r);
            Console.WriteLine("Yarıçapı " + r + " olan dairenin çevresi : "+ cevre);
            Console.WriteLine("Yarıçapı " + r + " olan dairenin alanı : "+ alan);



        }

        static  double Cevre(float r)
        {
           return 2 * Math.PI * r;
        }
        static double Alan(float r)
        {
           return Math.PI*Math.Pow(r,2);
        }*/


        //****************************************************************
        #endregion


        #region              
        //****************************************************************

        //Klavyeden girilen iki sayı arasındaki sayılardan
        //3 ile tam bölünüp 5 ile bölünmeyen çift sayıların toplamını veren program tasarlayınız
        //hesapla isimli bir metot oluşturunuz
        //ilk sayı büyük veya küçük program çalışsın
        //metot ile geri döndürülmelidir






        //static int Hesapla(int s1, int s2)
        //{
        //    int toplam = 0;

        //    if (s1 > s2)
        //    {
        //        for (int i = s2; i <= s1; i++)
        //        {
        //            if (i % 3 == 0 && i % 5 != 0 && i % 2 == 0)
        //                toplam = toplam + i;
        //        }
        //    }
        //    else
        //    {
        //        for (int i = s1; i <= s2; i++)
        //        {
        //            if (i % 3 == 0 && i % 5 != 0 && i % 2 == 0)
        //                toplam = toplam + i;
        //        }
        //    }

        //    return toplam;
        //}


        //static void Main(string[] args)
        //{
        //    Console.WriteLine("iki sayı giriniz : ");
        //    Console.Write("Sayı 1 : ");
        //    int sayi1 = Convert.ToInt32(Console.ReadLine());
        //    Console.Write("Sayı 2 : ");
        //    int sayi2 = Convert.ToInt32(Console.ReadLine());

        //    Console.WriteLine("Sonuç : " + Hesapla(sayi1, sayi2));
        //    Console.ReadLine();

        //}



        //****************************************************************
        #endregion



        #region              
        //****************************************************************

        //Klavyeden girilen iki sayı arasındaki sayılardan
        //3 ile tam bölünüp 5 ile bölünmeyen çift sayıların toplamını , kaç adet olduğunu ve ortalamasını veren program tasarlayınız
        //hesapla isimli bir metot oluşturunuz
        //ilk sayı büyük veya küçük program çalışsın
        //metot ile geri döndürülmelidir


         static void Hesapla(int s1, int s2)
         {
             int toplam = 0;
             int adet = 0;
             if (s1 > s2)
             {
                 for (int i = s2; i <= s1; i++)
                 {
                     if (i % 3 == 0 && i % 5 != 0 && i % 2 == 0)
                         toplam = toplam + i;
                     adet++;
                 }
             }
             else
             {
                 for (int i = s1; i <= s2; i++)
                 {
                     if (i % 3 == 0 && i % 5 != 0 && i % 2 == 0)
                         toplam = toplam + i;
                     adet++;
                 }
             }


             double ortalama;
             if (adet > 0)
             {
                 ortalama = (double)toplam / adet;
             }
             else
             {
                 ortalama = 0;
             }


             Console.WriteLine("Toplam   : " + toplam);
             Console.WriteLine("Adet     : " + adet);
             Console.WriteLine("Ortalama : " + ortalama);
         }

         static void Main(string[] args)
         {
             Console.WriteLine("İki sayı giriniz : ");
             Console.Write("Sayı 1 : ");
             int sayi1 = Convert.ToInt32(Console.ReadLine());
             Console.Write("Sayı 2 : ");
             int sayi2 = Convert.ToInt32(Console.ReadLine());

             Hesapla(sayi1, sayi2);

             Console.ReadLine();
         }
        //****************************************************************
        #endregion


        #region              
        //****************************************************************

        //Klavyeden girilen iki sayı arasındaki sayılardan
        //3 ile tam bölünüp 5 ile bölünmeyen sayılardan tek ise "t"
        //çift ise "ç"
        // bğtğn hepsi ise "b"
        // işlem tercihi hatalı ise uyarı 


        //toplamını , kaç adet olduğunu ve ortalamasını veren program tasarlayınız
        //hesapla isimli bir metot oluşturunuz
        //ilk sayı büyük veya küçük program çalışsın
        //metot ile geri döndürülmelidir


        static void Hesapla(int s1, int s2, string tercih)
        {
            int toplam = 0;
            int adet = 0;
     

            for (int i = s1; i <= s2; i++)
            {
                if (i % 3 == 0 && i % 5 != 0)
                {
                    if (tercih == "t" && i % 2 != 0) // tek
                    {
                        toplam += i;
                        adet++;
                    }
                    else if (tercih == "ç" && i % 2 == 0) // çift
                    {
                        toplam += i;
                        adet++;
                    }
                    else if (tercih == "b") // hepsi
                    {
                        toplam += i;
                        adet++;
                    }
                }
            }

            if (tercih != "t" && tercih != "ç" && tercih != "b")
            {
                Console.WriteLine("Hatalı işlem tercihi!");
                return;
            }

            double ortalama;
            if (adet > 0)
            {
                ortalama = (double)toplam / adet;
            }
            else
            {
                ortalama = 0;
            }

            Console.WriteLine("Toplam   : " + toplam);
            Console.WriteLine("Adet     : " + adet);
            Console.WriteLine("Ortalama : " + ortalama);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("İki sayı giriniz : ");
            Console.Write("Sayı 1 : ");
            int sayi1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Sayı 2 : ");
            int sayi2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("İşlem tercihi (t/ç/b) : ");
            string tercih = Console.ReadLine();

            Hesapla(sayi1, sayi2, tercih);

            Console.ReadLine();


            //****************************************************************
            #endregion


        }

    }
}

