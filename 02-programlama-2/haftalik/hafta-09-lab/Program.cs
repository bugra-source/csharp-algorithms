using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_9_Proglamlama_lab_2
{
    internal class Program
    {
        #region
        /*class ogrenci
        {
            public string ogrNo { get; private set; }

            public void NoDegis(string no)
            {
                ogrNo = no;
                Console.WriteLine(no);
            }
        }

        static void Main(string[] args)
        {
            ogrenci o1 = new ogrenci();
            //o1.ogrNo("19");
            o1.NoDegis("20");
        }*/
        #endregion

        #region
        //Bir insan için bir sınıf tanımla 
        //Bu kişinin isim , yaş  ve cinsiyet bilgilerinin
        //girilebildiği bir yapıcı metot tanımlayınız.

        //bu sınıftan nesne oluşturarak bilgileri giriniz.


        //Ogr 1 = new Ogrenci("Ali", 20, "Erkek"); gibi 



        class Ningen
        {
            public string isim;
            public string yas;
            public string cinsiyet;


            public Ningen(string x, string y, string z)
            {
                isim = x;
                yas = y;
                cinsiyet = z;
                Console.WriteLine("İnsanın ismi : " + isim);
                Console.WriteLine("İnsanın yaşı : " + yas);
                Console.WriteLine("İnsanın cinsiyeti : " + cinsiyet);
                Console.ReadLine();
            }
            public Ningen()
            {
                isim = "Bilmem";
                yas = "0";
                cinsiyet = "Bilinmiyor";
                Console.WriteLine("İnsanın ismi : " + isim);
                Console.WriteLine("İnsanın yaşı : " + yas);
                Console.WriteLine("İnsanın cinsiyeti : " + cinsiyet);
                Console.ReadLine();
            }

        }
        static void Main(string[] args)
        {
            Ningen insan1 = new Ningen("Ali", "20", "Erkek");
            Ningen insan2 = new Ningen();//aşırı yüklenmiş yapıcı metot

        }
        #endregion
    }
}
