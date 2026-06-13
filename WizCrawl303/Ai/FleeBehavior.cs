using System;
using WizCrawl303.Actors;

namespace WizCrawl303.Ai
{
    public class FleeBehavior : IBehavior
    {
        public bool Act(Monster monster)
        {
            if (!monster.IsAlive)
                return false;

            int dx = monster.X - World.PlayerX;
            int dy = monster.Y - World.PlayerY;
            int dist = Math.Abs(dx) + Math.Abs(dy);

            if (dist > 5)
            {
                PursueAndAttackBehavior wander = new PursueAndAttackBehavior();
                return wander.Act(monster);
            }

            int stepX = Math.Sign(dx);
            int stepY = Math.Sign(dy);

            if (TryMove(monster, monster.X + stepX, monster.Y))
                return true;
            if (TryMove(monster, monster.X, monster.Y + stepY))
                return true;
            if (TryMove(monster, monster.X + stepX, monster.Y + stepY))
                return true;

            return true;
        }

        private bool TryMove(Monster monster, int x, int y)
        {
            if (x < 0 || x >= GameConfig.MapWidth || y < 0 || y >= GameConfig.MapHeight)
                return false;

            if (!World.RogueMap.IsWalkable(x, y))
                return false;

            if (World.TryGetMonsterAt(x, y) != null)
                return false;

            if (x == World.PlayerX && y == World.PlayerY)
                return false;

            monster.X = x;
            monster.Y = y;
            return true;
        }
    }
}
