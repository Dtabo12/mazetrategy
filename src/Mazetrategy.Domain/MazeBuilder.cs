namespace Mazetrategy.Domain;

/// <summary>
/// Construye un <see cref="Maze"/> a partir de la lista de pasajes abiertos entre celdas,
/// en vez de tener que declarar las 25 celdas con sus paredes a mano.
/// </summary>
internal static class MazeBuilder
{
    public static Maze Build(int size, Position start, Position exit, IEnumerable<(Position From, Direction To)> openPassages)
    {
        var cells = new Walls[size, size];
        for (var row = 0; row < size; row++)
            for (var col = 0; col < size; col++)
                cells[row, col] = Walls.All;

        bool IsInside(Position p) => p.Row >= 0 && p.Row < size && p.Col >= 0 && p.Col < size;

        foreach (var (from, direction) in openPassages)
        {
            var to = from.Move(direction);

            if (!IsInside(from) || !IsInside(to))
                throw new ArgumentOutOfRangeException(nameof(openPassages), $"El pasaje {from} -> {direction} sale del laberinto.");

            cells[from.Row, from.Col] &= ~direction.ToWall();
            cells[to.Row, to.Col] &= ~direction.Opposite().ToWall();
        }

        return new Maze(cells, start, exit);
    }
}
