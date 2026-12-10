using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace week7proglamlama2
{
    //class KrediHesabi
    //{
    //    public ulong hesapNo; //public vardı başında //eğer hiçbirşey yazmıyorsa private olarak tanımlanır
    //    public double Limit; //public vardı başında
    //    public string KartSahibi;
    //}


    // ************************//************************//*****************//***********//
    //class sayi
    //{
    //    public int i;
    //}
    //class NesnelerdeAtama
    //{
    //    static void Main(string[] args)
    //    {
    //        sayi s1 = new sayi(); //slaytta var
    //        sayi s2 = new sayi();
    //        s1.i = 9;
    //        s2.i = 47;
    //        Console.WriteLine("1 : s1.i : " + s1.i + " , s2.i : " + s2.i);
    //        s1 = s2;//referanslar kopyalanıyor.. nesneler değil
    //        Console.WriteLine("2 : s1.i : " + s1.i + " , s2.i : " + s2.i);
    //        s1.i = 27;
    //        Console.WriteLine("3 : s1.i : " + s1.i + " , s2.i : " + s2.i);
    //    }
    //}
    //****************//*********************//****************//******************//


    internal class Program
    {
        #region system math sınıfı
        /*static void Main(string[] args)
        {
            double e = Math.Round(Math.E, 0);
            double pi = Math.PI;
            pi = Math.Round(pi, 2);
            Console.WriteLine("e :  {0} ",e);
            Console.WriteLine(Math.E);
            Console.WriteLine();
            Console.WriteLine("pi :  {0} ", pi);
            Console.WriteLine(Math.PI);
            Console.Read();
        }*/
        #endregion

        #region
        /*static void yaz(object o)
          {
             Console.WriteLine(o.ToString());
          }
         static void Main(string[] args)
         {
             yaz(Math.Abs(-10.5));
             yaz(Math.Abs(10));
             yaz(Math.Cos(Math.PI * 60 / 180));
             yaz(Math.Sin(Math.PI * 60 / 180));
             yaz(Math.Tan(Math.PI * 60 / 180));
             yaz(Math.Ceiling(5.6));
             yaz(Math.Floor(5.6));
             yaz(Math.Max(5.56,12.78));
             yaz(Math.Min(5.56, 12.78));
             yaz(Math.Pow(2.4,3.1));
             yaz(Math.Sqrt(144.23));
             yaz(Math.Log(10));
             yaz(Math.Log10(1000));
             yaz(Math.Exp(1));
             Console.ReadLine();

         }*/
        #endregion

        #region
        //Kendisine değişken sayıda parametre olarak gelen bütün sayıların karekökünü 
        //bir diziye aktarıp bu dizinin referansı ile geri dönen metot
        /*static double[] KarekokBul(params double[] sayilar)
        {
            double[] kokler = new double[sayilar.Length];
            for(int i= 0;i < sayilar.Length;i++)
            {
                kokler[i] = Math.Sqrt(sayilar[i]);
            }
            return kokler;
        }
        static void Main(string[] args)
        {
            double[] dizi = KarekokBul(1, 2, 3, 4, 9, 144, 500);
            foreach(double i in dizi)
                Console.WriteLine(i);
            Console.ReadLine();
        }*/
        #endregion

        #region
        //fibonacci sayı dizisini belirli bir değer için hesaplayan
        //bir programı recursive metot kullanarak yazınız

        /*  static int Fib(int a)
          {
              if(a==0)
                  return 0;
              if(a==1) 
                  return 1;
              return Fib(a - 1) + Fib(a - 2);
          }

          static void Main(string[] args)
          {
              int k;
              Console.Write("Üst sınır giriniz : ");
              k = Convert.ToInt32(Console.ReadLine());
              for(int i = 0; i <= k; i++)
                  Console.WriteLine("Fib({0}) = {1}",i,Fib(i));
                  Console.Read();

          }*/
        #endregion

        #region
        //Main()  metodunun komut satırı argümanlarını kullanarak bir karakter dizisini şifreleyen 
        // ve aynı zamanda şifreyi çözen program
        /*static void Main(string[] args)
         {
             if (args.Length != 1)
             {
                 Console.WriteLine("Hatalı kullanım");
                 return;
             }
             Console.Write("Anahtar girin : ");
             string anahtar = Console.ReadLine();

             int XOR = 0;

             for (int i = 0; i < anahtar.Length; i++)
             {
                 XOR += (int)anahtar[i];
             }
             char[] sifre = new char[args[0].Length];

             for (int i = 0; i < args[0].Length; i++)
             {
                 sifre[i] = (char)(XOR ^ (int)args[0][i]);
             }
             Console.WriteLine(sifre);*/

        #endregion

        #region claslar
        //static void Main(string[] args)
        //{
        /* KrediHesabi hesap = new KrediHesabi();

         //sınıflar new anahtar sözcüğü ile tanımlandığı için
         // bütün üyeler varsayılan değere atanır

         //sınıf elemanlarına değer atama
         //üye elemanlar public olarak tanımlandığı için üye elemanların değerini
         //istediğimiz gibi değiştirebiliriz.

         hesap.hesapNo = 1020304050;
         hesap.Limit = 90000000000;
         hesap.KartSahibi = "Ahmet Yılmaz";

         Console.WriteLine(hesap.hesapNo);
         Console.WriteLine(hesap.Limit);
         Console.WriteLine(hesap.KartSahibi);
         //Kart sahibi string olduğu için null değeri atanır ve ekranda bişey gözükmez.
         Console.ReadLine();*/
        //}

        #endregion

        #region bura bitmedi fotolardan tekrar yaz

        /*static void Main(string[] args)
        {
            KrediHesabi hesap = new KrediHesabi();
            KrediHesabi hesap2;
            //hesap1 nesensi için bellekte yer ayrılmasında rağmen hesap2 için ayrılmamıştır
            //Çünkü new anahtar sözcüğü kullanılmamıştır
            //Hesap2 için stack bölgesinde referans tutabilecek kadar alan ayrılmıştır
            hesap1.HesapNo = 1020304050;
       }  */


        #endregion

        #region
        class dortgen
        {
            public int En;
            public int Boy;
            public int alan()
            {
                int alan = En * Boy;
                return alan;
            }
            public int cevre()
            {
                return 2 * (En + Boy);
            }
            public void enboybelirle(int En, int Boy)//en boy baş harfleri büyütüldü
            {
                //En = en;
                //Boy = boy;

                if (En < 0 || Boy < 0)
                {
                    this.En = 0; // this ne demek bak !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                    this.Boy = 0;//this ne demek bak !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

                }
                else
                {
                    this.En = En;
                    this.Boy = Boy;
                }
            }
            public void yaz()
            {
                Console.WriteLine("*******************");
                Console.WriteLine("En = {0,5}", En);
                Console.WriteLine("Boy = {0,5}", Boy);
                Console.WriteLine("Alan = {0,5}", alan());
                Console.WriteLine("Çevre = {0,5}", cevre());
                Console.WriteLine("*******************");
            }
        }
        internal class anasınıf
        {
            static void Main(string[] args)
            {
                dortgen d1 = new dortgen();
                // klavyeden girilen değerleri class değişlkenlerine atama
                Console.WriteLine("En, boy giriniz: ");
                d1.En = Convert.ToInt32(Console.ReadLine());
                d1.Boy = Convert.ToInt32(Console.ReadLine());
                d1.yaz();

                Console.Read();

                // metpt kullanrak değer atama
                d1.enboybelirle(-20, 50);
                d1.yaz();

                Console.Read();
                Console.Read();

                // class değişkenlerine doğrudan değer atama
                // metot kullanarak değer atama
                d1.En = 12;
                d1.Boy = 20;
                d1.yaz();

                Console.Read();


            }
        }

        #endregion

        #region
        // int topla = 4; // Global alandaki değişken
        // public void sayiTopla(int topla) // yerel alandaki değişken
        // {
        //    this.topla += topla;
        // }
        // public void sayiyiEkranaYaz()
        // {
        //     Console.WriteLine("Toplam = " + topla);
        // }
        // static void Main(string[] args)
        // {
        //     Program th = new Program();
        //     th.sayiTopla(2); 
        //     th.sayiTopla(3); 
        //     th.sayiyiEkranaYaz();

        // }
        #endregion
    }
}
