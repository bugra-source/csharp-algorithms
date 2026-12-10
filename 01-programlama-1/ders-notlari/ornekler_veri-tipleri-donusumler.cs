// Programlama I ders içi alıştırmalar (tek tek çalıştırılacak parçalar, tek dosya olarak derlenmez)


        int i = 156;
        byte b;
        checked {
            b = (byte)i; }
        Console.WriteLine(b);

////////////

int a = 0; int d = (int)6.0;
object k = "Merhaba" + 15;
float b = 10.5f;
double c = 20.1;
double dd = new double();
const double pi = 3.14;
string[] isimler = { "Nesrin", "Ozlem", "Ozge", "Fulya" };
object[] isim = { "Nesrin", "Ozlem", "Ozge", "Fulya" };
string s = "true";
string ddd = "12.45f";
b = float.Parse(ddd);
b = Convert.ToSingle(ddd);
a = Convert.ToInt32(b + c);
bool cevap = (Convert.ToBoolean(s));
Console.WriteLine((float)a / d + "/n");
Console.WriteLine("cevap =" + cevap);
Console.WriteLine(k.GetType());
b = Convert.ToSingle(Console.ReadLine());
Console.WriteLine("a={0}b={1}c={2}d={3}"+ a,b, c, d);
if (isimler[0].Equals("Ozlem") == true) {
    Console.WriteLine("Birinci isim ozlem ");

}
foreach (string ss in isimler) {
    Console.WriteLine(ss);
}

////////


int a = 1, b = 1;
switch (a)
{
    case 1:
        Console.WriteLine("Case 1-a");
        goto case 2;
    case 2:
        Console.WriteLine("Case 2-a");
        break;
    default:
        break;

}
switch (b)
{
    case 1:
    case2:
        Console.WriteLine("Case 2-b");
        break;
    case 3:
        Console.WriteLine("Case b-3");
        break;
}

////////////////

char ch;
int i = 0, j = 0, k = 0;
for (ch = Convert.ToChar(Console.ReadLine))
ch != 'q';
ch = Convert.ToChar(Console.ReadLine());
Console.WriteLine(ch);

Console.WriteLine("\n\n");
Console.ReadLine();
for (; i < 10; ++i)
    Console.Write(i + " ");
Console.WriteLine("\n\n");
Console.ReadLine();
for (; j < 10;)
{
    Console.Write(j + " ");
    ++j;
}
Console.WriteLine("\n\n");
Console.ReadLine();
for (; ; )
{
    Console.Write(k + " ");
    ++k
}

(bozuk)
/////////////77