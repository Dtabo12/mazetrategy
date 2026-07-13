namespace Mazetrategy.Domain;

internal static class DirectionExtensions
{
    public static Walls ToWall(this Direction direction) => direction switch
    {
        Direction.Up => Walls.North,
        Direction.Down => Walls.South,
        Direction.Left => Walls.West,
        Direction.Right => Walls.East,
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };

    public static Direction Opposite(this Direction direction) => direction switch
    {
        Direction.Up => Direction.Down,
        Direction.Down => Direction.Up,
        Direction.Left => Direction.Right,
        Direction.Right => Direction.Left,
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };
}
