using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week_14_proglamlama_2
{
    //#region
    //class Sinif
    //{

    //    public int sayi;

    //    public int this[int indeks]
    //    {
    //        get 
    //        {
    //            return sayi;
    //        }
    //        set
    //        {
    //            sayi = value;
    //        }
    //    }

    //}
    //class Program
    //        {
    //    static void Main(string[] args)
    //    {
    //        //Sinif a = new Sinif();
    //        //a[5] = 30;
    //        //Console.WriteLine(a[5]);
    //        //a[5] = 30 satırıyla a[5] in değil a nın sayı öz. değiştiriliyor.  



    //        Sinif a = new Sinif();
    //        a[5] = 30;
    //        a[1] = 2;

    //    }
    //}



    //#endregion


    //#region
    //class Sinif
    //{
    //    public int sayi;
    //    public int this[int indeks]
    //    {
    //        get
    //        {
    //            return sayi;
    //        }
    //        set
    //        {
    //            if(indeks > 0 )
    //             sayi += value;
    //            else if(indeks < 0)
    //                sayi -= value;
    //            else
    //                sayi = sayi;
    //        }
    //    }
    //}

    //class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Sinif a = new Sinif();
    //        a[5] = 45; 
    //        a[-10] = 23; 
    //        a[100] = 87;
    //        a[-80] = 100;
    //        Console.WriteLine(a[0]);
    //    }
    //}

    //#endregion


    //#region
    //class İndexer
    //{
    //    public double sayi;

    //    public double this[double indeks]
    //    {
    //        get
    //        {
    //            return indeks*indeks;
    //        }
    //        set
    //        {
    //           sayi = value;
    //        }
    //    }
    //}
    //class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        İndexer i = new İndexer();
    //        Console.WriteLine("i[1.2] = {0}", i[1.2]);
    //        Console.WriteLine(i.sayi);
    //        i[5] = 5.3;
    //        Console.WriteLine(i.sayi);
    //        Console.WriteLine("****************");
    //        i[3] = 7;
    //        Console.WriteLine(i.sayi);
    //        Console.WriteLine("i[3] = {0}", i[3]);
    //        Console.ReadLine(); 

    //    }
    //}


    //#endregion

    //#region
    //class İndexer
    //{
    //    public int[] dizi;

    //    public İndexer(int DiziUzunluğu)
    //    {
    //        dizi = new int[DiziUzunluğu];
    //    }
    //    public int DiziBoyut
    //    {
    //        get { return dizi.Length; }
    //    }
    //    public int this[int indeks]
    //    {
    //        get
    //        {
    //            return dizi[indeks];
    //        }
    //        set
    //        {
    //            dizi[indeks] = value;
    //        }
    //    }
    //}
    //    class Program
    //    {
    //        static void Main(string[] args)
    //        {
    //            İndexer x = new İndexer(5);
    //            for (int i = 0; i < x.DiziBoyut; i++)
    //            {
    //                x[i] = i * i;
    //                Console.WriteLine("i[{0}] = {1}", i, x[i]);
    //            }

    //            Console.ReadLine();

    //            for (int i = 0; i < x.DiziBoyut; i++)
    //            {
    //                Console.WriteLine("i[{0}] = {1}", i, x[i]);
    //            }
    //            Console.ReadLine();

    //        }
    //    }


    //#endregion

    //#region
    //class İndexer
    //{
    //    public int[] dizi;
    //    private double[] dizi1;

    //    public İndexer(int DiziUzunluğu)
    //    {
    //        dizi = new int[DiziUzunluğu];
    //        dizi1 = new double[DiziUzunluğu];
    //    }

    //    public int this[int indeks]
    //    {
    //        get
    //        {
    //            return dizi[indeks];
    //        }
    //        set
    //        {
    //            dizi[indeks] = value;
    //        }
    //    }
    //    public double this[short indeks]
    //    {
    //        get
    //        {
    //            return dizi1[indeks];
    //        }
    //        set
    //        {
    //            dizi1[indeks] = value;
    //        }
    //    }
    //    public int DiziBoyut
    //    {
    //        get { return dizi.Length; }
    //    }
    //}
    //class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        İndexer x = new İndexer(6);
    //        x[0] = 11;

    //        x[(short)4] = 17.6;
    //        Console.WriteLine(x[0]);
    //        Console.WriteLine(x[4]);
    //        Console.WriteLine(x[(short)4]);
    //        Console.WriteLine("\n");
    //        for (int i = 0; i < x.DiziBoyut; i++)
    //        {
    //            x[i] = i * i;
    //            Console.WriteLine("i[{0}] = {1}", i, x[i]);
    //        }

    //        Console.WriteLine("\n");

    //        for (short i = 0; i < x.DiziBoyut; i++)
    //        {
    //            x[i] = i * i / 3.0;
    //            Console.WriteLine("i[{0}] = {1}", i, x[i]);
    //        }
    //        Console.ReadLine();

    //    }
    //}

    //    #endregion

    #region
    // class Sinif
    //     { 
    //    private int Sayi;
    //     public int this[int indeks1, int indeks2]
    //     {
    //             get { return indeks1 + indeks2 + Sayi; }
    //             set { Sayi = indeks1 * indeks2 + value; }
    //     }
    // }
    // class AnaProgram
    //{
    //    static void Main()
    //    {
    //        Sinif a = new Sinif(); a[5, 4] = 45; Console.WriteLine(a[-6, 12]);
    //    } 
    //}
    //     //Bu programda a[5, 4]=45; satırında 5*4+45 işlemi yapılır ve sonuç Sayi özelliğine
    //    //atanır.Console.WriteLine(a[-6, 12]); satırında ise -6+12+65 işlemi yapılır ve sonuç ekrana yazılır.
    //    //(sonuç: 71




    //******************************************************************************************************



    //Çok Boyutlu İndeksleyici

    class Indexer2
    {
        private int[,] dizi;

        public Indexer2(int Boyut1, int Boyut2)
        {
            dizi = new int[Boyut1, Boyut2];
        }

        public int boyut1
        {
            get { return dizi.GetLength(0); }
        }

        public int boyut2
        {
            get { return dizi.GetLength(1); }
        }
        public int this[int indeks1, int indeks2]
        {
            get { return dizi[indeks1, indeks2]; }
            set { dizi[indeks1, indeks2] = value; }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Indexer2 x = new Indexer2(9, 6);
            for (int i = 0; i < x.boyut1; i++)
                for (int j = 0; j < x.boyut2; j++)
                    x[i, j] = i + j;

            for (int i = 0; i < x.boyut1; i++)
            {
                for (int j = 0; j < x.boyut2; j++)
                {
                    Console.Write("{0,4}", x[i, j]);

                }
                Console.WriteLine();
            }

            Console.ReadLine();
        }  
    }

    #endregion
}
