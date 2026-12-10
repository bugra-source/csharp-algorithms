// Programlama II ders içi alıştırmalar (parçalar halinde, tek dosya olarak derlenmeyebilir)

//parametrelerle dizi döndürme sınav sorusu olabilir
using System;
class program
{
static double[] KarekokBul(params double[] sayilar)
{
    double[] kokler = new double[sayilar.Length];
    for (int i=0;i<sayilar.Length;i++)
    {
        kokler[i]=Math.Sqrt(sayilar[i]);
    }
    return kokler;
}
static void Main(string[] args)
{
    double[] dizi= KarekokBul(1,2,4,9,144);
    foreach (double i in dizi)
    {
        Console.WriteLine(i);
        Console.ReadLine();
    }
}
}

///////////////

using System;
class program
{
static int fib(int a)
    {
        if (a == 0)
            return 0;
        else if (a == 1)
            return 1;
        else
            return fib(a - 1) + fib(a - 2);
    }
static void Main(string[] args)
    {
        Console.WriteLine("Fibonacci serisi için kaç terim istiyorsunuz?");
        int n = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Fibonacci serisi:");
        for (int i = 0; i < n; i++)
        {
            Console.Write(fib(i) + " ");
        }
    }
}

///////////////

using System;
class program
{
static void Main(string[] args)
    {
        if (args.Length==0)
        {
            Console.WriteLine("No arguments provided.");
        }
        Console.WriteLine("Anahtarı giriniz: ");
        string key = Console.ReadLine();
        int xor =0;

        for (int i = 0; i < key.Length; i++)
        {
            xor += (int)key[i];
        }
        char[] sifre = new char[args[0].Length];
        for (int i = 0; i < args[0].Length; i++)
        {
            sifre[i] = (char)(args[0][i] ^ xor);
        }
        Console.WriteLine("Şifrelenmiş metin: " + new string(sifre));
    }
}

///////////////

//CMD ile çalıştırmak için CMD-> cd dosya konumu -> dir -> program.exe "şifrelenecek metin"
using System;
class program
{
static void Main(string[] args)
    {
        if (args.Length==0)
        {
            Console.WriteLine("No arguments provided.");
        }
        Console.WriteLine("Anahtarı giriniz: ");
        string key = Console.ReadLine();
        int xor =0;

        for (int i = 0; i < key.Length; i++)
        {
            xor += (int)key[i];
        }
        char[] sifre = new char[args[0].Length];
        for (int i = 0; i < args[0].Length; i++)
        {
            sifre[i] = (char)(args[0][i] ^ xor);
        }
        Console.WriteLine("Şifrelenmiş metin: " + new string(sifre));
    }
}

/////////////

// public private farkı 
class krediHesabi
{
    public ulong hesapNumarası;
    public string hesapSahibi;
    public int limit;

}
class AnaSınıf
{
    static void Main(string[] args)
    {
        krediHesabi hesap1 = new krediHesabi();

        hesap1.hesapNumarası = 1234567890;
        hesap1.hesapSahibi = "Ahmet Yılmaz";
        hesap1.limit = 5000;

        Console.WriteLine("Hesap numarası: " + hesap1.hesapNumarası);
        Console.WriteLine("Hesap sahibi: " + hesap1.hesapSahibi);
        Console.WriteLine("Hesap limiti: " + hesap1.limit);
        Console.ReadLine();
    }
}

/////////////////

class Sayi
{
    public int i;
}

class NesnelerdeAtama
{
    public static void Main(string[] args)
    {
        Sayi s1 = new Sayi();
        Sayi s2 = new Sayi();

        s1.i = 9; s2.i = 47;
        Console.WriteLine("1: s1.i: " + s1.i + ", s2.i: " + s2.i);
        s1 = s2; // referanslar kopyalaniyor.. nesneler degil
        Console.WriteLine("2: s1.i: " + s1.i + ", s2.i: " + s2.i);
        s1.i = 27;
        Console.WriteLine("3: s1.i: " + s1.i + ", s2.i: " + s2.i);
    }
}

//////////////

//sınav sorusu tarzı

class Dortgen
{
    public int en;
    public int boy;

    public int alan()
    {
        return en * boy;    
    }
    public int cevre()
    {
        return 2 * (en + boy);
    }
    public void EnBoyBelirle(int En, int Boy)
    {
       en=En;
       boy=Boy;
    }
    public void Yaz()
    {
        Console.WriteLine("*************");
        Console.WriteLine("En = {0,5}",en);
        Console.WriteLine("Boy = {0,5}",boy);
        Console.WriteLine("Alan = {0,5}",alan());
        Console.WriteLine("Çevre = {0,5}",cevre());
        Console.WriteLine("*************");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Dortgen d1 = new Dortgen();
        Console.WriteLine("Dortgenin enini giriniz:");
        int en = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Dortgenin boyunu giriniz:");
        int boy = Convert.ToInt32(Console.ReadLine());
        d1.EnBoyBelirle(en, boy);
        d1.Yaz();
        Console.ReadLine();
        d1.EnBoyBelirle(5, 10);
        d1.Yaz();
        Console.ReadLine();
    }
}              

//////////////

/this'in önemini anlattı
 
class Program
{
int topla; // Global alandaki değişken
public void sayiTopla(int topla) // yerel alandaki değişken
{
    this.topla += topla;
}
public void sayiyiEkranaYaz()
{
    Console.WriteLine("Toplam = " + topla);
}
static void Main(string[] args)
{
    Program th = new Program();
    th.sayiTopla(2); th.sayiTopla(3); th.sayiyiEkranaYaz();
}
}

