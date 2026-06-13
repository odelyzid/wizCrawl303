using Xunit;
using WizCrawl303.Items;

namespace WizCrawl303.Tests
{
    public class ItemTests
    {
        [Fact]
        public void CreateWeapon_SetsCorrectProperties()
        {
            var item = ItemFactory.CreateWeapon(WeaponType.Sword, 2);
            Assert.Equal(ItemCategory.Weapon, item.Category);
            Assert.Equal((int)WeaponType.Sword, item.SubType);
            Assert.Equal(2, item.Plus);
            Assert.Equal('/', item.Symbol);
        }

        [Fact]
        public void CreateArmor_SetsCorrectDefenseBonus()
        {
            var item = ItemFactory.CreateArmor(ArmorType.Chain, 1);
            Assert.Equal(ItemCategory.Armor, item.Category);
            Assert.Equal((int)ArmorType.Chain, item.SubType);
            Assert.True(item.DefenseBonus > 0);
        }

        [Fact]
        public void CreateShield_SetsCorrectDefenseBonus()
        {
            var item = ItemFactory.CreateShield(ShieldType.Kite, 2);
            Assert.Equal(ItemCategory.Shield, item.Category);
            Assert.True(item.DefenseBonus > 0);
        }

        [Fact]
        public void CreatePotion_HasQuantity()
        {
            var item = ItemFactory.CreatePotion(PotionType.Healing, 3);
            Assert.Equal(ItemCategory.Potion, item.Category);
            Assert.Equal(3, item.Quantity);
            Assert.Equal('!', item.Symbol);
        }

        [Fact]
        public void CreateScroll_HasCorrectSymbol()
        {
            var item = ItemFactory.CreateScroll(ScrollType.Identify);
            Assert.Equal(ItemCategory.Scroll, item.Category);
            Assert.Equal('?', item.Symbol);
        }

        [Fact]
        public void CreateGold_HasQuantity()
        {
            var item = ItemFactory.CreateGold(42);
            Assert.Equal(ItemCategory.Gold, item.Category);
            Assert.Equal(42, item.Quantity);
            Assert.Equal('$', item.Symbol);
        }

        [Fact]
        public void WeaponPlus_ScalesAttackBonus()
        {
            var dagger0 = ItemFactory.CreateWeapon(WeaponType.Dagger, 0);
            var dagger3 = ItemFactory.CreateWeapon(WeaponType.Dagger, 3);

            Assert.True(dagger3.AttackBonus > dagger0.AttackBonus,
                "+3 weapon should have higher attack than +0");
        }

        [Fact]
        public void ArmorPlus_ScalesDefenseBonus()
        {
            var robe0 = ItemFactory.CreateArmor(ArmorType.Robe, 0);
            var plate3 = ItemFactory.CreateArmor(ArmorType.Plate, 3);

            Assert.True(plate3.DefenseBonus > robe0.DefenseBonus,
                "+3 plate should have higher defense than +0 robe");
        }

        [Fact]
        public void RandomItem_ReturnsValidItem()
        {
            var rng = new Rng(777);
            for (int depth = 1; depth <= 10; depth++)
            {
                for (int i = 0; i < 50; i++)
                {
                    var item = ItemFactory.RandomItem(depth, rng);
                    Assert.NotNull(item);
                    Assert.False(string.IsNullOrEmpty(item.Name));
                    Assert.True(item.Category >= ItemCategory.Weapon &&
                                item.Category <= ItemCategory.Food);
                }
            }
        }

        [Fact]
        public void Inventory_Add_RespectsCapacity()
        {
            var inv = new Inventory(3);
            for (int i = 0; i < 3; i++)
                Assert.True(inv.Add(ItemFactory.CreateFood()));

            Assert.True(inv.IsFull);
            Assert.False(inv.Add(ItemFactory.CreateFood()));
        }

        [Fact]
        public void Inventory_GoldAutoStacks()
        {
            var inv = new Inventory();
            inv.Add(ItemFactory.CreateGold(10));
            inv.Add(ItemFactory.CreateGold(20));

            Assert.Single(inv.Items);
            Assert.Equal(30, inv.Items[0].Quantity);
        }

        [Fact]
        public void Equipment_EquipUnequip_Cycle()
        {
            var eq = new Equipment();
            var sword = ItemFactory.CreateWeapon(WeaponType.Sword, 1);

            Item old = eq.Equip(sword);
            Assert.Null(old);
            Assert.Same(sword, eq.Weapon);

            Item removed = eq.UnequipSlot(ItemCategory.Weapon);
            Assert.Same(sword, removed);
            Assert.Null(eq.Weapon);
        }

        [Fact]
        public void Equipment_SwapReplacesAndReturnsOld()
        {
            var eq = new Equipment();
            var sword1 = ItemFactory.CreateWeapon(WeaponType.Sword, 1);
            var sword2 = ItemFactory.CreateWeapon(WeaponType.Axe, 2);

            eq.Equip(sword1);
            Item old = eq.Equip(sword2);

            Assert.Same(sword1, old);
            Assert.Same(sword2, eq.Weapon);
        }

        [Fact]
        public void Equipment_IsEquipped_DetectsEquippedItems()
        {
            var eq = new Equipment();
            var sword = ItemFactory.CreateWeapon(WeaponType.Sword, 0);
            var shield = ItemFactory.CreateShield(ShieldType.Buckler, 0);

            Assert.False(eq.IsEquipped(sword));
            eq.Equip(sword);
            Assert.True(eq.IsEquipped(sword));
            Assert.False(eq.IsEquipped(shield));
        }
    }
}
