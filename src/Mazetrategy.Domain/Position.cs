namespace Mazetrategy.Domain;

public readonly record struct Position(int Row, int Col)
{
    public Position Move(Direction direction) => direction switch
    {
        Direction.Up => this with { Row = Row - 1 },
        Direction.Down => this with { Row = Row + 1 },
        Direction.Left => this with { Col = Col - 1 },
        Direction.Right => this with { Col = Col + 1 },
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };

    public override string ToString() => $"({Row}, {Col})";
}
