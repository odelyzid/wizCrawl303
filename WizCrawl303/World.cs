using System.Collections.Generic;
using RogueSharp;
using WizCrawl303.Actors;
using WizCrawl303.Data;
using WizCrawl303.Fov;
using WizCrawl303.Items;
using WizCrawl303.Map;

namespace WizCrawl303
{
    public static class World
    {
        public static Rng GameRng;
        public static Player Player;

        public static RogueSharp.Map RogueMap;
        public static FieldOfView Fov;

        public static int DungeonDepth = 1;
        public static int TurnCount = 0;
        public static bool GameOver = false;

        public static bool IsOnStairsDown = false;
        public static int StairsDownX;
        public static int StairsDownY;

        public static List<Monster> Monsters = new List<Monster>();
        public static Dictionary<long, List<Item>> FloorItems = new Dictionary<long, List<Item>>();

        public static void Initialize(ulong seed)
        {
            GameRng = new Rng(seed);
            Player = ActorFactory.CreatePlayer();
        }

        public static void GenerateLevel()
        {
            Monsters.Clear();
            Monsters = new List<Monster>();
            FloorItems.Clear();
            FloorItems = new Dictionary<long, List<Item>>();

            RogueMap = DungeonBuilder.Build(
                GameConfig.MapWidth,
                GameConfig.MapHeight,
                GameRng
            );

            Fov = new FieldOfView(RogueMap);

            PlacePlayer();
            PlaceStairs();
            Populator.PopulateLevel();

            FovManager.ComputeFov();
        }

        public static int PlayerX
        {
            get { return Player.X; }
            set { Player.X = value; }
        }

        public static int PlayerY
        {
            get { return Player.Y; }
            set { Player.Y = value; }
        }

        public static long PositionKey(int x, int y)
        {
            return ((long)x << 32) | (uint)y;
        }

        public static List<Item> GetItemsAt(int x, int y)
        {
            long key = PositionKey(x, y);
            List<Item> items;
            if (FloorItems.TryGetValue(key, out items))
                return items;
            return null;
        }

        public static void AddFloorItem(int x, int y, Item item)
        {
            long key = PositionKey(x, y);
            if (!FloorItems.ContainsKey(key))
                FloorItems[key] = new List<Item>();
            FloorItems[key].Add(item);
        }

        public static Monster TryGetMonsterAt(int x, int y)
        {
            foreach (Monster m in Monsters)
            {
                if (m.IsAlive && m.X == x && m.Y == y)
                    return m;
            }
            return null;
        }

        private static void PlacePlayer()
        {
            for (int y = 0; y < GameConfig.MapHeight; y++)
            {
                for (int x = 0; x < GameConfig.MapWidth; x++)
                {
                    if (RogueMap.IsWalkable(x, y))
                    {
                        Player.X = x;
                        Player.Y = y;
                        return;
                    }
                }
            }
        }

        private static void PlaceStairs()
        {
            int sx, sy;
            int attempts = 0;
            do
            {
                sx = GameRng.Next(1, GameConfig.MapWidth - 1);
                sy = GameRng.Next(1, GameConfig.MapHeight - 1);
                attempts++;
            }
            while (!RogueMap.IsWalkable(sx, sy) && attempts < 100);

            StairsDownX = sx;
            StairsDownY = sy;
        }
    }
}
