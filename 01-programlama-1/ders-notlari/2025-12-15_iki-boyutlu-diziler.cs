// Programlama I ders içi alıştırmalar (tek tek çalıştırılacak parçalar, tek dosya olarak derlenmez)

/*int[,] dizi={{1,2,3},{4,5,6},{7,8,9}};
dizi[1,1]=100;
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 2; j++)
    {
        Console.Write("{0,5}",dizi[i,j]);
    }
    Console.WriteLine();
}*/

/*int [,] dizi = new int[4, 4];
int k=1;
for (int i = 0; i < 4; i++)
{
    for (int j = 0; j < 4; j++)
    {
        dizi[i,j]=k;
        dizi[j,i]=k;
        k++;
    }
}
k=1;
foreach (int x in dizi)
{
    Console.Write(x+" ");
    if (k%4==0)
    {
        Console.WriteLine();
    }
    k++;
}
Console.ReadLine();*/

/*int[,,] dizi = {{{1,2,3},{4,5,6},{7,8,9}},{{10,11,12},{13,14,15},{16,17,18}},{{19,20,21},{22,23,24},{25,26,27}}};
int i,j,k;
for (i = 0; i < 3; i++)
{
    for (j = 0; j < 3; j++)
    {
        for (k = 0; k < 3; k++)
        {
            Console.Write("dizi{0}[{1},{2}={3} ",i,j,k,dizi[i,j,k]);
        }
    }
}*/

/*int val=15;
int[,] dizi=new int[val,val];
for (int i = 0; i < val; i++)

    for (int j = 0; j < val; j++)
    {
        if (i==j){
        dizi[i,j]=1;
        dizi[i,val-j-1]=1;
        }
        if ((i==val/2)||(j==val/2))
        {
            dizi[i,j]=1;
        }
    }
    for (int i = 0; i < val; i++)
    {
        for (int j = 0; j < val; j++)
        {
        if (dizi[i,j]==1)
            Console.Write("*");
        else
            Console.Write(" ");
        }
        Console.ReadLine();
    }
Console.ReadLine();*/

/*int[][]dizi=new int[3][];
dizi[0]=new int[]{1,2,3};
dizi[1]=new int[]{4,5,6,7};
dizi[2]=new int[]{8,9};

for (int i = 0; i < dizi.GetLength(0); i++)
{
    for (int j = 0; j < dizi[i].Length; j++)
    {
        Console.WriteLine("dizi{0}[{1}]={2}",i,j,dizi[i][j]);
        Console.WriteLine("\n****************\n");
        Console.ReadLine();
    }
}
for (int i = 0; i < dizi.Length; i++)

    for (int j = 0; j < dizi[i].Length; j++)
    
        Console.WriteLine("dizi{0}[{1}]={2}",i,j,dizi[i][j]);
        Console.WriteLine("\n****************\n");
        Console.ReadLine();

foreach (int[] altDizi in dizi)
    foreach (int j in altDizi)
    {
        Console.WriteLine("{0,3}",j);
    }
Console.ReadLine();*/

/*Random r = new Random();
Array dizi = Array.CreateInstance(typeof(int), 4, 3, 2);
for (int i = 0; i <= dizi.GetUpperBound(0); i++)
    for (int j = 0; j <= dizi.GetUpperBound(1); j++)
        for (int k = 0; k <= dizi.GetUpperBound(2); k++)
            dizi.SetValue(i+j+k, i, j, k);
            for (int i = 0; i <= dizi.GetUpperBound(0); i++)
                for (int j = 0; j <= dizi.GetUpperBound(1); j++)
                    for (int k = 0; k <= dizi.GetUpperBound(2); k++)
                        Console.WriteLine("{0}{1}{2}", i, j, k, dizi.GetValue(i, j, k));
Console.WriteLine("**************");
Console.ReadLine();

for (int i=0;i<dizi.Length;i++)
    for (int j = 0; j < dizi.GetLength(1); j++)
        for (int k = 0; k < dizi.GetLength(2); k++)
        {
            dizi.SetValue(r.Next(10,100), i, j, k);
            Console.WriteLine("{0}{1}{2}={3}", i, j, k, dizi.GetValue(i, j, k));
        }
Console.WriteLine("**************");
Console.ReadLine();*/