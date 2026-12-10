while True:
    try:
        vize = int(input("Vize notunuzu giriniz: "))

        if 0 <= vize <= 100:
            break 
        else:
            print("HATA: Notunuz 0 ile 100 arasında değer alabilir! Lütfen tekrar girin.")

    except ValueError:
        print("HATA: Lütfen yalnızca sayısal bir değer girin.")

while True:
    try:
        final = int(input("Final notunuzu giriniz: "))

        if 0 <= final <= 100:
            break
        else:
            print("HATA: Notunuz 0 ile 100 arasında değer alabilir! Lütfen tekrar girin.")

    except ValueError:
        print("HATA: Lütfen yalnızca sayısal bir değer girin.")

ortalama = ((vize*40/100)+(final*60/100))

if ortalama >= 90:
    print ("Ortalamanız : "+ str(ortalama) + " , AA ile geçtiniz!" )
elif ortalama >= 80:
    print ("Ortalamanız : "+ str(ortalama) + " ,BA ile geçtiniz!" )
elif ortalama >= 70:
    print("Ortalamanız : " + str(ortalama) + " , BB ile geçtiniz!")
elif ortalama >=60 :
    print("Ortalamanız : " + str(ortalama) + " , BC ile geçtiniz!")
elif ortalama >=50:
    print ("Ortalamanız : "+ str(ortalama) + " , CC ile geçtiniz!" )
elif ortalama < 50:
    print ("Ortalamanız : "+ str(ortalama) + " , Dersten Kaldınız!" )


/////////////////////

boy = float(input("Boyunuzu giriniz : "))
kilo = int(input("Kilonuzu giriniz : "))
vki = (kilo/(boy*boy))

print ("Vücut Kitle Endeksiniz: "+ str(vki) )

////////////////

sayi = int(input ("Bir sayı giriniz: "))

if (sayi % 2 == 0):
    print ("Girdiğiniz sayı ("+str(sayi)+") çifttir! " )
else :
    print ("Girdiğiniz Sayı ("+str(sayi)+") tektir ")

///////////////

while True:
    try:
        gizlisayi = 28

        sayi1 = int(input("Gizli sayıyı bulmak için rasgele bir sayı giriniz: "))

        if gizlisayi < sayi1 :
            print("Daha düşük!")
        elif gizlisayi > sayi1:
            print("Daha yüksek")
        else:
            print("Tebrikler gizli sayıyı ("+str(gizlisayi)+") buldunuz!")
            break
    except ValueError:
        print("Lütfen sayı haricinde karakter girmeyiniz!")

//////////////////////

sayi = int(input("Bir sayı giriniz: "))
toplamT = 0
toplamC = 0
for i in range(1,sayi+1):
    if i % 2 == 0 :
        toplamC += i
    else:
        toplamT += i
print("Tek sayıların toplamı : "+ str(toplamT))
print("Çift sayıların toplamı : "+ str(toplamC))

//////////////////////////



import math

try:
    sayi = int(input("Bir sayı giriniz: "))
    if sayi <= 1:
        print("Birden büyük bir sayı giriniz!")
        exit()
    elif sayi == 2:
        print("Girdiğiniz sayı (2) asaldır.")
        exit()
except ValueError:
    print("Lütfen bir tam sayı giriniz!")
    exit()
asal = True
karekok = int(math.sqrt(sayi)) + 1

for i in range(2,karekok):
    if sayi % i == 0:
        asal = False
        break
if asal:
    print("Sayınız ("+str(sayi)+") asaldır")
else:
    print("Sayınız ("+str(sayi)+") asal değilidir " + "örneğin "+ str(i) +" 'ye bölünür")

////////////////

sayi1 = int(input("Bir sayı giriniz : "))
toplam = 0
for i in range(1,sayi1):
 if sayi1 % i == 0:
        toplam += i

if sayi1 == toplam:
         print("Sayınız ("+str(sayi1)+") muhteşem sayıdır!")
else:
         print("Sayınız ("+str(sayi1)+") muhteşem sayı değildir!")

