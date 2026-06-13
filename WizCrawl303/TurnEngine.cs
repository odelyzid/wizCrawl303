using System;
using WizCrawl303.Actors;
using WizCrawl303.Combat;
using WizCrawl303.Fov;
using WizCrawl303.Items;
using WizCrawl303.Render;

namespace WizCrawl303
{
    using Input;

    public static class TurnEngine
    {
        public static void Run()
        {
            bool playerActed = false;

            EnergySystem.GainTurn();

            Command cmd = InputHandler.GetCommand();

            if (cmd == Command.Quit)
            {
                World.GameOver = true;
                return;
            }

            if (cmd == Command.Help)
            {
                ShowHelp();
                return;
            }

            if (cmd == Command.Wait)
            {
                if (EnergySystem.CanAct(EnergySystem.WaitCost))
                {
                    EnergySystem.Spend(EnergySystem.WaitCost);
                    playerActed = true;
                }
            }

            if (IsMovementCommand(cmd))
            {
                if (EnergySystem.CanAct(EnergySystem.MoveCost))
                {
                    int dx = 0, dy = 0;
                    GetMovementDelta(cmd, ref dx, ref dy);
                    playerActed = TryMoveOrAttack(World.PlayerX + dx, World.PlayerY + dy);
                    if (playerActed)
                        EnergySystem.Spend(EnergySystem.MoveCost);
                }
            }

            if (cmd == Command.Pickup)
            {
                if (EnergySystem.CanAct(EnergySystem.PickupCost))
                {
                    ItemActions.Pickup();
                    EnergySystem.Spend(EnergySystem.PickupCost);
                    playerActed = true;
                }
            }

            if (cmd == Command.Drop)
            {
                if (EnergySystem.CanAct(EnergySystem.PickupCost))
                {
                    HandleDrop();
                    EnergySystem.Spend(EnergySystem.PickupCost);
                    playerActed = true;
                }
            }

            if (cmd == Command.Equip)
            {
                if (EnergySystem.CanAct(EnergySystem.PickupCost))
                {
                    HandleEquip();
                    EnergySystem.Spend(EnergySystem.PickupCost);
                    playerActed = true;
                }
            }

            if (cmd == Command.Unequip)
            {
                HandleUnequip();
                EnergySystem.Spend(EnergySystem.PickupCost);
                playerActed = true;
            }

            if (cmd == Command.Inventory)
            {
                ShowInventoryScreen();
            }

            if (cmd == Command.Read || cmd == Command.Quaff)
            {
                MessageLog.Add("Use 'i' to open inventory and select items.", ConsoleColor.Yellow);
            }

            if (playerActed)
            {
                World.TurnCount++;
                WorldReacts();
            }
        }

        private static void HandleDrop()
        {
            var inv = World.Player.Inventory;
            if (inv.Items.Count == 0)
            {
                MessageLog.Add("You have nothing to drop.", ConsoleColor.Yellow);
                return;
            }

            MessageLog.Add("Drop which item? (letter, Esc to cancel)", ConsoleColor.White);
            Renderer.Draw();
            int idx = InputHandler.GetLetterIndex();
            if (idx < 0 || idx >= inv.Items.Count)
            {
                MessageLog.Add("Never mind.", ConsoleColor.Yellow);
                return;
            }

            ItemActions.Drop(idx);
        }

        private static void HandleEquip()
        {
            var inv = World.Player.Inventory;
            if (inv.Items.Count == 0)
            {
                MessageLog.Add("You have nothing to equip.", ConsoleColor.Yellow);
                return;
            }

            MessageLog.Add("Equip which item? (letter, Esc to cancel)", ConsoleColor.White);
            Renderer.Draw();
            int idx = InputHandler.GetLetterIndex();
            if (idx < 0 || idx >= inv.Items.Count)
            {
                MessageLog.Add("Never mind.", ConsoleColor.Yellow);
                return;
            }

            ItemActions.Equip(idx);
        }

        private static void HandleUnequip()
        {
            MessageLog.Add("Unequip which slot? (w)eapon, (a)rmor, (s)hield, Esc to cancel", ConsoleColor.White);
            Renderer.Draw();
            ConsoleKeyInfo key = Console.ReadKey(true);
            switch (key.Key)
            {
                case ConsoleKey.W: ItemActions.Unequip(ItemCategory.Weapon); break;
                case ConsoleKey.A: ItemActions.Unequip(ItemCategory.Armor); break;
                case ConsoleKey.S: ItemActions.Unequip(ItemCategory.Shield); break;
                default: MessageLog.Add("Never mind.", ConsoleColor.Yellow); break;
            }
        }

        private static void ShowInventoryScreen()
        {
            while (true)
            {
                Renderer.DrawInventory();
                int idx = InputHandler.GetLetterIndex();

                if (idx < 0)
                {
                    MessageLog.Add("Close inventory.", ConsoleColor.White);
                    return;
                }

                var inv = World.Player.Inventory;
                if (idx >= inv.Items.Count)
                    continue;

                Item item = inv.Items[idx];
                if (item.Category == ItemCategory.Potion)
                {
                    if (EnergySystem.CanAct(EnergySystem.QuaffCost))
                    {
                        ItemActions.Quaff(idx);
                        EnergySystem.Spend(EnergySystem.QuaffCost);
                        World.TurnCount++;
                        WorldReacts();
                        return;
                    }
                }
                else if (item.Category == ItemCategory.Scroll)
                {
                    if (EnergySystem.CanAct(EnergySystem.QuaffCost))
                    {
                        ItemActions.Read(idx);
                        EnergySystem.Spend(EnergySystem.QuaffCost);
                        World.TurnCount++;
                        WorldReacts();
                        return;
                    }
                }
                else if (item.Category == ItemCategory.Weapon ||
                         item.Category == ItemCategory.Armor ||
                         item.Category == ItemCategory.Shield)
                {
                    if (EnergySystem.CanAct(EnergySystem.PickupCost))
                    {
                        ItemActions.Equip(idx);
                        EnergySystem.Spend(EnergySystem.PickupCost);
                        World.TurnCount++;
                        WorldReacts();
                        return;
                    }
                }
                else
                {
                    MessageLog.Add("You can't use that.", ConsoleColor.Yellow);
                }
            }
        }

        private static bool IsMovementCommand(Command cmd)
        {
            return cmd == Command.MoveUp || cmd == Command.MoveDown ||
                   cmd == Command.MoveLeft || cmd == Command.MoveRight ||
                   cmd == Command.MoveUpLeft || cmd == Command.MoveUpRight ||
                   cmd == Command.MoveDownLeft || cmd == Command.MoveDownRight;
        }

        private static void GetMovementDelta(Command cmd, ref int dx, ref int dy)
        {
            switch (cmd)
            {
                case Command.MoveUp:       dy = -1; break;
                case Command.MoveDown:     dy = 1;  break;
                case Command.MoveLeft:     dx = -1; break;
                case Command.MoveRight:    dx = 1;  break;
                case Command.MoveUpLeft:   dx = -1; dy = -1; break;
                case Command.MoveUpRight:  dx = 1;  dy = -1; break;
                case Command.MoveDownLeft: dx = -1; dy = 1;  break;
                case Command.MoveDownRight:dx = 1;  dy = 1;  break;
            }
        }

        private static bool TryMoveOrAttack(int newX, int newY)
        {
            if (newX < 0 || newX >= GameConfig.MapWidth ||
                newY < 0 || newY >= GameConfig.MapHeight)
                return false;

            Monster target = World.TryGetMonsterAt(newX, newY);
            if (target != null)
            {
                CombatSystem.PlayerAttackMonster(target);
                return true;
            }

            if (!World.RogueMap.IsWalkable(newX, newY))
            {
                MessageLog.Add("You bump into a wall.", ConsoleColor.Yellow);
                return false;
            }

            World.PlayerX = newX;
            World.PlayerY = newY;

            var items = World.GetItemsAt(newX, newY);
            if (items != null && items.Count > 0)
                MessageLog.Add(string.Format("There is {0} here. (g to pick up)", items[0].Name), ConsoleColor.Cyan);

            World.IsOnStairsDown = (newX == World.StairsDownX && newY == World.StairsDownY);
            if (World.IsOnStairsDown)
                MessageLog.Add("You see stairs leading deeper.", ConsoleColor.Green);

            return true;
        }

        private static void WorldReacts()
        {
            for (int i = World.Monsters.Count - 1; i >= 0; i--)
            {
                Monster m = World.Monsters[i];
                if (!m.IsAlive)
                {
                    int roll = World.GameRng.Next(100);
                    if (roll < 40)
                    {
                        Item loot = ItemFactory.RandomItem(World.DungeonDepth, World.GameRng);
                        World.AddFloorItem(m.X, m.Y, loot);
                        MessageLog.Add(string.Format("{0} drops {1}.", m.Name, loot.Name), ConsoleColor.Cyan);
                    }
                    World.Monsters.RemoveAt(i);
                    continue;
                }

                if (m.Behavior != null)
                    m.Behavior.Act(m);
            }

            if (World.IsOnStairsDown)
            {
                GoDownStairs();
                return;
            }

            FovManager.ComputeFov();
        }

        private static void GoDownStairs()
        {
            World.DungeonDepth++;
            World.IsOnStairsDown = false;
            World.GenerateLevel();
            MessageLog.Add(string.Format("You descend to depth {0}.", World.DungeonDepth), ConsoleColor.Cyan);
        }

        private static void ShowHelp()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(" wizCrawl303 - Help");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("======================");
            Console.WriteLine(" Arrow keys / Numpad  - Move (8 directions)");
            Console.WriteLine(" 5 / .  / s  - Wait a turn");
            Console.WriteLine(" g     - Pick up item");
            Console.WriteLine(" d     - Drop item (prompts for letter)");
            Console.WriteLine(" i     - Inventory (select item to use/equip)");
            Console.WriteLine(" e     - Equip from inventory");
            Console.WriteLine(" u     - Unequip (w)eapon/(a)rmor/(s)hield");
            Console.WriteLine(" ?     - This help");
            Console.WriteLine(" q     - Quit");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
        }
    }
}
