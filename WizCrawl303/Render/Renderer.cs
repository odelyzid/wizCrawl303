using System;
using System.Linq;
using RogueSharp;
using WizCrawl303.Actors;
using WizCrawl303.Items;

namespace WizCrawl303.Render
{
    using Fov;

    public static class Renderer
    {
        public static void Draw()
        {
            try { Console.CursorVisible = false; } catch { }
            try { Console.SetCursorPosition(0, 0); } catch { }

            DrawMap();
            DrawFloorItems();
            DrawMonsters();
            DrawPlayer();
            DrawSidebar();
            DrawMessageLog();
        }

        public static void DrawInventory()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(" ┌─ Inventory ──────────────────────┐");
            var inv = World.Player.Inventory;

            if (inv.Items.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(" │   (empty)                        │");
            }
            else
            {
                for (int i = 0; i < inv.Items.Count; i++)
                {
                    Item item = inv.Items[i];
                    string line = FormatItemLine(item);
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.Write(" │ ");
                    Console.ForegroundColor = item.Color;
                    Console.Write((char)('a' + i));
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write(" - ");
                    Console.ForegroundColor = ConsoleColor.White;
                    int maxLen = 35;
                    if (line.Length > maxLen) line = line.Substring(0, maxLen - 3) + "...";
                    Console.Write(line.PadRight(maxLen));
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.WriteLine(" │");
                }
            }

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(" └──────────────────────────────────┘");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" Press a letter to use/equip, Esc to close");
            DrawMessageLog();
        }

        private static string FormatItemLine(Item item)
        {
            string line = item.Name;
            if (item.Quantity > 1)
                line += " (" + item.Quantity + ")";

            if (item.Category == ItemCategory.Weapon ||
                item.Category == ItemCategory.Armor ||
                item.Category == ItemCategory.Shield)
            {
                if (World.Player.Equipment.IsEquipped(item))
                    line += " [equipped]";
            }

            return line;
        }

        private static void DrawMap()
        {
            if (World.RogueMap == null)
                return;

            for (int y = 0; y < GameConfig.MapHeight; y++)
            {
                for (int x = 0; x < GameConfig.MapWidth; x++)
                {
                    ICell cell = World.RogueMap.GetCell(x, y);

                    if (FovManager.IsInFov(x, y))
                    {
                        Console.ForegroundColor = GetTileColor(cell);
                        Console.Write(GetTileChar(cell));
                    }
                    else if (FovManager.IsExplored(x, y))
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write(GetTileChar(cell));
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.Write(' ');
                    }
                }
                Console.WriteLine();
            }
        }

        private static void DrawFloorItems()
        {
            if (World.FloorItems == null)
                return;

            foreach (var kv in World.FloorItems)
            {
                int x = (int)(kv.Key >> 32);
                int y = (int)(uint)kv.Key;

                if (!FovManager.IsInFov(x, y))
                    continue;

                if (x == World.PlayerX && y == World.PlayerY)
                    continue;

                if (kv.Value == null || kv.Value.Count == 0)
                    continue;

                Item top = kv.Value[0];
                try
                {
                    Console.SetCursorPosition(x, y);
                    Console.ForegroundColor = top.Color;
                    Console.Write(top.Symbol);
                }
                catch { }
            }
        }

        private static void DrawMonsters()
        {
            foreach (Monster m in World.Monsters)
            {
                if (!m.IsAlive)
                    continue;

                if (!FovManager.IsInFov(m.X, m.Y))
                    continue;

                try
                {
                    Console.SetCursorPosition(m.X, m.Y);
                    Console.ForegroundColor = m.Color;
                    Console.Write(m.Symbol);
                }
                catch { }
            }
        }

        private static void DrawPlayer()
        {
            if (!FovManager.IsInFov(World.PlayerX, World.PlayerY))
                return;

            try
            {
                Console.SetCursorPosition(World.PlayerX, World.PlayerY);
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write('@');
            }
            catch { }
        }

        private static void DrawSidebar()
        {
            int barX = GameConfig.MapWidth + 2;
            int y = 0;

            try
            {
                Player p = World.Player;

                Console.SetCursorPosition(barX, y++);
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write(" wizCrawl303 ");
                Console.SetCursorPosition(barX, y++);
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" Depth: {0}", World.DungeonDepth);
                Console.SetCursorPosition(barX, y++);
                Console.Write(" Turn:  {0}", World.TurnCount);
                Console.SetCursorPosition(barX, y++);
                Console.Write(" Level: {0}", p.Level);
                y++;
                Console.SetCursorPosition(barX, y++);
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(" HP: {0}/{1}", p.Hp, p.MaxHp);
                Console.SetCursorPosition(barX, y++);
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" ATK: {0}  DEF: {1}", p.TotalAttack, p.TotalDefense);
                Console.SetCursorPosition(barX, y++);
                Console.Write(" XP:  {0}", p.Xp);
                y++;

                int xpNeeded = p.Level * 10;
                Console.SetCursorPosition(barX, y++);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(" Next: {0}", xpNeeded);

                y++;
                int alive = World.Monsters.Count(m => m.IsAlive);
                Console.SetCursorPosition(barX, y++);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(" Monsters: {0}", alive);

                y++;
                Console.SetCursorPosition(barX, y++);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(" (i)nv (?) Hlp");
                Console.SetCursorPosition(barX, y++);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(" (q)uit     ");
            }
            catch { }
        }

        private static void DrawMessageLog()
        {
            int logY = GameConfig.MapHeight + 1;
            try { Console.SetCursorPosition(0, logY); } catch { }

            GameMessage[] msgs = MessageLog.GetAll();
            int start = Math.Max(0, msgs.Length - 5);

            for (int i = start; i < msgs.Length; i++)
            {
                try
                {
                    Console.ForegroundColor = msgs[i].Color;
                    Console.Write(new string(' ', GameConfig.MapWidth));
                    Console.SetCursorPosition(0, logY + (i - start));
                    Console.Write(msgs[i].Text);
                }
                catch { }
            }
        }

        private static char GetTileChar(ICell cell)
        {
            if (!cell.IsWalkable && !cell.IsTransparent)
                return '#';
            if (cell.IsWalkable && cell.IsTransparent)
                return '.';
            if (cell.IsWalkable && !cell.IsTransparent)
                return '+';
            return '?';
        }

        private static ConsoleColor GetTileColor(ICell cell)
        {
            if (!cell.IsWalkable && !cell.IsTransparent)
                return ConsoleColor.Gray;
            if (cell.IsWalkable && cell.IsTransparent)
                return ConsoleColor.DarkGray;
            if (cell.IsWalkable && !cell.IsTransparent)
                return ConsoleColor.Yellow;
            return ConsoleColor.White;
        }
    }
}
