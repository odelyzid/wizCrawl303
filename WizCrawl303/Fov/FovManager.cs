using System.Collections.Generic;
using RogueSharp;

namespace WizCrawl303.Fov
{
    public static class FovManager
    {
        private static HashSet<long> _explored = new HashSet<long>();

        public static void ComputeFov()
        {
            if (World.Fov == null)
                return;

            World.Fov.ComputeFov(
                World.PlayerX,
                World.PlayerY,
                GameConfig.FovRadius,
                true
            );

            for (int y = 0; y < GameConfig.MapHeight; y++)
            {
                for (int x = 0; x < GameConfig.MapWidth; x++)
                {
                    if (World.Fov.IsInFov(x, y))
                        _explored.Add(Pack(x, y));
                }
            }
        }

        public static bool IsInFov(int x, int y)
        {
            if (World.Fov == null)
                return false;

            return World.Fov.IsInFov(x, y);
        }

        public static bool IsExplored(int x, int y)
        {
            return _explored.Contains(Pack(x, y));
        }

        private static long Pack(int x, int y)
        {
            return ((long)x << 32) | (uint)y;
        }
    }
}
