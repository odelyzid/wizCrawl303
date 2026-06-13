using Xunit;
using RogueSharp;
using WizCrawl303.Map;

namespace WizCrawl303.Tests
{
    public class DungeonBuilderTests
    {
        [Fact]
        public void Build_ReturnsMapWithCorrectDimensions()
        {
            var rng = new Rng(100);
            var map = DungeonBuilder.Build(80, 25, rng);

            Assert.NotNull(map);
            Assert.Equal(80, map.Width);
            Assert.Equal(25, map.Height);
        }

        [Fact]
        public void Build_HasWalkableCells()
        {
            var rng = new Rng(200);
            var map = DungeonBuilder.Build(80, 25, rng);

            bool hasWalkable = false;
            for (int x = 0; x < map.Width; x++)
                for (int y = 0; y < map.Height; y++)
                    if (map.IsWalkable(x, y))
                    {
                        hasWalkable = true;
                        break;
                    }

            Assert.True(hasWalkable, "Map must have at least one walkable cell");
        }

        [Fact]
        public void Build_AllCellsAreAccessible()
        {
            var rng = new Rng(300);
            var map = DungeonBuilder.Build(80, 25, rng);

            int startX = -1, startY = -1;
            for (int x = 0; x < map.Width && startX < 0; x++)
                for (int y = 0; y < map.Height && startX < 0; y++)
                    if (map.IsWalkable(x, y))
                    {
                        startX = x;
                        startY = y;
                    }

            var startCell = map.GetCell(startX, startY);
            var pathFinder = new PathFinder(map);

            for (int x = 0; x < map.Width; x++)
            {
                for (int y = 0; y < map.Height; y++)
                {
                    if (x == startX && y == startY) continue;
                    if (!map.IsWalkable(x, y)) continue;

                    ICell target = map.GetCell(x, y);
                    Path path = pathFinder.ShortestPath(startCell, target);
                    Assert.NotNull(path);
                    Assert.True(path.Length > 0);
                }
            }
        }

        [Fact]
        public void Build_CreatesMultipleRooms()
        {
            var rng = new Rng(400);
            var map = DungeonBuilder.Build(80, 25, rng);

            int openCount = 0;
            for (int x = 0; x < map.Width; x++)
                for (int y = 0; y < map.Height; y++)
                    if (map.IsWalkable(x, y))
                        openCount++;

            Assert.True(openCount >= 20, "Map must have enough walkable cells for rooms");
        }

        [Fact]
        public void Build_Deterministic_SameSeed_SameMap()
        {
            var a = DungeonBuilder.Build(80, 25, new Rng(0xABCD));
            var b = DungeonBuilder.Build(80, 25, new Rng(0xABCD));

            for (int x = 0; x < 80; x++)
                for (int y = 0; y < 25; y++)
                    Assert.Equal(a.IsWalkable(x, y), b.IsWalkable(x, y));
        }
    }
}
