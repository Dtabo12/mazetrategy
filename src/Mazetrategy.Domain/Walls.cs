namespace Mazetrategy.Domain;

[Flags]
public enum Walls
{
    None = 0,
    North = 1 << 0,
    South = 1 << 1,
    East = 1 << 2,
    West = 1 << 3,
    All = North | South | East | West
}
