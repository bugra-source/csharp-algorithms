string sifre= "1b4C";
int denemeSayisi = 0;

Console.WriteLine("Şifre deneniyor..."  );

    for (char a = ' '; a <= '~'; a++)
    {
        for (char b = ' '; b <= '~'; b++)
        {
            for (char c = ' '; c <= '~'; c++)
            {
                for (char d = ' '; d <= '~'; d++)
                {
                    denemeSayisi++;
                    string tahmin = "" + a + b + c + d;
                    if (tahmin == sifre)
                    {
                        Console.WriteLine($"Şifre bulundu: {tahmin}");
                        Console.WriteLine($"Toplam deneme sayısı: {denemeSayisi}");
                        return;
                    }
                }
            }
        }
    }