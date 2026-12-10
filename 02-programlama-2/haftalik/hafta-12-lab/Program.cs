using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using week_12_proglamlama_lab_2;

namespace week_12_proglamlama_lab_2
{
    #region
    //İki insan nesnesinin tc numarasının eşit olup olmadığını 
    //kontrol eden operatörü yazınız
    //eşitse aynı kişi değilse farklı birisi olduğuunu yazdırın
    //mainde iki nesne oluşturarak operatörü yazınız

    /* class Ningen
     {
         public int TC;

         public Ningen(int tc)
         {
             TC = tc;
         }

         public static string operator ==(Ningen x, Ningen y)
         {
             if (x.TC == y.TC)

                 return "Aynı kişi";

             else

                 return "Farklı kişi";

         }
         public static string operator !=(Ningen x, Ningen y)
         {
             if (x.TC != y.TC)

                 return "Farklı kişi";

             else

                 return "Aynı kişi";

         }

     }
     class Program
     {
         static void Main(string[] args)
         {
             Ningen n1 = new Ningen(123);
             Ningen n2 = new Ningen(123);

             Console.WriteLine(n1 == n2);
         }
     }  */
    #endregion

    #region
    //sıvı sınıfından türetilen bir nesnenin sıcaklığı 
    //100 derecenin üzerinde ise true döndüren
    //altında ise false döndüren operatörü tanımla

    /* class Sivi
     {
         public int Sicaklik;

         public Sivi(int sicaklik)
         {
             Sicaklik = sicaklik;
         }


         public static bool operator true(Sivi x)
         {
             if (x.Sicaklik > 100)
                 return true;
             else
                 return false;

         }

         public static bool operator false(Sivi x)
         {
             if (x.Sicaklik < 100)
                 return false;
             else
                 return true;
         }
     }

     class Program
     {
         static void Main()
         {
             Sivi su = new Sivi(105);

             Sivi su1 = new Sivi(50);

             if(su)
                 Console.WriteLine("Sıcaklık 100'ün üzerinde!");
             else
                 Console.WriteLine("Sıcaklık 100'ün altında!");
             if(su1)
                 Console.WriteLine("Sıcaklık 100'ün üzerinde!");
             else
                 Console.WriteLine("Sıcaklık 100'ün altında!");
         }
     }*/


    #endregion

    #region
    //bir kare ve bir daire sınıfı tanımlayınız
    //kare nesnesinin kenar uzunlunu daire nesnesinin yarıçapına 
    // eşitleyen bilinçsiz ve Daire nesnesinin yarıçapını karenin kenarına eşitleyen bilinçli operatörleri tanımlayınız
    //İki farklı nesne oluşturup birbirlerine eşitleyiniz.

    class Kare
    {
        public int Kenar;

        public Kare(int kenar)
        {
            Kenar = kenar;
        }

        //public static explicit operator Kare(Daire d)
        //{
        //    return new Kare(d.Yaricap);
        //}
        public static implicit operator Daire(Kare k)
        {
            return new Daire(k.Kenar);
        }
    }

    class Daire
    {
        public int Yaricap;

        public Daire(int yaricap)
        {
            Yaricap = yaricap;
        }
        //public static implicit operator Daire(Kare k)
        //{
        //    return new Daire(k.Kenar);
        //}

        public static explicit operator Kare(Daire d)
        {
            return new Kare(d.Yaricap);
        }
    }

    class Program
    {
        static void Main()
        {

            Kare k = new Kare(5);

         
            Daire d1 = k;
            Console.WriteLine("Daire yarıçapı (bilinçsiz): " + d1.Yaricap);

            Daire d2 = new Daire(7);

            
            Kare k2 = (Kare)d2;
            Console.WriteLine("Kare kenarı (bilinçli): " + k2.Kenar);
        }
    }

            #endregion

        }
