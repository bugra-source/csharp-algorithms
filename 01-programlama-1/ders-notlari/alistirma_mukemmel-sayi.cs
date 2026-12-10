// Programlama I ders içi alıştırmalar (tek tek çalıştırılacak parçalar, tek dosya olarak derlenmez)

int sayi1;
int toplam = 0;

Console.Write("Lütfen bir sayı giriniz: ");
sayi1 = Convert.ToInt32(Console.ReadLine());

for (int i = 1; i < sayi1; i++)
{
    if (sayi1 % i == 0)
    {
        toplam += i;
    }
    else
    {
        continue;
    }
}
if (toplam == sayi1)
{
    Console.WriteLine("{0} mükemmel bir sayıdır.", sayi1);
}
else
{
    Console.WriteLine("{0} mükemmel bir sayı değildir.", sayi1);
}