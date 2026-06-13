using System;
using WizCrawl303.Networking;
using WizCrawl303.Render;

namespace WizCrawl303
{
    class Program
    {
        static void Main(string[] args)
        {
            try { Console.Title = DefaultGameData.GameTitle; } catch { }
            try { Console.CursorVisible = false; } catch { }

            ParseArgs(args);
            ShowLauncher();
        }

        static void ShowLauncher()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("  __        __   _ ______                      _ ");
            Console.WriteLine("  \\ \\      / /__| |____ /  ___ __ _ _ __ __ _| |");
            Console.WriteLine("   \\ \\ /\\ / / _ \\ |__ / \\ / '__/ _` | '__/ _` | |");
            Console.WriteLine("    \\ V  V /  __/ | __) | | | | (_| | | | (_| |_|");
            Console.WriteLine("     \\_/\\_/ \\___|_|____/|_|  \\__\\__,_|_|  \\__,_(_)");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ╔════════════════════════════════════╗");
            Console.WriteLine("  ║  [1]  Play Solo                   ║");
            Console.WriteLine("  ║  [2]  Connect to Server           ║");
            Console.WriteLine("  ║  [q]  Quit                        ║");
            Console.WriteLine("  ╚════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("  Select: ");

            ConsoleKeyInfo key = Console.ReadKey(true);
            Console.WriteLine();

            switch (key.Key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    RunSolo();
                    break;
                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    RunClient();
                    break;
                case ConsoleKey.Q:
                case ConsoleKey.Escape:
                    return;
                default:
                    ShowLauncher();
                    break;
            }
        }

        static void RunSolo()
        {
            World.Initialize(GameConfig.Seed);
            World.GenerateLevel();

            MessageLog.Add("Welcome to wizCrawl303!", ConsoleColor.Magenta);
            MessageLog.Add("Press ? for help, q to quit.", ConsoleColor.Cyan);

            while (!World.GameOver)
            {
                Renderer.Draw();
                TurnEngine.Run();
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Game Over. Thanks for playing!");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Turn count: {0}", World.TurnCount);
            Console.WriteLine("Depth reached: {0}", World.DungeonDepth);
        }

        static void RunClient()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter server IP: ");
            Console.ForegroundColor = ConsoleColor.Gray;
            string host = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(host))
                host = "127.0.0.1";

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter port [{0}]: ", DefaultGameData.DefaultServerPort);
            Console.ForegroundColor = ConsoleColor.Gray;
            string portStr = Console.ReadLine();
            int port = DefaultGameData.DefaultServerPort;
            if (!string.IsNullOrWhiteSpace(portStr))
                int.TryParse(portStr, out port);

            Console.WriteLine("Connecting to {0}:{1}...", host, port);

            using (var client = new GameClient())
            {
                if (!client.Connect(host, port))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Failed to connect. Press any key to return...");
                    Console.ReadKey(true);
                    return;
                }

                Console.Clear();
                Console.WriteLine("Connected! Waiting for server state...");
                bool running = true;
                bool gameOver = false;

                client.OnMessage += (type, payload) =>
                {
                    switch (type)
                    {
                        case NetMessageType.Frame:
                            RemoteRenderer.ParseFrame(payload);
                            break;
                        case NetMessageType.GameOver:
                            gameOver = true;
                            running = false;
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Game Over. Thanks for playing!");
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.WriteLine(payload);
                            break;
                        case NetMessageType.Disconnect:
                            running = false;
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Disconnected from server.");
                            break;
                    }
                };

                while (running && !gameOver)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    client.SendKey(key);

                    if (key.Key == ConsoleKey.Q &&
                        key.Modifiers == 0)
                    {
                        running = false;
                    }
                }

                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine("Press any key to return to launcher...");
                Console.ReadKey(true);
            }
        }

        static void ParseArgs(string[] args)
        {
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--seed" && i + 1 < args.Length)
                {
                    string seedStr = args[i + 1];
                    if (seedStr.StartsWith("0x"))
                        GameConfig.Seed = Convert.ToUInt64(seedStr.Substring(2), 16);
                    else
                        GameConfig.Seed = ulong.Parse(seedStr);
                    i++;
                }
                else if (args[i] == "--debug")
                {
                    GameConfig.DebugMode = true;
                }
                else if (args[i] == "--server")
                {
                    GameConfig.StartAsServer = true;
                }
                else if (args[i] == "--help" || args[i] == "-h")
                {
                    Console.WriteLine("Usage: WizCrawl303 [--seed <num|0xhex>] [--debug] [--server] [--help]");
                    Environment.Exit(0);
                }
            }
        }
    }
}
