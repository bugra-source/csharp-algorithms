using System;

namespace KutuphaneSistemi
{
    class Kitap
    {
        
        public string Ad { get; set; }
        public string Yazar { get; set; }

        public int KitapNo { get; private set; }
        public double Fiyat { get; private set; }

        public Kitap()
        {
            Ad = "Yok";
            Yazar = "Yok";
            KitapNo = 0;
            Fiyat = 0.0;
        }
        public Kitap(string ad, string yazar, int kitapNo, double fiyat)
        {
            Ad = ad;
            Yazar = yazar;
            KitapNo = kitapNo;
            Fiyat = fiyat;
        }

        public Kitap(string ad, string yazar)
        {
            Ad = ad;
            Yazar = yazar;
            KitapNo = new Random().Next(1000, 9999); 
            Fiyat = 50.0; 
        }

        public Kitap(Kitap kopyalanacakKitap)
        {
            Ad = kopyalanacakKitap.Ad;
            Yazar = kopyalanacakKitap.Yazar;
            KitapNo = kopyalanacakKitap.KitapNo;
            Fiyat = kopyalanacakKitap.Fiyat;
        }

        ~Kitap()
        {
            Console.WriteLine($"'{Ad}' adlı kitap bellekten siliniyor...");
        }

        public void BilgileriYazdir()
        {
            Console.WriteLine($"Kitap No: {KitapNo} | Ad: {Ad} | Yazar: {Yazar} | Fiyat: {Fiyat} TL");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            Kitap kitap1 = new Kitap();
            
            Kitap kitap2 = new Kitap("Suç ve Ceza", "Dostoyevski", 1001, 120.50);
    
            Kitap kitap3 = new Kitap("1984", "George Orwell");

            Kitap kopyaKitap = new Kitap(kitap2);
            kopyaKitap.Ad = "Suç ve Ceza (Özel Basım)"; 

            Console.WriteLine("Sistemdeki Kitaplar:");
            kitap1.BilgileriYazdir();
            kitap2.BilgileriYazdir();
            kitap3.BilgileriYazdir();
            kopyaKitap.BilgileriYazdir();

            SilinecekNesneyiOlustur();

            GC.Collect();
            GC.WaitForPendingFinalizers(); 

            Console.WriteLine("Program sonlanıyor.");
            Console.ReadLine();
        }

        static void SilinecekNesneyiOlustur()
        {
            Kitap geciciKitap = new Kitap("Geçici Roman", "Bilinmeyen", 9999, 10);
            Console.WriteLine($"\n'{geciciKitap.Ad}' oluşturuldu");
        }
    }
}