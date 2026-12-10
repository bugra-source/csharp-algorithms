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