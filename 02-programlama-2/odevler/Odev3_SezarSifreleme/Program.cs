using System;

class Sifre
{
    public string Metin { get; set; }

    public Sifre(string metin)
    {
        Metin = metin;
    }

    public static Sifre operator +(Sifre s, int anahtar)
    {
        char[] karakterler = s.Metin.ToCharArray();
        
        for (int i = 0; i < karakterler.Length; i++)
        {
            karakterler[i] = (char)(karakterler[i] + anahtar);
        }
        
        return new Sifre(new string(karakterler));
    }
    public static Sifre operator -(Sifre s, int anahtar)
    {
        char[] karakterler = s.Metin.ToCharArray();
        
        for (int i = 0; i < karakterler.Length; i++)
        {
            karakterler[i] = (char)(karakterler[i] - anahtar);
        }
        
        return new Sifre(new string(karakterler));
    }

    public override string ToString()
    {
        return Metin;
    }
}

class Program
{
    static void Main()
    {
        Sifre metin = new Sifre("ABC");
        int anahtar = 1;

        Console.WriteLine("Asıl Metin:    " + metin);

        Sifre sifreli = metin + anahtar; 
        Console.WriteLine("Şifreli Metin: " + sifreli);

        Sifre coz = sifreli - anahtar; 
        Console.WriteLine("Çözülen Metin: " + coz);

        Console.ReadLine();
    }
}