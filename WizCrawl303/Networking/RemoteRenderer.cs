using System;
using WizCrawl303.Render;

namespace WizCrawl303.Networking
{
    public static class RemoteRenderer
    {
        private static char[,] _cells;
        private static ConsoleColor[,] _colors;
        private static int _width, _height;
        private static int _playerX, _playerY;

        public static void ParseFrame(string payload)
        {
            string[] parts = payload.Split('|');
            if (parts.Length < 4) return;

            string[] dims = parts[0].Split('x');
            _width = int.Parse(dims[0]);
            _height = int.Parse(dims[1]);

            string[] pos = parts[1].Split(',');
            _playerX = int.Parse(pos[0]);
            _playerY = int.Parse(pos[1]);

            string mapData = parts[2];
            _cells = new char[_width, _height];
            int idx = 0;
            for (int y = 0; y < _height; y++)
                for (int x = 0; x < _width; x++)
                    _cells[x, y] = idx < mapData.Length ? mapData[idx++] : ' ';

            string colorData = parts[3];
            _colors = new ConsoleColor[_width, _height];
            string[] colorVals = colorData.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            idx = 0;
            for (int y = 0; y < _height && idx < colorVals.Length; y++)
                for (int x = 0; x < _width && idx < colorVals.Length; x++)
                    _colors[x, y] = (ConsoleColor)int.Parse(colorVals[idx++]);

            Render(parts);
        }

        private static void Render(string[] parts)
        {
            try { Console.CursorVisible = false; } catch { }
            try { Console.SetCursorPosition(0, 0); } catch { }

            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    try
                    {
                        Console.ForegroundColor = _colors[x, y];
                        Console.Write(_cells[x, y]);
                    }
                    catch { }
                }
                Console.WriteLine();
            }

            if (parts.Length >= 5)
            {
                string[] sidebarLines = parts[4].Split('\t');
                int barX = _width + 2;
                for (int i = 0; i < sidebarLines.Length; i++)
                {
                    try
                    {
                        Console.SetCursorPosition(barX, i);
                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.Write(sidebarLines[i]);
                    }
                    catch { }
                }
            }

            if (parts.Length >= 6)
            {
                string[] msgLines = parts[5].Split('\t');
                int logY = _height + 1;
                for (int i = 0; i < msgLines.Length; i++)
                {
                    try
                    {
                        Console.SetCursorPosition(0, logY + i);
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(new string(' ', _width));
                        Console.SetCursorPosition(0, logY + i);
                        Console.Write(msgLines[i]);
                    }
                    catch { }
                }
            }
        }
    }
}
