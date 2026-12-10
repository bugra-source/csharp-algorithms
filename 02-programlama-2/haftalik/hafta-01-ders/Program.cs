using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace week_1_proglamlama_2
{
    internal class Program
    {
        #region
        //**********************************************************************************************

        /*static void Main(string[] args)
        {
            Program p1 = new Program();
            int sonuc;
            sonuc = p1.topla(5, 9);
            Console.WriteLine("Sonuç : " + sonuc);
            Console.ReadLine();
        }
        int topla(int s1_par, int s2_par) //başa public yazarasak erişim belirleyicisi ekleyebiliriz.(farklı classlardan erişime açılır)
        //static yazarsak nesne oluşturmadan erişebiliriz.
        {
            return s1_par + s2_par;
        }*/

        //**********************************************************************************************
        #endregion

        #region klavyeden girilen iki sayı ve işlem için  dört işlemi yapan metodu tasarla
        //**********************************************************************************************

        /*static float Hesapla(int s1_par, int s2_par, string islem_par) // float yerine void yazarsak geri dönüş değeri olmaz ve return kullanamayız. void yazarsak sonucu ekrana yazdırmamız gerekir.
        {
            float cevap = 0;
            if(islem_par == "+")
                cevap = s1_par + s2_par;
            if (islem_par == "-")
                cevap = s1_par - s2_par;
             if (islem_par == "*")
                cevap = s1_par * s2_par;
             if (islem_par == "/")
                cevap = s1_par / s2_par;
            return cevap;
        }

        static void Main(string[] args)
        {

            int sayi1, sayi2;
            string islem;
            float sonuc;

            Console.Write("Lütfen ilk sayıyı giriniz : ");
            sayi1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Lütfen ikinci sayıyı giriniz : ");
            sayi2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Lütfen yapmak istediğiniz işlemi giriniz:");
            islem = Console.ReadLine();

            sonuc = Hesapla(sayi1, sayi2, islem);
            Console.WriteLine("Sonuç: " + sonuc);
        }*/

        //**********************************************************************************************
        #endregion

            #region
        //**********************************************************************************************

        /*static int EnBuyuk2(int a , int b )
        {
            if (a > b)
                return a;
            else
            {
                return b;
            }
        }
        static int EnBuyuk3(int a, int b, int c)
        {
            return EnBuyuk2(a, EnBuyuk2(b, c));
        }
        static void Main(string[] args)
        {
            int sayi1, sayi2, sayi3;
            Console.Write("Lütfen ilk sayıyı giriniz : ");
            sayi1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Lütfen ikinci sayıyı giriniz : ");
            sayi2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Lütfen üçüncü sayıyı giriniz : ");
            sayi3 = Convert.ToInt32(Console.ReadLine());
            int max  = EnBuyuk3(sayi1, sayi2, sayi3);
            Console.WriteLine("En büyük sayı: " + max);
            Console.ReadLine();
        }*/

        //**********************************************************************************************
        #endregion














    }
}
