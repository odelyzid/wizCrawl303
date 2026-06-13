using System;

namespace WizCrawl303.Actors
{
    public class Player : Actor
    {
        public Player()
        {
            Name = "You";
            Symbol = '@';
            Color = ConsoleColor.White;
            MaxHp = 20;
            Hp = 20;
            Attack = 4;
            Defense = 2;
        }
    }
}
