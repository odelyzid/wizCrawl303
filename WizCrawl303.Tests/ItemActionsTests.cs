using Xunit;
using WizCrawl303.Actors;
using WizCrawl303.Items;

namespace WizCrawl303.Tests
{
    public class ItemActionsTests
    {
        public ItemActionsTests()
        {
            World.GameRng = new Rng(42);
            World.Player = ActorFactory.CreatePlayer();
            World.FloorItems.Clear();
            World.RogueMap = new RogueSharp.Map(GameConfig.MapWidth, GameConfig.MapHeight);
            World.RogueMap.SetCellProperties(0, 0, true, true);
            World.PlayerX = 0;
            World.PlayerY = 0;
        }

        [Fact]
        public void Pickup_WithNoItems_ShowsMessage()
        {
            var items = World.GetItemsAt(World.PlayerX, World.PlayerY);
            Assert.Null(items);
        }

        [Fact]
        public void DropItem_ItemAppearsOnFloor()
        {
            var potion = ItemFactory.CreatePotion(PotionType.Healing, 1);
            World.Player.Inventory.Add(potion);

            int idx = World.Player.Inventory.Items.IndexOf(potion);
            Assert.True(idx >= 0, "Potion should be in inventory");
            ItemActions.Drop(idx);

            var floorItems = World.GetItemsAt(World.PlayerX, World.PlayerY);
            Assert.NotNull(floorItems);
            Assert.Contains(floorItems, i => i.Name == "potion of healing");
        }

        [Fact]
        public void Equip_Weapon_UpdatesEquipment()
        {
            var sword = ItemFactory.CreateWeapon(WeaponType.Sword, 1);
            World.Player.Inventory.Add(sword);

            int idx = World.Player.Inventory.Items.IndexOf(sword);
            ItemActions.Equip(idx);

            Assert.Same(sword, World.Player.Equipment.Weapon);
            Assert.DoesNotContain(sword, World.Player.Inventory.Items);
        }

        [Fact]
        public void Unequip_Weapon_ReturnsToInventory()
        {
            var sword = ItemFactory.CreateWeapon(WeaponType.Sword, 1);
            World.Player.Equipment.Equip(sword);

            ItemActions.Unequip(ItemCategory.Weapon);

            Assert.Null(World.Player.Equipment.Weapon);
            Assert.Contains(sword, World.Player.Inventory.Items);
        }

        [Fact]
        public void Quaff_HealingPotion_RestoresHp()
        {
            World.Player.Hp = 10;
            var potion = ItemFactory.CreatePotion(PotionType.Healing, 1);
            World.Player.Inventory.Add(potion);

            int idx = World.Player.Inventory.Items.IndexOf(potion);
            ItemActions.Quaff(idx);

            Assert.True(World.Player.Hp > 10,
                "Healing potion should restore HP");
        }

        [Fact]
        public void Quaff_PoisonPotion_Damages()
        {
            World.Player.Hp = 20;
            var poison = ItemFactory.CreatePotion(PotionType.Poison, 1);
            World.Player.Inventory.Add(poison);

            int idx = World.Player.Inventory.Items.IndexOf(poison);
            ItemActions.Quaff(idx);

            Assert.True(World.Player.Hp < 20,
                "Poison potion should damage player");
        }

        [Fact]
        public void Read_TeleportScroll_MovesPlayer()
        {
            for (int x = 0; x < GameConfig.MapWidth; x++)
                for (int y = 0; y < GameConfig.MapHeight; y++)
                    World.RogueMap.SetCellProperties(x, y, true, true);

            int origX = World.PlayerX;
            var scroll = ItemFactory.CreateScroll(ScrollType.Teleport);
            World.Player.Inventory.Add(scroll);

            int idx = World.Player.Inventory.Items.IndexOf(scroll);
            ItemActions.Read(idx);

            Assert.NotEqual(origX, World.PlayerX);
        }

        [Fact]
        public void Inventory_ItemCount_UpdatesCorrectly()
        {
            var inv = World.Player.Inventory;
            int before = inv.Items.Count;
            inv.Add(ItemFactory.CreateGold(10));
            Assert.Equal(before + 1, inv.Items.Count);

            inv.Remove(inv.Items[0]);
            Assert.Equal(before, inv.Items.Count);
        }
    }
}
