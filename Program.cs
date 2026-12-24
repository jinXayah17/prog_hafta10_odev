//using System;
//using System.Collections.Generic;
//
//List<int> notlar = new List<int>();
//
//while (true)
//{
//    Console.Write("Not giriniz (çıkış için -1): ");
//    int puan = Convert.ToInt32(Console.ReadLine());
//
//    if (puan == -1)
//        break;
//
//    if (puan >= 0 && puan <= 100)
//        notlar.Add(puan);
//    else
//        Console.WriteLine("0 ile 100 arasında bir not giriniz.");
//}
//
//if (notlar.Count == 0)
//{
//    Console.WriteLine("Not girilmedi.");
//}
//else
//{
//    int toplam = 0;
//    foreach (int puan in notlar)
//        toplam += puan;
//
//    double ortalama = (double)toplam / notlar.Count;
//    Console.WriteLine("Ortalama: " + ortalama);
//    Console.WriteLine("Ortalamanın üzerindeki notlar:");
//
//    foreach (int puan in notlar)
//    {
//        if (puan > ortalama)
//            Console.WriteLine(puan);
//    }
//}


//using System;
//using System.Collections.Generic;
//
//List<string> canta = new List<string>();
//int secim;
//
//do
//{
//    Console.WriteLine("1 - İksir ekle");
//    Console.WriteLine("2 - Çantayı göster");
//    Console.WriteLine("3 - İksir kullan");
//    Console.WriteLine("0 - Çıkış");
//    Console.Write("Seçiminiz: ");
//    secim = Convert.ToInt32(Console.ReadLine());
//
//    switch (secim)
//    {
//        case 1:
//            canta.Add("İksir");
//            Console.WriteLine("Çantaya bir iksir eklendi.");
//            break;
//        case 2:
//            if (canta.Count == 0)
//                Console.WriteLine("Çanta boş.");
//            foreach (string esya in canta)
//                Console.WriteLine(esya);
//            break;
//        case 3:
//            if (canta.Remove("İksir"))
//                Console.WriteLine("Bir iksir kullanıldı.");
//            else
//                Console.WriteLine("Çantada iksir yok.");
//            break;
//        case 0:
//            Console.WriteLine("Oyundan çıkılıyor.");
//            break;
//        default:
//            Console.WriteLine("Geçersiz seçim.");
//            break;
//    }
//} while (secim != 0);


using System;
using System.Collections.Generic;

List<string> adlar = new List<string> { "Ece", "Can" };

for (int i = 0; i < adlar.Count; i++)
{
    Console.WriteLine(adlar[i]);
}