int sayi = 42;                 // Stack'te duran normal sayı
           // BOXING: 42'nin kopyası Heap'te bir kutuya kondu
sayi = 100;                    // Asıl sayi değişkenini 100 yaptık
object kutu = sayi;
int kutudanCikan = (int)kutu;  // UNBOXING: Kutuyu açıp içindeki sayıyı geri aldık

Console.WriteLine("sayi = " + sayi);
Console.WriteLine("kutu = " + kutu);
Console.WriteLine("kutudanCikan = " + kutudanCikan);