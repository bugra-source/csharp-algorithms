using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week_4_proglamalama_2
{
    internal class Program
    {


        //static void degertipi(int deger)
        //{
        //    deger = 50;
        //}

        //static void Main(string[] args)
        //{
        //    int  a = 10;
        //    Console.WriteLine(a);
        //    degertipi(a);
        //    Console.WriteLine(a);
        //    Console.ReadLine();
        //}   


        //static void referansturu(string[] deger)
        //{
        //    deger[0] = "88";
        //}
        //static void Main(string[] args)
        //{
        //    string[] a = { "10", "50" };
        //    Console.WriteLine(a[0]);
        //    referansturu(a);
        //    Console.WriteLine(a[0]);
        //    Console.ReadLine();
        //    static void referansturu(int[] deger)
        //    {
        //        deger[0] = 88;
        //    }
        //    static void Main(string[] args)
        //    {
        //        int[] a = { 10, 50 };
        //        Console.WriteLine(a[0]);
        //        referansturu(a);
        //        Console.WriteLine(a[0]);
        //        Console.ReadLine();
        //    }

        //static void degistir(int[] dizi)
        //{
        //    for (int i = 0; i < 5; i++)
        //        dizi[i] = 100;
        //}
        //static void yaz(Array dizi)
        //{
        //    foreach (object a in dizi)
        //        Console.WriteLine(a);
        //}
        //static void Main()
        //{
        //    int[] dizi = { 1, 2, 4, 7, 8 };
        //    degistir(dizi);
        //    yaz(dizi);
        //}


        static void DenemeRef(ref int x2)
        {
            x2 = 100;
        }
        static void Main(string[] args)
        {
            //ref parametrelerini aktarırken ilk değerin verilmiş olması  gerekir. Aksi takdirde hata verir.
            int x = 10;
            Console.WriteLine(x);
            //parametre ref ile kullanılmak zorunda
            DenemeRef(ref x);         // ekranda ne görürüz soruları
            Console.WriteLine(x);
            Console.Read();

        }


        //static void DenemeOut(out int x2)
        //{
        //    x2 = 17;
        //}
        //static void Main(string[] args)
        //{
        //    //out parametrelerini aktarırken ilk değerin verilmiş olması  gerekli değil.
        //    int x;

        //    DenemeOut(out x);
        //    Console.WriteLine(x);
        //    Console.Read();

        //}


        //static void Metot1(int x, int y)
        //{
        //    Console.WriteLine("1. metot çağırıldı");
        //}
        //static void Metot1(float x, float y)
        //{
        //    Console.WriteLine("2. metot çağırıldı");
        //}
        //static void Metot1(string x, string y)
        //{
        //    Console.WriteLine("3. metot çağırıldı");
        //}
        //static void Main(string[] args)
        //{
        //    Metot1("deneme", "deneme");
        //    Metot1(5, 6);
        //    Metot1(10f, 56f);
        //    Console.Read();
        //}



        //static void Metot1(int x, int y , int z)
        //{
        //    Console.WriteLine("1. metot çağırıldı");
        //}
        //static void Metot1(int x , int y )
        //{
        //    Console.WriteLine("2. metot çağırıldı");
        //}
        //static void Metot1(int x , int y , double z )
        //{
        //    Console.WriteLine("3. metot çağırıldı");
        //}
        //static void Main(string[] args)
        //{
        //    Metot1(5,10);
        //    Metot1(5, 6 , 10);
        //    Metot1(10, 56, 78.9);
        //    Console.Read();
        //}




    
    }
}
