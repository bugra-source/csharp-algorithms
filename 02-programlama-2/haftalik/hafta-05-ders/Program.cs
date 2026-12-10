using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace week_5_proglamlama_2
{
    internal class Program
    {

        //static int Toplam(params int[] sayılar)
        //{
        //    if (sayılar.Length == 0)
        //        return 0;
        //    int toplam = 1;
        //    foreach (int sayi in sayılar)
        //        toplam *= sayi;
        //    return toplam;
        //}
        //static void Main()
        //{
        //    Console.WriteLine(Toplam());
        //    Console.WriteLine(Toplam(5));
        //    Console.WriteLine(Toplam(5, 10));
        //    Console.WriteLine(Toplam(0, 5, 10, 15));
        //    Console.WriteLine(Toplam(5, 10, 15, 30, 50));
        //}





        //static int Islem(string a, params int[] sayilar)
        //{
        //    if (a == "carp")
        //    {
        //        if (sayilar.Length == 0)
        //            return 1;

        //        int carpim = 1;
        //        foreach (int i in sayilar)
        //            carpim *= i;

        //        return carpim;
        //    }
        //    else if (a == "topla")
        //    {
        //        if (sayilar.Length == 0)
        //            return 0;

        //        int toplam = 0;
        //        foreach (int i in sayilar)
        //            toplam += i;

        //        return toplam;
        //    }
        //    else
        //        return 0;
        //}

        //static void Main()
        //{
        //    Console.WriteLine(Islem("topla", 3, 4, 7, 8));
        //    Console.WriteLine(Islem("carp", 5, 23, 6));
        //}




        //static void yaz(int bicim, params object[] nesne)
        //{
        //    if (nesne.Length == 0)
        //    {
        //        return;
        //    }
        //    if (bicim == 0)
        //    {
        //        foreach (object o in nesne)
        //        {
        //            Console.Write(o.ToString() + " ");
        //        }
        //    }
        //    else
        //        foreach (object o in nesne)
        //        {
        //            Console.WriteLine(o.ToString());
        //        }
        //}
        //static void Main(string[] args)
        //{
        //    yaz(1, " deneme ", 2, 25f, 26.5);
        //    yaz(0, 1, 2, 3, 'c');
        //    yaz(1);
        //    Console.Read();
        //}





        //static void yaz(int a, params object[] o)
        //{
        //    Console.WriteLine("1. metot");
        //}
        //static void yaz(int a, object b)
        //{
        //    Console.WriteLine("2. metot");
        //}
        //static void Main(string[] args)
        //{
        //    yaz(0, 5);
        //    yaz(0, 5, 10);
        //    Console.Read();
        //}


        //Hesapla isimli metot tanimlayiniz.
        //İşlem tercihi ve iki parametre
        // işlem tercihi ve üc parametre
        // İslem tercihi ve değişken sayıda parametre alabilir yapıda tasarlansın.
        //İslem tercihi: "+" girilirse sayilar toplansin
        //"-"girilirse çikarlsın
        //"*" girilirse çarpilsin
        //"/" girilirse bölünsün.Örnek a/ b/c.  Payda kısmina sifir geliyorsa program uyarı versin


        //static void Hesapla(string islem, int sayi1, int sayi2)
        //{
        //    float sonuc;
        //    if (islem == "+")
        //        sonuc = sayi1 + sayi2;
        //    else if (islem == "-")
        //        sonuc = sayi1 - sayi2;
        //    else if (islem == "*")
        //        sonuc = sayi1 * sayi2;
        //    else if (islem == "/")
        //    {
        //        if (sayi2 == 0)
        //        {
        //            Console.WriteLine("Payda kısmına sıfır giremezsiniz");
        //            return;
        //        }
        //        else
        //            sonuc = (float)sayi1 / sayi2;
        //    }
        //    else
        //    {
        //        Console.WriteLine("Hatalı işlem girişi !!!!!");
        //        return;
        //    }
        //    Console.WriteLine("İşlem sonucu : " + sonuc);

        //}
        //static void Hesapla(string islem, int sayi1, int sayi2, int sayi3)
        //{
        //    float sonuc;
        //    if (islem == "+")
        //        sonuc = sayi1 + sayi2 + sayi3;
        //    else if (islem == "-")
        //        sonuc = sayi1 - sayi2 - sayi3;
        //    else if (islem == "*")
        //        sonuc = sayi1 * sayi2 * sayi3;
        //    else if (islem == "/")
        //    {
        //        if (sayi2 == 0 || sayi3 == 0)
        //        {
        //            Console.WriteLine("Payda kısmına sıfır giremezsiniz");
        //            return;
        //        }
        //        else
        //            sonuc = (float)sayi1 / sayi2 / sayi3;
        //    }
        //    else
        //    {
        //        Console.WriteLine("Hatalı işlem girişi !!!!!");
        //        return;
        //    }
        //    Console.WriteLine("İşlem sonucu : " + sonuc);

        //}
        static void Hesapla(string islem, params int[] dizi)
        {
            float sonuc = dizi[0];
            int sıfırkontrol = 0;
            if (islem == "+")
            {
                for (int i = 1; i < dizi.Length; i++)
                    sonuc += dizi[i];
            }
            else if (islem == "-")
                for (int i = 1; i < dizi.Length; i++)
                    sonuc -= dizi[i];
            else if (islem == "*")
                for (int i = 1; i < dizi.Length; i++)
                    sonuc *= dizi[i];
            else if (islem == "/")
            {
                for (int i = 1; i < dizi.Length; i++)
                {
                    if (dizi[i] == 0)
                        sıfırkontrol++;
                }
                if (sıfırkontrol != 0)
                {
                    Console.WriteLine("Payda kısmına sıfır giremezsiniz");
                    return;
                }
                else
                    for (int i = 1; i < dizi.Length; i++)
                        sonuc /= dizi[i];
            }
            else
            {
                Console.WriteLine("Hatalı işlem girişi !!!!!");
                return;
            }
            Console.WriteLine("İşlem sonucu : " + sonuc);

        }

        static void Main(string[] args)
        {
            Hesapla("+", 5, 10);
            Hesapla("*", 5, 10, 15);
            Hesapla("/", 100, 5, 2);
            Hesapla("/", 100, 0, 2);
            Hesapla("-", 100, 5, 2, 10, 10, 23, 41);
            Hesapla(")", 5, 10, 15, 20);


        }





























    }
}
