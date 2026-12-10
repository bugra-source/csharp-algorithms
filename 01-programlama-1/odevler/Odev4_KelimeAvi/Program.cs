Random rnd = new Random();
char[,] matris = new char[10, 10];

for (int i = 0; i < 10; i++)
{
    for (int j = 0; j < 10; j++)
    {
        matris[i, j] = (char)rnd.Next('A', 'Z' + 1); 
        
        Console.Write(matris[i, j] + "  ");
    }
    Console.WriteLine();
}
Console.ReadLine();    

Console.Write("Aramak istediğiniz kelimeyi giriniz:");
string kelime = Console.ReadLine().ToUpper();

bool bulundu = false;

for (int i = 0; i < 10; i++)
{
    for (int j = 0; j < 10; j++)
    {
        if (kelime[0] == matris[i, j])
        {
            if (j + kelime.Length <= 10)
            {
                bool eslesme = true;
                for (int k = 0; k < kelime.Length; k++)
                {
                    if (matris[i, j + k] != kelime[k])
                    {
                        eslesme = false;
                        break;
                    }
                }
                if (eslesme == true)
                {
                    Console.WriteLine($"Kelimeniz yatay kısımda bulundu: Satır {i + 1}, Sütun {j + 1}");
                    bulundu = true;
                }
            }
            if (i + kelime.Length <= 10)
            {
                bool eslesme = true;
                for (int k = 0; k < kelime.Length; k++)
                {
                    if (matris[i + k, j] != kelime[k])
                    {
                        eslesme = false;
                        break;
                    }
                }
                if (eslesme == true)
                {
                    Console.WriteLine($"Kelimeniz dikey kısımda bulundu: Satır {i + 1}, Sütun {j + 1}");
                    bulundu = true;
                }
            }
        }
    }
}

if (bulundu == false) Console.WriteLine("Aranan kelime tabloda mevcut değil.");