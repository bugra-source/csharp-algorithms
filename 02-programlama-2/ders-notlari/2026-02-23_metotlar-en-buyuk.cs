// Programlama II ders içi alıştırmalar (parçalar halinde, tek dosya olarak derlenmeyebilir)

class Program
{
static int Enbuyuk2(int a,int b)
{
    if (a > b)
        return a;
    else
        return b;
}
static int Enbuyuk3(int a, int b, int c)
{
    return Enbuyuk2(a,Enbuyuk2(b,c));
}
static void Main(string[] args)
{
    int sayi1,sayi2,sayi3;
    Console.WriteLine("1.sayıyı giriniz:");
    sayi1 = int.Parse(Console.ReadLine());
    Console.WriteLine("2.sayıyı giriniz:");
    sayi2 = int.Parse(Console.ReadLine());
    Console.WriteLine("3.sayıyı giriniz:");
    sayi3 = int.Parse(Console.ReadLine());
    int max = Enbuyuk3(sayi1,sayi2,sayi3);
    Console.WriteLine("En büyük sayı: {0}", max);
    Console.ReadLine();
}
}

////////////////////

//yarıçapı klavyeden girilen dairenin metot kullanarak alanını ve çevresini hesaplayan program
using System;
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Dairenin yarıçapını girin: ");
            double yaricap = Convert.ToDouble(Console.ReadLine());

            double alan = DaireAlani(yaricap);
            double cevre = DaireCevresi(yaricap);

            Console.WriteLine($"Dairenin alanı: {alan}");
            Console.WriteLine($"Dairenin çevresi: {cevre}");
        }
        static double DaireAlani(double r)
        {
            return Math.PI * r * r;
        }
        static double DaireCevresi(double r)
        {
            return 2 * Math.PI * r;
        }
    }

////////////////////

//klavyeden girilen iki sayı arasındaki sayıların 3 ile tam bölünüp 5 ile bölünmeyen çift sayıların toplamını metotlarla bulan program
using System;
    class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Lütfen ilk sayıyı giriniz: ");
        int sayi1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Lütfen ikinci sayıyı giriniz: ");
        int sayi2 = Convert.ToInt32(Console.ReadLine());
        int toplam = toplam1(sayi1, sayi2);
        Console.WriteLine($"3 ile tam bölünüp 5 ile bölünmeyen çift sayıların toplamı: {toplam}");
    }
    static int toplam1(int a, int b)
    {
        int toplam1 = 0;
        for (int i = a; i <= b; i++)
        {
            if (i % 3 == 0 && i % 5 != 0 && i % 2 == 0)
            {
                toplam1 += i;
            }
        }
        return toplam1;
    }
}

////////////////

//klavyeden girilen iki sayı arasındaki sayıların 3 ile tam bölünüp 5 ile bölünmeyen çift sayıların toplamını metotlarla bulan program
using System;
    class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Lütfen ilk sayıyı giriniz: ");
        int sayi1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Lütfen ikinci sayıyı giriniz: ");
        int sayi2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Lütfen yapmak istediğiniz işlemi seçiniz: (t)oplama, (ç)ıkarma, (h)aritmetik ortalama");
        string islem = Console.ReadLine();
        int sonuc = para1(sayi1, sayi2, islem);
        Console.WriteLine("Sonuç: " + sonuc);
    }
    static int para1(int a, int b,string islem)
    {
         if (a > b)
        {
            int c = a;
            a = b;
            b = c;
        }
        if (islem == "t")
        {
            int toplam = 0;
            for (int i = a; i <= b; i++)
            {
                if (i % 3 == 0 && i % 5 != 0 && i % 2 == 0)
                {
                    toplam += i;
                }
            }            return toplam;
        }
         if (islem == "ç")
        {
            int toplam = 0;
            for (int i = a; i <= b; i++)
            {
                if (i % 3 == 0 && i % 5 != 0 && i % 2 != 0)
                {
                    toplam += i;
                }
            }
            return toplam;
        }
         if (islem == "h")
        {
            int toplam = 0;
            for (int i = a; i <= b; i++)
            {
                if (i % 3 == 0 && i % 5 != 0)
                {
                    toplam += i;
                }
            }
        }     return 0;
    }
}

/////////////////7
