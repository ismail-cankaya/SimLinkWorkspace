using System;
using SimLink.Core.Network;

namespace SimLink.Server
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SimLink Server Başlatılıyor ===");

            // Çekirdek kütüphanemizdeki sınıfı örneklendiriyoruz
            UdpNetworkManager networkManager = new UdpNetworkManager(5000);

            // Çekirdekten gelen "Veri Alındı" (OnDataReceived) olayına abone oluyoruz
            networkManager.OnDataReceived += (sender, message) =>
            {
                // Arayüz (Konsol) sadece ekrana basma işinden sorumlu
                Console.WriteLine($"Gelen Veri: {message}");
            };

            // Dinlemeyi başlat
            networkManager.StartListening();

            Console.WriteLine("5000 portu dinleniyor. Çıkmak için 'q' tuşuna basın...");

            while (Console.ReadLine()?.ToLower() != "q")
            {
                // Uygulamayı ayakta tutan döngü
            }

            networkManager.StopListening();
            Console.WriteLine("Sunucu kapatıldı.");
        }
    }
}