using System.Net.WebSockets;
using System.Text;

namespace Project1.Servises
{
    public class WebSocketService
    {
        private readonly List<WebSocket> _clients = new();

        public void AddClient(WebSocket socket)
        {
            _clients.Add(socket);
        }

        public async Task BroadcastAsync(string message)
        {
            var buffer = Encoding.UTF8.GetBytes(message);
            var segment = new ArraySegment<byte>(buffer);

            foreach (var client in _clients.ToList())
            {
                if (client.State == WebSocketState.Open)
                {
                    await client.SendAsync(segment, WebSocketMessageType.Text, true, CancellationToken.None);
                }
            }
        }
    }
}
