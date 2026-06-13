using System;
using System.Text;
using WizCrawl303.Actors;
using WizCrawl303.Fov;
using WizCrawl303.Render;
using RogueSharp;

namespace WizCrawl303.Server
{
    public static class ServerFrameBuilder
    {
        public static string BuildFrame()
        {
            var sb = new StringBuilder();
            int w = GameConfig.MapWidth;
            int h = GameConfig.MapHeight;

            sb.Append(w).Append('x').Append(h).Append('|');
            sb.Append(World.PlayerX).Append(',').Append(World.PlayerY).Append('|');

            char[,] cells = new char[w, h];
            ConsoleColor[,] colors = new ConsoleColor[w, h];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (FovManager.IsInFov(x, y))
                    {
                        ICell cell = World.RogueMap.GetCell(x, y);
                        cells[x, y] = GetTileChar(cell);
                        colors[x, y] = GetTileColor(cell);
                    }
                    else if (FovManager.IsExplored(x, y))
                    {
                        ICell cell = World.RogueMap.GetCell(x, y);
                        cells[x, y] = GetTileChar(cell);
                        colors[x, y] = ConsoleColor.DarkGray;
                    }
                    else
                    {
                        cells[x, y] = ' ';
                        colors[x, y] = ConsoleColor.Black;
                    }
                }
            }

            foreach (Monster m in World.Monsters)
            {
                if (m.IsAlive && FovManager.IsInFov(m.X, m.Y))
                {
                    cells[m.X, m.Y] = m.Symbol;
                    colors[m.X, m.Y] = m.Color;
                }
            }

            var items = World.GetItemsAt(World.PlayerX, World.PlayerY);
            if (items != null && items.Count > 0)
            {
                cells[World.PlayerX, World.PlayerY] = items[0].Symbol;
                colors[World.PlayerX, World.PlayerY] = items[0].Color;
            }

            if (FovManager.IsInFov(World.PlayerX, World.PlayerY))
            {
                cells[World.PlayerX, World.PlayerY] = '@';
                colors[World.PlayerX, World.PlayerY] = ConsoleColor.White;
            }

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    sb.Append(cells[x, y]);

            sb.Append('|');

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    sb.Append((int)colors[x, y]).Append(',');

            sb.Append('|');

            string sidebar = BuildSidebar();
            sb.Append(sidebar);
            sb.Append('|');

            string msgs = BuildMessages();
            sb.Append(msgs);

            return sb.ToString();
        }

        private static string BuildSidebar()
        {
            var sb = new StringBuilder();
            Player p = World.Player;

            sb.Append("wizCrawl303").Append('\t');
            sb.Append("Depth: ").Append(World.DungeonDepth).Append('\t');
            sb.Append("Turn: ").Append(World.TurnCount).Append('\t');
            sb.Append("Level: ").Append(p.Level).Append('\t');
            sb.Append("HP: ").Append(p.Hp).Append('/').Append(p.MaxHp).Append('\t');
            sb.Append("ATK: ").Append(p.TotalAttack).Append("  DEF: ").Append(p.TotalDefense).Append('\t');
            sb.Append("XP: ").Append(p.Xp).Append('\t');
            sb.Append("Next: ").Append(p.Level * 10).Append('\t');

            int alive = 0;
            foreach (Monster m in World.Monsters)
                if (m.IsAlive) alive++;
            sb.Append("Monsters: ").Append(alive).Append('\t');
            sb.Append("(i)nv (?)Hlp").Append('\t');
            sb.Append("(q)uit");

            return sb.ToString();
        }

        private static string BuildMessages()
        {
            GameMessage[] all = MessageLog.GetAll();
            int start = Math.Max(0, all.Length - 5);
            var sb = new StringBuilder();
            for (int i = start; i < all.Length; i++)
            {
                if (i > start) sb.Append('\t');
                sb.Append(all[i].Text);
            }
            return sb.ToString();
        }

        private static char GetTileChar(ICell cell)
        {
            if (!cell.IsWalkable && !cell.IsTransparent) return '#';
            if (cell.IsWalkable && cell.IsTransparent) return '.';
            if (cell.IsWalkable && !cell.IsTransparent) return '+';
            return '?';
        }

        private static ConsoleColor GetTileColor(ICell cell)
        {
            if (!cell.IsWalkable && !cell.IsTransparent) return ConsoleColor.Gray;
            if (cell.IsWalkable && cell.IsTransparent) return ConsoleColor.DarkGray;
            if (cell.IsWalkable && !cell.IsTransparent) return ConsoleColor.Yellow;
            return ConsoleColor.White;
        }
    }
}
