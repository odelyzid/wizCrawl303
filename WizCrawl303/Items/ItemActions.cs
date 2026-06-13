using System;
using WizCrawl303.Actors;
using WizCrawl303.Render;

namespace WizCrawl303.Items
{
    public static class ItemActions
    {
        public static bool Pickup()
        {
            var items = World.GetItemsAt(World.PlayerX, World.PlayerY);
            if (items == null || items.Count == 0)
            {
                MessageLog.Add("Nothing to pick up here.", ConsoleColor.Yellow);
                return false;
            }

            int picked = 0;
            for (int i = items.Count - 1; i >= 0; i--)
            {
                Item item = items[i];
                if (World.Player.Inventory.Add(item))
                {
                    items.RemoveAt(i);
                    picked++;
                    MessageLog.Add(string.Format("You pick up {0}.", item.Name), ConsoleColor.White);
                }
                else
                {
                    MessageLog.Add("Your inventory is full!", ConsoleColor.Yellow);
                    break;
                }
            }

            if (items.Count == 0)
                World.FloorItems.Remove(World.PositionKey(World.PlayerX, World.PlayerY));

            return picked > 0;
        }

        public static void Drop(int inventoryIndex)
        {
            Item item = World.Player.Inventory.Get(inventoryIndex);
            if (item == null)
                return;

            if (World.Player.Equipment.IsEquipped(item))
            {
                MessageLog.Add("You cannot drop an equipped item. Unequip it first.", ConsoleColor.Yellow);
                return;
            }

            World.Player.Inventory.Remove(item);
            World.AddFloorItem(World.PlayerX, World.PlayerY, item);
            MessageLog.Add(string.Format("You drop {0}.", item.Name), ConsoleColor.White);
        }

        public static void Quaff(int inventoryIndex)
        {
            Item item = World.Player.Inventory.Get(inventoryIndex);
            if (item == null || item.Category != ItemCategory.Potion)
            {
                MessageLog.Add("That is not a potion.", ConsoleColor.Yellow);
                return;
            }

            PotionType type = (PotionType)item.SubType;
            switch (type)
            {
                case PotionType.Healing:
                    int heal = 10 + World.GameRng.Next(1, 6);
                    World.Player.Hp = Math.Min(World.Player.MaxHp, World.Player.Hp + heal);
                    MessageLog.Add(string.Format("You drink a potion of healing. (+{0} HP)", heal), ConsoleColor.Green);
                    break;
                case PotionType.Mana:
                    MessageLog.Add("You feel magical energy course through you.", ConsoleColor.Cyan);
                    break;
                case PotionType.Poison:
                    World.Player.Hp -= 5;
                    MessageLog.Add("You feel sick! (-5 HP)", ConsoleColor.Red);
                    break;
                case PotionType.Strength:
                    World.Player.Attack += 1;
                    MessageLog.Add("You feel stronger! (+1 ATK)", ConsoleColor.Magenta);
                    break;
                case PotionType.Speed:
                    MessageLog.Add("You feel speedy.", ConsoleColor.Cyan);
                    break;
            }

            Consume(inventoryIndex, item);
        }

        public static void Read(int inventoryIndex)
        {
            Item item = World.Player.Inventory.Get(inventoryIndex);
            if (item == null || item.Category != ItemCategory.Scroll)
            {
                MessageLog.Add("That is not a scroll.", ConsoleColor.Yellow);
                return;
            }

            ScrollType type = (ScrollType)item.SubType;
            switch (type)
            {
                case ScrollType.Identify:
                    MessageLog.Add("You identify your items mentally.", ConsoleColor.Cyan);
                    foreach (Item inv in World.Player.Inventory.Items)
                        inv.IsIdentified = true;
                    break;
                case ScrollType.Teleport:
                    TeleportPlayer();
                    break;
                case ScrollType.Mapping:
                    World.Fov.ComputeFov(World.PlayerX, World.PlayerY, 80, true);
                    MessageLog.Add("You see the entire level!", ConsoleColor.Cyan);
                    break;
                case ScrollType.Fireball:
                    DamageAdjacentMonsters(8);
                    MessageLog.Add("A fireball erupts around you!", ConsoleColor.Red);
                    break;
                case ScrollType.Confusion:
                    DamageAdjacentMonsters(3);
                    MessageLog.Add("A wave of confusion bursts forth!", ConsoleColor.Magenta);
                    break;
            }

            Consume(inventoryIndex, item);
        }

        public static bool Equip(int inventoryIndex)
        {
            Item item = World.Player.Inventory.Get(inventoryIndex);
            if (item == null)
                return false;

            if (item.Category != ItemCategory.Weapon &&
                item.Category != ItemCategory.Armor &&
                item.Category != ItemCategory.Shield)
            {
                MessageLog.Add("You cannot equip that.", ConsoleColor.Yellow);
                return false;
            }

            Item old = World.Player.Equipment.Equip(item);
            World.Player.Inventory.Remove(item);

            if (old != null)
                World.Player.Inventory.Add(old);

            int atk = World.Player.Equipment.TotalAttackBonus;
            int def = World.Player.Equipment.TotalDefenseBonus;
            MessageLog.Add(string.Format("You equip {0}. (ATK+{1} DEF+{2})", item.Name, atk, def), ConsoleColor.Cyan);
            return true;
        }

        public static bool Unequip(ItemCategory slot)
        {
            Item old = World.Player.Equipment.UnequipSlot(slot);
            if (old == null)
            {
                MessageLog.Add("Nothing to unequip there.", ConsoleColor.Yellow);
                return false;
            }

            if (World.Player.Inventory.Add(old))
                MessageLog.Add(string.Format("You unequip {0}.", old.Name), ConsoleColor.Cyan);
            else
            {
                World.AddFloorItem(World.PlayerX, World.PlayerY, old);
                MessageLog.Add(string.Format("You drop {0} (inventory full).", old.Name), ConsoleColor.Yellow);
            }

            return true;
        }

        private static void Consume(int index, Item item)
        {
            item.Quantity--;
            if (item.Quantity <= 0)
                World.Player.Inventory.Remove(item);
        }

        private static void TeleportPlayer()
        {
            for (int i = 0; i < 100; i++)
            {
                int nx = World.GameRng.Next(1, GameConfig.MapWidth - 1);
                int ny = World.GameRng.Next(1, GameConfig.MapHeight - 1);
                if (World.RogueMap.IsWalkable(nx, ny) && World.TryGetMonsterAt(nx, ny) == null)
                {
                    World.PlayerX = nx;
                    World.PlayerY = ny;
                    World.IsOnStairsDown = false;
                    MessageLog.Add("You teleport to a random location!", ConsoleColor.Cyan);
                    return;
                }
            }
            MessageLog.Add("The teleport fizzles.", ConsoleColor.Yellow);
        }

        private static void DamageAdjacentMonsters(int damage)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    Monster m = World.TryGetMonsterAt(World.PlayerX + dx, World.PlayerY + dy);
                    if (m != null && m.IsAlive)
                    {
                        m.Hp -= damage;
                        if (!m.IsAlive)
                            MessageLog.Add(string.Format("{0} is killed!", m.Name), ConsoleColor.Green);
                    }
                }
            }
        }
    }
}
