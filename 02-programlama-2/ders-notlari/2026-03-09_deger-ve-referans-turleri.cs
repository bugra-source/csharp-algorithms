// Programlama II ders içi alıştırmalar (parçalar halinde, tek dosya olarak derlenmeyebilir)

class program
{
    static void referansturu(string[] Deger)
    {
        Deger[0]="88";
    }
    static void Main(string[] args)
    {
        string[] a = {"10","50"};
        Console.WriteLine(a[0]);
        referansturu(a);
        Console.WriteLine(a[0]);
        Console.ReadLine();
    }
}

/////////////////

class program
{
    static void degertipi(int deger)
    {
        deger=50;
    }
    static void Main(string[] args)
    {
        int a =10;
        Console.WriteLine("deger:"+a);
        degertipi(a);
        Console.WriteLine("deger:"+a);
        Console.ReadLine();
    }
}

///////////////

using System;
class metotlar1
{
    static void degistir(int[] dizi)
    {
        for (int i = 0; i < 5; i++)
        {
            dizi[i] = 10;
        }
    }
    static void Yaz(Array dizi)
    {
        foreach (object a in dizi)
        {
            Console.WriteLine(a);
        }
    }
    static void Main()
    {
        int[] dizi = {1,2,4,7,8};
        degistir(dizi);
        Yaz(dizi);
    }
}

//////////////////7

using System;
class metotlar1
{
    static void Main(string[] args)
    {
        int x = 5;
        Console.WriteLine(x);
        denemeref(ref x);
        Console.WriteLine(x);
        Console.ReadLine();
    }
    static void denemeref(ref int a)
    {
        a = 55;
    }
}

//////////////////

class program
{
static void metot1(float x,float y)
{
    Console.WriteLine("1. metot çalıştı");
}
static void metot1(int x, int y)
{
    Console.WriteLine("2. metot çalıştı");
}
static void metot1(string x , string y)
{
    Console.WriteLine("3. metot çalıştı");
}
static void Main(string[] args)
{
    metot1("deneme", "deneme");
    metot1(5, 6);
    metot1(5.5f, 6.6f);
}
}

/////////////

class program //SINAVDA BÖYLE ÇIKAR DEDİİİ!!! EKRANDA NE ÇIKAR??
{
static void metot1(int x, int y, double z)
{
    Console.WriteLine("1. metot çalıştı");
}
static void metot1(int x, int y)
{
    Console.WriteLine("2. metot çalıştı");
}
static void metot1(int x, int y, int z)
{
    Console.WriteLine("3. metot çalıştı");
}
static void Main(string[] args)
    {
        metot1(1, 2, 3);
        metot1(1, 2);
        metot1(1, 2, 3.0);
    }
}

///////////////

