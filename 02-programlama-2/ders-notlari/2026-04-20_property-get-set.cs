// Programlama II ders içi alıştırmalar (parçalar halinde, tek dosya olarak derlenmeyebilir)

//privite get set önemi anlattı önemli sınavda bu konu çıkabilir
using System;

class Dortgen
{
    private double mEn;
    private double mBoy;

    public double en
    {
        get 
        { 
            return mEn; 
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("En negatif olamaz");
            }
            else
            {
                mEn = value;
            }
        }
    }
    public double boy
    {
        get 
        { 
            return mBoy; 
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("En negatif olamaz");
            }
            else
            {
                mBoy = value;
            }
        }
    }
    public double Alan()
    {
        return en * boy;
    }
    public void enboybelirle(double en, double boy)
    {
            this.en = en;
            this.boy = boy;
    }
    public void Yaz()
    {
        Console.WriteLine("En: " + en);
        Console.WriteLine("Boy: " + boy);
        Console.WriteLine("Alan: " + Alan());
        
    }

}
class Program
{
    static void Main(string[] args)
    {
        Dortgen d1 = new Dortgen();
        d1.enboybelirle(5, 10);
        d1.Yaz();

        Console.WriteLine();

        Dortgen d2 = new Dortgen();
        d2.enboybelirle(-3, 7);
        d2.Yaz();
    }
}

/////////////////////


using System;
class YardimciSinif
{
    public int[] Dizi={7,4,3};
    public int[] Metot()
    {
        int[] a ={23,45,67};
        return a;
    }
}
class AnaSinif
{
    static void Main(string[] args)
    {
        YardimciSinif nesne = new YardimciSinif();
        Console.WriteLine(nesne.Dizi[0]);
        Console.WriteLine(nesne.Metot()[2]);
    }
}

//////////

using System.Diagnostics.Contracts;

class Zaman
{
    public int Saat;
    public int Dakika;
    public int Saniye;
    public Zaman(int h,int m,int s)
    {
        Saniye = s%60;
        int yeniDakika = (m + s / 60);
        Dakika = yeniDakika % 60;
        Saat = (h + yeniDakika / 60);
    }
    public void Yazdir()
    {
        Console.WriteLine($"{Saat}:{Dakika}:{Saniye}");
    }
    class Program
    {
        static void Main(string[] args)
        {
            Zaman z1 = new Zaman(5, 59, 60);
            z1.Yazdir();
        }
    }
}

////////////////////

using System;

class Zaman
{
    private int saatp;
    private int Dakikap;
    private int Saniyep;
    public Zaman(int h,int m,int s)
    {
        Saniyep = s%60;
        int yeniDakika = (m + s / 60);
        Dakikap = yeniDakika % 60;
        saatp = (h + yeniDakika / 60);
    }
    public int Saat
    {
        get
        {
            return saatp;
        }
        set
        {
            saatp = value;
        }
    }
    public int Dakika
    {
        get
        {
            return Dakikap;
        }
        set
        {
            Dakikap = value;
        }
    }
    public int Saniye
    {
        get
        {
            return Saniyep;
        }
        set
        {
            Saniyep = value;
        }
    }
    public void Yazdir()
    {
        Console.WriteLine($"{Saat}:{Dakika}:{Saniye}");
    }
    class Program
    {
        static void Main(string[] args)
        {
            Zaman z1 = new Zaman(5, 59, 60);
            z1.Yazdir();
        }
    }
}

////////////////////

class Zaman
{
    public int Saat;
    public int Dakika;
    public int Saniye;

    public Zaman(int h, int m, int s)
    {
        Saat = h; Dakika = m; Saniye = s;
    }
    public Zaman(int h, int m) : this(h, m, 0)
    {
    }
    public Zaman(int h) : this(h, 0, 0)
    {   
    }
    public void ZamanNe(int h, int m, int s)
    {
        Saat = h; Dakika = m; Saniye = s;
    }
    public void Yaz()
    {
        Console.WriteLine($"{Saat}:{Dakika}:{Saniye}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Zaman z = new Zaman(10);
        z.Yaz();
        z.ZamanNe(12, 30, 45);
        z.Yaz();
    }
}

/////////////////////