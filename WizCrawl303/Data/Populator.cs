using System.Collections.Generic;
using WizCrawl303.Actors;
using WizCrawl303.Items;

namespace WizCrawl303.Data
{
    public static class Populator
    {
        public static void PopulateLevel()
        {
            int monsterCount = 5 + World.DungeonDepth * 2;
            int placed = 0;
            int attempts = 0;

            while (placed < monsterCount && attempts < 200)
            {
                int x = World.GameRng.Next(1, GameConfig.MapWidth - 1);
                int y = World.GameRng.Next(1, GameConfig.MapHeight - 1);
                attempts++;

                if (!World.RogueMap.IsWalkable(x, y))
                    continue;

                if (x == World.PlayerX && y == World.PlayerY)
                    continue;

                if (World.TryGetMonsterAt(x, y) != null)
                    continue;

                int distFromPlayer = System.Math.Abs(x - World.PlayerX) + System.Math.Abs(y - World.PlayerY);
                if (distFromPlayer < 4)
                    continue;

                MonsterType type = ActorFactory.RandomMonsterForDepth(World.DungeonDepth, World.GameRng);
                Monster monster = ActorFactory.CreateMonster(type);
                monster.X = x;
                monster.Y = y;

                World.Monsters.Add(monster);
                placed++;
            }

            int itemCount = 2 + World.DungeonDepth;
            for (int i = 0; i < itemCount; i++)
            {
                int ix = World.GameRng.Next(1, GameConfig.MapWidth - 1);
                int iy = World.GameRng.Next(1, GameConfig.MapHeight - 1);

                if (!World.RogueMap.IsWalkable(ix, iy))
                    continue;

                if (ix == World.PlayerX && iy == World.PlayerY)
                    continue;

                if (World.TryGetMonsterAt(ix, iy) != null)
                    continue;

                Item item = ItemFactory.RandomItem(World.DungeonDepth, World.GameRng);
                World.AddFloorItem(ix, iy, item);
            }
        }
    }
}
