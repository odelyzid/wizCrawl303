using System.Collections.Generic;

namespace WizCrawl303.Actors
{
    public struct MonsterStats
    {
        public string Name;
        public int Hp;
        public int Attack;
        public int Defense;
        public int Xp;
        public char Symbol;
        public int MinDepth;
        public int MaxDepth;
    }

    public static class MonsterData
    {
        private static Dictionary<MonsterType, MonsterStats> _stats;

        static MonsterData()
        {
            _stats = new Dictionary<MonsterType, MonsterStats>
            {
                { MonsterType.Rat,      new MonsterStats { Name = "rat",       Hp = 5,  Attack = 2,  Defense = 0, Xp = 1,  Symbol = 'r', MinDepth = 1, MaxDepth = 5 } },
                { MonsterType.Bat,      new MonsterStats { Name = "bat",       Hp = 4,  Attack = 2,  Defense = 0, Xp = 1,  Symbol = 'b', MinDepth = 1, MaxDepth = 4 } },
                { MonsterType.Snake,    new MonsterStats { Name = "snake",     Hp = 6,  Attack = 3,  Defense = 0, Xp = 2,  Symbol = 's', MinDepth = 1, MaxDepth = 6 } },
                { MonsterType.Goblin,   new MonsterStats { Name = "goblin",    Hp = 8,  Attack = 4,  Defense = 1, Xp = 3,  Symbol = 'g', MinDepth = 1, MaxDepth = 5 } },
                { MonsterType.Orc,      new MonsterStats { Name = "orc",       Hp = 12, Attack = 5,  Defense = 2, Xp = 5,  Symbol = 'o', MinDepth = 2, MaxDepth = 8 } },
                { MonsterType.GiantBat, new MonsterStats { Name = "giant bat", Hp = 10, Attack = 4,  Defense = 1, Xp = 4,  Symbol = 'B', MinDepth = 2, MaxDepth = 7 } },
                { MonsterType.Hobgoblin,new MonsterStats { Name = "hobgoblin", Hp = 14, Attack = 5,  Defense = 1, Xp = 6,  Symbol = 'h', MinDepth = 3, MaxDepth = 9 } },
                { MonsterType.Gnoll,    new MonsterStats { Name = "gnoll",     Hp = 16, Attack = 6,  Defense = 2, Xp = 8,  Symbol = 'n', MinDepth = 3, MaxDepth = 10 } },
                { MonsterType.Zombie,   new MonsterStats { Name = "zombie",    Hp = 20, Attack = 5,  Defense = 0, Xp = 7,  Symbol = 'Z', MinDepth = 4, MaxDepth = 12 } },
                { MonsterType.Skeleton, new MonsterStats { Name = "skeleton",  Hp = 15, Attack = 7,  Defense = 3, Xp = 9,  Symbol = 'S', MinDepth = 5, MaxDepth = 12 } },
                { MonsterType.Ogre,     new MonsterStats { Name = "ogre",      Hp = 25, Attack = 9,  Defense = 3, Xp = 12, Symbol = 'O', MinDepth = 5, MaxDepth = 15 } },
                { MonsterType.Troll,    new MonsterStats { Name = "troll",     Hp = 30, Attack = 10, Defense = 2, Xp = 15, Symbol = 'T', MinDepth = 7, MaxDepth = 20 } },
                { MonsterType.Wraith,   new MonsterStats { Name = "wraith",    Hp = 20, Attack = 8,  Defense = 4, Xp = 18, Symbol = 'W', MinDepth = 8, MaxDepth = 20 } },
                { MonsterType.Dragon,   new MonsterStats { Name = "dragon",    Hp = 50, Attack = 15, Defense = 8, Xp = 30, Symbol = 'D', MinDepth = 10, MaxDepth = 99 } },
            };
        }

        public static MonsterStats GetStats(MonsterType type)
        {
            MonsterStats stats;
            if (_stats.TryGetValue(type, out stats))
                return stats;
            return _stats[MonsterType.Rat];
        }

        public static MonsterStats GetStats(string name)
        {
            foreach (var kv in _stats)
            {
                if (kv.Value.Name == name)
                    return kv.Value;
            }
            return _stats[MonsterType.Rat];
        }
    }
}
