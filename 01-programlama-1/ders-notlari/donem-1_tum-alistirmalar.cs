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
{]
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

Console.Write("Eleman sayısını giriniz: ");
int n=Convert.ToInt32(Console.ReadLine());
int sayac=0;

int []sayi = new int[n];

Random rnd = new Random();

while (true)
{
for (int i=0; i<sayi.Length; i++)
{
    sayi[i]=rnd.Next(1,10);
}
if (sayi.SequenceEqual(sayi.Reverse()))
{
    Console.WriteLine("Palindrom diziniz " +sayac+" denemede bulundu.");
    break;
}
else
{
    sayac++;
}
}

////////////

int sayac=0;
char [] gen = new char[6];
char [] anne= new char[6];
char [] baba= new char[6];
char [] yenidizilim= new char[6];
char [] nukleotitler = new char []{'A','T','G','C'};
Random rnd = new Random();

for (int i = 0; i < gen.Length; i++)
{
    Console.Write("Nükleotitleri giriniz: ");
    gen[i]=Convert.ToChar(Console.ReadLine());
}

while(true)
{

for (int i=0;i<baba.Length;i++)
{
    baba[i]=nukleotitler[rnd.Next(0,4)];
}

for (int i=0;i<anne.Length;i++)
{
    anne[i]=nukleotitler[rnd.Next(0,4)];
}

for (int i=0;i<3;i++)
    {
    yenidizilim[i]=anne[i];
    }
for (int i=3;i<6;i++)
    {
    yenidizilim[i]=baba[i];
    }
    
    if (new string(yenidizilim) == new string(gen))
    {
        break;
    }
    else
    {
        sayac++;
    }
}
Console.WriteLine("--------------");
Console.WriteLine("Deneme sayısı: "+sayac);
Console.WriteLine("--------------");
Console.WriteLine("Yeni Dizilim: "+new string(yenidizilim));
Console.WriteLine("--------------");
Console.WriteLine("Annenin Gen Dizilimi: "+new string(anne));
Console.WriteLine("--------------");
Console.WriteLine("Babanın Gen Dizilimi: "+new string(baba));
Console.WriteLine("--------------");

////////////////////////

/*int[,] dizi={{1,2,3},{4,5,6},{7,8,9}};
dizi[1,1]=100;
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 2; j++)
    {
        Console.Write("{0,5}",dizi[i,j]);
    }
    Console.WriteLine();
}*/

/*int [,] dizi = new int[4, 4];
int k=1;
for (int i = 0; i < 4; i++)
{
    for (int j = 0; j < 4; j++)
    {
        dizi[i,j]=k;
        dizi[j,i]=k;
        k++;
    }
}
k=1;
foreach (int x in dizi)
{
    Console.Write(x+" ");
    if (k%4==0)
    {
        Console.WriteLine();
    }
    k++;
}
Console.ReadLine();*/

/*int[,,] dizi = {{{1,2,3},{4,5,6},{7,8,9}},{{10,11,12},{13,14,15},{16,17,18}},{{19,20,21},{22,23,24},{25,26,27}}};
int i,j,k;
for (i = 0; i < 3; i++)
{
    for (j = 0; j < 3; j++)
    {
        for (k = 0; k < 3; k++)
        {
            Console.Write("dizi{0}[{1},{2}={3} ",i,j,k,dizi[i,j,k]);
        }
    }
}*/

/*int val=15;
int[,] dizi=new int[val,val];
for (int i = 0; i < val; i++)

    for (int j = 0; j < val; j++)
    {
        if (i==j){
        dizi[i,j]=1;
        dizi[i,val-j-1]=1;
        }
        if ((i==val/2)||(j==val/2))
        {
            dizi[i,j]=1;
        }
    }
    for (int i = 0; i < val; i++)
    {
        for (int j = 0; j < val; j++)
        {
        if (dizi[i,j]==1)
            Console.Write("*");
        else
            Console.Write(" ");
        }
        Console.ReadLine();
    }
Console.ReadLine();*/

/*int[][]dizi=new int[3][];
dizi[0]=new int[]{1,2,3};
dizi[1]=new int[]{4,5,6,7};
dizi[2]=new int[]{8,9};

for (int i = 0; i < dizi.GetLength(0); i++)
{
    for (int j = 0; j < dizi[i].Length; j++)
    {
        Console.WriteLine("dizi{0}[{1}]={2}",i,j,dizi[i][j]);
        Console.WriteLine("\n****************\n");
        Console.ReadLine();
    }
}
for (int i = 0; i < dizi.Length; i++)

    for (int j = 0; j < dizi[i].Length; j++)
    
        Console.WriteLine("dizi{0}[{1}]={2}",i,j,dizi[i][j]);
        Console.WriteLine("\n****************\n");
        Console.ReadLine();

foreach (int[] altDizi in dizi)
    foreach (int j in altDizi)
    {
        Console.WriteLine("{0,3}",j);
    }
Console.ReadLine();*/

/*Random r = new Random();
Array dizi = Array.CreateInstance(typeof(int), 4, 3, 2);
for (int i = 0; i <= dizi.GetUpperBound(0); i++)
    for (int j = 0; j <= dizi.GetUpperBound(1); j++)
        for (int k = 0; k <= dizi.GetUpperBound(2); k++)
            dizi.SetValue(i+j+k, i, j, k);
            for (int i = 0; i <= dizi.GetUpperBound(0); i++)
                for (int j = 0; j <= dizi.GetUpperBound(1); j++)
                    for (int k = 0; k <= dizi.GetUpperBound(2); k++)
                        Console.WriteLine("{0}{1}{2}", i, j, k, dizi.GetValue(i, j, k));
Console.WriteLine("**************");
Console.ReadLine();

for (int i=0;i<dizi.Length;i++)
    for (int j = 0; j < dizi.GetLength(1); j++)
        for (int k = 0; k < dizi.GetLength(2); k++)
        {
            dizi.SetValue(r.Next(10,100), i, j, k);
            Console.WriteLine("{0}{1}{2}={3}", i, j, k, dizi.GetValue(i, j, k));
        }
Console.WriteLine("**************");
Console.ReadLine();*/

/////////////////////


int[,] matris = new int[5, 5];
string[,] gorunenMatris = new string[5, 5];
Random rnd = new Random();
int yerlestirilenMayin = 0;

for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        matris[i, j] = 0;
        gorunenMatris[i, j] = "O";
    }
}

while (yerlestirilenMayin < 3)
{
    int satir = rnd.Next(0, 5); 
    int sutun = rnd.Next(0, 5); 

    if (matris[satir, sutun] == 0)
    {
        matris[satir, sutun] = 1;
        yerlestirilenMayin++;
    }
}
for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        Console.Write(gorunenMatris[i, j] + " ");
    }
    Console.WriteLine();
}     
while (true)
{
    Console.Write("Satır ve Sütun sırayla girin : ");
    int satir = Convert.ToInt32(Console.ReadLine());
    int sutun = Convert.ToInt32(Console.ReadLine());

    if (matris[satir, sutun] == 1)
    {
        Console.WriteLine("Mayına bastınız! Oyun bitti.");
        break;
    }
    else
    {
        gorunenMatris[satir, sutun] = "X";
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                Console.Write(gorunenMatris[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}

////////////

/*int[] dizi1 = { 1, 2, 3, 4, 5, 6 };
int[] dizi2 = new int[10];
int [] dizi3 = new int[10];
Array.Copy(dizi1,2,dizi2,5,3); //dizi1'in 2. elemanından başlayıp 3 elemanı, dizi2 nin 5. elemanından başlarayarak yapıştır
foreach (int i in dizi2)
{
    Console.WriteLine(i+" ");
    Console.ReadLine();
    Console.WriteLine("***************");
}*/
/*
dizi1.CopyTo(dizi3, 2); dizi1'in tüm elemanlarını dizi3'ün 2. elemanından başlayarak yapıştır
foreach (int i in dizi3)
{
    Console.WriteLine(i + " ");
    Console.ReadLine();
}
*/
/*
Array strArray = Array.CreateInstance(typeof(string), 6); //string türünde 5 elemanlı dizi oluşturur
strArray.SetValue("Ankara", 0);
strArray.SetValue("İstanbul", 1);
strArray.SetValue("İzmir", 2);
strArray.SetValue("Adana", 3);
strArray.SetValue("Antalya", 4);
strArray.SetValue("Trabzon", 5);

Console.WriteLine("Sırasız dizi elemanları:");
foreach (string sehir in strArray)
{
    Console.WriteLine(sehir);
}
Array.Sort(strArray); //dizi elemanlarını sıralar
Console.WriteLine("Sıralı dizi elemanları:");
foreach (string sehir in strArray)
{
    Console.WriteLine(sehir);
}*/
/*
string[] sehirler = { "Ankara", "İstanbul", "İzmir", "Adana", "Antalya", "Trabzon" };
string str;
int index;
Console.WriteLine("Aranan şehir adını giriniz:");
str = Console.ReadLine();
Array.Sort(sehirler);
index = Array.BinarySearch(sehirler, str);
if (index >= 0)
    Console.WriteLine("{0} bulundu, index değeri: {1}", str, index);
else
    Console.WriteLine("{0} bulunamadı.", str);
Console.ReadLine();*/

/*int a=0, b=0;
string[] isimler = { "Ali", "Veli", "Ayşe", "Fatma", "Ahmet" };
Console.WriteLine("Aranan ismi giriniz:");
string aranacak = Console.ReadLine();
foreach (string isim in isimler)
{
    if (aranacak.Equals(isim))
    {
        a++;
        break;
    }
    else
    {
        b++;
    }
}
if (a>0)
    Console.WriteLine("Aranan isim dizide vardır.");
else
    Console.WriteLine("Aranan isim dizide yoktur.");
    Console.WriteLine("index {0}", b);
Console.ReadLine();*/
/*
int[] dizi = { 7, 3, 5, 1, 2, 6, 4 }; // Karışık bir dizi örneği
int gecici, j;

for (int i = 1; i < dizi.Length; i++)
{
    gecici = dizi[i];
    j = i - 1;

    // Kendisinden önceki elemanlar gecici'den büyük olduğu sürece sağa kaydır
    while (j >= 0 && dizi[j] > gecici)
    {
        dizi[j + 1] = dizi[j];
        j--;
    }
    // Boş kalan yere gecici elemanı yerleştir
    dizi[j + 1] = gecici;
}

// Sonucu Yazdır
foreach (int i in dizi)
{
    Console.WriteLine(i);
}
*/

/*int[] dizi = { 7, 3, 5, 1, 2, 6, 4 }; // Karışık bir dizi örneği
int gecici;

for (int i = 0; i < dizi.Length / 2; i++)
{
    gecici = dizi[1];
    dizi[i]=dizi[dizi.Length - 1 - i];  //diziyi ters çevirme
    dizi[dizi.Length - 1 - i] = gecici;
}
foreach (int i in dizi)
{
    Console.WriteLine(i+" ");
}
*/

/*Array.Reverse(dizi,1,4); //diziyi ters çevirme
foreach (int i in dizi)
{
    Console.WriteLine(i + " ");
}*/


/////////////////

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

///////////////////////

/* program  çalıştırıldığında 1 ile 100 arasında elemanları olan 20 elemanlı bir dizi oluştursun. Daha sonra bu dizide en küçük ve en büyük elemanları ekrana yazdırsın.*/

/*Random rnd = new Random();
int[] sayilar = new int[10];

for (int i = 0; i < sayilar.Length; i++)
{
    Console.Write("Sayı Giriniz:");
    sayilar[i] = Convert.ToInt32(Console.ReadLine());
}
int[] sayilar2 = (int[])sayilar.Clone();
Array.Sort(sayilar);

for (int i = 0; i < sayilar.Length; i++)
{
    Console.Write(sayilar[i] + " ");
}
Console.WriteLine();
Console.WriteLine($"En Küçük Eleman: {sayilar[0]}");
Console.WriteLine($"En Büyük Eleman: {sayilar[sayilar.Length - 1]}");

for (int i = 0; i < sayilar2.Length; i++)
{
    if (sayilar2[i] == sayilar[0])
    {
        Console.WriteLine($"Orijinal Dizideki En Küçük Elemanın İndexi: {i}");
    }    if (sayilar2[i] == sayilar[sayilar.Length - 1])
    {
        Console.WriteLine($"Orijinal Dizideki En Büyük Elemanın İndexi: {i}");
    }
}*/


//MUHTEMEL SINAV SORUSU (çalışın falan diye zırvaladı)

/*string anahtar ,sonuc="bulunamadı";
int indeks=0,i=0;
string[] isimler = new string[5];
int [] sıra = new int[5];
isimler[0] = "Ali";
isimler[1] = "Veli";
isimler[2] = "Ali";
isimler.SetValue("Ali",3);
isimler.SetValue("Osman",4);
Console.WriteLine(isimler[4][3]);
Console.ReadLine();
Console.WriteLine("Anahter Kelimeyi Giriniz:");
anahtar = Console.ReadLine();

do
{
    if (isimler[indeks] == anahtar)
    {
        sıra[i] = indeks;
        i++;
    }
indeks++;
}while (indeks < isimler.Length);

if (i == 0)
{
    Console.WriteLine(sonuc);
    Console.ReadLine();
}
else
{
    Console.WriteLine(anahtar+ " ");
    for (int j = 0; j < i; j++)
    {
        Console.WriteLine(sıra[j]+ " .");
        Console.WriteLine("İndekslerde mevcuttur.");
        Console.ReadLine();
    }
}*/

//muhtemel sınav sorusu(aynı şekil zırvaladı çalışın falan diye)

/*string metin;
string sesliHarfler = "aeıioöuü";
string sessizHarfler = "bcçdfgğhjklmnprsştvyz";
string rakamlar = "0123456789";
int sesliSay=0, sessizSay=0, rakamSay=0, digerSay=0;
Console.WriteLine("Bir Metin Giriniz:");
metin = Console.ReadLine().ToLower();

foreach (char ch in metin)
{
    foreach (char sh in sesliHarfler)
    {
        if (ch == sh)
        {
            sesliSay++;
        }
    }
    foreach (char sh in sessizHarfler)
    {
        if (ch == sh)
        {
            sessizSay++;
        }
    }
    foreach (char sh in rakamlar)
    {
        if (ch == sh)
        {
            rakamSay++;
        }
    }
}
digerSay = metin.Length - (sesliSay + sessizSay + rakamSay);
Console.WriteLine($"Sesli Harf Sayısı: {sesliSay}");
Console.WriteLine($"Sessiz Harf Sayısı: {sessizSay}");
Console.WriteLine($"Rakam Sayısı: {rakamSay}");
Console.WriteLine($"Diğer Karakter Sayısı: {digerSay}");
*/
/*
int toplamRakam =0;
string metinX;
Console.WriteLine("Bir Sayı Giriniz:");
metinX = Console.ReadLine();

for (int i=0;i<metinX.Length;i++)
{
        toplamRakam += Convert.ToInt32(metinX[i].ToString());
}
Console.WriteLine("Sayının rakamları toplamı: "+toplamRakam);
Console.ReadLine();*/