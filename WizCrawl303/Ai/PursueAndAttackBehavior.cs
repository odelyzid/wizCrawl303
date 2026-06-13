using System;
using WizCrawl303.Actors;
using WizCrawl303.Fov;
using WizCrawl303.Render;

namespace WizCrawl303.Ai
{
    public class PursueAndAttackBehavior : IBehavior
    {
        public bool Act(Monster monster)
        {
            if (!monster.IsAlive)
                return false;

            int dx = World.PlayerX - monster.X;
            int dy = World.PlayerY - monster.Y;
            int dist = Math.Abs(dx) + Math.Abs(dy);

            if (dist == 0)
                return false;

            if (dist == 1)
            {
                Combat.CombatSystem.MonsterAttackPlayer(monster);
                return true;
            }

            if (!FovManager.IsInFov(monster.X, monster.Y))
            {
                Wander(monster);
                return true;
            }

            if (FovManager.IsInFov(monster.X, monster.Y))
            {
                Pursue(monster, dx, dy);
                return true;
            }

            Wander(monster);
            return true;
        }

        private void Pursue(Monster monster, int dx, int dy)
        {
            int stepX = Math.Sign(dx);
            int stepY = Math.Sign(dy);

            if (TryMove(monster, monster.X + stepX, monster.Y))
                return;
            if (TryMove(monster, monster.X, monster.Y + stepY))
                return;
            if (TryMove(monster, monster.X + stepX, monster.Y + stepY))
                return;
        }

        private void Wander(Monster monster)
        {
            int dir = World.GameRng.Next(4);
            int nx = monster.X;
            int ny = monster.Y;

            switch (dir)
            {
                case 0: nx++; break;
                case 1: nx--; break;
                case 2: ny++; break;
                case 3: ny--; break;
            }

            TryMove(monster, nx, ny);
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
