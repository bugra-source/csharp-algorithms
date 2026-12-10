// Programlama I ders içi alıştırmalar (tek tek çalıştırılacak parçalar, tek dosya olarak derlenmez)

int i = 0;

while (i < 1000)
{
    i += 5;
    Console.Write("{0,5}", i);
    if (i%50==0)
    Console.WriteLine(); 
}

/////////////

int i = 2;
while (i < 1000)
{
    for (int j = 0; j < 2; j++)
    {
        Console.WriteLine(i + " ");
    }
    i = i * i;
}
Console.ReadLine();

///////////////

float borc = 50f;
int sayac = 0;
while (borc < 100)
{
    borc = borc + 0.02f * borc;
    sayac++;
}
Console.WriteLine("{0} ay sonra borcunuz 100 TL'yi geçecektir.", sayac);
Console.ReadLine();

///////////////

int sayi,toplam=0,sayac=0;

while (true)
{
    Console.Write("bir sayı giriniz (çıkmak için 0): ");
    sayi = Convert.ToInt32(Console.ReadLine());
    toplam += sayi;
    sayac++;
    if (sayi == 0)
    {
        float ortalama = toplam / (sayac-1);
        Console.WriteLine(ortalama);     
        break;
    }
}

////////////

int secim;

do
{
    Console.WriteLine("İşlemler Menüsü: ");
    Console.WriteLine("1 - Toplama");
    Console.WriteLine("2 - Çıkarma");
    Console.WriteLine("3 - Çarpma");
    Console.WriteLine("4 - Bölme");
    Console.WriteLine("5 - Çıkış");
    Console.Write("Lütfen bir işlem seçiniz (1-5): ");
    secim = Convert.ToInt32(Console.ReadLine());

    switch (secim)
    {
        case 1:
            Console.WriteLine("Toplama işlemi seçildi.");
            // Toplama işlemi kodları buraya gelecek
            break;
        case 2:
            Console.WriteLine("Çıkarma işlemi seçildi.");
            // Çıkarma işlemi kodları buraya gelecek
            break;
        case 3:
            Console.WriteLine("Çarpma işlemi seçildi.");
            // Çarpma işlemi kodları buraya gelecek
            break;
        case 4:
            Console.WriteLine("Bölme işlemi seçildi.");
            // Bölme işlemi kodları buraya gelecek
            break;
        case 5:
            Console.WriteLine("Çıkış yapılıyor...");
            break;
        default:
            Console.WriteLine("Geçersiz seçim, lütfen tekrar deneyiniz.");
            break;
    }
} while (secim != 0);

//////////////

object a;
int b;

do
{
    Console.Write("Bir değer giriniz: ");
    a = Convert.ToString(Console.ReadLine());
    Console.Write("Bir sayı giriniz: ");
    b = Convert.ToInt32(Console.ReadLine());
    for (int i = 0; i < b; i++)
    {
        Console.Write(a);
    }
    break;
} while (a != "e" || a != "E");

Console.WriteLine("               ");
Console.WriteLine("Çıkış yapıldı.");
Console.ReadLine();

/////////////////


int sayi1,sayi2;

Console.Write("bir sayi giriniz: ");
sayi1 = Convert.ToInt32(Console.ReadLine());

for (sayi2 =1; sayi2 <= sayi1; sayi2++)
{
    for (int i = 1; i <= sayi2; i++)
    {
        Console.Write("*");
    }
Console.WriteLine();
}

///////////////7