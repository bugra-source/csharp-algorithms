// Programlama I ders içi alıştırmalar (tek tek çalıştırılacak parçalar, tek dosya olarak derlenmez)


var names = new List<string> { "hasan", "bugra", "kerem", "onur" };

foreach (var name in names)
{
    Console.WriteLine($"Merhaba {name.ToUpper()}!");

}

////////

int vize, final;
float ortalama;

Console.Write("Vize notunuzu giriniz: ");
vize = Convert.ToInt32(Console.ReadLine());
Console.Write("Final notunuzu giriniz: ");
final = Convert.ToInt32(Console.ReadLine());
ortalama = (vize * 40.0f / 100) + (final * 60.0f / 100.0f);

if (final < 50)
{
    Console.WriteLine("Dersten kaldınız. Final notunuz 50'den az!");
}
else if (ortalama < 45)
{
    Console.WriteLine($"Dersten kaldınız!:{ortalama}");
}

else if (ortalama >= 45)
{
    Console.WriteLine($"Ortalamanız:{ortalama} , Dersten geçtiniz");
}
if (ortalama >= 90)
{
    Console.WriteLine("AA");
}
else if (ortalama >= 80)
{
    Console.WriteLine("BB");
}
else if (ortalama >= 70)
{
    Console.WriteLine("CC");
}
else if (ortalama >= 45)
{
    Console.WriteLine("DD");
}
///////

for (int i = 0; i < 10; i++)
{
  if (i == 4)
  {
    continue;
  }
  Console.WriteLine(i);
}

///////////

int i = 0;
while (i < 10)
{
    if (i == 4)
    {
        i++;
        continue;
    }
        Console.WriteLine(i);
    
    i++;
}   

//////////

Console.WriteLine("Bir sayı giriniz: ");
string a = Console.ReadLine();
char b = Convert.ToChar(a);
int c = Convert.ToInt32(b);

Console.WriteLine(c);

/////////

Console.Write("Bölünmesini istediğiniz sayıyı giriniz: ");
int sayi1 = int.Parse(Console.ReadLine());
Console.Write("Böleni giriniz: ");
int sayi2 = int.Parse(Console.ReadLine());
int kalan = sayi1 / sayi2;
Console.WriteLine("Kalan: " + (sayi1 - sayi2 * kalan));

////////////

/*int sayi1 = 2;
object x = sayi1;
Console.WriteLine(x);
int sayi2 = (int)x;*/

/////////////