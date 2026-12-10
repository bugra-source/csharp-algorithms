// Programlama II ders içi alıştırmalar (parçalar halinde, tek dosya olarak derlenmeyebilir)

using System;

class Program
{
    public struct Ogrenci
    {
        public string Ad;
        public string Soyad;
        public int no;

        public Ogrenci(string ad, string soyad, int no)
        {
            Ad = ad;
            Soyad = soyad;
            this.no = no;
        }
    }
    public static void Metot(Ogrenci ogr)
    {
        ogr.no=20;
    }
    static void Main(string[] args)
    {
        Ogrenci ali=new Ogrenci("Ali", "Yılmaz", 100);
        Console.WriteLine(ali.no);
        Console.WriteLine(ali.Ad);
        Ogrenci can=new Ogrenci("Can", "Kaya", 200);
        ali.no=310;
        can.no=20;
        Console.WriteLine(ali.no);
        Console.WriteLine(can.no);
        Ogrenci veli=new Ogrenci("Veli", "Demir", 300);
        Metot(veli);
        Console.WriteLine(veli.no);
    }
}

////////////////////////

//Hoca çok önem verdiğim soru dedi
 using System;
 struct ayapi { public int cx; public int cy; }
 class bsinif { public int cx; public int cy; }
 class anasinif
 {
     static public void Main()
     {
         ayapi ay1, ay2;
         ay1.cx = 10; ay1.cy = 20;
         ay2 = ay1;
         ay1.cx = 30; ay1.cy = 40;
         Console.WriteLine("Yapılar:");
         Console.WriteLine("ay1 için {0},{1}", ay1.cx, ay1.cy);
         Console.WriteLine("ay2 için {0},{1}", ay2.cx, ay2.cy);
         bsinif bs1, bs2;
         bs1 = new bsinif();
         bs1.cx = 10; bs1.cy = 20;
         bs2 = bs1;
         bs1.cx = 30; bs1.cy = 40;
         Console.WriteLine("Sınıflar:");
         Console.WriteLine("bs1 için {0},{1}", bs1.cx, bs1.cy);
         Console.WriteLine("bs2 için {0},{1}", bs2.cx, bs2.cy);
     }
 }

///////////////

using System;
enum Bicim:byte{Dikey,Yatay}
class Program
{
    static void DiziYaz(Array Dizi, Bicim b)
    {
        foreach (object i in Dizi)
        {
         if(b==Bicim.Dikey) Console.WriteLine(i.ToString());
         else Console.Write(i.ToString()+" ");
        }
    }
    static void Main(string[] args)
    {
        int [] dizi1 = { 15, 24, 33, 42, 51 };
        DiziYaz(dizi1, Bicim.Dikey);
        DiziYaz(dizi1, Bicim.Yatay);
        Console.ReadLine();
        Console.WriteLine("*************");
        Console.WriteLine((int)Bicim.Dikey);
        Console.WriteLine(Bicim.Yatay);
        Console.WriteLine((Bicim)(0));
    }
}

/////////////

using System;
enum Bicim:byte{Dikey,Yatay}
enum Not : Byte
{
    basarisiz,gecmez,gecer,orta,iyi,pekiyi
}
class Program
{
    static void DiziYaz(Array Dizi, Bicim b)
    {
        foreach (object i in Dizi)
        {
         if(b==Bicim.Dikey) Console.WriteLine(i.ToString());
         else Console.Write(i.ToString()+" ");
        }
    }
    static void Main(string[] args)
    {
        int [] dizi1 = { 15, 24, 33, 42, 51 };
        DiziYaz(dizi1, Bicim.Dikey);
        DiziYaz(dizi1, Bicim.Yatay);
        Console.ReadLine();
        Console.WriteLine("*************");
        Console.WriteLine((int)Bicim.Dikey);
        Console.WriteLine(Bicim.Yatay);
        Console.WriteLine((Bicim)(0));
    }
}

////////////////7

enum BICIM : byte { DIKEY, YATAY }
//DIKEY 0, YATAY 1 sayısını temsil etmektedir.
enum Not : byte { basarisiz, gecmez, gecer, orta, iyi, pekiyi }
class Program
{
    static void DiziYaz(Array dizi, BICIM b)
    {
        foreach (Object i in dizi)
        {
            if (b == BICIM.DIKEY)
                Console.WriteLine(i.ToString());
            else
                Console.Write(i.ToString() + " ");
        }
    }
    static void Main(string[] args)
    {
        Console.Write("Lütfen notunuzu giriniz: ");
        Not a = (Not)Convert.ToByte(Console.ReadLine());
        Console.WriteLine(a);
    }
}

////////////////

class üniversite
   {
       enum Bolumler
       {
           Bilgisayar_öğretmenliği,Elektronik_öğretmenliği,Elektrik_öğretmenliği,Yapı_öğretmenliği,Otomotiv_öğretmenliği
       }

       public static void Main()
       {
           Bolumler b;
           for (b = Bolumler.Bilgisayar_öğretmenliği; b <= Bolumler.Otomotiv_öğretmenliği; b++)
           {
               Console.WriteLine("{0} 'nın etiketi ={1,4:d}", b, (int)b);
           }
       }
   }

/////////////

using System;
enum Bicim:byte{dikey=5, yatay=9}
enum Sekil:byte{dikey=1, yatay=2}
enum Not:byte{pekiyi=5, iyi=4, orta=3, zayıf=2, çokzayıf=1}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine((int)Bicim.dikey);
        Console.WriteLine((int)Bicim.yatay);
        Console.WriteLine("*****************");
        Console.WriteLine((int)Sekil.dikey);
        Console.WriteLine((int)Sekil.yatay);
        Console.WriteLine("*****************");
        Console.WriteLine((int)Not.pekiyi);
        Console.WriteLine((int)Not.iyi);
        Console.WriteLine((int)Not.orta);
        Console.WriteLine((int)Not.zayıf);
        Console.WriteLine((int)Not.çokzayıf);
    }
}

/////////////////////

//önemli diyor
using System;
enum Not: byte{pekiyi=15,iyi,orta=10,gecersiz,zayıf=5}
class Program
{
    static void Main(string[] args)
    {
        string[] semboller=Not.GetNames(typeof(Not));
        foreach (string s in semboller)
        {
            Console.WriteLine(s);
        }
        Array deger= Not.GetValues(typeof(Not));
        foreach (byte d in deger)
        {
            Console.WriteLine(d);
        }
    }
}

///////////////





