// Programlama I ders içi alıştırmalar (tek tek çalıştırılacak parçalar, tek dosya olarak derlenmez)

float borc=50f;
int sayac=0;

while (borc < 100)
{
    borc=borc+borc*0.02f;
    sayac++;
}
Console.WriteLine(sayac);

///////////

string cevap,kelime;
int sayi;

do
{
Console.Write("Bir kelime giriniz: ");
kelime=Console.ReadLine();

Console.Write("Bir sayı giriniz: ");
sayi=Convert.ToInt32(Console.ReadLine());

for (int i = 0; i < sayi; i++)
{
    Console.WriteLine(kelime);
}
Console.Write("Devam etmek istiyor musunuz? e/E H/h: ");
cevap = Convert.ToString(Console.ReadLine());

}while(cevap=="e"||cevap=="E");

///////////////

char ch;
do
{
    Console.Write("bir karakter giriniz:");
    ch = Convert.ToChar(Console.ReadLine());
    if (ch == 'q' || ch == 'Q')
    {
        Console.WriteLine("Döngüden çıkıyorsunuz.");
        break;
    }
    else
    {
        Console.WriteLine("döngüye devam.");
    }
}while(true);
Console.ReadLine();

//////////////////

int sayi,toplam=0,bironcekisayi=0;

for (; ; )
{
    Console.Write("bir sayı giriniz: ");
    sayi = Convert.ToInt32(Console.ReadLine());
    if (sayi == 0)
    {
        break;
    }
    if (sayi == bironcekisayi)
    {
        Console.WriteLine("Farklı bir sayı giriniz: ");
        continue;
    }
toplam+=sayi;
bironcekisayi=sayi;
        
}
Console.WriteLine("toplam: " + toplam);
Console.ReadLine();

//////////////////

int []sayilar = {8,4,12,3,5,7,1};
int toplam=0;

for (int i = 0; i < sayilar.Length; i++)
{
    toplam=toplam+sayilar[i];
}
Console.WriteLine(toplam);

//////////////

int [] sayilar=[6];
int ortalama,sayac=0,toplam=0;

for (int i = 0; i < sayilar.Length; i++)
{
Console.Write("6 tane sayı giriniz: ");

sayilar[i] = Convert.ToInt32(Console.ReadLine());
}


                                                                              /*(bunu düzelt!)*/
for (int i = 0; i < sayilar.Length; i++)
{
    if (sayilar[i] % 2 != 0)
    {
        sayac++;
        toplam+=toplam+sayilar[i];
    }
}
ortalama=toplam/sayac;

Console.WriteLine(ortalama);

                                                                              (bunu düzelt!)

//////


