class Program
{
    static int[] girilenPuanlar = new int[100];
    static string[] girilenYorumlar = new string[100];
    
    static int puanIndex = 0;
    static int yorumIndex = 0;
     static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Yapmak istediğiniz işlemi giriniz: 1-Puan Verme 2- Yorum Yapma 3-Puanların ortalaması 4-Yorum gösterme 5-Çıkış");
            int secim = Convert.ToInt32(Console.ReadLine());
            if (secim == 1)
            {
                int puan = puanVerme();
                if (puan >= 0 && puan <= 5)
                {
                    girilenPuanlar[puanIndex] = puan;
                    puanIndex++;
                    Console.WriteLine("Puanınız kaydedildi.");
                }
                else
                {
                    Console.WriteLine("Geçersiz puan, lütfen 0-5 arasında bir değer giriniz.");
                }
            }
            else if (secim == 2)
            {
                string yorum = yorumYapma();
                girilenYorumlar[yorumIndex] = yorum;
                yorumIndex++;
                Console.WriteLine("Yorumunuz kaydedildi.");
            }
            else if (secim == 3)
            {
                if (puanIndex == 0)
                {
                    Console.WriteLine("Henüz puan girilmedi.");
                    continue;
                }
                double ortalama = puanOrtalamasi(girilenPuanlar);
                Console.WriteLine("Puanların ortalaması: " + ortalama);
            }
            else if (secim == 4)
            {
                yorumGosterme(girilenYorumlar);
            }
            else if (secim == 5)
            {
                Console.WriteLine("Programdan çıkılıyor...");
                break;
            }
            else
            {
                Console.WriteLine("Geçersiz seçim, lütfen tekrar deneyiniz.");
            }
        }
    static int puanVerme()
    {
        Console.WriteLine("Puanınızı giriniz (0-5): ");
        int puan = Convert.ToInt32(Console.ReadLine());
        return puan;
    }
    static string yorumYapma()
    {
        Console.WriteLine("Yorumunuzu giriniz: ");
        string yorum = Console.ReadLine();
        return yorum;
    }
    static double puanOrtalamasi(int[] puanlar)
    {
        double toplam = 0;
        for (int i = 0; i < puanIndex; i++)
        {
            toplam += puanlar[i];
        }
        double ortalama = toplam / puanIndex;

        return ortalama;
    }
    static void yorumGosterme(string[] yorumlar)
    {
        for (int i = 0; i < yorumIndex; i++)
        {
            Console.WriteLine(yorumlar[i]);
        }
    }       
    }
}
