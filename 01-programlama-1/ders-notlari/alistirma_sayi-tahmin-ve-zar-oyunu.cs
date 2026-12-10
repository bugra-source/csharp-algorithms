// Programlama I ders içi alıştırmalar (tek tek çalıştırılacak parçalar, tek dosya olarak derlenmez)

int gizli_sayi = 28;
int sayi1;
 Console.Write("Gizli sayıyı tahmin etmek için bir sayı giriniz: ");
while (true)

{
    sayi1= Convert.ToInt32(Console.ReadLine());
 
    if (sayi1 < gizli_sayi)
    {
        Console.Write("Daha büyük bir sayı giriniz: ");
    }
    else if (sayi1 > gizli_sayi)
    {
        Console.Write("Daha küçük bir sayı giriniz: ");
    }
    else
    {
        Console.Write("Tebrikler! Doğru tahmin ettiniz.");
        break;
    }
}

/////////////////

Random rnd = new Random();
int randomNumber = rnd.Next(1, 7);

int randomNumber2 = rnd.Next(1, 7);

switch (randomNumber)
{
    case (1):
        Console.WriteLine("Birinci oyuncu: *");
        break;
    case (2)    :
        Console.WriteLine("Birinci oyuncu: * *");
        break;
    case (3):
        Console.WriteLine("Birinci oyuncu: * * *");
        break;
    case (4):
        Console.WriteLine("Birinci oyuncu: * * ");
        Console.WriteLine("                * *");
        break;
    case (5):
        Console.WriteLine("Birinci oyuncu:  * * *");
        Console.WriteLine("                  * *");
        break;
    case (6):
        Console.WriteLine("Birinci oyuncu: * * *");
        Console.WriteLine("                * * *");
        break;
}
Console.WriteLine("----------------------------");
switch (randomNumber2)
{
    case (1):
        Console.WriteLine("İkinci oyuncu: *");
        break;
    case (2)    :
        Console.WriteLine("İkinci oyuncu: * *");
        break;
    case (3):
        Console.WriteLine("İkinci oyuncu: * * *");
        break;
    case (4):
        Console.WriteLine("İkinci oyuncu: * * ");
        Console.WriteLine("                * *");
        break;
    case (5):
        Console.WriteLine("İkinci oyuncu: * * *");
        Console.WriteLine("                 * *");
        break;
    case (6):
        Console.WriteLine("İkinci oyuncu:  * * *");
        Console.WriteLine("                 * * *");
        break;
}

if (randomNumber > randomNumber2)
{
    Console.WriteLine("Birinci oyuncu kazandı!");
}
else if (randomNumber < randomNumber2)
{
    Console.WriteLine("İkinci oyuncu kazandı!");
}
else
{
    Console.WriteLine("Beraberlik!");
}

/////////////////