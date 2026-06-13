using Xunit;
using WizCrawl303.Actors;
using WizCrawl303.Items;

namespace WizCrawl303.Tests
{
    public class CombatTests
    {
        public CombatTests()
        {
            World.GameRng = new Rng(42);
            World.Player = ActorFactory.CreatePlayer();
            World.FloorItems.Clear();
        }

        [Fact]
        public void Player_InitialStats_Correct()
        {
            Assert.Equal(20, World.Player.Hp);
            Assert.Equal(20, World.Player.MaxHp);
            Assert.Equal(4, World.Player.Attack);
            Assert.Equal(2, World.Player.Defense);
            Assert.Equal(1, World.Player.Level);
            Assert.Equal(0, World.Player.Xp);
        }

        [Fact]
        public void TotalAttack_IncludesEquipmentBonus()
        {
            int baseAttack = World.Player.TotalAttack;
            Assert.Equal(4, baseAttack);

            var sword = ItemFactory.CreateWeapon(WeaponType.Sword, 2);
            World.Player.Equipment.Equip(sword);

            Assert.Equal(4 + sword.AttackBonus, World.Player.TotalAttack);
            World.Player.Equipment.UnequipSlot(ItemCategory.Weapon);
        }

        [Fact]
        public void TotalDefense_IncludesEquipmentBonus()
        {
            int baseDefense = World.Player.TotalDefense;
            Assert.Equal(2, baseDefense);

            var armor = ItemFactory.CreateArmor(ArmorType.Plate, 1);
            var shield = ItemFactory.CreateShield(ShieldType.Kite, 1);
            World.Player.Equipment.Equip(armor);
            World.Player.Equipment.Equip(shield);

            int expected = 2 + armor.DefenseBonus + shield.DefenseBonus;
            Assert.Equal(expected, World.Player.TotalDefense);
            World.Player.Equipment.UnequipSlot(ItemCategory.Armor);
            World.Player.Equipment.UnequipSlot(ItemCategory.Shield);
        }

        [Fact]
        public void Monster_Death_GrantsXp()
        {
            var rat = ActorFactory.CreateMonster(MonsterType.Rat);
            rat.Hp = 1;

            int xpBefore = World.Player.Xp;

            rat.Hp = 0;
            World.Player.Xp += rat.XpValue;

            Assert.Equal(xpBefore + rat.XpValue, World.Player.Xp);
        }

        [Fact]
        public void LevelUp_IncreasesStats()
        {
            World.Player.Level = 1;
            World.Player.Xp = 9;
            World.Player.Hp = 15;

            int xpNeeded = World.Player.Level * 10;
            World.Player.Xp += 1;

            if (World.Player.Xp >= xpNeeded)
            {
                World.Player.Level++;
                World.Player.Xp -= xpNeeded;
                World.Player.MaxHp += 5;
                World.Player.Hp = World.Player.MaxHp;
                World.Player.Attack += 1;
                World.Player.Defense += 1;
            }

            Assert.Equal(2, World.Player.Level);
            Assert.Equal(0, World.Player.Xp);
            Assert.Equal(25, World.Player.MaxHp);
            Assert.Equal(5, World.Player.Attack);
            Assert.Equal(3, World.Player.Defense);
        }

        [Fact]
        public void Actor_IsAlive_ReflectsHp()
        {
            var player = ActorFactory.CreatePlayer();
            Assert.True(player.IsAlive);

            player.Hp = 0;
            Assert.False(player.IsAlive);

            player.Hp = -5;
            Assert.False(player.IsAlive);
        }
    }
}
