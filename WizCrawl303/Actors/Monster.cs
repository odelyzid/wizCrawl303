using System;

namespace WizCrawl303.Actors
{
    public enum MonsterType
    {
        Rat,
        Bat,
        Snake,
        Goblin,
        Orc,
        GiantBat,
        Hobgoblin,
        Gnoll,
        Zombie,
        Skeleton,
        Ogre,
        Troll,
        Wraith,
        Dragon
    }

    public class Monster : Actor
    {
        public MonsterType Type;
        public int XpValue;
        public Ai.IBehavior Behavior;

        public Monster()
        {
            Symbol = 'm';
            Color = ConsoleColor.Red;
        }
    }
}
