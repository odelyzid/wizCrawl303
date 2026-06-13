using System;

namespace WizCrawl303
{
    public static class GameLog
    {
        public static event Action<string> OnLine;

        public static void Write(string text)
        {
            Console.Write(text);
        }

        public static void WriteLine(string text)
        {
            Console.WriteLine(text);
            OnLine?.Invoke(text);
        }

        public static void WriteColor(string text, ConsoleColor color)
        {
            ConsoleColor prev = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ForegroundColor = prev;
        }

        public static void WriteLineColor(string text, ConsoleColor color)
        {
            WriteColor(text + "\n", color);
            OnLine?.Invoke(text);
        }
    }
}
