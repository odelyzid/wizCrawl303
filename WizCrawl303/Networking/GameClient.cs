using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace WizCrawl303.Networking
{
    public class GameClient : IDisposable
    {
        private TcpClient _tcp;
        private NetworkStream _stream;
        private byte[] _recvBuffer;
        private byte[] _partialBuffer;
        private int _partialLen;
        private Thread _readThread;
        private volatile bool _running;

        public event Action<NetMessageType, string> OnMessage;

        public bool Connect(string host, int port)
        {
            try
            {
                _tcp = new TcpClient();
                _tcp.Connect(host, port);
                _stream = _tcp.GetStream();
                _recvBuffer = new byte[65536];
                _partialBuffer = new byte[65536];
                _partialLen = 0;
                _running = true;
                _readThread = new Thread(ReadLoop);
                _readThread.Start();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Connection failed: {0}", ex.Message);
                return false;
            }
        }

        public void Disconnect()
        {
            _running = false;
            try { _stream?.Close(); } catch { }
            try { _tcp?.Close(); } catch { }
        }

        public void SendKey(ConsoleKeyInfo key)
        {
            string payload = (int)key.Key + "," + (int)key.Modifiers;
            byte[] data = GameProtocol.Encode(NetMessageType.KeyPress, payload);
            try { _stream.Write(data, 0, data.Length); } catch { }
        }

        public void SendCommand(string cmd)
        {
            byte[] data = GameProtocol.Encode(NetMessageType.KeyPress, cmd);
            try { _stream.Write(data, 0, data.Length); } catch { }
        }

        private void ReadLoop()
        {
            int headerRead = 0;
            int msgLength = 0;
            byte[] lenBuf = new byte[2];

            while (_running)
            {
                try
                {
                    int read = _stream.Read(_recvBuffer, 0, _recvBuffer.Length);
                    if (read <= 0) break;

                    int offset = 0;
                    while (offset < read)
                    {
                        if (headerRead < 2)
                        {
                            int need = 2 - headerRead;
                            int take = Math.Min(need, read - offset);
                            Buffer.BlockCopy(_recvBuffer, offset, lenBuf, headerRead, take);
                            headerRead += take;
                            offset += take;

                            if (headerRead == 2)
                                msgLength = BitConverter.ToUInt16(lenBuf, 0);
                        }
                        else
                        {
                            int need = msgLength - _partialLen;
                            int take = Math.Min(need, read - offset);
                            Buffer.BlockCopy(_recvBuffer, offset, _partialBuffer, _partialLen, take);
                            _partialLen += take;
                            offset += take;

                            if (_partialLen >= msgLength)
                            {
                                NetMessageType type;
                                string payload;
                                if (GameProtocol.TryDecode(_partialBuffer, _partialLen, out type, out payload))
                                {
                                    var handler = OnMessage;
                                    if (handler != null)
                                        handler(type, payload);
                                }
                                headerRead = 0;
                                _partialLen = 0;
                            }
                        }
                    }
                }
                catch
                {
                    break;
                }
            }

            _running = false;
            var disconnectHandler = OnMessage;
            if (disconnectHandler != null)
                disconnectHandler(NetMessageType.Disconnect, "");
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
