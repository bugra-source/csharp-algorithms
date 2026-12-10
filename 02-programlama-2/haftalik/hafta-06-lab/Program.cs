using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Week_6_Proglamlama_Lab_2
{
    internal class Program
    {
        #region
        //alan ve çevre metotları yaz
        //tek parametre : kare 
        // iki parametre : dikdörtgen
        // üç parametre : üçgen
        /*public static void Alan(double kenar1)
        {
            double alan = kenar1 * kenar1;
            Console.WriteLine("Kare Alanı: " + alan);
        }
        public static void cevre(double kenar1)
        {
            Console.WriteLine("Kare Çevresi: " + (4 * kenar1));
        }
        public static void Alan(double kenar1, double kenar2)
        {
            double alan = kenar1 * kenar2;
            Console.WriteLine("Dikdörtgen Alanı: " + alan);
        }
        public static void cevre(double kenar1, double kenar2)
        {
            double cevre = 2 * (kenar1 + kenar2);
            Console.WriteLine("Dikdörtgen Çevresi: " + cevre);
        }       

        
        
        
        public static void cevre(double kenar1, double kenar2, double kenar3)
        {
            double cevre = kenar1 + kenar2 + kenar3;
            Console.WriteLine("Üçgenin çevresi : " + cevre);
        }

        

        public static void Main(string[] args)
        {
            Alan(5);
            cevre(5, 7);
            cevre(5, 7, 9);
        }*/

        #endregion

        #region
        //kullanıcının parametre olarak girdiği sayısı belli olmayan kelimeler ile bir cümle oluşturan metodu yazınız
        //params kullanılacaktır


        /* public static void kelime(params string[] kelimeler)
         {
             string cumle = "";
            foreach (string kelime in kelimeler)
             {
                 cumle += kelime + " ";
             }
             Console.WriteLine("Oluşturulan Cümle: " + cumle);

         }

          static void Main(string[] args)
         {
             kelime("selam", "ali","naber","burak");
         }*/

        #endregion

        #region
        static void Main(string[] args)
        {
          for(int i = 0; i < args.Length; i++)
            {
                Console.Write(args[i] + " ");
            }
            Console.Write(" . ");
        }
        #endregion




    }
}
