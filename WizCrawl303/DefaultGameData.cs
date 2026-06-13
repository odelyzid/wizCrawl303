using System;

namespace WizCrawl303
{
    public enum TileType
    {
        Floor,
        Wall,
        Door,
        StairsDown,
        StairsUp
    }

    public enum Command
    {
        None,
        MoveUp, MoveDown, MoveLeft, MoveRight,
        MoveUpLeft, MoveUpRight, MoveDownLeft, MoveDownRight,
        Wait,
        Pickup,
        Drop,
        Quaff,
        Read,
        Equip,
        Unequip,
        Inventory,
        Help,
        Quit
    }

    public static class DefaultGameData
    {
        public const string GameTitle = "wizCrawl303";
        public const int DefaultServerPort = 12170;

        public static char TileChar(TileType t)
        {
            switch (t)
            {
                case TileType.Wall: return '#';
                case TileType.Floor: return '.';
                case TileType.Door: return '+';
                case TileType.StairsDown: return '>';
                case TileType.StairsUp: return '<';
                default: return '?';
            }
        }

        public static ConsoleColor TileColor(TileType t)
        {
            switch (t)
            {
                case TileType.Wall: return ConsoleColor.Gray;
                case TileType.Floor: return ConsoleColor.DarkGray;
                case TileType.Door: return ConsoleColor.Yellow;
                case TileType.StairsDown: return ConsoleColor.Green;
                case TileType.StairsUp: return ConsoleColor.Cyan;
                default: return ConsoleColor.White;
            }
        }
    }
}
