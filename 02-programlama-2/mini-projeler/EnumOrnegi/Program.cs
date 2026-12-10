//önemli diyor
using System;
enum Not: byte{pekiyi=15,iyi,orta=10,gecersiz,zayıf=5}
class Program
{
    static void Main(string[] args)
    {
        string[] semboller=Not.GetNames(typeof(Not));
        foreach (string s in semboller)
        {
            Console.WriteLine(s);
        }
        Array deger= Not.GetValues(typeof(Not));
        foreach (byte d in deger)
        {
            Console.WriteLine(d);
        }
    }
}