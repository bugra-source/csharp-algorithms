int sayi1, sayi2;

Console.Write("İlk sayıyı giriniz: ");

sayi1 = Convert.ToInt32(Console.ReadLine());

Console.Write("İkinci sayıyı giriniz: ");

sayi2 = Convert.ToInt32(Console.ReadLine());

Console.Write("Yapmak istediğiniz işlemi giriniz. Toplama= + Çıkarma= - Çarpma = * Bölme = / : ");

string islem = (Console.ReadLine());

if (islem == "+") 
{
    Console.WriteLine($"Cevap: {sayi1 + sayi2}");
}
else if (islem == "-")
{
    Console.WriteLine($"Cevap: {sayi1 - sayi2}");
}
else if (islem == "*")
{
    Console.WriteLine($"Cevap : {sayi1 * sayi2}");
} 
else if (islem == "/") ;
{
    Console.WriteLine($"Cevap: {sayi1 / sayi2}");
}
 
 if (islem != "+" && islem != "-" && islem != "*" && islem != "/"){
    Console.WriteLine("Geçersiz işlem girdiniz.");
 }