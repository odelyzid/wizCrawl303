using System;
using WizCrawl303.Actors;
using WizCrawl303.Render;

namespace WizCrawl303.Combat
{
    public static class CombatSystem
    {
        public static bool PlayerAttackMonster(Monster monster)
        {
            int roll = World.GameRng.Next(1, 21);
            int attackRoll = roll + World.Player.TotalAttack;
            int defense = 10 + monster.Defense;

            if (attackRoll >= defense)
            {
                int damage = Math.Max(1, World.GameRng.Next(1, 5) + (World.Player.TotalAttack / 2));
                monster.Hp -= damage;
                MessageLog.Add(string.Format("You hit {0} for {1} damage.", monster.Name, damage), ConsoleColor.White);

                if (!monster.IsAlive)
                {
                    MessageLog.Add(string.Format("You kill {0}!", monster.Name), ConsoleColor.Green);
                    World.Player.Xp += monster.XpValue;
                    CheckLevelUp();
                    return true;
                }
                return true;
            }
            else
            {
                MessageLog.Add(string.Format("You miss {0}.", monster.Name), ConsoleColor.Yellow);
                return false;
            }
        }

        public static bool MonsterAttackPlayer(Monster monster)
        {
            int roll = World.GameRng.Next(1, 21);
            int attackRoll = roll + monster.Attack;
            int defense = 10 + World.Player.TotalDefense;

            if (attackRoll >= defense)
            {
                int damage = Math.Max(1, World.GameRng.Next(1, 4) + (monster.Attack / 2));
                World.Player.Hp -= damage;
                MessageLog.Add(string.Format("{0} hits you for {1} damage!", monster.Name, damage), ConsoleColor.Red);

                if (!World.Player.IsAlive)
                {
                    MessageLog.Add("You have died!", ConsoleColor.DarkRed);
                    World.GameOver = true;
                }
                return true;
            }
            else
            {
                MessageLog.Add(string.Format("{0} misses you.", monster.Name), ConsoleColor.Yellow);
                return false;
            }
        }

        private static void CheckLevelUp()
        {
            int xpNeeded = World.Player.Level * 10;
            if (World.Player.Xp >= xpNeeded)
            {
                World.Player.Level++;
                World.Player.Xp -= xpNeeded;
                World.Player.MaxHp += 5;
                World.Player.Hp = World.Player.MaxHp;
                World.Player.Attack += 1;
                World.Player.Defense += 1;
                MessageLog.Add(string.Format("You reach level {0}!", World.Player.Level), ConsoleColor.Magenta);
            }
        }
    }
}
