using System;
using WizCrawl303;

namespace WizCrawl303.Server
{
    class ServerProgram
    {
        static void Main(string[] args)
        {
            Console.Title = "wizCrawl303 Server";
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("wizCrawl303 Server");
            Console.ForegroundColor = ConsoleColor.Gray;

            int port = DefaultGameData.DefaultServerPort;
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--port" && i + 1 < args.Length)
                {
                    int.TryParse(args[i + 1], out port);
                    i++;
                }
                else if (args[i] == "--seed" && i + 1 < args.Length)
                {
                    string seedStr = args[i + 1];
                    if (seedStr.StartsWith("0x"))
                        GameConfig.Seed = Convert.ToUInt64(seedStr.Substring(2), 16);
                    else
                        GameConfig.Seed = ulong.Parse(seedStr);
                    i++;
                }
                else if (args[i] == "--help" || args[i] == "-h")
                {
                    Console.WriteLine("Usage: WizCrawl303.Server [--port <num>] [--seed <num|0xhex>]");
                    return;
                }
            }

            Console.WriteLine("Starting on port {0}...", port);
            var server = new GameServer();
            server.Start(port);
            Console.WriteLine("Server stopped.");
        }
    }
}
