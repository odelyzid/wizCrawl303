using System;
using System.Net.Sockets;
using WizCrawl303.Actors;
using WizCrawl303.Combat;
using WizCrawl303.Fov;
using WizCrawl303.Input;
using WizCrawl303.Items;
using WizCrawl303.Networking;
using WizCrawl303.Render;

namespace WizCrawl303.Server
{
    public class ServerSession
    {
        public int Id { get; private set; }
        private TcpClient _tcp;
        private NetworkStream _stream;
        private byte[] _recvBuffer;
        private byte[] _partialBuffer;
        private int _partialLen;
        private int _headerRead;
        private int _msgLength;
        private byte[] _lenBuf;

        private bool _gameOver;

        public ServerSession(int id, TcpClient client)
        {
            Id = id;
            _tcp = client;
            _stream = client.GetStream();
            _recvBuffer = new byte[65536];
            _partialBuffer = new byte[65536];
            _partialLen = 0;
            _headerRead = 0;
            _msgLength = 0;
            _lenBuf = new byte[2];
            _gameOver = false;
        }

        public void Run()
        {
            World.Initialize((ulong)Math.Abs(Id * 7919 + Environment.TickCount));
            World.GenerateLevel();
            MessageLog.Add("Welcome to wizCrawl303!", ConsoleColor.Magenta);
            SendFrame();

            while (!_gameOver)
            {
                ConsoleKeyInfo? key = ReceiveKey();
                if (key == null)
                    break;

                if (key.Value.Key == ConsoleKey.Q && key.Value.Modifiers == 0)
                {
                    SendGameOver();
                    break;
                }

                ProcessKey(key.Value);

                SendFrame();
            }
        }

        private void ProcessKey(ConsoleKeyInfo key)
        {
            Command cmd = InputHandler.MapKey(key);

            if (cmd == Command.Quit)
            {
                _gameOver = true;
                return;
            }

            if (cmd == Command.Help)
            {
                MessageLog.Add("(remote session) ? for help", ConsoleColor.Cyan);
                return;
            }

            if (cmd == Command.Wait)
            {
                if (EnergySystem.CanAct(EnergySystem.WaitCost))
                {
                    EnergySystem.Spend(EnergySystem.WaitCost);
                    World.TurnCount++;
                    WorldReacts();
                }
                return;
            }

            if (IsMovementCommand(cmd))
            {
                if (EnergySystem.CanAct(EnergySystem.MoveCost))
                {
                    int dx = 0, dy = 0;
                    GetDelta(cmd, ref dx, ref dy);
                    if (TryMoveOrAttack(World.PlayerX + dx, World.PlayerY + dy))
                        EnergySystem.Spend(EnergySystem.MoveCost);
                }
                return;
            }

            if (cmd == Command.Pickup)
            {
                if (EnergySystem.CanAct(EnergySystem.PickupCost))
                {
                    Items.ItemActions.Pickup();
                    EnergySystem.Spend(EnergySystem.PickupCost);
                    World.TurnCount++;
                    WorldReacts();
                }
                return;
            }

            if (cmd == Command.Inventory)
            {
                MessageLog.Add("Use 'i' in-game to see inventory.", ConsoleColor.Yellow);
                return;
            }

            MessageLog.Add("Command not available in remote mode.", ConsoleColor.Yellow);
        }

        private void WorldReacts()
        {
            for (int i = World.Monsters.Count - 1; i >= 0; i--)
            {
                Actors.Monster m = World.Monsters[i];
                if (!m.IsAlive)
                {
                    if (World.GameRng.Next(100) < 40)
                    {
                        Items.Item loot = Items.ItemFactory.RandomItem(World.DungeonDepth, World.GameRng);
                        World.AddFloorItem(m.X, m.Y, loot);
                        MessageLog.Add(string.Format("{0} drops {1}.", m.Name, loot.Name), ConsoleColor.Cyan);
                    }
                    World.Monsters.RemoveAt(i);
                    continue;
                }

                if (m.Behavior != null)
                    m.Behavior.Act(m);
            }

            if (World.IsOnStairsDown)
            {
                World.DungeonDepth++;
                World.IsOnStairsDown = false;
                World.GenerateLevel();
                MessageLog.Add(string.Format("You descend to depth {0}.", World.DungeonDepth), ConsoleColor.Cyan);
            }

            FovManager.ComputeFov();
        }

        private bool TryMoveOrAttack(int newX, int newY)
        {
            if (newX < 0 || newX >= GameConfig.MapWidth ||
                newY < 0 || newY >= GameConfig.MapHeight)
                return false;

            Actors.Monster target = World.TryGetMonsterAt(newX, newY);
            if (target != null)
            {
                Combat.CombatSystem.PlayerAttackMonster(target);
                World.TurnCount++;
                WorldReacts();
                return true;
            }

            if (!World.RogueMap.IsWalkable(newX, newY))
            {
                MessageLog.Add("You bump into a wall.", ConsoleColor.Yellow);
                return false;
            }

            World.PlayerX = newX;
            World.PlayerY = newY;

            var items = World.GetItemsAt(newX, newY);
            if (items != null && items.Count > 0)
                MessageLog.Add(string.Format("There is {0} here.", items[0].Name), ConsoleColor.Cyan);

            World.IsOnStairsDown = (newX == World.StairsDownX && newY == World.StairsDownY);
            if (World.IsOnStairsDown)
                MessageLog.Add("You see stairs leading deeper.", ConsoleColor.Green);

            return true;
        }

        private bool IsMovementCommand(Command cmd)
        {
            return cmd == Command.MoveUp || cmd == Command.MoveDown ||
                   cmd == Command.MoveLeft || cmd == Command.MoveRight ||
                   cmd == Command.MoveUpLeft || cmd == Command.MoveUpRight ||
                   cmd == Command.MoveDownLeft || cmd == Command.MoveDownRight;
        }

        private void GetDelta(Command cmd, ref int dx, ref int dy)
        {
            switch (cmd)
            {
                case Command.MoveUp: dy = -1; break;
                case Command.MoveDown: dy = 1; break;
                case Command.MoveLeft: dx = -1; break;
                case Command.MoveRight: dx = 1; break;
                case Command.MoveUpLeft: dx = -1; dy = -1; break;
                case Command.MoveUpRight: dx = 1; dy = -1; break;
                case Command.MoveDownLeft: dx = -1; dy = 1; break;
                case Command.MoveDownRight: dx = 1; dy = 1; break;
            }
        }

        private void SendFrame()
        {
            string frame = ServerFrameBuilder.BuildFrame();
            byte[] data = GameProtocol.Encode(NetMessageType.Frame, frame);
            try { _stream.Write(data, 0, data.Length); } catch { }
        }

        private void SendGameOver()
        {
            string payload = string.Format("Turn count: {0}\nDepth reached: {1}",
                World.TurnCount, World.DungeonDepth);
            byte[] data = GameProtocol.Encode(NetMessageType.GameOver, payload);
            try { _stream.Write(data, 0, data.Length); } catch { }
        }

        private ConsoleKeyInfo? ReceiveKey()
        {
            while (true)
            {
                int read;
                try
                {
                    read = _stream.Read(_recvBuffer, 0, _recvBuffer.Length);
                }
                catch
                {
                    return null;
                }

                if (read <= 0) return null;

                int offset = 0;
                while (offset < read)
                {
                    if (_headerRead < 2)
                    {
                        int need = 2 - _headerRead;
                        int take = Math.Min(need, read - offset);
                        Buffer.BlockCopy(_recvBuffer, offset, _lenBuf, _headerRead, take);
                        _headerRead += take;
                        offset += take;

                        if (_headerRead == 2)
                            _msgLength = BitConverter.ToUInt16(_lenBuf, 0);
                    }
                    else
                    {
                        int need = _msgLength - _partialLen;
                        int take = Math.Min(need, read - offset);
                        Buffer.BlockCopy(_recvBuffer, offset, _partialBuffer, _partialLen, take);
                        _partialLen += take;
                        offset += take;

                        if (_partialLen >= _msgLength)
                        {
                            NetMessageType type;
                            string payload;
                            if (GameProtocol.TryDecode(_partialBuffer, _partialLen, out type, out payload))
                            {
                                ResetFraming();
                                if (type == NetMessageType.KeyPress)
                                    return ParseKey(payload);
                            }
                            else
                            {
                                ResetFraming();
                            }
                        }
                    }
                }
            }
        }

        private void ResetFraming()
        {
            _headerRead = 0;
            _partialLen = 0;
            _msgLength = 0;
        }

        private ConsoleKeyInfo? ParseKey(string payload)
        {
            string[] parts = payload.Split(',');
            if (parts.Length >= 2)
            {
                int keyVal, modVal = 0;
                if (int.TryParse(parts[0], out keyVal) &&
                    int.TryParse(parts[1], out modVal))
                {
                    ConsoleKey key = (ConsoleKey)keyVal;
                    ConsoleModifiers mods = (ConsoleModifiers)modVal;
                    return new ConsoleKeyInfo((char)key, key, false, false, false);
                }
            }

            return null;
        }

        public void Disconnect()
        {
            try { _stream.Close(); } catch { }
            try { _tcp.Close(); } catch { }
        }
    }
}
