using System;

namespace WizCrawl303.Input
{
    public static class InputHandler
    {
        public static Command GetCommand()
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            return MapKey(key);
        }

        public static Command MapKey(ConsoleKeyInfo key)
        {
            switch (key.Key)
            {
                case ConsoleKey.NumPad7:
                case ConsoleKey.Home:    return Command.MoveUpLeft;
                case ConsoleKey.NumPad8:
                case ConsoleKey.UpArrow: return Command.MoveUp;
                case ConsoleKey.NumPad9:
                case ConsoleKey.PageUp:  return Command.MoveUpRight;
                case ConsoleKey.NumPad4:
                case ConsoleKey.LeftArrow:  return Command.MoveLeft;
                case ConsoleKey.NumPad6:
                case ConsoleKey.RightArrow: return Command.MoveRight;
                case ConsoleKey.NumPad1:
                case ConsoleKey.End:     return Command.MoveDownLeft;
                case ConsoleKey.NumPad2:
                case ConsoleKey.DownArrow:   return Command.MoveDown;
                case ConsoleKey.NumPad3:
                case ConsoleKey.PageDown:return Command.MoveDownRight;
                case ConsoleKey.NumPad5:
                case ConsoleKey.Clear:   return Command.Wait;
                case ConsoleKey.S:       return Command.Wait;
                case ConsoleKey.G:       return Command.Pickup;
                case ConsoleKey.D:       return Command.Drop;
                case ConsoleKey.R:       return Command.Read;
                case ConsoleKey.E:       return Command.Equip;
                case ConsoleKey.U:       return Command.Unequip;
                case ConsoleKey.I:       return Command.Inventory;
                case ConsoleKey.F1:
                case ConsoleKey.Oem2:    return Command.Help;
                case ConsoleKey.Escape:
                case ConsoleKey.Q:       return Command.Quit;
                default: return Command.None;
            }
        }

        public static int GetLetterIndex()
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Escape)
                return -1;

            if (key.Key >= ConsoleKey.A && key.Key <= ConsoleKey.Z)
                return key.Key - ConsoleKey.A;

            return -1;
        }
    }
}
