using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week_13_proglamlama_2
{
    #region
    //İki dizinin toplanması ve sonucun ekrana yazılması istenmektedir. Operatör aşırı yükleme yöntemi uygulayarak , aşağıda verilen
    //yapıyı kullanarak ve boşlukları tamamlayarak istenilen işi yapan C# programını tasarlayınız


    //class Program
    //{
    //static void Main(string[] args)
    //{
    //Dizi a = new Dizi(-5 , 9, 12 , -7 , 6 ,0);
    //Dizi b = new Dizi(3 , 8 , 14 ,-1 , 9 , 2);
    //Dizi c = a + b;

    //eski sınav sorusu !!!!!!
    class Dizi
    {
         public int[] dizi;
        public Dizi(params int[] dizi_par)
        {
            dizi = dizi_par;
        }

        public static Dizi operator +(Dizi a_par, Dizi b_par)
        {
            int[] Dizi1 = new int[a_par.dizi.Length];
            for(int i = 0; i < a_par.dizi.Length; i++)
            {
                Dizi1[i] = a_par.dizi[i] + b_par.dizi[i];
            }
            return  new Dizi(Dizi1);
        }

        public static Dizi operator *(Dizi a_par, int sayi_par)
        {
            int[] Dizi1 = new int[a_par.dizi.Length];
            for (int i = 0; i < a_par.dizi.Length; i++)
            {
                Dizi1[i] = a_par.dizi[i] * sayi_par;
            }
            return new Dizi(Dizi1);
        }
        public static Dizi operator +(int sayi_par, Dizi b_par)
        {
            int[] Dizi1 = new int[b_par.dizi.Length];
            for (int i = 0; i < b_par.dizi.Length; i++)
            {
                Dizi1[i] = sayi_par + b_par.dizi[i];
            }
            return new Dizi(Dizi1);
        }
      
        
        public void Yazdir()
        {
            for(int i = 0; i < dizi.Length; i++)
            {
                Console.Write(dizi[i] + " ");
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int[] diziA = new int[10];
            int[] diziB = new int[10];
            for(int i = 0; i < diziA.Length; i++)
            {
               diziA[i] = rnd.Next(0,20);
               diziB[i] = rnd.Next(0,20);
            }
            Dizi a = new Dizi(diziA);
            Dizi b = new Dizi(diziB);
            Dizi c = a + b;
            c.Yazdir();
            //Klavyeden girilen bir sayı için ...
            Console.WriteLine();
            Console.Write("Bir sayı giriniz : ");
            
            int sayi = Convert.ToInt32(Console.ReadLine());

            Dizi d = sayi + a;
            Dizi e = b * sayi;

            Console.WriteLine();
            Console.Write("Girdiğiniz sayı : " + sayi);
            Console.WriteLine();
            Console.Write("Dizi a  : ");
            a.Yazdir();
            Console.WriteLine();
            Console.Write("Dizi b  : ");
            b.Yazdir();
            Console.WriteLine();
            Console.WriteLine();

            Console.Write("Dizi d  : ");
            d.Yazdir();
            Console.WriteLine();
            Console.Write("Dizi e  : ");
            e.Yazdir();
            

            
        }
    }
    #endregion
}