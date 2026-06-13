using System.Collections.Generic;
using RogueSharp;

namespace WizCrawl303.Map
{
    public static class DungeonBuilder
    {
        public static RogueSharp.Map Build(int width, int height, Rng rng)
        {
            RogueSharp.Map map = new RogueSharp.Map();
            map.Initialize(width, height);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    bool isWall = (x == 0 || x == width - 1 || y == 0 || y == height - 1);
                    map.SetCellProperties(x, y, !isWall, !isWall, false);
                }
            }

            List<Rect> rooms = new List<Rect>();
            const int maxRooms = 50;
            const int minRoomSize = 3;
            const int maxRoomSize = 8;

            for (int i = 0; i < maxRooms; i++)
            {
                int roomW = rng.Next(minRoomSize, maxRoomSize + 1);
                int roomH = rng.Next(minRoomSize, maxRoomSize + 1);
                int roomX = rng.Next(1, width - roomW - 1);
                int roomY = rng.Next(1, height - roomH - 1);

                Rect newRoom = new Rect(roomX, roomY, roomW, roomH);

                if (rooms.Exists(r => r.Intersect(newRoom)))
                    continue;

                CarveRoom(map, newRoom);
                if (rooms.Count > 0)
                {
                    Rect prev = rooms[rooms.Count - 1];
                    var (cx1, cy1) = prev.Center;
                    var (cx2, cy2) = newRoom.Center;
                    CarveCorridor(map, cx1, cy1, cx2, cy2);
                }

                rooms.Add(newRoom);
            }

            return map;
        }

        private static void CarveRoom(RogueSharp.Map map, Rect room)
        {
            for (int y = room.Y; y < room.Y + room.Height; y++)
            {
                for (int x = room.X; x < room.X + room.Width; x++)
                {
                    bool isEdge = (x == room.X || x == room.X + room.Width - 1 ||
                                   y == room.Y || y == room.Y + room.Height - 1);
                    map.SetCellProperties(x, y, true, true, false);
                }
            }
        }

        private static void CarveCorridor(RogueSharp.Map map, int x1, int y1, int x2, int y2)
        {
            int x = x1, y = y1;

            while (x != x2)
            {
                map.SetCellProperties(x, y, true, true, false);
                x += (x2 > x) ? 1 : -1;
            }

            while (y != y2)
            {
                map.SetCellProperties(x, y, true, true, false);
                y += (y2 > y) ? 1 : -1;
            }
        }

        private struct Rect
        {
            public int X, Y, Width, Height;
            public Rect(int x, int y, int w, int h) { X = x; Y = y; Width = w; Height = h; }
            public int Left => X;
            public int Right => X + Width - 1;
            public int Top => Y;
            public int Bottom => Y + Height - 1;

            public (int X, int Y) Center =>
                (X + Width / 2, Y + Height / 2);

            public bool Intersect(Rect other)
            {
                return !(Left > other.Right + 1 || Right < other.Left - 1 ||
                         Top > other.Bottom + 1 || Bottom < other.Top - 1);
            }
        }
    }
}
