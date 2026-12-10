// Programlama II ders içi alıştırmalar (parçalar halinde, tek dosya olarak derlenmeyebilir)

static int Toplam(params int[] sayılar)
{
    if (sayılar.Length == 0)
        return 0;
    int toplam = 0;
    foreach (int sayi in sayılar)
        toplam += sayi;
    return toplam;
}
static void Main(string[] args)
{
    Console.WriteLine(Toplam());
    Console.WriteLine(Toplam(5));
    Console.WriteLine(Toplam(5,10));
    Console.WriteLine(Toplam(5,10,15));
    Console.WriteLine(Toplam(5,10,15,30,50));
}

///////////////

static int Islem(string a,params int[]sayilar)
{
    if (a == "carp")
    {
        if (sayilar.Length == 0)
            return 1;
        int carpim = 1;
        foreach (int i in sayilar)
            carpim *= i;
        return carpim;
    }
    else if (a == "topla")
    {
        if (sayilar.Length == 0)
            return 0;
        int toplam = 0;
        foreach (int i in sayilar)
            toplam += i;
        return toplam;
    }
    else return 0;
}
static void Main()
{
    Console.WriteLine(Islem("topla", 3, 4, 7, 8));
    Console.WriteLine(Islem("carp", 5, 23, 6));
}

/////////////////

static void Yaz(int bicim,params object[] degerler)
{
    if (degerler.Length == 0)
    return;
    if (bicim == 0)
    foreach (object deger in degerler)
    Console.WriteLine(deger.ToString()+" ");
    else
     foreach (object deger in degerler)
     Console.Write(deger.ToString()+" ");
}
static void Main(string[] args)
{
    Yaz(0, "Merhaba", 2,25f,26.5);
    Yaz(0,1 ,2,3,'c');
    Yaz(1);
    Console.ReadLine();
}

/////////////////

class Program
{
static void Yaz(int a,params object[] o)
{
    Console.WriteLine("1. metot");
}
static void Yaz(int a,object b)
{
    Console.WriteLine("2. metot");
}
static void Main(string[] args)
{
    Yaz(5, 10);
    Yaz(5, 10,15);
    Console.ReadLine();
}
}

/////////////////

using System;
class program
{
    static void Main(string[] args)
    {
        Console.WriteLine("İşlem tercihi giriniz (+, -, *, /):");
        string islemTercihi = Console.ReadLine();
        Console.WriteLine("Kaç adet sayı gireceksiniz?");
        int sayiAdedi = Convert.ToInt32(Console.ReadLine());
        double[] sayilar = new double[sayiAdedi];
        for (int i = 0; i < sayiAdedi; i++)
        {
            Console.WriteLine($"Sayı {i + 1} giriniz:");
            sayilar[i] = Convert.ToDouble(Console.ReadLine());
        }
        double sonuc = Hesapla(islemTercihi, sayilar);
        Console.WriteLine($"Sonuç: {sonuc}");
    }
    static double Hesapla(string islemTercihi, params double[] sayilar)
    {
        double sonuc =0;
        switch (islemTercihi)
        {
            case "+":
                foreach (double sayi in sayilar)
                {
                    sonuc += sayi;
                }
                break;
            case "-":
                sonuc = sayilar[0];
                for (int i = 1; i < sayilar.Length; i++)
                {
                    sonuc -= sayilar[i];
                }
                break;
            case "*":
                sonuc = 1;
                foreach (double sayi in sayilar)
                {
                    sonuc *= sayi;
                }                                                             //(SINAVDA ÇIKABİLİR!)
                break;
            case "/":
                sonuc = sayilar[0];
                for (int i = 1; i < sayilar.Length; i++)
                {
                    if (sayilar[i] == 0)
                    {
                        Console.WriteLine("Sıfıra bölme hatası!");
                        return 0;
                    }
                    else
                    {
                        sonuc /= sayilar[i];
                    }
                }
                break;
            default:
                Console.WriteLine("Geçersiz işlem tercihi!");
                return 0;
        }
        return sonuc;
    }
}

/////////////////

//Hesapla isimli metot tanimlayiniz.
    //İşlem tercihi ve iki parametre
    // işlem tercihi ve üc parametre
    // İslem tercihi ve değişken sayıda parametre alabilir yapıda tasarlansın.
    //İslem tercihi: "+" girilirse sayilar toplansin
    //"-"girilirse çikarlsın
    //"*" girilirse çarpilsin
    //"/" girilirse bölünsün.Örnek a/ b/c.  Payda kısmina sifir geliyorsa program uyarı versin


    static void Hesapla(string islem, int sayi1, int sayi2)
    {
        float sonuc;
        if (islem == "+")
            sonuc = sayi1 + sayi2;
        else if (islem == "-")
            sonuc = sayi1 - sayi2;
        else if (islem == "*")
            sonuc = sayi1 * sayi2;
        else if (islem == "/")
        {
            if (sayi2 == 0)
            {
                Console.WriteLine("Payda kısmına sıfır giremezsiniz");
                return;
            }
            else
                sonuc = (float)sayi1 / sayi2;                                               //(SINAVDA ÇIKABİLİR!)
        }
        else                                                                
        {
            Console.WriteLine("Hatalı işlem girişi !!!!!");
            return;
        }
        Console.WriteLine("İşlem sonucu : " + sonuc);

    }
    static void Hesapla(string islem, int sayi1, int sayi2, int sayi3)
    {
        float sonuc;
        if (islem == "+")
            sonuc = sayi1 + sayi2 + sayi3;
        else if (islem == "-")
            sonuc = sayi1 - sayi2 - sayi3;
        else if (islem == "*")
            sonuc = sayi1 * sayi2 * sayi3;
        else if (islem == "/")
        {
            if (sayi2 == 0 || sayi3 == 0)
            {
                Console.WriteLine("Payda kısmına sıfır giremezsiniz");
                return;
            }
            else
                sonuc = (float)sayi1 / sayi2 / sayi3;
        }
        else
        {
            Console.WriteLine("Hatalı işlem girişi !!!!!");
            return;
        }
        Console.WriteLine("İşlem sonucu : " + sonuc);

    }
    static void Hesapla(string islem, params int[] dizi)
    {
        float sonuc = dizi[0];
        int sıfırkontrol = 0;
        if (islem == "+")
        {
            for (int i = 1; i < dizi.Length; i++)
                sonuc += dizi[i];
        }
        else if (islem == "-")
            for (int i = 1; i < dizi.Length; i++)
                sonuc -= dizi[i];
        else if (islem == "*")
            for (int i = 1; i < dizi.Length; i++)
                sonuc *= dizi[i];
        else if (islem == "/")
        {
            for (int i = 1; i < dizi.Length; i++)
            {
                if (dizi[i] == 0)
                    sıfırkontrol++;
            }
            if (sıfırkontrol != 0)
            {
                Console.WriteLine("Payda kısmına sıfır giremezsiniz");
                return;
            }
            else
                for (int i = 1; i < dizi.Length; i++)
                    sonuc /= dizi[i];
        }
        else
        {
            Console.WriteLine("Hatalı işlem girişi !!!!!");
            return;
        }
        Console.WriteLine("İşlem sonucu : " + sonuc);

    }

    static void Main(string[] args)
    {
        Hesapla("+", 5, 10);
        Hesapla("*", 5, 10, 15);
        Hesapla("/", 100, 5, 2);
        Hesapla("/", 100, 0, 2);
        Hesapla("-", 100, 5, 2, 10);
        Hesapla(")", 5, 10, 15, 20);


    }

////////////////

