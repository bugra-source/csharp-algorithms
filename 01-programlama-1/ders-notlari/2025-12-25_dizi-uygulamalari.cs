// Programlama I ders içi alıştırmalar (tek tek çalıştırılacak parçalar, tek dosya olarak derlenmez)

/*Console.Write("1. Sınıfın mevcudunu giriniz: ");
int mevcut1 = Convert.ToInt32(Console.ReadLine());
int[] sinif1 = new int[mevcut1];
Console.Write("2. Sınıfın mevcudunu giriniz: ");
int mevcut2 = Convert.ToInt32(Console.ReadLine());
int[] sinif2 = new int[mevcut2];

for (int i = 0; i < mevcut1; i++)
{
 Console.Write("1. Sınıfın öğrencisinin notunu giriniz: ");   
 sinif1[i] = Convert.ToInt32(Console.ReadLine());
}
for (int i = 0; i < mevcut2; i++)
{
 Console.Write("2. Sınıfın öğrencisinin notunu giriniz: ");   
 sinif2[i]= Convert.ToInt32(Console.ReadLine());
}
float ortalama1=0,ortalama2=0;

for (int i = 0; i < mevcut1; i++)
{
    ortalama1 += Convert.ToSingle(sinif1[i]);
}
for (int i = 0; i < mevcut2; i++)
{
    ortalama2 += Convert.ToSingle(sinif2[i]);
}

ortalama1 = ortalama1 / mevcut1;
ortalama2 = ortalama2 / mevcut2;

Console.WriteLine($"1. Sınıfın Ortalaması: {ortalama1}");
Console.WriteLine($"2. Sınıfın Ortalaması: {ortalama2}");
*/


/*int [][] sınıflar = new int[2][];

Console.Write("1. Sınıfın mevcudunu giriniz: ");
int mevcut1 = Convert.ToInt32(Console.ReadLine());
sınıflar[0] = new int[mevcut1];
Console.Write("2. Sınıfın mevcudunu giriniz: ");
int mevcut2 = Convert.ToInt32(Console.ReadLine());
sınıflar[1] = new int[mevcut2];

for (int i = 0; i < mevcut1; i++)
{
 Console.Write("1. Sınıfın öğrencisinin notunu giriniz: ");   
 sınıflar[0][i] = Convert.ToInt32(Console.ReadLine());
}
for (int i = 0; i < mevcut2; i++)
{
 Console.Write("2. Sınıfın öğrencisinin notunu giriniz: ");   
 sınıflar[1][i]= Convert.ToInt32(Console.ReadLine());
}

float ortalama1=0,ortalama2=0;

for (int i=0;i<sınıflar[0].Length;i++)
{
    ortalama1 += Convert.ToSingle(sınıflar[0][i]);
}
for (int i=0;i<sınıflar[1].Length;i++)
{
    ortalama2 += Convert.ToSingle(sınıflar[1][i]);
}

ortalama1 = ortalama1 / sınıflar[0].Length;
ortalama2 = ortalama2 / sınıflar[1].Length;

Console.WriteLine($"1. Sınıfın Ortalaması: {ortalama1}");
Console.WriteLine($"2. Sınıfın Ortalaması: {ortalama2}");*/