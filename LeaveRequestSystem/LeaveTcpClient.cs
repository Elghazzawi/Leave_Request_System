using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LeaveRequestSystem
{
    public class LeaveTcpClient
    {
        private TcpClient? _client;
        private NetworkStream? _stream;
        private CancellationTokenSource? _cts;
        private readonly SemaphoreSlim _writeLock = new SemaphoreSlim(1, 1);

        public bool IsConnected => _client != null && _client.Connected;

        public event Action<string>? MessageReceived;
        public event Action<string>? ConnectionStatusChanged;
        public event Action? StatusUpdatePushed;

        public async Task ConnectAsync(string host, int port, string employeeName)
        {
            if (IsConnected)
                throw new InvalidOperationException("Client is already connected.");

            _cts = new CancellationTokenSource();
            _client = new TcpClient();

            try
            {
                await _client.ConnectAsync(host, port, _cts.Token);
                _stream = _client.GetStream();

                ConnectionStatusChanged?.Invoke($"Connected ({host}:{port})");
                MessageReceived?.Invoke($"[{DateTime.Now:HH:mm:ss}] Connected to HR Server at {host}:{port}");

                // Start continuous asynchronous receive loop
                _ = ReceiveLoopAsync(_cts.Token);

                // Identify logged-in employee to the server
                await SendRawAsync($"HELLO|{employeeName}|Online");
            }
            catch
            {
                CleanupResources();
                ConnectionStatusChanged?.Invoke("Disconnected");
                throw;
            }
        }

        private async Task ReceiveLoopAsync(CancellationToken token)
        {
            byte[] buffer = new byte[1024];
            StringBuilder frameBuffer = new StringBuilder();

            try
            {
                while (!token.IsCancellationRequested && _client != null && _client.Connected && _stream != null)
                {
                    int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length, token);
                    if (bytesRead == 0)
                    {
                        // Server closed connection
                        MessageReceived?.Invoke($"[{DateTime.Now:HH:mm:ss}] Server closed the connection.");
                        break;
                    }

                    string chunk = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    frameBuffer.Append(chunk);

                    // Parse newline-delimited frames
                    while (true)
                    {
                        string currentText = frameBuffer.ToString();
                        int newlineIdx = currentText.IndexOf('\n');
                        if (newlineIdx < 0)
                            break;

                        string rawMessage = currentText.Substring(0, newlineIdx).Trim();
                        frameBuffer.Remove(0, newlineIdx + 1);

                        if (!string.IsNullOrEmpty(rawMessage))
                        {
                            HandleServerMessage(rawMessage);
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Expected on user disconnect
            }
            catch (IOException)
            {
                MessageReceived?.Invoke($"[{DateTime.Now:HH:mm:ss}] Network Error: Lost connection to HR Server.");
            }
            catch (SocketException)
            {
                MessageReceived?.Invoke($"[{DateTime.Now:HH:mm:ss}] Socket Error: Server unreachable.");
            }
            catch (Exception ex)
            {
                MessageReceived?.Invoke($"[{DateTime.Now:HH:mm:ss}] Receive Error: {ex.Message}");
            }
            finally
            {
                CleanupResources();
                ConnectionStatusChanged?.Invoke("Disconnected");
            }
        }

        private void HandleServerMessage(string rawMessage)
        {
            string[] parts = rawMessage.Split('|', 3);
            string command = parts[0];
            string sender = parts.Length > 1 ? parts[1] : "Server";
            string payload = parts.Length > 2 ? parts[2] : rawMessage;

            if (command == "STATUS_UPDATE")
            {
                MessageReceived?.Invoke($"[{DateTime.Now:HH:mm:ss}] ★ {sender}: {payload}");
                StatusUpdatePushed?.Invoke();
            }
            else if (command == "BROADCAST")
            {
                MessageReceived?.Invoke($"[{DateTime.Now:HH:mm:ss}] 📢 [{sender} Broadcast]: {payload}");
            }
            else if (command == "ACK" || command == "ECHO")
            {
                MessageReceived?.Invoke($"[{DateTime.Now:HH:mm:ss}] {sender}: {payload}");
            }
            else
            {
                MessageReceived?.Invoke($"[{DateTime.Now:HH:mm:ss}] {rawMessage}");
            }
        }

        public async Task SendRawAsync(string message)
        {
            if (!IsConnected || _stream == null)
                throw new InvalidOperationException("Not connected to the HR Server.");

            byte[] data = Encoding.UTF8.GetBytes(message + "\n");
            await _writeLock.WaitAsync();
            try
            {
                await _stream.WriteAsync(data, 0, data.Length);
                await _stream.FlushAsync();
            }
            finally
            {
                _writeLock.Release();
            }
        }

        public void Disconnect()
        {
            if (!IsConnected && _cts == null) return;

            try { _cts?.Cancel(); } catch { }
            CleanupResources();
            ConnectionStatusChanged?.Invoke("Disconnected");
            MessageReceived?.Invoke($"[{DateTime.Now:HH:mm:ss}] Disconnected from HR Server.");
        }

        private void CleanupResources()
        {
            try { _stream?.Close(); } catch { }
            try { _client?.Close(); } catch { }
            try { _cts?.Dispose(); } catch { }
            _stream = null;
            _client = null;
            _cts = null;
        }
    }
}