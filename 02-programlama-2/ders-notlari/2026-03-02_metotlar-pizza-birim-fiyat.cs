// Programlama II ders içi alıştırmalar (parçalar halinde, tek dosya olarak derlenmeyebilir)

//Örnek: Çap ve fiyat bilgileri klavyeden girilen küçük ve büyük pizzanın hangisinin daha ekonomik olduğunu metotlarla hesaplayan program, birim_fiyat(float cap_par, float fiyat_par) Sınav Tarzı!!

using System;
class Program
{
static void Main(string[] args)
{   
    Console.WriteLine("Küçük pizzanın çapını giriniz:");
    double kucuk_cap = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Küçük pizzanın fiyatını giriniz:");
    double kucuk_fiyat = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine("Büyük pizzanın çapını giriniz:");
    double buyuk_cap = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Büyük pizzanın fiyatını giriniz:");
    double buyuk_fiyat = Convert.ToDouble(Console.ReadLine());

    double kucuk_birim_fiyat = birim_fiyat(kucuk_cap, kucuk_fiyat);
    double buyuk_birim_fiyat = birim_fiyat(buyuk_cap, buyuk_fiyat);

    if (kucuk_birim_fiyat < buyuk_birim_fiyat)
    {
        Console.WriteLine("Küçük pizza daha ekonomiktir.");
    }
    else if (buyuk_birim_fiyat < kucuk_birim_fiyat)
    {
        Console.WriteLine("Büyük pizza daha ekonomiktir.");
    }
    else
    {
        Console.WriteLine("Her iki pizza da aynı ekonomik değere sahiptir.");
    }
}

static double birim_fiyat(double cap_par, double fiyat_par)
{
    double yaricap = cap_par / 2;
    double alan = Math.PI * Math.Pow(yaricap, 2);
    return fiyat_par / alan;
}
}

////////////////7

 // klavyeden girilen bir iki yarıçap arasındaki değerler için çevre ve alan hesabını yapınız, çevre ve alan isimnde iki metot tanımlayarak programı yazınız.

using System;
class Program
{
    static void Main(string[] agrs)
    {
        Console.WriteLine("Yarıçap değerlerini aralık olarak giriniz:");
        Console.Write("Başlangıç yarıçapı: ");
        double baslangic = Convert.ToDouble(Console.ReadLine());
        Console.Write("Bitiş yarıçapı: ");
        double bitis = Convert.ToDouble(Console.ReadLine());

        for (double yaricap = baslangic; yaricap <= bitis; yaricap += 0.5)
        {
            double cevre = Cevre(yaricap);
            double alan = Alan(yaricap);
            Console.WriteLine($"Yarıçap: {yaricap}, Çevre: {cevre}, Alan: {alan}");
        }
    }
    static double Cevre(double yaricap)
    {
        return 2 * Math.PI * yaricap;
    }
    static double Alan(double yaricap)
    {
        return Math.PI * Math.Pow(yaricap, 2);
    }
}

//////////////////

static void DiziYaz(int[] dizi_yaz,int secim)
{
    if  (secim == 1)
    {
        foreach (int sayi in dizi_yaz)
        {
            Console.Write(sayi+" ");
        }
    }
    else
    {
        foreach (int sayi in dizi_yaz)
        {
            Console.WriteLine(sayi);
        }
    }
    Console.ReadLine();
}

////////////////

using System;
class Program
{
static void DiziYaz(int[] dizi_yaz,int secim)
{
    if  (secim == 1)
    {
        foreach (int sayi in dizi_yaz)
        {
            Console.Write(sayi+" ");
        }
    }
    else
    {
        foreach (int sayi in dizi_yaz)
        {
            Console.WriteLine(sayi);
        }
    }
    Console.ReadLine();
}

static void Main(string[] args)
{
    int boyut,maks,tercih;
    Console.WriteLine("Dizinin boyutunu giriniz:");
    boyut = Convert.ToInt32(Console.ReadLine());

    int[] dizi = new int [boyut];
    Random rnd = new Random();
    
    for (int i=0;i<boyut;i++)
    {
        dizi[i] = rnd.Next(1,100);
    }
    Console.WriteLine("Diziyi yazdırma tercihi (1:Yanyana, 2:Alt alta):");
    tercih = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Tek mi çift mi yazdırmak istersiniz? (1:Tek, 2:Çift):");
    int tek_cift = Convert.ToInt32(Console.ReadLine());
    Console.ReadLine();
    Console.Write("maksimum:");
    Console.WriteLine(maks = Maksimum(dizi));
    DiziYaz(dizi,tercih);

}
static int Maksimum(int[] dizi)
{
    int maks = dizi[0];
    foreach (int sayi in dizi)
    {
        if (sayi > maks)
        {
            maks = sayi;
        }
    }
    return maks;
}
static int tek_cift(int[] dizi,int tek_cift)
{
    int sayac = 0;
    foreach (int sayi in dizi)
    {
        if (tek_cift == 1 && sayi % 2 != 0)
        {
            int sayi1 = sayi;
            if (sayi1 > sayac)
            {
                sayac = sayi1;
                     if (tek_cift == 1)
                      {
                        Console.Write("Tek sayıların en büyüğü:");
                        Console.WriteLine(sayi1);
                      }
            }
        }
        else if (tek_cift == 2 && sayi % 2 == 0)
        {
            int sayi2 = sayi;
            if (sayi2 > sayac)
            {
                sayac = sayi2;
                Console.WriteLine("Çift sayıların en büyüğü:");
                Console.WriteLine(sayi2);
            }
        }
    }
    return sayac;
}
}

///////////////

