using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LeaveRequestSystem
{
    public class ConnectedClientSession
    {
        public string ClientId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = "Guest";
        public string RemoteEndPoint { get; set; } = string.Empty;
        public TcpClient Client { get; set; } = null!;
        public NetworkStream Stream { get; set; } = null!;
        public SemaphoreSlim WriteLock { get; } = new SemaphoreSlim(1, 1);

        public string DisplayName => $"{EmployeeName} ({RemoteEndPoint})";
    }

    public class LeaveTcpServer
    {
        private TcpListener? _listener;
        private CancellationTokenSource? _cts;
        private readonly List<ConnectedClientSession> _clients = new List<ConnectedClientSession>();
        private readonly object _clientsLock = new object();

        public bool IsRunning { get; private set; }

        public event Action<string>? LogMessage;
        public event Action<List<string>>? ClientsListChanged;
        public event Action<string, string>? ClientPayloadReceived;

        public void Start(IPAddress ipAddress, int port)
        {
            if (IsRunning)
                throw new InvalidOperationException("Server is already running.");

            _cts = new CancellationTokenSource();
            _listener = new TcpListener(ipAddress, port);
            _listener.Start();
            IsRunning = true;

            LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Server Started & Listening on {ipAddress}:{port}");
            _ = AcceptClientsLoopAsync(_cts.Token);
        }

        private async Task AcceptClientsLoopAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested && _listener != null)
                {
                    TcpClient tcpClient = await _listener.AcceptTcpClientAsync(token);
                    string endpoint = tcpClient.Client.RemoteEndPoint?.ToString() ?? "Unknown";

                    var session = new ConnectedClientSession
                    {
                        ClientId = Guid.NewGuid().ToString("N")[..6],
                        RemoteEndPoint = endpoint,
                        Client = tcpClient,
                        Stream = tcpClient.GetStream()
                    };

                    lock (_clientsLock)
                    {
                        _clients.Add(session);
                    }

                    LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Client Connected: {endpoint}");
                    NotifyClientsChanged();

                    // Handle each connected client independently in its own asynchronous task
                    _ = HandleClientAsync(session, token);
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when Stop() cancels the token
            }
            catch (ObjectDisposedException)
            {
                // Expected when listener stops
            }
            catch (SocketException sockEx)
            {
                if (IsRunning)
                    LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Server Listener SocketError: {sockEx.Message}");
            }
            catch (Exception ex)
            {
                if (IsRunning)
                    LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Server Accept Error: {ex.Message}");
            }
        }

        private async Task HandleClientAsync(ConnectedClientSession session, CancellationToken token)
        {
            byte[] buffer = new byte[1024];
            StringBuilder frameBuffer = new StringBuilder();

            try
            {
                while (!token.IsCancellationRequested && session.Client.Connected)
                {
                    int bytesRead = await session.Stream.ReadAsync(buffer, 0, buffer.Length, token);
                    if (bytesRead == 0)
                    {
                        // Remote client closed the connection cleanly
                        break;
                    }

                    string chunk = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    frameBuffer.Append(chunk);

                    // Newline-delimited message framing to separate individual TCP messages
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
                            await ProcessIncomingFrameAsync(session, rawMessage, token);
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Server shutting down
            }
            catch (IOException)
            {
                LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Client disconnected unexpectedly: {session.DisplayName}");
            }
            catch (SocketException)
            {
                LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Socket closed for client: {session.DisplayName}");
            }
            catch (Exception ex)
            {
                LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Client handler error ({session.DisplayName}): {ex.Message}");
            }
            finally
            {
                RemoveClient(session);
            }
        }

        private async Task ProcessIncomingFrameAsync(ConnectedClientSession session, string message, CancellationToken token)
        {
            // Protocol format: COMMAND|SENDER|PAYLOAD
            string[] parts = message.Split('|', 3);
            string command = parts[0];
            string sender = parts.Length > 1 ? parts[1] : session.EmployeeName;
            string payload = parts.Length > 2 ? parts[2] : string.Empty;

            if (command == "HELLO")
            {
                lock (_clientsLock)
                {
                    session.EmployeeName = sender;
                }
                LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Identified Employee: {session.DisplayName}");
                NotifyClientsChanged();
                await SendToClientAsync(session, $"ACK|HR Server|Welcome {sender}! Connected to HR Live Notification Server.", token);
            }
            else if (command == "REQ_SUBMITTED")
            {
                LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] New Leave Request from {sender}: {payload}");
                ClientPayloadReceived?.Invoke("REFRESH_REQUESTS", $"{sender}: {payload}");
                await SendToClientAsync(session, $"ACK|HR Server|Confirmed: Your request ({payload}) was received by HR.", token);
            }
            else if (command == "REQ_UPDATED")
            {
                LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Leave Request Updated by {sender}: {payload}");
                ClientPayloadReceived?.Invoke("REFRESH_REQUESTS", $"{sender}: {payload}");
                await SendToClientAsync(session, $"ACK|HR Server|Confirmed: Update ({payload}) synced with HR.", token);
            }
            else if (command == "MSG")
            {
                LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Message from {sender}: {payload}");
                await SendToClientAsync(session, $"ECHO|HR Server|HR received your note: \"{payload}\"", token);
            }
            else
            {
                LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Received from {sender}: {message}");
                await SendToClientAsync(session, $"ECHO|HR Server|{message}", token);
            }
        }

        public async Task SendToEmployeeAsync(string employeeName, string framedMessage)
        {
            List<ConnectedClientSession> targets = new List<ConnectedClientSession>();
            lock (_clientsLock)
            {
                foreach (var c in _clients)
                {
                    if (c.EmployeeName.Equals(employeeName, StringComparison.OrdinalIgnoreCase))
                        targets.Add(c);
                }
            }

            foreach (var target in targets)
            {
                await SendToClientAsync(target, framedMessage, CancellationToken.None);
            }
        }

        public async Task BroadcastAsync(string message)
        {
            List<ConnectedClientSession> snapshot;
            lock (_clientsLock)
            {
                snapshot = new List<ConnectedClientSession>(_clients);
            }

            string framed = $"BROADCAST|HR Admin|{message}";
            foreach (var client in snapshot)
            {
                await SendToClientAsync(client, framed, CancellationToken.None);
            }

            LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Broadcast sent to {snapshot.Count} client(s): {message}");
        }

        private async Task SendToClientAsync(ConnectedClientSession session, string message, CancellationToken token)
        {
            if (!session.Client.Connected) return;

            byte[] data = Encoding.UTF8.GetBytes(message + "\n");
            await session.WriteLock.WaitAsync(token);
            try
            {
                await session.Stream.WriteAsync(data, 0, data.Length, token);
                await session.Stream.FlushAsync(token);
            }
            catch
            {
                // Disconnect cleanup is handled by the receive loop
            }
            finally
            {
                session.WriteLock.Release();
            }
        }

        private void RemoveClient(ConnectedClientSession session)
        {
            bool removed = false;
            lock (_clientsLock)
            {
                removed = _clients.Remove(session);
            }

            try { session.Stream.Close(); } catch { }
            try { session.Client.Close(); } catch { }
            session.WriteLock.Dispose();

            if (removed)
            {
                LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Client Disconnected: {session.DisplayName}");
                NotifyClientsChanged();
            }
        }

        private void NotifyClientsChanged()
        {
            List<string> names = new List<string>();
            lock (_clientsLock)
            {
                foreach (var c in _clients)
                {
                    names.Add(c.DisplayName);
                }
            }
            ClientsListChanged?.Invoke(names);
        }

        public void Stop()
        {
            if (!IsRunning) return;

            IsRunning = false;
            try { _cts?.Cancel(); } catch { }
            try { _listener?.Stop(); } catch { }

            List<ConnectedClientSession> snapshot;
            lock (_clientsLock)
            {
                snapshot = new List<ConnectedClientSession>(_clients);
                _clients.Clear();
            }

            foreach (var session in snapshot)
            {
                try { session.Stream.Close(); } catch { }
                try { session.Client.Close(); } catch { }
                session.WriteLock.Dispose();
            }

            _cts?.Dispose();
            _cts = null;
            _listener = null;

            NotifyClientsChanged();
            LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Server Stopped cleanly.");
        }
    }
}