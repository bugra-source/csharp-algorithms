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

int[][][] indeksler = new int[3][][];
Random rnd = new Random();
int []satisAdedi = new int[5]{3,4,2,5,10};
string [] isimleri = new string[5]{"palto","elmas","altın", "silgi", "kalem"};
int []stokAdedi = new int[5]{10,20,15,30,50};

Console.WriteLine("Mağaza Satış Raporu");
Console.WriteLine("---------------------");
for (int i=0;i<isimleri.Length;i++)
{
    Console.WriteLine($"Ürün Adı: {isimleri[i]}");
    Console.WriteLine($"Stok Adedi: {stokAdedi[i]}");
    Console.WriteLine($"Satış Adedi: {satisAdedi[i]}");
}
Console.WriteLine("---------------------");

while (true){

Console.Write("Satmak istediğiniz ürünün adını giriniz(çıkmak için exit yazın): ");
string urunAdi = Console.ReadLine();
if (urunAdi.ToLower() == "exit")
{
    break;
}
Console.Write("Kaç adet satmak istiyorsunuz(çıkmak için exit yazın): ");
int adet = Convert.ToInt32(Console.ReadLine());

if (urunAdi.ToLower() == "exit")
{
    break;
}

for (int i = 0; i < isimleri.Length; i++)
{
    if (urunAdi == isimleri[i])
    {
        if (adet <= stokAdedi[i])
        {
            stokAdedi[i] -= adet;
            Console.WriteLine($"{urunAdi} ürününden {adet} adet satıldı. Kalan stok: {stokAdedi[i]}");
        }
}
        else
        {
            Console.WriteLine($"Yetersiz stok! Mevcut stok: {stokAdedi[i]}");
        }
    }
}

//int[] coksatanlar = (int[])satisAdedi.Clone();
//Array.Sort(coksatanlar);

//Array.Resize(ref isimleri, isimleri.Length + 1);
//Array.Reverse(coksatanlar);