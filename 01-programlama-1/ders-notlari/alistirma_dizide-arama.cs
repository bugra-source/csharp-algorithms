// Programlama I ders içi alıştırmalar (tek tek çalıştırılacak parçalar, tek dosya olarak derlenmez)

/*Random rnd = new Random();
int[] dizi = new int[20];
int sayac=0;
int aranan;

for (int i = 0; i < dizi.Length; i++)
{
    dizi[i]=rnd.Next(0,51);
}
for (int i = 0; i < dizi.Length; i++)
{
    Console.WriteLine(dizi[i]);
}

Console.Write("Dizide aramak istediğiniz sayıyı giriniz: ");
aranan = Convert.ToInt32(Console.ReadLine());

bool bulundu=false;

for (int i = 0; i < dizi.Length; i++)
{
    if (aranan == dizi[i])
    {
    bulundu=true;
    Console.WriteLine($"Kelimeniz {i+1}. indekste bulundu");
    sayac++;

    }
}
if (!bulundu)
{
    Console.WriteLine("Kelimeniz bulunamadı");
}
Console.WriteLine($"Kelimeniz dizide {sayac} kere geçiyor");
*/
/*
string rakamlar = "0123456789";
string sesliharf = "aeıioöuü";
int sayac1=0,sayac2=0,toplam=0;
string metin;

Console.WriteLine("bir metin giriniz: ");
metin = Console.ReadLine().ToLower();

foreach (char i in metin)
{
    foreach(char k in rakamlar)
    {
        if (i==k)
        {
            toplam+=Convert.ToInt32(k.ToString());
            sayac1++;
        }
    }
    foreach(char c in sesliharf)
    {
        if (c==i)
        {
            sayac2++;
        }
    }
}
Console.WriteLine($"{sayac1} {sayac2}");
Console.WriteLine(toplam);
*/
/*
int[][] departman = new int [3][];
departman [0]= new int[3];
departman [1]= new int[2];
departman [2]= new int[4];
double ortalama1=0,ortalama2=0,ortalama3=0;
Random rnd = new Random();

for (int i = 0; i < departman[0].Length; i++)
{
    departman[0][i]= rnd.Next(10000,20000);
}
for (int i = 0; i < departman[1].Length; i++)
{
    departman[1][i]= rnd.Next(10000,20000);
}
for (int i = 0; i < departman[2].Length; i++)
{
    departman[2][i]= rnd.Next(10000,20000);
}

for (int i = 0; i < departman[0].Length; i++)
{
    ortalama1+=departman[0][i];
}
for (int i = 0; i < departman[1].Length; i++)
{
    ortalama2+=departman[1][i];
}
for (int i = 0; i < departman[2].Length; i++)
{
    ortalama3+=departman[2][i];
}

ortalama1=ortalama1/departman[0].Length;
ortalama2=ortalama2/departman[1].Length;
ortalama3=ortalama3/departman[2].Length;

Console.WriteLine($"1. departmanın ortalaması: {ortalama1}, ikinci departmanın ortalaması: {ortalama2}, üçüncü departmanın ortalaması: {ortalama3}");
*/

int[,] matris = new int[5, 5];
int solkosegentoplam=0;
int kosetoplam=0;
Random rnd = new Random();

for (int i = 0; i < 5; i++)
{
    for(int j = 0; j < 5; j++)
    {
        matris[i,j]=rnd.Next(0,10);
    }
    Console.WriteLine();
}
for (int i = 0; i < 5; i++)
{
    for(int j = 0; j < 5; j++)
    {
        Console.Write(matris[i,j]+"  ");
    }
    Console.WriteLine();
}


for (int i = 0; i < 5; i++)
{
    for(int j = 0; j < 5; j++)
    {
        if (i + j == 4)
        {
            solkosegentoplam+=matris[i,j];
        }
    }
}
for (int i = 0; i < 5; i++)
{
    for(int j = 0; j < 5; j++)
    {
        if (i == 0 && j==0||i == 4 && j==4||i == 0 && j==4||i == 4 && j==0)
        {
            kosetoplam+=matris[i,j];
        }
    }
}
Console.WriteLine($"Sol köşegen toplamı: {solkosegentoplam} , köşelerin toplamı: {kosetoplam}");
