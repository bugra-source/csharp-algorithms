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