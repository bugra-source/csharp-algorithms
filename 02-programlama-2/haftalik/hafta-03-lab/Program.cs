using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace wekk_3_proglamlama_lab_2
{
    internal class Program
    {



        #region
        //x2 + 3y + z denkleminin çözümünü veren metot
        //parametre almalı ve geriye değer döndürmelidir

        /* static void Main(string[] args)
         {
             Console.WriteLine("X Y ve Z değerlerini giriniz : ");
             double x = Convert.ToDouble(Console.ReadLine());
             Console.WriteLine("");
             double y = Convert.ToDouble(Console.ReadLine());

             double z = Convert.ToDouble(Console.ReadLine());

             double sonuc = cozum(x, y, z);

             Console.WriteLine("Sonuç : " + sonuc);


         }
         public static double cozum(double x, double y, double z)
         {
             return Math.Pow (x,2) + 3 * y + z;
         }*/

        #endregion

        #region
        //kullanıcının girdiği bir metni 
        //kullanıcının seçtiği renkte yazdıran metot
        //RGB renkleri kullanın

        //Console.ForegroundColor = ConsoleColor.Green;
        //Console.WriteLine("Bu metin yeşil renkte yazdırılacak.");
        //Console.ResetColor();




        //public static void Main(string[] args)
        //{

        //    Console.WriteLine("Hangi renkte bir metin yazmak istiyorsunuz k/s/m");
        //    string renk = Console.ReadLine();

        //    Console.WriteLine("İstediğiniz metni giriniz : ");
        //    string metin = Console.ReadLine();

        //    yazı(metin, renk);
        //    Console.WriteLine(metin);
        //    Console.ResetColor();

        //}
        //public static void yazı( string metin,string renk)
        //{
        //    if (renk == "k")
        //    {
        //        Console.ForegroundColor = ConsoleColor.Red;


        //    }
        //    else if (renk == "s")
        //    {
        //        Console.ForegroundColor = ConsoleColor.Yellow;

        //    }
        //    else if (renk == "m")
        //    {
        //        Console.ForegroundColor = ConsoleColor.Blue;

        //    }


        //}
        /* static void Main(string[] args)
         {
             Console.WriteLine("renk giriniz : ");
             string renk = Console.ReadLine();
             yaz(renk);
         }

         static void yaz(string renk)
         {
             Console.WriteLine("Metin giriniz : ");
            string metin = Console.ReadLine();

             switch(renk)
             {
                 case "k":
                     Console.ForegroundColor = ConsoleColor.Red;
                     Console.WriteLine(metin);
                     Console.ResetColor();
                     break;
                 case "s":
                     Console.ForegroundColor = ConsoleColor.Yellow;
                     Console.WriteLine(metin);
                     Console.ResetColor();
                     break;
                 case "m":
                     Console.ForegroundColor = ConsoleColor.Blue;
                     Console.WriteLine(metin);
                     Console.ResetColor();
                     break;
                     default:
                     Console.WriteLine("Yanlış seçim .");
                     break;

             }


         }
        */



        #endregion

        #region
        //Int olarak verilen sayıyı tersten yazdıran metot
        //Örn : 1234 -> 4321



        static void Main(string[] args)
        {
            Console.WriteLine("Bir sayı giriniz : ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(sayi(a));

           }



        public static int sayi(int a)
        {  
         string b = a.ToString();
            string c = "";
            for(int i = b.Length -1 ; i >= 0; i--)
            {
                c += b[i];
            }
            int d = int.Parse(c);
             

            return d;
        }


        #endregion



    }
}
