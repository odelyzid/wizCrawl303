using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace WizCrawl303.Server
{
    public class GameServer
    {
        private TcpListener _listener;
        private List<ServerSession> _sessions;
        private Thread _acceptThread;
        private volatile bool _running;
        private int _nextSessionId;

        public void Start(int port)
        {
            _sessions = new List<ServerSession>();
            _nextSessionId = 1;
            _running = true;

            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();

            Console.WriteLine("Server listening on port {0}", port);

            _acceptThread = new Thread(AcceptLoop);
            _acceptThread.Start();

            Console.WriteLine("Press q to stop server...");
            while (_running)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Q)
                        Stop();
                }
                Thread.Sleep(100);
            }
        }

        public void Stop()
        {
            _running = false;
            try { _listener.Stop(); } catch { }

            lock (_sessions)
            {
                foreach (var session in _sessions)
                    session.Disconnect();
                _sessions.Clear();
            }

            Console.WriteLine("Server stopped.");
        }

        private void AcceptLoop()
        {
            while (_running)
            {
                try
                {
                    TcpClient client = _listener.AcceptTcpClient();
                    int id = Interlocked.Increment(ref _nextSessionId);
                    var session = new ServerSession(id, client);

                    lock (_sessions)
                        _sessions.Add(session);

                    ThreadPool.QueueUserWorkItem(HandleSession, session);

                    Console.WriteLine("Client {0} connected. ({1} total)", id, _sessions.Count);
                }
                catch (SocketException)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
            }
        }

        private void HandleSession(object state)
        {
            var session = (ServerSession)state;

            try
            {
                session.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Session {0} error: {1}", session.Id, ex.Message);
            }
            finally
            {
                lock (_sessions)
                {
                    _sessions.Remove(session);
                    Console.WriteLine("Client {0} disconnected. ({1} remaining)",
                        session.Id, _sessions.Count);
                }
            }
        }
    }
}
