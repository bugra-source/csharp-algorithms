int kilo;
float boy;

Console.Write("Boyunuzu giriniz (örneğin: 1,80): ");
boy = Convert.ToSingle(Console.ReadLine());

Console.Write("Kilonuzu giriniz (örneğin: 80): ");
kilo = Convert.ToInt32(Console.ReadLine());

float endeks = kilo/(boy*boy);

if (endeks < 18.5)
{
    Console.WriteLine($"Boyunuz: {boy}m | Kilonuz: {kilo}kg");
    Console.WriteLine($"Endeks skorunuz: {endeks}");
    Console.WriteLine("Sonuç olarak zayıfsınız!");
}
else if (endeks < 24.9)
{
    Console.WriteLine($"Boyunuz: {boy}m | Kilonuz: {kilo}kg");
    Console.WriteLine($"Endeks skorunuz: {endeks}");
    Console.WriteLine("Sonuç olarak normal kilolusunuz!");
}
else if (endeks < 29.9)
{
    Console.WriteLine($"Boyunuz: {boy}m | Kilonuz: {kilo}kg");
    Console.WriteLine($"Endeks skorunuz: {endeks}");
    Console.WriteLine("Sonuç olarak fazla kilolusunuz!");
}
else if (endeks < 34.9)
{
    Console.WriteLine($"Boyunuz: {boy}m | Kilonuz: {kilo}kg");
    Console.WriteLine($"Endeks skorunuz: {endeks}");
    Console.WriteLine("Sonuç olarak 1. derece obezsiniz!");
}
else if (endeks < 39.9)
{
    Console.WriteLine($"Boyunuz: {boy}m | Kilonuz: {kilo}kg");
    Console.WriteLine($"Endeks skorunuz: {endeks}");
    Console.WriteLine("Sonuç olarak 2. derece obezsiniz!");
}
else
{
    Console.WriteLine($"Boyunuz: {boy}m | Kilonuz: {kilo}kg");
    Console.WriteLine($"Endeks skorunuz: {endeks}");
    Console.WriteLine("Sonuç olarak 3. derece obezsiniz!");
}