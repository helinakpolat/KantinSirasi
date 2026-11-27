# Kantin Sırası

C# ile yazılmış bu konsol uygulaması kantindeki servis sırasını yönetir. İlk gelen öğrenci ilk servisi alır. Bu kurala **FIFO (First In, First Out)** denir.

## Çalıştırma

.NET 10 SDK ile proje klasöründe `dotnet run` komutunu çalıştırın. Visual Studio kullanıyorsanız `KantinSirasi.csproj` dosyasını açıp **Ctrl + F5** tuşlarına basın.

## Deneyin

1. Menüden **1** seçerek önce ayşe’yi, sonra aynı işlemi tekrarlayarak ahmet’i ekleyin.
2. **2** ile sıradakini görün. `Peek()` ayşe’yi gösterir ve iki öğrenci de sırada kalır.
3. **3** ile servis yapın. `Dequeue()` ayşe’yi sıradan çıkarır.
4. **4** ile sırayı listeleyin. Artık yalnızca ahmet vardır.

## Kapasite nasıl değişir?

`new Queue<string>(32)` başlangıçta 32 öğrenci için yer ayırır. Kuyruk boşken `Count` değeri 0, `Capacity` değeri 32’dir. Her `Enqueue()` çağrısı sıranın sonuna bir öğrenci ekler. Arada servis yapmadan 33 öğrenci ekleyip **5** seçeneğine bastığınızda .NET 10 üzerinde 33 kişinin beklediğini ve kapasitenin 64 olduğunu görebilirsiniz.
