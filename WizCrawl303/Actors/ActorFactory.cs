using System;
using System.Collections.Generic;

namespace WizCrawl303.Actors
{
    using Ai;

    public static class ActorFactory
    {
        public static Player CreatePlayer()
        {
            return new Player();
        }

        public static Monster CreateMonster(MonsterType type)
        {
            MonsterStats stats = MonsterData.GetStats(type);
            Monster monster = new Monster();
            monster.Type = type;
            monster.Name = stats.Name;
            monster.Symbol = stats.Symbol;
            monster.Color = ConsoleColor.Red;
            monster.MaxHp = stats.Hp;
            monster.Hp = stats.Hp;
            monster.Attack = stats.Attack;
            monster.Defense = stats.Defense;
            monster.XpValue = stats.Xp;
            monster.Behavior = MonsterAiFactory.Create(type);
            return monster;
        }

        public static MonsterType RandomMonsterForDepth(int depth, Rng rng)
        {
            List<MonsterType> eligible = new List<MonsterType>();
            foreach (MonsterType type in System.Enum.GetValues(typeof(MonsterType)))
            {
                MonsterStats stats = MonsterData.GetStats(type);
                if (depth >= stats.MinDepth && depth <= stats.MaxDepth)
                    eligible.Add(type);
            }

            if (eligible.Count == 0)
                return MonsterType.Rat;

            return eligible[rng.Next(eligible.Count)];
        }
    }
}
