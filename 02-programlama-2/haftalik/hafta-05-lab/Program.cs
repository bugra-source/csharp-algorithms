using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week_5_proglamlama_lab_2
{
    internal class Program
    {
        public static void ATM_paragöster(int bakiye)
        {
            Console.WriteLine("Anlık bakiyeniz= " + bakiye);
        }
        public static int ATM_paracek(int bakiye)
        {
            Console.WriteLine("Çekmek istediğiniz Miktarı belirtiniz");
            int cekilecek_miktar = Convert.ToInt32(Console.ReadLine());


            if (cekilecek_miktar < bakiye && cekilecek_miktar > 0)
            {
                bakiye -= cekilecek_miktar;
                Console.WriteLine("Hesabınızdan " + cekilecek_miktar + "TL para çekilmiştir. " +
                    "\nYeni bakiyeniz: " + (bakiye));
            }
            else
            {
                Console.WriteLine("Geçersiz bir değer girdiniz.");

            }
            return bakiye;
        }
        public static int ATM_parayatır(int bakiye)
        {
            Console.WriteLine("Yatırılacak para miktarını giriniz.");
            int yatırılacak_para = Convert.ToInt32(Console.ReadLine());

            if (yatırılacak_para > 0)
            {
                bakiye += yatırılacak_para;
                Console.WriteLine("Hesabınıza " + yatırılacak_para + "TL para yatırılmıştır. " +
                    "\nYeni bakiyeniz: " + (bakiye));
            }
            else
            {
                Console.WriteLine("Geçersiz bir değer girdiniz.");
            }
            return bakiye;
        }
        public static void ATM(int bakiye, int sifre)
        {
            bool kapat = false;
            bool bulundu = false;
            int deneme = 0;
            do
            {
                deneme++;
                Console.Write("şifrenizi giriniz." +
                    "\nŞifre:");
                if (sifre == Convert.ToInt32(Console.ReadLine()))
                {
                    Console.WriteLine("Şifre doğru.");
                    bulundu = true;
                }
                else
                {
                    Console.WriteLine("şifre yanlış");
                }
            } while (deneme != 3 && !(bulundu));

            do
            {
                Console.WriteLine("Yapmak istediğiniz işlemi seçiniz." +
                    "\n1.Bakiye sorgulama" +
                    "\n2.Para yatırma" +
                    "\n3.Para çekme" +
                    "\n4.Çıkış");
                string secim = Console.ReadLine();
                if (secim == "1")
                {
                    ATM_paragöster(bakiye);
                }
                else if (secim == "2")
                {
                    bakiye = ATM_parayatır(bakiye);
                }
                else if (secim == "3")
                {
                    bakiye = ATM_paracek(bakiye);
                }
                else if (secim == "4")
                {
                    kapat = true;
                }
                else
                {
                    Console.WriteLine("Yanlış bir sayı girdiniz");
                }
            } while (!kapat);

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Kartın şifresi nedir?");
            int sifre = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Kartın bakiyesi nedir?");
            int bakiye = Convert.ToInt32(Console.ReadLine());
            Console.Clear();
            ATM(bakiye, sifre);
        }
    }
}
