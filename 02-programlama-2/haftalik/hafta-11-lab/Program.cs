using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_11_proglamlama_lab_2
{
    #region
    ////Etkinlik adında bir sınıf oluşturun
    ////const bir yil değişkeni olsun
    ////readonly bir başlangıç tarihi tanımlayın
    ////DateTime türünden olacak bu değişken
    ////Nesne oluşturulduğunda Yapıcı metotta DateTime.Now ile otomatik atanacak
    ////Bir Yazdır metodu ile yıl ve başlangıç tarihini yazdırınız.
    ////Nesne oluşturup yazdır metodunu çağırınız.
    ////readonly değişkene yeni değer atamaya çalışınız.


    //class Etkinlik
    //{
    //    public const int yil = 2024;
    //    public readonly DateTime baslangicTarihi;

    //    public Etkinlik()
    //    {
    //        baslangicTarihi = DateTime.Now;
    //    }

    //    public void Yazdir()
    //    {
    //        Console.WriteLine("Yıl: " + yil);
    //        Console.WriteLine("Başlangıç Tarihi: " + baslangicTarihi);
    //        //baslangicTarihi = 1; // readonly değişkene yeni değer atamaya çalıştık, hata verecektir.
    //    }

    //}

    //class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Etkinlik etkinlik = new Etkinlik();
    //        etkinlik.Yazdir();
    //        //readonly değişkene yeni değer atamaya çalışalım
    //        //etkinlik.baslangicTarihi = DateTime.Now; // Bu satır hata verecektir çünkü baslangicTarihi readonly olarak tanımlanmıştır.
    //        Console.WriteLine(Etkinlik.yil);
    //    }
    //}

    #endregion

    #region
    //x ve y koordinatlarına sahip bir vektor sınıfı oluşturun
    //yapıcı metotta bu koordinatların girilmesini sağlayınız
    //Bu sınıf içerisinde iki farklı nesnenin koordinatlarınıtoplayan ve çıkaran
    //+ - operatörlerini tanımlayınız
    //iki nesne oluşturarak bu operatörleri kullanınız

    class Vektor
    {
        public int x;
        public int y;

        public Vektor(int X, int Y)
        {
            x = X;
            y = Y;
         
        }

        public static Vektor operator + (Vektor v1 , Vektor v2)
        {
           return new Vektor(v1.x + v2.x, v1.y + v2.y);
        }
        public static Vektor operator - (Vektor v1 , Vektor v2)
        {
           return new Vektor(v1.x - v2.x, v1.y - v2.y);
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
          Vektor v = new Vektor(9 , 15);
          Vektor v2 = new Vektor(3 , 5);
           
           Vektor v3 = v + v2;
            
            Console.WriteLine(v3.x + "  " + v3.y );

        }
    }
    #endregion

}
