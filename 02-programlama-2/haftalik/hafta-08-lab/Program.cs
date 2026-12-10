using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_8_proglamlama_lab_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Siparis siparis = new Siparis();

            siparis.YemekAdi = "Karnıyarık";
            siparis.fiyat = 200;
            siparis.siparis();

            Console.WriteLine();
            Siparis siparis1 = new Siparis();

            siparis1.YemekAdi = "İmamBayıldı";
            siparis1.fiyat = 150;
            siparis1.siparis();

            siparis.siparisHazırla();
            siparis.siparisHazırla();
            siparis.siparisgoster();
            Console.WriteLine();
            siparis1.siparisgoster();
            Console.WriteLine();
            Siparis.toplamsaykaz();
            
        }
    }
    class Siparis
    {
        public static int ToplamSiparisSayisi;
        public static double ToplamKazanc;
        public string YemekAdi;
        public int fiyat;
        public bool hazırmı;//true false

        public void siparis()
        {
            Console.WriteLine("Yeni sipariş oluşturuldu.");
            ToplamSiparisSayisi++;
            hazırmı = false;
        }

        public void siparisHazırla()
        {
            if (hazırmı == false)
            {
                Console.WriteLine("Sipariş hazırlandı.");

                ToplamKazanc += fiyat;
                hazırmı = true;
            }
            else
            {
                Console.WriteLine("Sipariş zaten  hazır.");
            }
        }
        public void siparisgoster()
        {
            Console.WriteLine($"Yemeğin adı : {YemekAdi} \nFiyatı : {fiyat}");
            Console.WriteLine("Yemeğiniz hazırlanıyor ...");
            if(hazırmı)
            {
                Console.WriteLine("Sipariş hazır");
            }
            else
            {
                Console.WriteLine("Sipariş hazırlanıyor");
            }
        }
        public static void toplamsaykaz()
        {
            Console.WriteLine($"Toplam sipariş sayısı : {ToplamSiparisSayisi} , \nToplam kazanç : {ToplamKazanc}");
        }// burda neden static kullandık ??
    }
}
