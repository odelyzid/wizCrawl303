using System;
using System.Collections.Generic;

namespace WizCrawl303.Render
{
    public struct GameMessage
    {
        public string Text;
        public ConsoleColor Color;
    }

    public static class MessageLog
    {
        private static Queue<GameMessage> _messages = new Queue<GameMessage>(GameConfig.MessageLogSize);

        public static void Add(string text, ConsoleColor color)
        {
            if (_messages.Count >= GameConfig.MessageLogSize)
                _messages.Dequeue();

            _messages.Enqueue(new GameMessage { Text = text, Color = color });
        }

        public static void Add(string text)
        {
            Add(text, ConsoleColor.White);
        }

        public static void Clear()
        {
            _messages.Clear();
        }

        public static IEnumerator<GameMessage> GetMessages()
        {
            return _messages.GetEnumerator();
        }

        public static int Count => _messages.Count;

        public static GameMessage[] GetAll()
        {
            return _messages.ToArray();
        }
    }
}
