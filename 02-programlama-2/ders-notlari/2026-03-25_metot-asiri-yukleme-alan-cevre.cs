// Programlama II ders içi alıştırmalar (parçalar halinde, tek dosya olarak derlenmeyebilir)

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Kare alanı: " + Alan(5));
        Console.WriteLine("Dikdörtgen alanı: " + Alan(5, 10));
        Console.WriteLine("Kare çevresi: " + Cevre(5));
        Console.WriteLine("Dikdörtgen çevresi: " + Cevre(5, 10));
        Console.WriteLine("Üçgen çevresi: " + Cevre(5, 10, 15));
    }

    static double Alan(double kenar)
    {
        return kenar * kenar;
    }

    static double Alan(double uzunKenar, double kisaKenar)
    {
        return uzunKenar * kisaKenar;
    }
    static double Cevre(double taban, double yukseklik, double aaaa)
    {
        return taban + yukseklik + aaaa;
    }
    static double Cevre(double taban, double yukseklik)
    {
        return (taban + yukseklik) * 2;
    }
    static double Cevre(double kenar)
    {
        return kenar * 4;
    }
}

////////////////

using System;

class Program
{
    static void Main()
    {
        // 1. Durum: Sadece iki çay içtik. (Metoda 2 tane sayı fırlatıyoruz)
        int cayHesabi = HesapTopla(15, 15);
        Console.WriteLine("Çay hesabı: " + cayHesabi + " TL");

        // 2. Durum: Masayı donattık. (Metoda 6 tane sayı fırlatıyoruz)
        int yemekHesabi = HesapTopla(150, 45, 20, 15, 15, 30);
        Console.WriteLine("Yemek hesabı: " + yemekHesabi + " TL");

        // 3. Durum: Kafeye girdik ama bir şey almadan çıktık. (Hiç sayı göndermiyoruz)
        int sifirHesap = HesapTopla();
        Console.WriteLine("Aç kaldık: " + sifirHesap + " TL");
    }

    // İşte params'ın şov yaptığı metot burası!
    // "Bana istediğin kadar int (sayı) yolla, ben hallederim" diyor.
    static int HesapTopla(params int[] fiyatlar)
    {
        int toplam = 0;
        
        // Gönderdiğin sayıları arka planda bir torbaya (diziye) koydu bile.
        // Şimdi o torbanın içindekileri tek tek çıkarıp topluyoruz.
        foreach (int fiyat in fiyatlar)
        {
            toplam += fiyat;
        }
        
        return toplam;
    }
}

//////////////////////