// Programlama I ders içi alıştırmalar (tek tek çalıştırılacak parçalar, tek dosya olarak derlenmez)

int sayi1, sayi2, toplam = 0, adet1 = 0, adet2 = 0;


Console.Write("Lütfen bir sayı giriniz: ");
sayi1 = Convert.ToInt32(Console.ReadLine());

Console.Write("Lütfen bir sayı giriniz: ");
sayi2 = Convert.ToInt32(Console.ReadLine());

while (true)
{
    if (sayi1>=sayi2)
    {
        Console.WriteLine("1. sayı 2. sayıdan büyük veya eşit olamaz. Lütfen tekrar giriniz.");
        Console.Write("Lütfen bir sayı giriniz: ");
        sayi1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Lütfen bir sayı giriniz: ");
        sayi2 = Convert.ToInt32(Console.ReadLine());
    } 
    else
    {
        break;
    }
}

if (sayi1 > sayi2)
{
    Console.WriteLine("İlk sayı ikinci sayıdan büyük olamaz.");
    return;
}

for (int i = sayi1; i <= sayi2; i++)
{
    if (i % 3 == 0 && i % 5 == 0)
    {
        toplam = i;
        Console.WriteLine($"3 ile 5'e tam bölünen bir sayı: {toplam}");
        adet1++;
    }
    else if (i % 4 == 0 && i % 7 == 0)
    {
        toplam = i;
        Console.WriteLine($"4 ile 7'e tam bölünen bir sayı: {toplam}");
        adet2++;
    }
}
Console.WriteLine("--------------------------------------------------");
Console.WriteLine($"Bu sayılar arasında 3 ile 5'ye tam bölünen toplam {adet1} adet sayı bulunmaktadır.");
Console.WriteLine($"Bu sayılar arasında 4 ile 7'ye tam bölünen toplam {adet2} adet sayı bulunmaktadır.");
Console.ReadLine();

///////////////

int hedefsoru = 2750, soru = 30, artis = 0, toplam = 0;

while (toplam < hedefsoru)
{
    artis++;
    toplam += soru;
    soru += 15;
}
Console.WriteLine("Toplam soru sayısı: " + artis);

//////////////////


