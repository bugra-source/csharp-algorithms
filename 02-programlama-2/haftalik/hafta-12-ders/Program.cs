using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week_12_proglamlama_2
{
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
        #endregion
    }
