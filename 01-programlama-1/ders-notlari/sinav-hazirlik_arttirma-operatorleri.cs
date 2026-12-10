// Programlama I ders içi alıştırmalar (tek tek çalıştırılacak parçalar, tek dosya olarak derlenmez)

int a = 10;int b, c;
b = a++; c = a++;

Console.WriteLine("a={0}",a);
Console.WriteLine("b={0}",b);
Console.WriteLine("c={0}",c);

=> a = 12 çıkar
=> b = 10 çıkar
=> c = 11 çıkar

/////////

int i = 5;
int i2 = i--;

Console.WriteLine(i); => 4 çıkar
Console.WriteLine(i2); => 5 çıkar