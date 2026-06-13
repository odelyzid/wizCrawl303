using System;
using System.Text;

namespace WizCrawl303.Networking
{
    public enum NetMessageType
    {
        Unknown,
        KeyPress,
        Frame,
        Inventory,
        GameOver,
        Disconnect
    }

    public static class GameProtocol
    {
        public static byte[] Encode(NetMessageType type, string payload)
        {
            string msg = (int)type + ":" + payload + "\n";
            byte[] raw = Encoding.UTF8.GetBytes(msg);
            byte[] len = BitConverter.GetBytes((ushort)raw.Length);
            byte[] result = new byte[2 + raw.Length];
            Buffer.BlockCopy(len, 0, result, 0, 2);
            Buffer.BlockCopy(raw, 0, result, 2, raw.Length);
            return result;
        }

        public static bool TryDecode(byte[] buffer, int length, out NetMessageType type, out string payload)
        {
            type = NetMessageType.Unknown;
            payload = null;

            if (length < 3) return false;

            string text = Encoding.UTF8.GetString(buffer, 0, length);
            int colonIdx = text.IndexOf(':');
            if (colonIdx < 0) return false;

            int typeVal;
            if (!int.TryParse(text.Substring(0, colonIdx), out typeVal))
                return false;

            type = (NetMessageType)typeVal;
            payload = text.Substring(colonIdx + 1).TrimEnd('\n', '\r');
            return true;
        }

        public static string MakeFrame(int width, int height, char[,] cells, ConsoleColor[,] colors,
            int playerX, int playerY, string[] sidebarLines, string[] messageLines)
        {
            var sb = new StringBuilder();
            sb.Append(width).Append('x').Append(height).Append('|');
            sb.Append(playerX).Append(',').Append(playerY).Append('|');

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    char c = cells[x, y];
                    if (c == '\0') c = ' ';
                    sb.Append(c);
                }
            }
            sb.Append('|');

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    sb.Append((int)colors[x, y]).Append(',');
                }
            }
            sb.Append('|');

            for (int i = 0; i < sidebarLines.Length; i++)
            {
                if (i > 0) sb.Append('\t');
                sb.Append(sidebarLines[i]);
            }
            sb.Append('|');

            for (int i = 0; i < messageLines.Length; i++)
            {
                if (i > 0) sb.Append('\t');
                sb.Append(messageLines[i]);
            }

            return sb.ToString();
        }
    }
}
