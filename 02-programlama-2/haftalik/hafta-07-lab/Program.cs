using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week7proglamlamalab2
{
    internal class Program
    {


        #region

        //Girilen sayının faktöriyelini hesaplayan
        //özyinelemeli (recursive) bir metot yazınız.



        /* static int fak(int a)
           {
             if (a == 0 ) return 1;


             return a * fak(a-1);
           }

           static void Main(string[] args)
           {
               int k;
               Console.Write("Üst sınır giriniz : ");
               k = Convert.ToInt32(Console.ReadLine());
               for(int i = 0; i <= k; i++)
                   Console.WriteLine("Fib({0}) = {1}",i,fak(i));
                   Console.Read();

           }*/
        /* static int Fibonacci(int n)
           {
             if (n == 0) return 0;   
             if (n == 1) return 1;   
             return Fibonacci(n - 1) + Fibonacci(n - 2); 

         }

         static void Main(string[] args)
           {
               int k;
               Console.Write("Üst sınır giriniz : ");
               k = Convert.ToInt32(Console.ReadLine());
               for(int i = 0; i <= k; i++)
                   Console.WriteLine("Fib({0}) = {1}",i,Fibonacci(i));
                   Console.Read();

           }*/

        #endregion

        #region
        /*//İKİ KENARI VERİLEN BİR DİK ÜÇGENİN
        //HİPOTENÜSÜNÜ MATH SINIFI METOTLARI İLE 
        //HESAPLAYAN METODU YAZ

        public static void ücgenhipotenüs(double a , double b)
        {
            double hipotenüs = Math.Sqrt(Math.Pow(a, 2) + Math.Pow(b, 2));
            Console.WriteLine("Dik üçgenin hipotenüs uzunluğu : " + hipotenüs);
        }

        static void Main(string[] args)
        {
            Console.Write("Üçgenin 1. kenarını giriniz : ");
            double kenar1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Üçgenin 2. kenarını giriniz : ");
            double kenar2 = Convert.ToInt32(Console.ReadLine());

            ücgenhipotenüs(kenar1, kenar2); // math sınıfı öğren // !!!!!!!!!!!!//!!!!!!!!!!!!//!!!!!!

        }*/
        #endregion

    }

    #region
    //bir araba sınıfı tanımlayınız
    //sınıfın marka renk yıl hız değişkenleri ve gaz() fren() metotları olsun
    //bu sınıftan yeni bir araba nesnesi türetin 
    //değerlerini girerek metotları çağırın
    //metotlar değişim miktarını parametre olarak alarak hız değişkenine etki edecektir


    public class araba
    {
        public string marka;
        public string renk;
        public int hiz;
        //static int yil; ???
        public int yil;
            


        public  void Gaz(int a)
        {
           yil = this.yil;//this in anlamına ve niye kullanıldığına bak birde static public gibi şeylerin niye kullanıldığını öğren
            hiz += a;//statiğin this ile arasındaki bağlantı ney ???
            // Araba.yil = yil; ???
        }
        public  void Fren(int a )
        { 
            hiz -= a;
        
        }
        static void Main(string[] args)
        {
            araba araba1 = new araba();
           
            araba1.marka = "passat";
            araba1.renk = "siyah";
            araba1.hiz = 0;
            araba1.yil = 2020;
            araba1.Gaz(100);
            Console.WriteLine(araba1.hiz);
            araba1.Fren(50);
            Console.WriteLine(araba1.hiz);

            araba araba2 = new araba();
            araba2.hiz   = 25;
            Console.WriteLine(araba1.hiz);
            araba2 = araba1;
            araba2.Gaz(300);
            Console.WriteLine(araba1.hiz);
            Console.WriteLine(araba2.hiz);
        }
        #endregion
    }
}
