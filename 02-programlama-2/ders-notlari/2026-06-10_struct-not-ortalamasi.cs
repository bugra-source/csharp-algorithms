// Programlama II ders içi alıştırmalar (parçalar halinde, tek dosya olarak derlenmeyebilir)

//Not adında bir yapı (struct) tasarlayınız
//Vize ve final adında iki değişken ve
//Ortalama adında bir metot içermelidir
//Bu metot vizenin %40'ını finailn %60'ını
//toplayarak geçme değeri oluşturur.
//Ayrıca bir yapıcı metoda da sahip olmalıdır
//Program sınıfında bu yapıyı kullanınız
using System;
struct Not
{
    public double vize;
    public double final;
    public Not(double vize, double final)
    {
        this.vize = vize;
        this.final = final;
    }
    public double Ortalama()
    {
        return vize * 0.4 + final * 0.6;
    }
}
class Program
{
    static void Main(string[] args)
    {
        Not not = new Not(80, 90);
        Console.WriteLine(not.Ortalama());
    }
}

///////////////

// öğrencinin not durumunu gösteren bir enum yazınız
// üç durum olucak: kaldı bütünleme, geçti
// sırasıyla 0,1,2 değerleri atanacak
// mainde deneyiniz hem durumu hemde durumun int değerini yazdırınız
using System;
namespace mycode
{
    class Program
    {
        enum NotDurumu
        {
            Kaldı = 0,
            Bütünleme = 1,
            Geçti = 2
        }
        static void Main(string[] args)
        {
            NotDurumu ogrenciNotu = NotDurumu.Bütünleme;
            Console.WriteLine($"Öğrencinin not durumu: {ogrenciNotu}");
            Console.WriteLine($"Not durumunun int değeri: {(int)ogrenciNotu}");
        }
    }
}