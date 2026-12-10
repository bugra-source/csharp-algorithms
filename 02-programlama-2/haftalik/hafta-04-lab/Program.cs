using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace week_4_proglamlama_lab_2
{
    internal class Program
    {
        #region

        //rnd.NextDouble(); --> 0-1 arallğında rastgele değer üretir.
        //Math.Abs(değer) --> Mutlak değeri bulmak icin.
        //        Bir drone ucus sırasında birden fazla motor ölçümü üretir.
        //        Her motor icin 10 titresin değeri ölçülmektedir.
        //        Program şu şekilde çalışacaktır:

        //1) Kullanıcı kaç motor olduğunu girer.

        //2) Her motor için 0-1 arasında rastgele 10 titresim değeri üretilir. (dizi)

        //3) Her motor için MotorAnalizi metodu çağrılır. Ölçümler dizi olarak metoda gönderilir.
        //(void)

        //4) MotorAnalizi metodunun içinde OrtalamaAnaliz ve AniAnaliz isminde iki metod cağırılır.
        //(bool)

        //5) OrtalamaAnaliz: Eğer ortalama titresim 0.5'ten büyükse motor riskli kabul edilir.
        //(bool)

        //6) AniAnaliz: Eğer iki ardısık titresim değeri arasındaki fark 0.8'ten büyükse motor
        //riskli kabul edilir.



        //static void Main(string[] args)
        //{
        //    Random rnd = new Random();
        //    Console.WriteLine("Motor sayısını  giriniz: ");
        //    int motorSayisi = Convert.ToInt32(Console.ReadLine());
        //    for (int i = 0; i < motorSayisi; i++)
        //    {
        //        double[] titresim = new double[10];
        //        for (int j = 0; j < titresim.Length; j++)
        //        {
        //            titresim[j] = rnd.NextDouble();
        //        }
        //        MotorAnalizi(i + 1, titresim);
        //    }
        //}
        //static void MotorAnalizi(int motorNo, double[] titresim)
        //{
        //    bool ort = OrtalamaAnaliz(titresim);
        //    bool ani = AniAnaliz(titresim);
        //    if (!(ort || ani))
        //    {
        //        Console.WriteLine(motorNo + ". motor arızasız.");
        //    }
        //    else
        //    {
        //        if (ort)
        //        {
        //            Console.WriteLine(motorNo + ". Ortalama titreşim aşırı !!");
        //        }
        //        if (ani)
        //        {
        //            Console.WriteLine(motorNo + ". Ani titreşim aşırı !!");
        //        }
        //    }
        //}
        //static bool OrtalamaAnaliz(double[] titresim)
        //{
        //    double toplam = 0;
        //    for (int i = 0; i < titresim.Length; i++)
        //    {
        //        toplam += titresim[i];
        //    }
        //    return toplam / titresim.Length > 0.5;
        //}
        //static bool AniAnaliz(double[] titresim)
        //{
        //    for (int i = 0; i < titresim.Length - 1; i++)
        //    {
        //        if (Math.Abs(titresim[i + 1] - titresim[i]) > 0.8)
        //        {
        //            return true;
        //        }
        //    }
        //    return false;
        //}

        #endregion

        #region

        //Girilen uzunlukta rastgele harf ve rakamlardan oluşan bir şifre oluşturan metot

        /*static void Main(string[] args)
         {
             Console.WriteLine("Uzunluk giriniz");
             int uzunluk = Convert.ToInt32(Console.ReadLine());

             Console.WriteLine(Sifre(uzunluk));

         }


        public  static string Sifre(int a)
        {
             string krk = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
             string password = "";
             Random rnd = new Random();
             for (int i = 0; i < a; i++)
             {
                 int b = rnd.Next(0, krk.Length);
                 password += krk[b];
             }
             return password;
         }*/
        #endregion

        #region
        //eğer bir sözcük düzden veya tersten okunduğunda aynısı ise o sayı palindromdur. 
        //girilen sözcüğün palindrom olup olmadığını kontrol eden metot




        /* static void Main(string[] args)
         {
             Console.WriteLine("Bir cümle giriniz : ");
             string cümle = Console.ReadLine();
             if (yazı(cümle))
                 Console.WriteLine("Cümle palindromdur.");
             else
                 Console.WriteLine("Cümle palindrom değildir.");

         }   


         public static bool yazı(string s)
         {
             bool palindrom  = true;
             for (int i = 0; i < s.Length/2; i++)
             {
                 if(s[i]  != s[s.Length - 1 - i])
                 palindrom = false;

             }
             return palindrom;
         }*/



        #endregion

        #region
        //bir kargo şirketi paketlerin ağırlığını kontrol etmektedir
        //1. kullanıcı kaç paket olduğunu girecektir
        //Her paket için 1 ile 30 kg aralığında rastgele ağırlık üretilir
        //Her paket için PaketKontrolmetodu çağırılır.
        //Metod içinde eğer ağırlık 20 kg'dan büyükse "Ağır Paket" yazdırılır
        //Metod içinde eğer ağırlık 20 kg'dan düşükse "Normal Paket" yazdırılır


        //static void Main(string[] args)
        //{
        //    Console.Write("Kaç paket olduğunu giriniz : ");
        //    int paketsayısı = Convert.ToInt32(Console.ReadLine());
        //    PaketKontrol(paketsayısı);


        //}


        //public static void PaketKontrol(int a)
        //{
        //    Random rnd = new Random();
        //    for(int i = 0; i < a; i++)
        //    {
        //        int kg = rnd.Next(1, 31);

        //            if (kg > 20)
        //            Console.WriteLine($"{i + 1}. paket "+ kg + " kg ağırlığında bir Ağır Paketdir ");
        //        else
        //            Console.WriteLine($"{i + 1 }. paket " + kg + " kg ağırlığında bir Normal Paketdir");
        //    }

        //}
        #endregion

        #region
        //kahve yapım metodu yazınız.
        //kahve tipi parametre olarak verilecektir.
        //kahveEkle SuEkle SutEkle ve SekerEkle
        //diye alt metotları içerisinde çağırılcaktır.



        //static void Main(string[] args)
        //{
        //    Console.WriteLine("Hangi kahveyi istersiniz ? (americano, latte, mocha)");
        //    string coffe = Console.ReadLine();
        //    KahveYap(coffe);
        //}
        //public static void KahveYap(string coffe)
        //{
        //    if (coffe == "americano")
        //    {
        //        KahveEkle(coffe);
        //        SuEkle(coffe);
        //    }
        //    else if (coffe == "latte")
        //    {
        //        KahveEkle(coffe);
        //        SuEkle(coffe);
        //        SutEkle(coffe);
        //    }
        //    else if (coffe == "mocha")
        //    {
        //        KahveEkle(coffe);
        //        SuEkle(coffe);
        //        SutEkle(coffe);
        //        SekerEkle(coffe);
        //    }
        //    Console.WriteLine(coffe +"'niz hazır afiyet olsun");

        //}


        //public static void KahveEkle(string coffe)
        //{
        //    Console.WriteLine("Kahve eklendi");
        //}
        //public static void SuEkle(string coffe)
        //{
        //    Console.WriteLine("Su eklendi");
        //}
        //public static void SekerEkle(string coffe)
        //{
        //    Console.WriteLine("Şeker eklendi");

        //}
        //public static void SutEkle(string coffe)
        //{
        //    Console.WriteLine("Süt eklendi");

        //}

        //#endregion
        #endregion
    }
}


    

