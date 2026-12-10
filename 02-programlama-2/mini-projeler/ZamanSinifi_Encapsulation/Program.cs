using System;

class Zaman { 
    // 1. Private (Gizli) değişkenler
    private int saatp; 
    private int Dakikap; 
    
    // 2. Kontrollü erişim için Property'ler (Get ve Set)
    public int Saat 
    {
        get{return saatp;}
        set{if (0<=saatp&&saatp<24)saatp=value; else {Console.Write("hatali giris");}} 
    } 
    
    public int Dakika { 
        get { return Dakikap; } 
        set { Dakikap = value; } 
    } 
}

class Program { 
    static void Main(string[] args) { 
        Zaman z1 = new Zaman(); 
        z1.Saat = 15;
        z1.Dakika=120; // Set bloğu çalışır.
        Console.WriteLine("Saat: " + z1.Saat);
        Console.WriteLine("dakika"+z1.Dakika); // Get bloğu çalışır.
    } 
}