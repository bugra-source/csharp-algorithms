using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_10_proglamlama_2
{
    #region
    //1' den 100 e kadar sayıların toplamı

    /*class Topla
    {
        public int tpl;

        public Topla(int toplam)
        {
            tpl = toplam;
        }
        public int Toplama
        {
            get { return tpl; } // değer görüntüleme
            set { tpl = value+tpl; } // yeni değer toplama ---- buradaki value ne işe yarar ???
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Topla ekle = new Topla(0);
            Console.WriteLine("Başlangıç değeri --> " + ekle.Toplama);
            for(int i = 1; i> 100; i++)
            {
                ekle.Toplama = i;
            }
            Console.WriteLine("Sayıların toplamı --> " + ekle.Toplama);
            Console.ReadLine();
        }
    }
    }*/
    #endregion

    #region
    //class Zaman
    //{
    //    public int Saat;
    //    public int Dakika;
    //    public int Saniye;

    //    public Zaman(int h, int m, int s)
    //    {
    //        Saat = h;
    //        Dakika = m;
    //        Saniye = s;
    //    }

    //    public Zaman(Zaman yeni)
    //    {
    //        Saat = yeni.Saat;
    //        Dakika = yeni.Dakika;
    //        Saniye = yeni.Saniye;
    //    }
    //    public void yaz()
    //    {
    //        Console.WriteLine("Saat      : {0}", Saat);
    //        Console.WriteLine("Dakika    : {0}", Dakika);
    //        Console.WriteLine("Saniye    : {0}", Saniye);
    //        Console.WriteLine("****************************************\n\n");
    //    }

    //}
    //class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Zaman z1 = new Zaman(5, 5, 5);
    //        z1.yaz();
    //        Zaman z2 = new Zaman(z1);
    //        z2.yaz();
    //        //aşağıdaki 2 satır aynı davranışı gösterir
    //        //z2 = z1
    //        z1 = z2;
    //        z2.Dakika = 50;
    //        z1.yaz();
    //        Console.Read();
    //    }
    //}

    //***************************************************************************************


    //class Toplama
    //{
    //    public int s1; public int s2;

    //    public Toplama()
    //    {
    //        s1 = -1;
    //        s2 = -1;
    //    }
    //    public Toplama(int a, int b)
    //    {
    //        s1 = a;
    //        s2 = b;
    //    }
    //    public Toplama(Toplama t)
    //    {
    //        s1 = t.s1;
    //        s2 = t.s2;
    //    }
    //    public int Islem()
    //    {
    //        return s1 + s2;
    //    }
    //}
    //class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Toplama t1 = new Toplama(3, 5);
    //        Toplama t2 = new Toplama(t1);
    //        Console.WriteLine(t2.Islem());
    //        t1.s1 = 2;
    //        t2.s2 = 3;
    //        Console.WriteLine(t1.Islem());
    //        Console.ReadLine();
    //        //t1 = t2;
    //        t2.s1 = 20;
    //        Console.WriteLine(t1.Islem());
    //        Console.WriteLine(t2.Islem());
    //        Console.Read();
    //        Toplama t3 = new Toplama();
    //        Toplama t4 = new Toplama(t3);
    //        Console.WriteLine(t3.Islem());
    //        Console.WriteLine(t4.Islem());
    //        Console.Read();
    //    }
    //    //yanlış kod ysuuftan iste


    #endregion

    #region

    //class Dest
    //{


    //    ~Dest()
    //    {
    //        Console.WriteLine("Yıkıcı metot çağırıldı.");
    //        Console.ReadLine();
    //    }
    //}
    //class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Dest d = new Dest();
    //        Console.WriteLine("Balıkesir Üniversitesi");
    //        Console.ReadLine();
    //    }

    //}
    #endregion

    #region
    class Cebir
    {
        public static int Topla(params int[] dizi)
        {
            int toplam = 0;
            for (int i = 0; i < dizi.Length; i++)
            {
                toplam += dizi[i];
            }
            return toplam;

        }
    }
    class program
    {
        static void Main(string[] args)
        {
            int i;
            i = Cebir.Topla(7,8,9);
            Console.WriteLine(i);
            Console.ReadLine();
            //Cebir sınıfındaki Topla metodu static old. için sınıf ismi kullanılarak doğrudan çağırlabilir.
            //Aşağıdaki gibi bir kullanım yanlıştır
            //   Cebir = new Cebir();
            //

        }
    }
    #endregion
}
