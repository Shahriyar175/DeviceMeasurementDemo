using DeviceMonitor.Models;
using System.Net.Sockets;
using System.Security.RightsManagement;
using System.Text;
using System.Text.Json;

namespace DeviceMonitor.Services
{
    public class TcpService
    {
        private TcpClient _client;
        private NetworkStream _stream;

        public async Task ConnectAsync(string ip, int port)
        {
            _client = new TcpClient();
            await _client.ConnectAsync(ip, port);
            _stream = _client.GetStream();
        }

        public async Task<SensorData> ReceiveDataAsync()
        {
            byte[] buffer = new byte[1024];
            int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length);

            string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            return JsonSerializer.Deserialize<SensorData>(json);
        }

        public async Task SendCommandAsync(string command)
        {
            byte[] data = Encoding.UTF8.GetBytes(command);
            await _stream.WriteAsync(data, 0, data.Length);
        }
    }
}
