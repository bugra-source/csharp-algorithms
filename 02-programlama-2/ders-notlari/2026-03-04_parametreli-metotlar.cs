// Programlama II ders içi alıştırmalar (parçalar halinde, tek dosya olarak derlenmeyebilir)

//x*x + 3y + z denkleminin çözümünü veren metot parametre almalı ve geri dönüş değeri olmalı.

using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Lütfen x, y ve z değerlerini sırayla giriniz:");
        Console.Write("x: ");
        double x = Convert.ToDouble(Console.ReadLine());
        Console.Write("y: ");
        double y = Convert.ToDouble(Console.ReadLine());
        Console.Write("z: ");
        double z = Convert.ToDouble(Console.ReadLine());

        double sonuc = Cozum(x, y, z);
        Console.WriteLine($"2x + 3y + z denkleminin sonucu: {sonuc}");
    }
    static double Cozum(double x, double y, double z)
    {
        return x * x + 3 * y + z;
    }
}

////////////////////7

//kullanıcının girdiği metni kullanıcının seçtiği renkte ekrana metotlar ile yazdıran program rgb

using System;

class Program
{
    static void Main(string[] args)
    {
     Console.Write("Metni giriniz: ");
     string metin = Console.ReadLine();
        Console.Write("Renk seçiniz (kırmızı, yeşil, mavi ..): ");
        string renk = Console.ReadLine().ToLower();
        Console.ForegroundColor = RenkSec(renk);
        Console.WriteLine(metin);   
    }
    static ConsoleColor RenkSec(string renk)
    {
        switch (renk)
        {
            case "kırmızı":
                return ConsoleColor.Red;
            case "yeşil":
                return ConsoleColor.Green;
            case "mavi":
                return ConsoleColor.Blue;
            case "sarı":
                return ConsoleColor.Yellow;
            case "cyan":
                return ConsoleColor.Cyan;
            case "magenta":
                return ConsoleColor.Magenta;  
            default:
                return ConsoleColor.White;
        }
    }
}

/////////////

//kullanıcının girdiği metni kullanıcının seçtiği renkte ekrana metotlar ile yazdıran program rgb

using System;

class Program
{
    static void Main(string[] args)
    {
     Console.Write("Metni giriniz: ");
     string metin = Console.ReadLine();
        Console.Write("Renk seçiniz (kırmızı, yeşil, mavi ..): ");
        string renk = Console.ReadLine().ToLower();
        Console.ForegroundColor = RenkSec(renk);
        Console.WriteLine(metin);   
    }
    static ConsoleColor RenkSec(string renk)
    {
        switch (renk)
        {
            case "kırmızı":
                return ConsoleColor.Red;
            case "yeşil":
                return ConsoleColor.Green;
            case "mavi":
                return ConsoleColor.Blue;
            case "sarı":
                return ConsoleColor.Yellow;
            case "cyan":
                return ConsoleColor.Cyan;
            case "magenta":
                return ConsoleColor.Magenta;  
            default:
                return ConsoleColor.White;
        }
    }
}

////////////////

//int olarak verilen sayıyı tersine metotlarla çeviren program
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Lütfen bir sayı giriniz:");
        int sayi = Convert.ToInt32(Console.ReadLine());
        int tersSayi = TersineCevir(sayi);

        Console.WriteLine("Ters çevrilmiş sayı: " + tersSayi);
    }
    static int TersineCevir(int sayi)
    {
        int tersSayi = 0;

        while (sayi > 0)
        {
            int basamak = sayi % 10;
            tersSayi = tersSayi * 10 + basamak;
            sayi /= 10;
        }

        return tersSayi;
    }
}
////