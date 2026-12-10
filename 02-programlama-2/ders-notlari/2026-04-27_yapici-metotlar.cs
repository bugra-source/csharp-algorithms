// Programlama II ders içi alıştırmalar (parçalar halinde, tek dosya olarak derlenmeyebilir)

using System;
class Topla
{
    public int tpl;

    public Topla(int toplam)
    {
        tpl = toplam;
    }
    public int Toplama
    {
        get { return tpl; }
        set { tpl = value+tpl; }
    }
    static void Main(string[] args)
    {
        Topla t = new Topla(0);
        Console.WriteLine("Başlangıç değeri: " + t.Toplama);
        for (int i = 1; i <= 100; i++)
        {
            t.Toplama = i;
            Console.WriteLine("Toplam: " + t.Toplama);
        }
    }
}

////////////////////

class Zaman
{
    public int Saat { get; set; }
    public int Dakika { get; set; }
    public int Saniye { get; set; }

    public Zaman(int saat, int dakika, int saniye)
    {
        Saat = saat;
        Dakika = dakika;
        Saniye = saniye;
    }

    public Zaman(Zaman yeni)
    {
        Saat = yeni.Saat;
        Dakika = yeni.Dakika;
        Saniye = yeni.Saniye;
    }
    public void yazdir()
    {
        Console.WriteLine($"{Saat}:{Dakika}:{Saniye}");
    }   
}
class Program
{
    static void Main(string[] args)
    {
        Zaman z1 = new Zaman(5, 5, 5);
        Zaman z2 = new Zaman(z1);

        Console.WriteLine("Zaman 1:");
        z1.yazdir();

        Console.WriteLine("Zaman 2:");
        z2.yazdir();

        z1=z2;
        z2.Dakika = 50;
        z1.yazdir();
    }
}

///////////////////

class Toplama
{
    public int s1;public int s2;

    public Toplama()
    {
        s1 = -1;
        s2 = -1;
    }
    public Toplama(int a, int b)
    {
        s1 = a;
        s2 = b;
    }
    public Toplama(Toplama t)
    {
        s1 = t.s1;
        s2 = t.s2;
    }
    public int Islem()
    {
        return s1 + s2;
    }
}
class Program
{
    static void Main(string[] args)
    {
        Toplama t1 = new Toplama(3, 5);
        Console.WriteLine("Toplam: " + t1.Islem());

        Toplama t2 = new Toplama(t1);
        Console.WriteLine("Toplam (kopya): " + t2.Islem());
        t1.s1 = 2;
        t1.s2 = 3; // t1'in s2'sini değiştirelim
        Console.WriteLine("Güncellenmiş Toplam: " + t1.Islem());
        t2.s1 = 20;
        Toplama t3 = new Toplama();
        Toplama t4 = new Toplama(t3);
        Console.WriteLine("t3 Toplam: " + t3.Islem());
        Console.WriteLine("t4 Toplam: " + t4.Islem());
    }
}

///////////

//static yazınca direk cebir.topla olarak çağırılabilir fakat static olmayan bir sınıf oluşturursak önce nesne oluşturup sonra çağırmamız gerekir
class Cebir
{
    public static int Topla(params int[] sayilar)
    {
        int toplam = 0;
        foreach (int sayi in sayilar)
        {
            toplam += sayi;
        }
        return toplam;
    }
}
class Program
{
    static void Main(string[] args)
    {
        int i= Cebir.Topla(1, 2, 3, 4, 5);
        Console.WriteLine(i);
        Console.ReadLine();
    }
}

///////////////

class Statik
{
    public static void Metot1()
    {
        Console.WriteLine("Metot1 çalıştı");
    }
    public void Metot2()
    {
        Console.WriteLine("Metot2 çalıştı");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Statik.Metot1();
        Statik statik = new Statik();        statik.Metot2();

    }
}

//////////////

class Statik
{
    static public int a;
    static public bool b;
    static public double c;
    public float d;
    
    /*public static void den()
    {
        d = 4.29f;
    }*/
}
class Program
{
    static void Main(string[] args)
    {
        Statik.a = 10;
        Statik.b = true;
        Statik.c = 3.14;
        Statik s1 = new Statik();
        s1.d = 2.5f;

        Console.WriteLine("a: " + Statik.a);
        Console.WriteLine("b: " + Statik.b);
        Console.WriteLine("c: " + Statik.c);
        Console.WriteLine("d: " + s1.d);
    }
}

//////////////

//static 1 kez çalışır, statik olmayan ise her nesne oluşturulduğunda çalışır
using System;
class Oyuncu
{
    public Oyuncu()
    {
        Console.WriteLine("statik olmayan yapıcı metot çalıştı");
    }
    static Oyuncu()
    {
        Console.WriteLine("statik yapıcı metot çalıştı");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Oyuncu oyuncu1 = new Oyuncu();
        Oyuncu oyuncu2 = new Oyuncu();
    }
}

////////////////


using System;
class Oyuncu
{
    public static int Toplam;
    public Oyuncu()
    {
        Toplam++;
    }
    static Oyuncu()
    {
        Toplam = 0;
    }
    ~Oyuncu()
    {
        Toplam--;
        Console.WriteLine("Bir oyuncu nesnesi yok edildi. Kalan oyuncu sayısı: {0}", Toplam);
    }
}
class Deneme    
{
    public void den()
    {
        Console.WriteLine("Toplam oyuncu sayısı: {0}", Oyuncu.Toplam);
        Console.ReadLine();
    }

}
class Program
{
    static void Main(string[] args)
    {
        Oyuncu a = new Oyuncu();
        Console.WriteLine("Toplam oyuncu sayısı: {0}", Oyuncu.Toplam);
        Oyuncu b = new Oyuncu();
        Console.WriteLine("Toplam oyuncu sayısı: {0}", Oyuncu.Toplam);
        Console.ReadLine();
        Deneme d = new Deneme();
        d.den();
        Console.ReadLine();
    }
}

/////////////



