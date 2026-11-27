using System;
using System.Collections.Generic;

Queue<string> sira = new Queue<string>(32);

Console.WriteLine("Kantin Sırası");
while (true)
{
    Console.WriteLine("\n1. Sıraya katıl\n2. Sıradakini gör\n3. Servis yap\n4. Sırayı listele\n5. Kapasiteyi göster\n0. Çıkış");
    Console.Write("Seçiminiz: ");
    switch (Console.ReadLine())
    {
        case "1":
            Console.Write("Öğrencinin adı: ");
            string? ad = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(ad))
            {
                Console.WriteLine("Bir isim girin.");
                break;
            }
            sira.Enqueue(ad);
            Console.WriteLine(ad + " sıraya katıldı.");
            break;
        case "2":
            Console.WriteLine(sira.Count == 0 ? "Sıra boş." : "Sıradaki: " + sira.Peek());
            break;
        case "3":
            Console.WriteLine(sira.Count == 0 ? "Sıra boş." : "Servis yapıldı: " + sira.Dequeue());
            break;
        case "4":
            Console.WriteLine(sira.Count == 0 ? "Sıra boş." : string.Join(" → ", sira));
            break;
        case "5":
            Console.WriteLine($"Bekleyen kişi: {sira.Count} | Kapasite: {sira.Capacity}");
            break;
        case "0":
        case null:
            return;
        default:
            Console.WriteLine("Menüden geçerli bir sayı seçin.");
            break;
    }
}
