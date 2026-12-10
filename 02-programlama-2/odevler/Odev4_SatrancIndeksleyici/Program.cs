using System;
class Satranc
{
    public string[,] tahta = new string[8, 8];

    public string this[char sutun, int satir]
    {
        get
        {
            int sIndeks = SutunCevir(sutun);
            int rIndeks = satir - 1;
            return tahta[rIndeks, sIndeks];
        }
        set
        {
            int sIndeks = SutunCevir(sutun);
            int rIndeks = satir - 1; 
            tahta[rIndeks, sIndeks] = value;
        }
    }
    public int SutunCevir(char sutun)
    {
        if (sutun == 'a') return 0;
        if (sutun == 'b') return 1;
        if (sutun == 'c') return 2;
        if (sutun == 'd') return 3;
        if (sutun == 'e') return 4;
        if (sutun == 'f') return 5;
        if (sutun == 'g') return 6;
        if (sutun == 'h') return 7;
        
        return 0; 
    }

    public void Yazdir()
    {
        char[] harfler = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h' };

        for (int r = 0; r < 8; r++)
        {
            for (int s = 0; s < 8; s++)
            {
                if (tahta[r, s] != null)
                {
                    Console.WriteLine(harfler[s] + " sütunu, " + (r + 1) + ". satır : " + tahta[r, s]);
                }
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Satranc oyun = new Satranc();

        oyun['a', 8] = "Siyah Kale";
        oyun['b', 2] = "Beyaz Piyon";
        oyun['e', 1] = "Beyaz Şah";
        oyun['d', 4] = "Siyah Vezir";
        oyun['g', 6] = "Siyah At";
        
        oyun.Yazdir();
    }
}