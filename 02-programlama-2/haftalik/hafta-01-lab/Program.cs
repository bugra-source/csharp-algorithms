using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week_1_proglamlama_lab_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string isim = Console.ReadLine();

            yazı(isim);

        }
        public static void yazı(string isim)
        {
         
            Console.WriteLine("Selam " + isim); 
        }

      




        //static void Main(string[] args)
        //{

        //    Topla(3, 5);

        //}

        //public static void Topla(int s1, int s2)
        //{
        //    Console.WriteLine(s1 + s2);
        //}



        //static void Main(string[] args)
        //{
        //    Console.Write("1. kenarı gir : ");
        //    int kenar1 = Convert.ToInt32(Console.ReadLine());
        //    Console.Write("2. kenarı gir : ");
        //    int kenar2 = Convert.ToInt32(Console.ReadLine());

        //    cevre(kenar1, kenar2);
        //    alan(kenar1, kenar2);



        //}

        //public static void cevre(int x,int y)
        //{
        //    int cevre = 2*(x+y);
        //    Console.WriteLine("Çevre : "+  cevre );


        //}
        //public static void alan(int x , int y)
        //{
        //    int alan = x * y;
        //    Console.WriteLine("Alan : " + alan);


        //}


    }
}
