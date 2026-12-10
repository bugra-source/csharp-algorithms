// Programlama I ders içi alıştırmalar

/*int sayi=0;

while (sayi<100)
{
    sayi++;
    if (sayi % 3 == 0)
    {
        continue;
    }
    Console.WriteLine(sayi);
}*/

/*string sifre_1="1234";
int deneme=1;

Console.Write("Kullanıcı adınızı giriniz: ");
    string kullanıcı = Console.ReadLine();
    Console.Write("Şifrenizi giriniz: ");
    string sifre = Console.ReadLine();

do
{
    if (sifre_1 == sifre)
    {
        Console.WriteLine("Başarıyla giriş yaptınız!");
        continue;
    }
    Console.Write($"Şifreyi tekrar giriniz ({3-deneme} hakkınız kaldı): ");
    sifre = Console.ReadLine();
    deneme++;
 if (deneme == 3)
    {
        break;
    }

}while(sifre_1!=sifre);*/
/*puanlı sayı tahmin oyunu*/
int[] b=[100];
Random a = new Random();

for (int i = 0; i < b.Length; i++)
{
    b[i] = a.Next(1, 100);
}
while(true)
{
    Console.Write("1-100 arasında bir sayı tahmin ediniz: ");
    int tahmin = Convert.ToInt32(Console.ReadLine());
    bool bulundu = false;

    for (int i = 0; i < b.Length; i++)
    {
        if (b[i] == tahmin)
        {
            Console.WriteLine("Tebrikler, doğru tahmin!");
            bulundu = true;
            break;
        }
    }
    if (bulundu)
    {
        break;
    }
    else
    {
        Console.WriteLine("Yanlış tahmin, tekrar deneyiniz.");
    }
}


///////////////


char [] baba=new char[6];

for (int i=0;i<baba.Length;i++)
{
    baba[i]=rnd.Next('A','T','G','C');
}
