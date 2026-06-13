namespace WizCrawl303
{
    public static class EnergySystem
    {
        public const int MoveCost = 100;
        public const int WaitCost = 100;
        public const int AttackCost = 150;
        public const int PickupCost = 50;
        public const int QuaffCost = 100;

        public static int PlayerEnergy = 0;
        public static int MaxEnergy = 100;

        public static void Reset()
        {
            PlayerEnergy = 0;
        }

        public static bool CanAct(int cost)
        {
            return PlayerEnergy >= cost;
        }

        public static void Spend(int cost)
        {
            PlayerEnergy -= cost;
        }

        public static void GainTurn()
        {
            PlayerEnergy += MaxEnergy;
        }
    }
}
