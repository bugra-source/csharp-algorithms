// Programlama II ders içi alıştırmalar (parçalar halinde, tek dosya olarak derlenmeyebilir)

//Girilen sayının faktoriyelini hesaplayan program, özyinelemeli recursive metot kullanarak yap.
using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Faktoriyelini hesaplamak istediğiniz sayıyı giriniz:");
        int sayi = Convert.ToInt32(Console.ReadLine());
        int sonuc = Faktoriyel(sayi);
        Console.WriteLine($"{sayi}! = {sonuc}");
    }
    static int Faktoriyel(int n)
    {
        if (n==0 || n==1)
        {
            return 1;
        }
        else
        {
            return n * Faktoriyel(n - 1);
        }
    }
}

///////////////

using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Dik üçgenin kenarlarını giriniz:");
        double kenar1 = Convert.ToDouble(Console.ReadLine());
        double kenar2 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"Üçgenin hipotenüsü: {HipotenusHesapla(kenar1, kenar2)}");
    }
    static double HipotenusHesapla(double kenar1, double kenar2)
    {
        return Math.Sqrt(Math.Pow(kenar1,2) + Math.Pow(kenar2,2));
    }
}
 

///////////////

//Bir araba sınıfı tanımlayınız. Sınıfın birden fazla marka,renk,yıl ve hız özellikleri olsun. gaz ve fren metotları olsun. bu sınıfı kullanarak bir araba oluşturunuz ve gaz ve fren metotlarını kullanarak hızını değiştiriniz.
using System;

class Araba
{
    public string Marka;
    public string Renk;
    public int Yil;
    
    public int hiz = 0;

    static void Main(string[] args)
    {
        Random rnd = new Random();
        Araba araba1 = new Araba();
        string[] markalar = { "Toyota", "Honda", "Ford", "BMW", "Mercedes" };
        string[] renkler = { "Kırmızı", "Sarı", "Sarı", "Beyaz", "Mavi" };
        araba1.Marka = markalar[rnd.Next(markalar.Length)];
        araba1.Renk = renkler[rnd.Next(renkler.Length)];
        araba1.Yil = rnd.Next(2010, 2023);

        Console.WriteLine($"Araba Markası: {araba1.Marka}");
        Console.WriteLine($"Araba Rengi: {araba1.Renk}");
        Console.WriteLine($"Araba Yılı: {araba1.Yil}");
        while (true)
        {

        Console.WriteLine("Araba hızını belirleyin.(+/- 10 km/s)");
          string karakter = Console.ReadLine();
          if (karakter == "+")
          {
              araba1.Gaz();
          }
          else if (karakter == "-")
          {
              araba1.Fren();
          }
          else
          {
              Console.WriteLine("Geçersiz karakter. Lütfen '+' veya '-' girin.");
          }
    }

}

        public void Gaz()
        {
            hiz += 10;
            Console.WriteLine($"Gaz verildi. Hız: {hiz} km/s");
        }

        public void Fren()
        {
            if (hiz >= 10)
            {
                hiz -= 10;
                Console.WriteLine($"Fren yapıldı. Hız: {hiz} km/s");
            }
            else
            {
                Console.WriteLine("Araba durdu.");
                hiz = 0;
            }
        }
    }

/////////////////////

