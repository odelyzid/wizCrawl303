using System;
using WizCrawl303.Items;

namespace WizCrawl303.Actors
{
    public class Actor
    {
        public string Name { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Hp { get; set; }
        public int MaxHp { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int Level { get; set; }
        public int Xp { get; set; }
        public char Symbol { get; set; }
        public ConsoleColor Color { get; set; }

        public Inventory Inventory;
        public Equipment Equipment;

        public Actor()
        {
            Name = "";
            Level = 1;
            Symbol = '@';
            Color = ConsoleColor.White;
            Inventory = new Inventory();
            Equipment = new Equipment();
        }

        public int TotalAttack => Attack + Equipment.TotalAttackBonus;
        public int TotalDefense => Defense + Equipment.TotalDefenseBonus;

        public bool IsAlive => Hp > 0;
    }
}
