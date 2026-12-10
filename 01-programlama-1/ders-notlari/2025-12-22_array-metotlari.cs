// Programlama I ders içi alıştırmalar (tek tek çalıştırılacak parçalar, tek dosya olarak derlenmez)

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

