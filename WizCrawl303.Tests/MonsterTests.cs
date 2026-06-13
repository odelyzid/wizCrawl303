using System;
using Xunit;
using WizCrawl303.Actors;

namespace WizCrawl303.Tests
{
    public class MonsterTests
    {
        [Fact]
        public void RandomMonsterForDepth_ReturnsValidMonster()
        {
            var rng = new Rng(42);
            for (int depth = 1; depth <= 10; depth++)
            {
                MonsterType type = ActorFactory.RandomMonsterForDepth(depth, rng);
                Assert.True(type >= MonsterType.Rat && type <= MonsterType.Dragon);
            }
        }

        [Fact]
        public void CreateMonster_HasNonNullBehavior()
        {
            var rng = new Rng(123);
            for (int depth = 1; depth <= 5; depth++)
            {
                MonsterType type = ActorFactory.RandomMonsterForDepth(depth, rng);
                var monster = ActorFactory.CreateMonster(type);
                Assert.NotNull(monster);
                Assert.NotNull(monster.Behavior);
            }
        }

        [Fact]
        public void MonsterStats_ArePositive()
        {
            var rng = new Rng(456);
            for (int depth = 1; depth <= 10; depth++)
            {
                MonsterType type = ActorFactory.RandomMonsterForDepth(depth, rng);
                var monster = ActorFactory.CreateMonster(type);

                Assert.True(monster.MaxHp > 0);
                Assert.True(monster.Attack >= 0);
                Assert.True(monster.Defense >= 0);
                Assert.True(monster.XpValue > 0);
            }
        }

        [Fact]
        public void DeepMonsters_AreStrongerThanShallow()
        {
            var rat = ActorFactory.CreateMonster(MonsterType.Rat);
            var dragon = ActorFactory.CreateMonster(MonsterType.Dragon);

            Assert.True(dragon.MaxHp > rat.MaxHp);
            Assert.True(dragon.Attack > rat.Attack);
            Assert.True(dragon.XpValue > rat.XpValue);
        }

        [Fact]
        public void CreatePlayer_SetsCorrectDefaults()
        {
            var player = ActorFactory.CreatePlayer();
            Assert.Equal("You", player.Name);
            Assert.Equal('@', player.Symbol);
            Assert.Equal(ConsoleColor.White, player.Color);
            Assert.Equal(20, player.MaxHp);
            Assert.Equal(4, player.Attack);
            Assert.Equal(2, player.Defense);
            Assert.Equal(1, player.Level);
        }

        [Fact]
        public void CreateMonster_Rat_HasCorrectSymbolAndName()
        {
            var rat = ActorFactory.CreateMonster(MonsterType.Rat);
            Assert.Equal('r', rat.Symbol);
            Assert.Equal("rat", rat.Name);
        }
    }
}
