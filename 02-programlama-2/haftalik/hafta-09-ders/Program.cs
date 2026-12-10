using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using week_9_Proglamlama_2;

namespace week_9_Proglamlama_2
{
    #region
    /* class dortgen
     {
         private int mEn;
         private int mBoy;

         public int En
         {
             get
             {
                 return mEn;
             }
             set
             {
                 if (value < 0)
                 {
                     mEn = 0;
                 }
                 else
                     mEn = value;
             }
         }
         public int Boy
         {
             get
             {
                 return mBoy;
             }
             set
             {
                 if (value < 0)
                 {
                     mBoy = 0;
                 }
                 else
                     mBoy = value;
             }
         }
         public int Alan()
         {
             int Alan = En * Boy;
             return Alan;
         }
         public void EnBoyBelirle(int en, int boy)
         {
             if (En < 0 || Boy < 0)
             {
                 En = 0;
                 Boy = 0;
             }
             else
             {
                 En = en;
                 Boy = boy;
             }
         }
         public void yaz()
         {
             Console.WriteLine("**************************");
             Console.WriteLine("En : {0,5}", En);
             Console.WriteLine("Boy : {0,5}", Boy);
             Console.WriteLine("Alan : {0,5}", Alan());
             Console.WriteLine("**************************");
             Console.ReadLine();


         }


     }
     class program
     {
         static void Main(string[] args)
         {
             dortgen d1 = new dortgen();
             d1.EnBoyBelirle(20, 50);
             d1.En = -50;
             Console.WriteLine(d1.En);
             Console.Read();

         }
     }*/
    #endregion

    #region
    //class dortgen
    //{
    //    private int mEn;
    //    private int mBoy;

    //    public int En
    //    {
    //        get
    //        {
    //            return mEn;
    //        }
    //        private set
    //        {
    //            if (value < 0)
    //            {
    //                mEn = 0;
    //            }
    //            else
    //                mEn = value;
    //        }
    //    }
    //    public int Boy
    //    {
    //        private get
    //        {
    //            return mBoy;
    //        }
    //        set
    //        {
    //            if (value < 0)
    //            {
    //                mBoy = 0;
    //            }
    //            else
    //                mBoy = value;
    //        }
    //    }
    //    public int Alan()
    //    {
    //        int Alan = En * Boy;
    //        return Alan;
    //    }
    //    public void EnBoyBelirle(int en, int boy)
    //    {
    //        if (En < 0 || Boy < 0)
    //        {
    //            En = 0;
    //            Boy = 0;
    //        }
    //        else
    //        {
    //            En = en;
    //            Boy = boy;
    //        }
    //    }
    //    public void yaz()
    //    {
    //        Console.WriteLine("**************************");
    //        Console.WriteLine("En : {0,5}", En);
    //        Console.WriteLine("Boy : {0,5}", Boy);
    //        Console.WriteLine("Alan : {0,5}", Alan());
    //        Console.WriteLine("**************************");
    //        Console.ReadLine();


    //    }


    //}
    //class program
    //{
    //    static void Main(string[] args)
    //    {
    //        dortgen d1 = new dortgen();
    //        d1.EnBoyBelirle(20, 50);
    //        d1.En = -50;
    //        Console.WriteLine(d1.En);
    //        Console.Read();

    //    }
    //}
    #endregion

    #region
    //    class YardimciSinif
    //    {
    //        public int[] Dizi = { 7, 4, 3 };
    //        public int[] Metot()
    //        {
    //            int[] a = { 23, 45, 67 };
    //            return a;
    //        }
    //    }

    //class AnaSinif
    //{
    //    static void Main()
    //    {
    //        YardimciSinif nesne = new YardimciSinif();
    //        Console.WriteLine(nesne.Dizi[0]);
    //        Console.WriteLine(nesne.Metot()[2]);
    //    }
    //}


    #endregion

    #region

    //class Donustur
    //{
    //    public static int[] Inte(Array dizi)  //METOTLAR STATİC OLDUĞU İÇİN MAİNDE NESNE AÇMAYA GEREK KALMADI
    //    {
    //        int[] gecici = new int[dizi.Length];
    //        for (int i = 0; i < dizi.Length; i++)
    //        {
    //            gecici[i] = Convert.ToInt32(dizi.GetValue(i));
    //        }
    //        return gecici;
    //    }
    //    public static string[] Stringe(Array dizi)
    //    {
    //        string[] gecici = new string[dizi.Length];
    //        for (int i = 0; i < dizi.Length; i++)
    //        {
    //            gecici[i] = dizi.GetValue(i).ToString();
    //        }
    //        return gecici;
    //    }
    //}
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        string[] a = { "2", "5", "7", "9" };
    //        int[] b = Donustur.Inte(a);
    //        Console.WriteLine(b[1] + b[3]);
    //        int[] c = { 2, 7, 9, 4 };
    //        string[] d = Donustur.Stringe(c);
    //        Console.WriteLine(d[0] + d[3]);
    //    }
    //}

    #endregion

    #region
    ////YAPICI METOTLAR
    ////YAPICI METOTLARIN GERİ DÖNÜŞ DEĞERİ YOKTUR
    ////YAPICI METOTLARIN İSMİ SINIF İSMİ İLE AYNI OLMAK ZORUNDADIR

    //class Zaman
    //{
    //    public int Saat;
    //    public int Dakika;
    //    public int Saniye;
    //    public Zaman(int h, int m, int s) //VOID VEYA INT STRING YOK DİREKT YAZDIK
    //    {
    //        Saniye = s % 60;
    //        int YeniDakika = m + s / 60;
    //        Dakika = YeniDakika % 60;
    //        Saat = h + YeniDakika / 60;
    //    }
    //    public void Yaz()
    //    {
    //        Console.WriteLine("Saat   : {0}", Saat);
    //        Console.WriteLine("Dakika : {0}", Dakika);
    //        Console.WriteLine("Saniye : {0}", Saniye);
    //    }
    //}
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        //Yapıcı metotlar dışarıdan çağırıldığı için public olarak tanımlanmalıdır
    //        //Private olarak tanımlanırsa sadece sınıfın üye elemanları tarafından erişilir ve aşağıdaki kullanım geçersiz olur
    //        Zaman zaman = new Zaman(5, 59, 60);
    //        zaman.Yaz();
    //    }
    //}

    //*************************************************
    //*************************************************
    //*************************************************

    ////ÜYE ELEMANLARI PRIVATE OLSAYDI
    //class Zaman
    //{
    //    //ÜYELER PRIVATE OLARAK TANIMLANIR İSE GET-SET YAPILARI KULLANILARAK ERİŞİLEBİLİR
    //    private int pSaat;
    //    private int pDakika;
    //    private int pSaniye;
    //    public int Saat
    //    {
    //        get
    //        {
    //            return pSaat;
    //        }
    //        set
    //        {
    //            pSaat = value;
    //        }
    //    }
    //    public int Dakika
    //    {
    //        get
    //        {
    //            return pDakika;
    //        }
    //        set
    //        {
    //            pDakika = value;
    //        }
    //    }
    //    public int Saniye
    //    {
    //        get
    //        {
    //            return pSaniye;
    //        }
    //        set
    //        {
    //            pSaniye = value;
    //        }
    //    }
    //    public Zaman(int h, int m, int s) //VOID VEYA INT STRING YOK DİREKT YAZDIK
    //    {
    //        Saniye = s % 60;
    //        int YeniDakika = m + s / 60;
    //        Dakika = YeniDakika % 60;
    //        Saat = h + YeniDakika / 60;
    //    }
    //    public Zaman()
    //    {
    //        Console.WriteLine("Yapıcı metot çalışıyor.");
    //    }
    //    public void Yaz()
    //    {
    //        Console.WriteLine("Saat   : {0}", Saat);
    //        Console.WriteLine("Dakika : {0}", Dakika);
    //        Console.WriteLine("Saniye : {0}", Saniye);
    //    }
    //}
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        //Yapıcı metotlar dışarıdan çağırıldığı için public olarak tanımlanmalıdır
    //        //Private olarak tanımlanırsa sadece sınıfın üye elemanları tarafından erişilir ve aşağıdaki kullanım geçersiz olur
    //        Zaman zaman1 = new Zaman(5, 59, 60);
    //        zaman1.Yaz();
    //        Zaman zaman2 = new Zaman();
    //        zaman2.Yaz();
    //    }
    //}
    #endregion

    #region
    class zaman
    {
        public int saat;
        public int dakika;
        public int saniye;
        //yapıcı metotların geri dönüş tipinin olmadığına dikkat ediniz 
        // son iki yapıcı metodun birinci metodu kullanıldığına dikkat ediniz 
        public zaman(int h, int m, int s)
        {
            saat = h;
            dakika = m;
            saniye = s;
        }
        public zaman(int h, int m) : this(h, m, 0)
        {

        }
        public zaman(int h) : this(h, 0, 0)
        {

        }
        //Metot yoluyla değer atamak için kullanılır 
        // geri dönüş tipi void
        public void ZamanNe(int h, int m, int s)
        {
            saat = h;
            dakika = m;
            saniye = s;
        }
        public void Yazdir()
        {
            Console.WriteLine($"saat : {saat} \n dakika : {dakika}  \n saniye :{saniye}");
        }

    }
    class program
    {
        static void Main(string[] args)
        {
            zaman z = new zaman(10);
            z.dakika = 4;
            z.Yazdir();
            z.ZamanNe(5, 25, 45);
            z.Yazdir();
            Console.ReadLine();

        }
    }
    #endregion
}
