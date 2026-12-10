Random rnd=new Random();
string[,] matris = new string [10,10];
int sayac1=0,sayac2=0,sayac3=0;
int hayalet=3;
int puan=4;
int pacSatir = 0, pacSutun = 0;

for (int i = 0; i < 10; i++)
{
    for(int j = 0; j < 10; j++)
    {
        matris[i,j]=".";
    }
    Console.WriteLine();
}
while (sayac1 < hayalet)
{
    int satir = rnd.Next(0,10);
    int sutun = rnd.Next(0,10);
    if (matris[satir, sutun] == ".")
    {
        matris[satir, sutun] = "A";
        sayac1++;
    }
}
while (sayac2 < hayalet)
{
    int satir1 = rnd.Next(0,10);
    int sutun1 = rnd.Next(0,10);
    if (matris[satir1, sutun1] == ".")
    {
        matris[satir1, sutun1] = "*";
        sayac2++;
    }
}
while (sayac3 < 1)
{
    int satir3 = rnd.Next(0,10);
    int sutun3 = rnd.Next(0,10);
    if (matris[satir3, sutun3] == ".")
    {
        matris[satir3, sutun3] = "C";
        sayac3++;
    }
}

for (int i = 0; i < 10; i++)
{
    for(int j = 0; j < 10; j++)
    {
        Console.Write(matris[i,j]);
    }
    Console.WriteLine();
}
while (true)
{
    Console.Clear();
    for (int i = 0; i < 10; i++)
    {
        for (int j = 0; j < 10; j++)
        {
            Console.Write(matris[i, j] + " ");
        }
        Console.WriteLine();
    }
    Console.WriteLine("\nPuan: " + puan);

    matris[pacSatir, pacSutun] = ".";

    ConsoleKeyInfo tus = Console.ReadKey(true);

    if (tus.Key == ConsoleKey.UpArrow && pacSatir > 0) pacSatir--;
    if (tus.Key == ConsoleKey.DownArrow && pacSatir < 9) pacSatir++;
    if (tus.Key == ConsoleKey.LeftArrow && pacSutun > 0) pacSutun--;
    if (tus.Key == ConsoleKey.RightArrow && pacSutun < 9) pacSutun++;

    if (matris[pacSatir, pacSutun] == "A")
    {
        Console.Clear();
        Console.WriteLine("Hayalete yakalandın. Oyun Bitti");
        Console.WriteLine("Toplam Puan: " + puan);
        break;
    }
    if (matris[pacSatir, pacSutun] == "*")
    {
        puan += 10;
    }
    matris[pacSatir, pacSutun] = "C";
}

Console.ReadLine();