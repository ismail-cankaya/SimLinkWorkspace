using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SimLink.Core.Network
{
    public class UdpNetworkManager
    {
        private UdpClient _udpClient;
        private CancellationTokenSource _cancellationTokenSource;
        private readonly int _port;

        // Gelen veriyi arayüz katmanına iletmek için bir Event tanımlıyoruz
        public event EventHandler<string> OnDataReceived;

        public UdpNetworkManager(int port = 5000)
        {
            _port = port;
        }

        public void StartListening()
        {
            _udpClient = new UdpClient(_port);
            _cancellationTokenSource = new CancellationTokenSource();

            // Dinleme işlemini asenkron bir Task içinde başlatıyoruz ki UI kitlenmesin
            Task.Run(() => ReceiveLoopAsync(_cancellationTokenSource.Token));
        }

        public void StopListening()
        {
            _cancellationTokenSource?.Cancel();
            _udpClient?.Close();
        }

        private async Task ReceiveLoopAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    UdpReceiveResult result = await _udpClient.ReceiveAsync();
                    string data = Encoding.UTF8.GetString(result.Buffer);

                    // Veri geldiğinde event'i tetikle ve üst katmana (Server projesine) haber ver
                    OnDataReceived?.Invoke(this, $"[{result.RemoteEndPoint}] {data}");
                }
            }
            catch (ObjectDisposedException)
            {
                // UdpClient kapatıldığında fırlatılan beklenen istisna
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Core Network Error] {ex.Message}");
            }
        }
    }
}