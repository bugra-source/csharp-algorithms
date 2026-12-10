// Programlama II ders içi alıştırmalar (parçalar halinde, tek dosya olarak derlenmeyebilir)

public class Drone
    {
        public string DroneKodu { get; set; }
        public double MaksimumTasimaKapasitesi { get; set; }
        public double MevcutYuk { get; set; }
        public int PilSeviyesi { get; set; }
        public double MaksimumUcusMenzili { get; set; }
        public bool OncelikliTeslimatModu { get; set; }

        // + Operatörü
        public static Drone operator +(Drone drone, double eklenecekYuk)
        {
            if (drone.MevcutYuk + eklenecekYuk > drone.MaksimumTasimaKapasitesi)
            {
                Console.WriteLine("Hata: Maksimum taşıma kapasitesi aşıldı! Yük eklenemedi.");
            }
            else
            {
                drone.MevcutYuk += eklenecekYuk;
            }

            return drone;
        }

        // - Operatörü
        public static Drone operator -(Drone drone, double cikarilacakYuk)
        {
            if (drone.MevcutYuk - cikarilacakYuk < 0)
            {
                Console.WriteLine("Hata: Mevcut yük 0'ın altına düşemez! Yük boşaltılamadı.");
            }
            else
            {
                drone.MevcutYuk -= cikarilacakYuk;
            }

            return drone;
        }

        // ++ Operatörü
        public static Drone operator ++(Drone drone)
        {
            drone.PilSeviyesi += 10;
            if (drone.PilSeviyesi > 100)
                drone.PilSeviyesi = 100;

            return drone;
        }

        // -- Operatörü
        public static Drone operator --(Drone drone)
        {
            drone.PilSeviyesi -= 10;
            if (drone.PilSeviyesi < 0)
                drone.PilSeviyesi = 0;

            return drone;
        }

        // > ve < Operatörleri (Birlikte kullanılır)
        public static bool operator >(Drone d1, Drone d2)
        {
            double d1Kalan = d1.MaksimumTasimaKapasitesi - d1.MevcutYuk;
            double d2Kalan = d2.MaksimumTasimaKapasitesi - d2.MevcutYuk;

            return d1Kalan > d2Kalan;
        }
        public static bool operator <(Drone d1, Drone d2)
        {
            double d1Kalan = d1.MaksimumTasimaKapasitesi - d1.MevcutYuk;
            double d2Kalan = d2.MaksimumTasimaKapasitesi - d2.MevcutYuk;

            return d1Kalan < d2Kalan;
        }

        // == ve != Operatörleri
        public static bool operator ==(Drone d1, Drone d2)
        {
            return d1.DroneKodu == d2.DroneKodu;
        }

        public static bool operator !=(Drone d1, Drone d2)
        {
            return d1.DroneKodu != d2.DroneKodu;
        }

        // true ve false Operatörleri
        public static bool operator true(Drone drone)
        {
            return drone.PilSeviyesi > 30 && drone.MevcutYuk <= drone.MaksimumTasimaKapasitesi;
        }

        public static bool operator false(Drone drone)
        {
            return drone.PilSeviyesi <= 30 || drone.MevcutYuk > drone.MaksimumTasimaKapasitesi;
        }

        // Explicit Conversion (Drone -> int)
        public static explicit operator int(Drone drone)
        {
            return drone.PilSeviyesi;
        }

        // Implicit Conversion (string -> Drone)
        public static implicit operator Drone(string kod)
        {
            return new Drone
            {
                DroneKodu = kod,
                MaksimumTasimaKapasitesi = 15.0,
                MevcutYuk = 0.0,
                PilSeviyesi = 100,
                MaksimumUcusMenzili = 10.0,
                OncelikliTeslimatModu = false
            };
        }
        public void Yazdır()
        {
            Console.WriteLine("--- Drone Bilgileri ---");
            Console.WriteLine($"Drone Kodu         : {DroneKodu}");
            Console.WriteLine($"Taşıma Durumu      : {MevcutYuk} kg / {MaksimumTasimaKapasitesi} kg");
            Console.WriteLine($"Pil Seviyesi       : %{PilSeviyesi}");
            Console.WriteLine($"Maks. Uçuş Menzili : {MaksimumUcusMenzili} km");
            Console.WriteLine($"Öncelikli Teslimat : {(OncelikliTeslimatModu ? "Aktif" : "Pasif")}");
            Console.WriteLine("-----------------------");
        }
        class Program
        {
            static void Main(string[] args)
            {
                // Implicit Conversion (string -> Drone)
                Drone d1 = "DRN-500";
                Drone d2 = "DRN-501";

                d1.MaksimumTasimaKapasitesi = 25.0;
                d2.MaksimumTasimaKapasitesi = 25.0;

                // + ve - Operatörleri
                d1 = d1 + 10; // 10 kg yük eklendi
                d1 = d1 - 2;  // 2 kg çıkarıldı

                // ++ ve -- Operatörleri
                d1--; // Pil %10 azaldı
                d2++; // Pil %10 arttı (Zaten 100 olduğu için 100 kalacak)

                // Ekrana yazdırma
                d1.Yazdır();

                // > ve < Operatörleri
                Console.WriteLine($"d1'in kalan boş kapasitesi d2'den büyük mü? {d1 > d2}");

                // == ve != Operatörleri
                Console.WriteLine($"d1 ve d2 drone kodları aynı mı? {d1 == d2}");

                // true ve false Operatörleri
                if (d1)
                {
                    Console.WriteLine("d1 drone'u aktif (Şartlar sağlanıyor).");
                }

                //  Explicit Conversion (Drone -> int)
                int d1Pil = (int)d1;
                Console.WriteLine($"d1 Pil Seviyesi (int formatında): {d1Pil}");

                Console.ReadLine();
            }
        }
    }
}
//////////////

class Program1
{
    static void Main(string[] args)
    {
        Dizi a = new Dizi(-5, 9, 12, -7, 6, 0);
        Dizi b = new Dizi(3, 8, 14, -1, 9, 2);
        Dizi c = a + b;
    }
}
class Dizi
{
    public int[] dizi;
    public Dizi(params int[] dizi_par)
    {
        dizi = dizi_par;
    }
    public static Dizi operator +(Dizi a_par,Dizi b_par)
    {
        int[] toplam = new int[a_par.dizi.Length];
        for (int i = 0; i < a_par.dizi.Length; i++)
        {
            toplam[i] = a_par.dizi[i] + a_par.dizi[i];
        }
        return new Dizi(toplam);
    }
    public void Yaz()
    {
        foreach (int s in dizi)
        {
            Console.Write(s + " ");
        }
        Console.WriteLine();
    }
}
class Program2
{
    public static void Main()
    {
        Dizi d1 = new Dizi(-5, 9, 12, -7, 6, 8);
        Dizi d2 = new Dizi(3, 8, 14, -1, 9, 2);
        Dizi t = d1 + d2;

        t.Yaz();
    }
}

//////////////////

namespace ornek
{
    class Dizi
    {
        private int[] elemanlar;

        // Parametre olarak gelen değerleri diziye atan constructor
        public Dizi(params int[] degerler)
        {
            elemanlar = new int[degerler.Length];
            for (int i = 0; i < degerler.Length; i++)
            {
                elemanlar[i] = degerler[i];
            }
        }

        // + operatörünün aşırı yüklenmesi (operator overloading)
        public static Dizi operator +(Dizi d1, Dizi d2)
        {
            int uzunluk = d1.elemanlar.Length;
            int[] sonuc = new int[uzunluk];

            for (int i = 0; i < uzunluk; i++)
            {
                sonuc[i] = d1.elemanlar[i] + d2.elemanlar[i];
            }

            return new Dizi(sonuc);
        }

        // Diziyi ekrana yazdıran metot
        public void Yaz()
        {
            for (int i = 0; i < elemanlar.Length; i++)
            {
                Console.Write(elemanlar[i] + " ");
            }
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Dizi a = new Dizi(-5, 9, 12, -7, 6, 0);
            Dizi b = new Dizi(3, 8, 14, -1, 9, 2);
            Dizi c = a + b;

            Console.Write("a dizisi: ");
            a.Yaz();

            Console.Write("b dizisi: ");
            b.Yaz();

            Console.Write("c = a + b : ");
            c.Yaz();

            Console.ReadLine();
        }
    }
}

/////////////

#region
 ////static yapıcı mrtot ekranda ne çıkar sorusu çıkabilir !!!!   

 //static class MatematikselIslem
 //{

 //    public static int topla(int a, int b)
 //    {
 //        return a + b;
 //    }   
 //    public static int carp(int a, int b)
 //    {
 //        return a * b;
 //    }
 //    //const elemanlar olarak otomatik olarak static olarak oluşturulur.
 //            public const double pi = 3.14;  
 //}

 //class Yeni//sonradan eklendi
 //{
 //    readonly public int[] dizi = { 1, 8, 14 };
 //    readonly public object sayi1 = 77;
 //    public readonly static object sayi2 = 77;
 //    public const double pı = 3.14;      
 //}

 //class Program
 //{
 //    static void Main(string[] args)
 //    {
 //        Yeni y1 = new Yeni();
 //        Console.WriteLine(y1.dizi[0]);
 //        Console.WriteLine(y1.sayi1);
 //        //y1.sayi1 = 88; //readonly olduğu için hata verir
 //        //Console.WriteLine(y1.sayi2);   //static olduğu için sınıf adıyla erişilir
 //        Console.WriteLine(Yeni.sayi2);

 //        //sınıf static olduğundan aşağıdaki nesne tanımlaması geçersizzdir
 //        //MatematikselIslem m = new MatematikselIslem(); //hata verir
 //        ////Console.WriteLine(MatematikselIslem.carp(2,8));
 //        ////Console.WriteLine(MatematikselIslem.pi);
 //    }

 //}
 #endregion


 #region
 //klasik sorulardan birisi operatör aşırı yükleme .
 //bu kodddan soru gelir .
 class Kompleks
 {
     private double mGercek;
     private double mSanal;

     public double Gercek
     {
         get { return mGercek; }
         set { mGercek = value; }
     }
     public double Sanal
     {
         get { return mSanal; }
         set { mSanal = value; }
     }
     public Kompleks(double a, double b)
     {
         mGercek = a;
         mSanal = b;
     }
     public Kompleks()
     {
         mGercek = 0;
         mSanal = 0;
     }
     public Kompleks(Kompleks a)
     {
         mGercek = a.Gercek;
         mSanal = a.Sanal;
     }
     public void yazdir()
     {
         if(mSanal > 0 )
             Console.WriteLine("{0} + j{1}",mGercek,mSanal);
         else 
             Console.WriteLine("{0} - j{1}",mGercek,-mSanal);
         Console.ReadLine();
     }
     //iki kompleks sayının toplanması için
     public static Kompleks operator + (Kompleks a, Kompleks b)
     {
         double GercekToplam = a.Gercek + b.Gercek;
         double SanalToplam = a.Sanal + b.Sanal;

         return new Kompleks(GercekToplam, SanalToplam);
     }
     //bir kompleks sayı ile bir double sayının toplanması için
     public static Kompleks operator +(Kompleks a, double b)
     {
         double GercekToplam = a.Gercek + b;
         return new Kompleks(GercekToplam, a.Sanal);
     }

     public static Kompleks operator +(double b , Kompleks a)
     {
         return a + b;
     }
     //iki kompleks sayının çarpımı için 

     public static Kompleks operator *(Kompleks a, Kompleks b)
     {
         double Sanal1 = a.Gercek * b.Sanal;
         double Sanal2 = a.Sanal * b.Gercek;
         double SanalCarpim = Sanal1 + Sanal2;

         double Gercek1 = a.Gercek * b.Gercek;
         double Gercek2 = a.Sanal * b.Sanal;
         double  GercekCarpim = Gercek1 - Gercek2;

         return new Kompleks(GercekCarpim, SanalCarpim);
     }   
 }
 class Program
 {
     static void Main(string[] args)
     {
         Kompleks a = new Kompleks(-5, 9);
         Kompleks b = new Kompleks(1, 2);
         Kompleks c = a + b; //new Kompleks(GercekToplam , SanalToplam);
         c.yazdir();
         Kompleks d = a + 8;
         d.yazdir();
         Kompleks d2 = 8 + a;
         d2.yazdir();
         Kompleks e = a + 5.6;
         e.yazdir();
         Kompleks f = a * b;
         f.yazdir();
       
     }
 }


/////////////////

#region
 //İLİŞKİSEL OPERATÖRLERİN AŞIRI YÜKLENMESİ
 //İLİŞKİSEL OPERATÖRLER 6 TANEDİR ---> <, >, <=, >=, ==, !=
 //ZIT ANLAMLI OPERATÖRLERİN HER İKİSİNİNDE YÜKLENMİŞ OLMASI ZORUNLUDUR 

 /*  class Kompleks
   {
       public double mGercek;
       public double mSanal;

       public Kompleks(double a, double b)
       {
           mGercek = a;
           mSanal = b;
       }

       public static bool operator ==(Kompleks a, Kompleks b)
       {
           if (a.mSanal == b.mSanal && a.mGercek == b.mGercek)
           {
               return true;
           }
           else
               return false;   
       }
       public static bool operator !=(Kompleks a, Kompleks b)
       {
         return!(a == b);
       }   
   }
   class Program
   {
       static void Main(string[] args)
       {
           Kompleks a = new Kompleks(-5,9);
           Kompleks b = new Kompleks(1,2);
           bool c = a == b;
           Console.WriteLine(c);
           Console.ReadLine();
           bool d = a != b;
           Console.WriteLine(d);
           Console.ReadLine();
       }
   }*/
 #endregion

 #region
 //true ve false operatörlerinin aşırı yüklenmesi
 //operator true
 //operator false

 /*class Kompleks
 {
     public double mGercek;
     public double mSanal;

     public Kompleks(double a, double b)
     {
         mGercek = a;
         mSanal = b;
     }

     public static bool operator true(Kompleks a)
     {
         if (a.mSanal != 0 || a.mGercek != 0)
         {
             return true;
         }
        else
         {
             return false;
         }
     }
     public static bool operator false(Kompleks a)
     {
         if (a.mSanal != 0 && a.mGercek != 0)
         {
             return true;
         }
         else
         {
             return false;
         }
     }
     class Program
     {
         static void Main(string[] args)
         {
             Kompleks a = new Kompleks(5,10);
             Kompleks b = new Kompleks(0,0);

             if(a)
                 Console.WriteLine("a sıfır değil");
             else
                 Console.WriteLine("a sıfır");
             if (b)
                 Console.WriteLine("b sıfır değil");
             else
                 Console.WriteLine("b sıfır");
             Console.ReadLine();
         }
          
     }
 }*/

 #endregion

 #region
 //Mnatıksal operatörlerin aşırı yüklenmesi
 // | , &, !

 //class Kompleks
 //{
 //    public double mGercek;
 //    public double mSanal;

 //    public Kompleks(double a, double b)
 //    {
 //        mGercek = a;
 //        mSanal = b;
 //    }

 //    public static bool operator |(Kompleks a, Kompleks b)
 //    {
 //        if ((a.mSanal != 0 || a.mGercek != 0) | (b.mSanal != 0 || b.mGercek != 0))
 //            return true;
 //        else
 //            return false;
 //    }
 //    public static bool operator &(Kompleks a, Kompleks b)
 //    {
 //        if ((a.mSanal != 0 && a.mGercek != 0) & (b.mSanal != 0 && b.mGercek != 0))
 //            return true;
 //        else
 //            return false;
 //    }
 //    public static bool operator !(Kompleks a)
 //    {
 //        if ((a.mSanal == 0 | a.mGercek == 0))
 //            return true;
 //        else
 //            return false;
 //    }


 //}
 //class Program
 //{
 //    static void Main(string[] args)
 //    {
 //        Kompleks a = new Kompleks(5, 1);
 //        Kompleks b = new Kompleks(0, 1);
 //        Kompleks c = new Kompleks(0, 0);
 //        if(a&b)
 //            Console.WriteLine("a & b doğru");
 //        else
 //            Console.WriteLine("a & b doğru değil");
 //        if(a | c)
 //            Console.WriteLine("a | c doğru");
 //        else
 //            Console.WriteLine("a | c doğru değil");
 //        if(!b)
 //            Console.WriteLine("!b doğru ");
 //        else
 //            Console.WriteLine("!b doğru değil");
 //            Console.ReadLine();

 //    }
 //}
 #endregion

 #region
 //dönüşüm operatörlerinin aşırı yüklenmesi
 //implicit operator double/kompleks metodu
 //implicit (bilinçsiz)

/* class Kompleks
 {
     public double mGercek;
     public double mSanal;

     public Kompleks(double a, double b)
     {
         mGercek = a;
         mSanal = b;
     }
     public static implicit operator double(Kompleks a)
     {
         return a.mGercek;
     }
     public static implicit operator Kompleks(double a)
     {
         return new Kompleks(a, 0);
     }
 }
 class Program
 {
     static void Main(string[] args)
     {
         Kompleks kompleks = new Kompleks(5, 1);
         double d = kompleks;
         Console.WriteLine(d);

         kompleks = 6.2;
         Console.WriteLine(kompleks.mGercek);
         Console.WriteLine(kompleks.mSanal);
         Console.ReadLine();
     }
 }*/
     #endregion

 #region
 //dönüşüm operatörlerinin aşırı yüklenmesi
 //explicit operator double/kompleks metodu
 //explicit (bilinçli)

 class Kompleks
 {
     public double mGercek;
     public double mSanal;

     public Kompleks(double a, double b)
     {
         mGercek = a;
         mSanal = b;
     }
     public static explicit operator double(Kompleks a)
     {
         return a.mGercek;
     }
     public static explicit operator Kompleks(double a)
     {
         return new Kompleks(a, 0);
     }
 }
 class Program
 {
     static void Main(string[] args)
     {
         Kompleks kompleks = new Kompleks(5, 1);
         //AŞAĞIDAKİ ATAMA GEÇERSİZDİR
         //double d = kompleks;
         double d = (double)kompleks;
         Console.WriteLine(d);


         //AŞAĞIDAKİ ATAMA GEÇERSİZDİR
         //kompleks = 6.2;
         kompleks = (Kompleks)6.2;
         Console.WriteLine(kompleks.mGercek);
         Console.WriteLine(kompleks.mSanal);
         Console.ReadLine();
     }
 }
    

////////////////

//iki insan nesnesini tc numarasının eşit olup olmadığını kontrol eden operatoru yazınız eşitse aynı kişi farklı is farklı kişi olduğunu yazdırınız mainde iki nesne oluşturarak operatoru deneyiniz.
using System;
class Tc
{
    public double TcNo;
    public static bool operator ==(Tc t1, Tc t2)
    {
        return t1.TcNo == t2.TcNo;
    }
    public static bool operator !=(Tc t1, Tc t2)
    {
        return t1.TcNo != t2.TcNo;
    }
}
class Program
{
    static void Main(string[] args)
    {
        Tc insan1 = new Tc();
        insan1.TcNo = 12345678901;

        Tc insan2 = new Tc();
        insan2.TcNo = 12345678901;

        if (insan1 == insan2)
        {
            Console.WriteLine("Aynı kişi");
        }
        else
        {
            Console.WriteLine("Farklı kişiler");
        }
    }
}

//////////////

class Kompleks
 {
     public double mGercek;
     public double mSanal;

     public Kompleks(double a, double b)
     {
         mGercek = a;
         mSanal = b;
     }
     public static bool operator |(Kompleks a, Kompleks b)
     {
         if ((a.mSanal != 0 || a.mGercek != 0) | (b.mSanal != 0 || b.mGercek != 0))
             return true;
         else
             return false;
     }
     public static bool operator &(Kompleks a, Kompleks b)
     {
         if ((a.mSanal == 0 && a.mGercek == 0) | (b.mSanal != 0 && b.mGercek == 0))
             return true;
         else
             return false;
     }
     public static bool operator !(Kompleks a)
     {
         if (a.mGercek != 0 | a.mSanal != 0)
             return true;
         else
             return false;
     }
 }
 class Program
 {
     static void Main(string[] args)
     {
         Kompleks a = new Kompleks(5, 1);
         Kompleks b = new Kompleks(0, 1);
         Kompleks c = new Kompleks(0, 0);
         if (a & b)
             Console.WriteLine("a & b doğru");
         else
             Console.WriteLine("a & b doğru değil");
         if (a | c)
             Console.WriteLine("a | c doğru");
         else
             Console.WriteLine("a | c doğru değil");
         if(!b)
             Console.WriteLine("!b doğru");
         else
             Console.WriteLine("|b doğru değil");
         Console.ReadLine();
     }
 }

/////////////////////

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

////////////////

class Vektor
 {
     public int x;
     public int y;

     public Vektor(int X, int Y)
     {
         x = X;
         y = Y;
     }

     public static Vektor operator + (Vektor v1 , Vektor v2)
     {
        return new Vektor(v1.x + v2.x, v1.y + v2.y);
     }
     public static Vektor operator - (Vektor v1 , Vektor v2)
     {
        return new Vektor(v1.x - v2.x, v1.y - v2.y);
     }

 }

/////////////////7

//klasik sorulardan birisi operatör aşırı yükleme .

 class Kompleks
 {
     private double mGercek;
     private double mSanal;

     public double Gercek
     {
         get { return mGercek; }
         set { mGercek = value; }
     }
     public double Sanal
     {
         get { return mSanal; }
         set { mSanal = value; }
     }
     public Kompleks(double a, double b)
     {
         mGercek = a;
         mSanal = b;
     }
     public Kompleks()
     {
         mGercek = 0;
         mSanal = 0;
     }
     public Kompleks(Kompleks a)
     {
         mGercek = a.Gercek;
         mSanal = a.Sanal;
     }
     public void yazdir()
     {
         if(mSanal > 0 )
             Console.WriteLine("{0} + j{1}",mGercek,mSanal);
         else 
             Console.WriteLine("{0} - j{1}",mGercek,-mSanal);
         Console.ReadLine();
     }
     //iki kompleks sayının toplanması için
     public static Kompleks operator + (Kompleks a, Kompleks b)
     {
         double GercekToplam = a.Gercek + b.Gercek;
         double SanalToplam = a.Sanal + b.Sanal;

         return new Kompleks(GercekToplam, SanalToplam);
     }
     //bir kompleks sayı ile bir double sayının toplanması için
     public static Kompleks operator +(Kompleks a, double b)
     {
         double GercekToplam = a.Gercek + b;
         return new Kompleks(GercekToplam, a.Sanal);
     }
     //iki kompleks sayının çarpımı için 

     public static Kompleks operator *(Kompleks a, Kompleks b)
     {
         double Sanal1 = a.Gercek * b.Sanal;
         double Sanal2 = a.Sanal * b.Gercek;
         double SanalCarpim = Sanal1 + Sanal2;

         double Gercek1 = a.Gercek * b.Gercek;
         double Gercek2 = a.Sanal * b.Sanal;
         double  GercekCarpim = Gercek1 - Gercek2;

         return new Kompleks(GercekCarpim, SanalCarpim);
     }   
 }
 class Program
 {
     static void Main(string[] args)
     {
         Kompleks a = new Kompleks(-5, 9);
         Kompleks b = new Kompleks(1, 2);
         Kompleks c = a + b;
         c.yazdir();
         Kompleks d = a + 8;
         d.yazdir();
         Kompleks e = a + 5.6;
         e.yazdir();
         Kompleks f = a * b;
         f.yazdir();
       
     }
 }

///////////////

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

//////////////

using System;

class Dortgen
{
    private double mEn;
    private double mBoy;

    public double en
    {
        get 
        { 
            return mEn; 
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("En negatif olamaz");
            }
            else
            {
                mEn = value;
            }
        }
    }
    public double boy
    {
        get 
        { 
            return mBoy; 
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("En negatif olamaz");
            }
            else
            {
                mBoy = value;
            }
        }
    }
    public double Alan()
    {
        return en * boy;
    }
    public void enboybelirle(double en, double boy)
    {
            this.en = en;
            this.boy = boy;
    }
    public void Yaz()
    {
        Console.WriteLine("En: " + en);
        Console.WriteLine("Boy: " + boy);
        Console.WriteLine("Alan: " + Alan());
        
    }

}
class Program
{
    static void Main(string[] args)
    {
        Dortgen d1 = new Dortgen();
        d1.enboybelirle(5, 10);
        d1.Yaz();

        Console.WriteLine();

        Dortgen d2 = new Dortgen();
        d2.enboybelirle(-3, 7);
        d2.Yaz();
    }
}

/////////////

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

///////////////

//privite get set önemi anlattı önemli sınavda bu konu çıkabilir
using System;

class Dortgen
{
    private double mEn;
    private double mBoy;

    public double en
    {
        get 
        { 
            return mEn; 
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("En negatif olamaz");
            }
            else
            {
                mEn = value;
            }
        }
    }
    public double boy
    {
        get 
        { 
            return mBoy; 
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("En negatif olamaz");
            }
            else
            {
                mBoy = value;
            }
        }
    }
    public double Alan()
    {
        return en * boy;
    }
    public void enboybelirle(double en, double boy)
    {
            this.en = en;
            this.boy = boy;
    }
    public void Yaz()
    {
        Console.WriteLine("En: " + en);
        Console.WriteLine("Boy: " + boy);
        Console.WriteLine("Alan: " + Alan());
        
    }

}
class Program
{
    static void Main(string[] args)
    {
        Dortgen d1 = new Dortgen();
        d1.enboybelirle(5, 10);
        d1.Yaz();

        Console.WriteLine();

        Dortgen d2 = new Dortgen();
        d2.enboybelirle(-3, 7);
        d2.Yaz();
    }
}

/////////////////////


using System;
class YardimciSinif
{
    public int[] Dizi={7,4,3};
    public int[] Metot()
    {
        int[] a ={23,45,67};
        return a;
    }
}
class AnaSinif
{
    static void Main(string[] args)
    {
        YardimciSinif nesne = new YardimciSinif();
        Console.WriteLine(nesne.Dizi[0]);
        Console.WriteLine(nesne.Metot()[2]);
    }
}

//////////

using System.Diagnostics.Contracts;

class Zaman
{
    public int Saat;
    public int Dakika;
    public int Saniye;
    public Zaman(int h,int m,int s)
    {
        Saniye = s%60;
        int yeniDakika = (m + s / 60);
        Dakika = yeniDakika % 60;
        Saat = (h + yeniDakika / 60);
    }
    public void Yazdir()
    {
        Console.WriteLine($"{Saat}:{Dakika}:{Saniye}");
    }
    class Program
    {
        static void Main(string[] args)
        {
            Zaman z1 = new Zaman(5, 59, 60);
            z1.Yazdir();
        }
    }
}

////////////////////

using System;

class Zaman
{
    private int saatp;
    private int Dakikap;
    private int Saniyep;
    public Zaman(int h,int m,int s)
    {
        Saniyep = s%60;
        int yeniDakika = (m + s / 60);
        Dakikap = yeniDakika % 60;
        saatp = (h + yeniDakika / 60);
    }
    public int Saat
    {
        get
        {
            return saatp;
        }
        set
        {
            saatp = value;
        }
    }
    public int Dakika
    {
        get
        {
            return Dakikap;
        }
        set
        {
            Dakikap = value;
        }
    }
    public int Saniye
    {
        get
        {
            return Saniyep;
        }
        set
        {
            Saniyep = value;
        }
    }
    public void Yazdir()
    {
        Console.WriteLine($"{Saat}:{Dakika}:{Saniye}");
    }
    class Program
    {
        static void Main(string[] args)
        {
            Zaman z1 = new Zaman(5, 59, 60);
            z1.Yazdir();
        }
    }
}

////////////////////

class Zaman
{
    public int Saat;
    public int Dakika;
    public int Saniye;

    public Zaman(int h, int m, int s)
    {
        Saat = h; Dakika = m; Saniye = s;
    }
    public Zaman(int h, int m) : this(h, m, 0)
    {
    }
    public Zaman(int h) : this(h, 0, 0)
    {   
    }
    public void ZamanNe(int h, int m, int s)
    {
        Saat = h; Dakika = m; Saniye = s;
    }
    public void Yaz()
    {
        Console.WriteLine($"{Saat}:{Dakika}:{Saniye}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Zaman z = new Zaman(10);
        z.Yaz();
        z.ZamanNe(12, 30, 45);
        z.Yaz();
    }
}

/////////////////////

//privite get set önemi anlattı önemli sınavda bu konu çıkabilir
using System;

class Dortgen
{
    private double mEn;
    private double mBoy;

    public double en
    {
        get 
        { 
            return mEn; 
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("En negatif olamaz");
            }
            else
            {
                mEn = value;
            }
        }
    }
    public double boy
    {
        get 
        { 
            return mBoy; 
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("En negatif olamaz");
            }
            else
            {
                mBoy = value;
            }
        }
    }
    public double Alan()
    {
        return en * boy;
    }
    public void enboybelirle(double en, double boy)
    {
            this.en = en;
            this.boy = boy;
    }
    public void Yaz()
    {
        Console.WriteLine("En: " + en);
        Console.WriteLine("Boy: " + boy);
        Console.WriteLine("Alan: " + Alan());
        
    }

}
class Program
{
    static void Main(string[] args)
    {
        Dortgen d1 = new Dortgen();
        d1.enboybelirle(5, 10);
        d1.Yaz();

        Console.WriteLine();

        Dortgen d2 = new Dortgen();
        d2.enboybelirle(-3, 7);
        d2.Yaz();
    }
}

/////////////////////


using System;
class YardimciSinif
{
    public int[] Dizi={7,4,3};
    public int[] Metot()
    {
        int[] a ={23,45,67};
        return a;
    }
}
class AnaSinif
{
    static void Main(string[] args)
    {
        YardimciSinif nesne = new YardimciSinif();
        Console.WriteLine(nesne.Dizi[0]);
        Console.WriteLine(nesne.Metot()[2]);
    }
}

//////////

using System.Diagnostics.Contracts;

class Zaman
{
    public int Saat;
    public int Dakika;
    public int Saniye;
    public Zaman(int h,int m,int s)
    {
        Saniye = s%60;
        int yeniDakika = (m + s / 60);
        Dakika = yeniDakika % 60;
        Saat = (h + yeniDakika / 60);
    }
    public void Yazdir()
    {
        Console.WriteLine($"{Saat}:{Dakika}:{Saniye}");
    }
    class Program
    {
        static void Main(string[] args)
        {
            Zaman z1 = new Zaman(5, 59, 60);
            z1.Yazdir();
        }
    }
}

////////////////////

using System;

class Zaman
{
    private int saatp;
    private int Dakikap;
    private int Saniyep;
    public Zaman(int h,int m,int s)
    {
        Saniyep = s%60;
        int yeniDakika = (m + s / 60);
        Dakikap = yeniDakika % 60;
        saatp = (h + yeniDakika / 60);
    }
    public int Saat
    {
        get
        {
            return saatp;
        }
        set
        {
            saatp = value;
        }
    }
    public int Dakika
    {
        get
        {
            return Dakikap;
        }
        set
        {
            Dakikap = value;
        }
    }
    public int Saniye
    {
        get
        {
            return Saniyep;
        }
        set
        {
            Saniyep = value;
        }
    }
    public void Yazdir()
    {
        Console.WriteLine($"{Saat}:{Dakika}:{Saniye}");
    }
    class Program
    {
        static void Main(string[] args)
        {
            Zaman z1 = new Zaman(5, 59, 60);
            z1.Yazdir();
        }
    }
}

////////////////////

class Zaman
{
    public int Saat;
    public int Dakika;
    public int Saniye;

    public Zaman(int h, int m, int s)
    {
        Saat = h; Dakika = m; Saniye = s;
    }
    public Zaman(int h, int m) : this(h, m, 0)
    {
    }
    public Zaman(int h) : this(h, 0, 0)
    {   
    }
    public void ZamanNe(int h, int m, int s)
    {
        Saat = h; Dakika = m; Saniye = s;
    }
    public void Yaz()
    {
        Console.WriteLine($"{Saat}:{Dakika}:{Saniye}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Zaman z = new Zaman(10);
        z.Yaz();
        z.ZamanNe(12, 30, 45);
        z.Yaz();
    }
}

/////////////////////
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


class Ex
{
    public int sayi = 0;
    public Ex(int a)
    {
        sayi = a;
    }
    public static Ex operator *(Ex t1,Ex t2)
    {
        return new Ex(t1.sayi*t2.sayi);
    }
    public void Yaz(Ex t)
    {
        Console.WriteLine(t.sayi);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Ex yeni = new Ex(10);
        Ex yeni1 = new Ex(9);
        Ex C = yeni * yeni1;
        C.Yaz(C);
        yeni.Yaz(yeni);
    }
}

////////////////7

class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int[] diziA = new int[10];
            int[] diziB = new int[10];
            for(int i = 0; i < diziA.Length; i++)
            {
               diziA[i] = rnd.Next(0,20);
               diziB[i] = rnd.Next(0,20);
            }
            Dizi a = new Dizi(diziA);
            Dizi b = new Dizi(diziB);
            Dizi c = a + b;
            c.Yazdir();
            //Klavyeden girilen bir sayı için ...
            Console.WriteLine();
            Console.Write("Bir sayı giriniz : ");
            
            int sayi = Convert.ToInt32(Console.ReadLine());

            Dizi d = sayi + a;
            Dizi e = b * sayi;

            Console.WriteLine();
            Console.Write("Girdiğiniz sayı : " + sayi);
            Console.WriteLine();
            Console.Write("Dizi a  : ");
            a.Yazdir();
            Console.WriteLine();
            Console.Write("Dizi b  : ");
            b.Yazdir();
            Console.WriteLine();
            Console.WriteLine();

            Console.Write("Dizi d  : ");
            d.Yazdir();
            Console.WriteLine();
            Console.Write("Dizi e  : ");
            e.Yazdir();
            

            
        }
    }
///////////////////

