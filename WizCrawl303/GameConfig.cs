namespace WizCrawl303
{
    public static class GameConfig
    {
        public const int MapWidth = 80;
        public const int MapHeight = 25;
        public const int FovRadius = 8;
        public const int MessageLogSize = 50;

        public static ulong Seed = (ulong)System.DateTime.UtcNow.Ticks;
        public static bool DebugMode = false;
        public static bool StartAsServer = false;
    }
}
