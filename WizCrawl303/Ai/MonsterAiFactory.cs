namespace WizCrawl303.Ai
{
    using Actors;

    public static class MonsterAiFactory
    {
        public static IBehavior Create(MonsterType type)
        {
            switch (type)
            {
                case MonsterType.Rat:
                case MonsterType.Bat:
                case MonsterType.Snake:
                case MonsterType.Goblin:
                case MonsterType.Orc:
                case MonsterType.Hobgoblin:
                case MonsterType.Gnoll:
                case MonsterType.Zombie:
                case MonsterType.Skeleton:
                case MonsterType.Ogre:
                case MonsterType.Troll:
                case MonsterType.Dragon:
                    return new PursueAndAttackBehavior();

                case MonsterType.GiantBat:
                case MonsterType.Wraith:
                    return new FleeBehavior();

                default:
                    return new PursueAndAttackBehavior();
            }
        }
    }
}
