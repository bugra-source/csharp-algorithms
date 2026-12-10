using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week_11_proglamlama_2
{
    #region
    ////static yapıcı mrtot ekranda ne çıkar sorusu çıkabilir !!!!   

    //static class MatematikselIslem
    //{

    //    public static int topla(int a, int b)
    //    {
    //        return a + b;
    //    }   
    //    public static int carp(int a, int b)
    //    {
    //        return a * b;
    //    }
    //    //const elemanlar olarak otomatik olarak static olarak oluşturulur.
    //            public const double pi = 3.14;  
    //}

    //class Yeni//sonradan eklendi
    //{
    //    readonly public int[] dizi = { 1, 8, 14 };
    //    readonly public object sayi1 = 77;
    //    public readonly static object sayi2 = 77;
    //    public const double pı = 3.14;      
    //}

    //class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Yeni y1 = new Yeni();
    //        Console.WriteLine(y1.dizi[0]);
    //        Console.WriteLine(y1.sayi1);
    //        //y1.sayi1 = 88; //readonly olduğu için hata verir
    //        //Console.WriteLine(y1.sayi2);   //static olduğu için sınıf adıyla erişilir
    //        Console.WriteLine(Yeni.sayi2);

    //        //sınıf static olduğundan aşağıdaki nesne tanımlaması geçersizzdir
    //        //MatematikselIslem m = new MatematikselIslem(); //hata verir
    //        ////Console.WriteLine(MatematikselIslem.carp(2,8));
    //        ////Console.WriteLine(MatematikselIslem.pi);
    //    }

    //}
    #endregion


    #region
    //klasik sorulardan birisi operatör aşırı yükleme .
    //bu kodddan soru gelir .
    class Kompleks
    {
        private double mGercek;
        private double mSanal;

        public double Gercek
        {
            get { return mGercek; }
            set { mGercek = value; }
        }
        public double Sanal
        {
            get { return mSanal; }
            set { mSanal = value; }
        }
        public Kompleks(double a, double b)
        {
            mGercek = a;
            mSanal = b;
        }
        public Kompleks()
        {
            mGercek = 0;
            mSanal = 0;
        }
        public Kompleks(Kompleks a)
        {
            mGercek = a.Gercek;
            mSanal = a.Sanal;
        }
        public void yazdir()
        {
            if(mSanal > 0 )
                Console.WriteLine("{0} + j{1}",mGercek,mSanal);
            else 
                Console.WriteLine("{0} - j{1}",mGercek,-mSanal);
            Console.ReadLine();
        }
        //iki kompleks sayının toplanması için
        public static Kompleks operator + (Kompleks a, Kompleks b)
        {
            double GercekToplam = a.Gercek + b.Gercek;
            double SanalToplam = a.Sanal + b.Sanal;

            return new Kompleks(GercekToplam, SanalToplam);
        }
        //bir kompleks sayı ile bir double sayının toplanması için
        public static Kompleks operator +(Kompleks a, double b)
        {
            double GercekToplam = a.Gercek + b;
            return new Kompleks(GercekToplam, a.Sanal);
        }

        public static Kompleks operator +(double b , Kompleks a)
        {
            return a + b;
        }
        //iki kompleks sayının çarpımı için 

        public static Kompleks operator *(Kompleks a, Kompleks b)
        {
            double Sanal1 = a.Gercek * b.Sanal;
            double Sanal2 = a.Sanal * b.Gercek;
            double SanalCarpim = Sanal1 + Sanal2;

            double Gercek1 = a.Gercek * b.Gercek;
            double Gercek2 = a.Sanal * b.Sanal;
            double  GercekCarpim = Gercek1 - Gercek2;

            return new Kompleks(GercekCarpim, SanalCarpim);
        }   
    }
    class Program
    {
        static void Main(string[] args)
        {
            Kompleks a = new Kompleks(-5, 9);
            Kompleks b = new Kompleks(1, 2);
            Kompleks c = a + b; //new Kompleks(GercekToplam , SanalToplam);
            c.yazdir();
            Kompleks d = a + 8;
            d.yazdir();
            Kompleks d2 = 8 + a;
            d2.yazdir();
            Kompleks e = a + 5.6;
            e.yazdir();
            Kompleks f = a * b;
            f.yazdir();
          
        }
    }
    #endregion
}
