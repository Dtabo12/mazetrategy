namespace Mazetrategy.Domain;

public sealed class Maze
{
    private readonly Walls[,] _cells;

    public int Rows { get; }
    public int Columns { get; }
    public Position Start { get; }
    public Position Exit { get; }

    public Maze(Walls[,] cells, Position start, Position exit)
    {
        Rows = cells.GetLength(0);
        Columns = cells.GetLength(1);

        if (Rows == 0 || Columns == 0)
            throw new ArgumentException("El laberinto no puede tener dimensiones vacías.", nameof(cells));

        _cells = cells;
        Start = start;
        Exit = exit;

        if (!IsInside(start))
            throw new ArgumentOutOfRangeException(nameof(start), start, "La posición de inicio está fuera del laberinto.");

        if (!IsInside(exit))
            throw new ArgumentOutOfRangeException(nameof(exit), exit, "La posición de salida está fuera del laberinto.");
    }

    public Walls WallsAt(Position position) => _cells[position.Row, position.Col];

    public bool IsInside(Position position) =>
        position.Row >= 0 && position.Row < Rows && position.Col >= 0 && position.Col < Columns;

    public bool CanMove(Position from, Direction direction)
    {
        if (!IsInside(from)) return false;
        if (_cells[from.Row, from.Col].HasFlag(direction.ToWall())) return false;

        return IsInside(from.Move(direction));
    }

    public Position Move(Position from, Direction direction)
    {
        if (!CanMove(from, direction))
            throw new InvalidOperationException($"No es posible moverse hacia {direction} desde {from}.");

        return from.Move(direction);
    }
}
