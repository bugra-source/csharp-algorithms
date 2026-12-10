using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace week_10_proglamlama_lab_2
{
    #region
    //bir kitap sınıfı oluşturunuz 
    //Bir tane yapıcı metot oluşturunuz 
    //bu sınıftan üretilen nesnelerin özelliklerini başka nesnelere kopyalayabilen
    // bir  kopyalayıcı metot oluşturunuz
    //bir nesne oluşturup başka bir nesneye kopyalayınız

    /*class Kitap
    {
        public string ad;
        public int yil;

        //normal yapıcı metot
        public Kitap(string a,int b)
        {
            ad = a;
            yil = b;
        }
        //kopyalayıcı yapıcı metot
        public Kitap(Kitap diğer)
        {
            ad = diğer.ad;
            yil = diğer.yil;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Kitap k1 = new Kitap("Sefiller", 1862);
            Kitap k2 = new Kitap(k1);
            Console.WriteLine(k2.ad + " " +  k2.yil);

        }
    }*/
    #endregion

    #region
    //bir sınıfın içerisinde nesne oluşturulduğunda 
    //" Nesne oluştu " yazan bir yapıcı metot tanımlayınız
    //Sonra bir yıkıcı metot tanımlayınız. BU metot " Nesne Bellekten Silindi " yazdırsın.
    //Bu sınıftan nesne oluşturunuz 
    //nesneyi null a  eşitleuerek referansını kaldırınız 
    //garbage collector(GC.Collect()) kullanarak bu nesneyi siliniz.

    class Kitap
    {
        public string ad;
        public int yil ;

        public Kitap(string a, int b)
        {
            ad = a;
            yil = b;
            Console.WriteLine("Nesne Oluştu");
        }

        ~Kitap()
        {
            Console.WriteLine("Nesne Bellekten Silindi");
        }
       
        
    }
    class Program
    {
        static void Main(string[] args)
        {
            Kitap k1 = new Kitap("Sefiller", 1862);
            k1 = null;
            GC.Collect();
          
        }
    }

            
    #endregion
}
