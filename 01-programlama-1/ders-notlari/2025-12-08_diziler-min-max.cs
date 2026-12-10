// Programlama I ders içi alıştırmalar (tek tek çalıştırılacak parçalar, tek dosya olarak derlenmez)

int [] dizi = {100,-250,400,1025,55,900,654,450,340,700};
int i,max=dizi[0];
for (i=0;i<dizi.Length;i++)
{
    if(max<dizi[i])
    {
        max=dizi[i];
    }
}
Console.WriteLine("dizinin en büyük elemanı: " + max);
Console.ReadLine();

///////////////////

int [] dizi = {100,-250,400,1025,55,900,654,450,340,700};
int i,max=dizi[0],max2=dizi[0],a=0,b=0;

for (i=0;i<dizi.Length;i++)
{
    if(max<dizi[i])
    {
        max=dizi[i];
        a=i;
    }
    if(max2>dizi[i])
    {
        max2=dizi[i];
        b=i;
    }
}
Console.WriteLine("Dizideki en büyük sayı: " + max);
Console.WriteLine("En büyük sayıya ulaşmak için yapılan artış sayısı: " + a);
Console.WriteLine("Dizideki en küçük sayı: " + max2);
Console.WriteLine("En küçük sayıya ulaşmak için yapılan azalış sayısı: " + b);
Console.ReadLine();

//////////////////////

int i,maks=0,maks2=0;
int [] puan=new int[6];
string [] isim=new string[6];

for (i = 0; i < 6; i++)
{
    Console.Write("{0}. öğrencinin ismini giriniz: ", i + 1);
    isim[i] = Console.ReadLine();
    Console.Write("{0}. öğrencinin notunu giriniz: ", i + 1);
    puan[i] = Convert.ToInt32(Console.ReadLine());

    if (puan[i] > maks)
    {
        maks = puan[i];    
    }
}

Console.WriteLine("en yüksek notu alan öğrenci {0},puanı: {1}", isim[maks2], maks);


////////////////////////

/*int [] dizi = {100,-250,400,1025,55,900,654,450,340,700};
int i,max=dizi[0],max2=dizi[0],a=0,b=0;

for (i=0;i<dizi.Length;i++)
{
    if(max<dizi[i])
    {
        max=dizi[i];
        a=i;
    }
    if(max2>dizi[i])
    {
        max2=dizi[i];
        b=i;
    }
}
Console.WriteLine("Dizideki en büyük sayı: " + max);
Console.WriteLine("En büyük sayıya ulaşmak için yapılan artış sayısı: " + a);
Console.WriteLine("Dizideki en küçük sayı: " + max2);
Console.WriteLine("En küçük sayıya ulaşmak için yapılan azalış sayısı: " + b);
Console.ReadLine();*/

using System.Numerics;

int i,maks=0,maks2=0;
int [] puan=new int[6];
string [] isim=new string[6];

for (i = 0; i < 6; i++)
{
    Console.Write("{0}. öğrencinin ismini giriniz: ", i + 1);
    isim[i] = Console.ReadLine();
    Console.Write("{0}. öğrencinin notunu giriniz: ", i + 1);
    puan[i] = Convert.ToInt32(Console.ReadLine());

    if (puan[i] > maks)
    {
        maks = puan[i];    
    }
}

Console.WriteLine("en yüksek notu alan öğrenci {0},puanı: {1}", isim[maks2], maks);

/////////////////7

int[] dizi = { 1, 2, 3, 4, 5};

foreach(int eleman in dizi)
{
    Console.WriteLine(eleman);
    Console.WriteLine("\n\n************");
    Console.ReadLine();
}
Random rnd=new Random();
int [] rasgeleDizi=new int[100];

for (int i = 0; i < 100; i++)
{
    rasgeleDizi[i]=rnd.Next(1,11);
}
int [] adet=new int[10];
for (int i = 0; i < rasgeleDizi.Length; i++)
{
    adet[rasgeleDizi[i]-1]++;
}
for (int i = 0; i < 10; i++)
{
    Console.WriteLine("{0,3} sayısından {1} adet var",i+1,adet[i]);
}

/////////////////

Random r=new Random();
int [] dizi=new int[20];
char [] chr =new char[20];

for (int i=0;i<dizi.Length;i++)
{
    dizi[i]=r.Next(1,15);
    chr[i]=(char)r.Next[33, 126];

}
for (int i=0;i<dizi.Length;i++)
{
    Console.Write("{0,2}. değer 1,2 <<<> ",i,dizi[i]);
    for (int j=0;j<dizi[i];j++)
    {
        Console.Write(chr[i]);
        Console.WriteLine();
}

////////////////////77

