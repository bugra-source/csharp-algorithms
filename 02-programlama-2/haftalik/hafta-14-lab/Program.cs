using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using week_14_proglamlama_lab_2;

namespace week_14_proglamlama_lab_2
{

    #region

    //Bir YemekTarifi sınıfı oluşturunuz.
    //Bu sınıfta bir indeksleyici tanımlayınız.
    //Bu indeksleyici yemeğin malzemeleri için kullanılacak.
    //Sınıftan bir nesne türetiniz.
    //Yemeğin Malzemelerini indeksleyici kullanarak giriniz.
    //Malzemeleri yazdırınız.


    //class YemekTarifi
    //{
    //    private string[] tarif = new string[5];


    //    public string this[int indeks]
    //    {
    //        get { return tarif[indeks]; }
    //        set { tarif[indeks] = value; }
    //    }
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        YemekTarifi menemen = new YemekTarifi();
    //        menemen[0] = "Soğan";
    //        menemen[1] = "Domates";
    //        menemen[2] = "yumurta";
    //        menemen[3] = "yağ";
    //        menemen[4] = "tuz";

    //        Console.WriteLine("Menemen malzemeleri : ");
    //        for (int i = 0; i < 5; i++)
    //        {
    //            Console.Write(menemen[i]+ " ");
    //        }
    //    }
    //}
    #endregion




    #region
    class Satranc
    {
        private int[,] tahta = new int[8, 8];
        private string[] taslar = new string[16];



        public string this[char x , int y]
        {
            get { }
            set { }
        }



    #endregion

}
