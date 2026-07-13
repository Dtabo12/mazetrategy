namespace Mazetrategy.Domain;

/// <summary>
/// Catálogo de laberintos fijos, uno por opción y TRAMO de tamaño/dificultad
/// (1 = 8x8/básico, 2 = 10x10/medio, 3 = 12x12/difícil). Los layouts provienen de
/// mazes generados por mazegenerator.net (ver docs/maze_options/), verificados
/// como completamente conectados y con solución única antes de transcribirlos.
/// Un "tramo" no es lo mismo que un "nivel de juego": <see cref="Campaign"/> reparte
/// varios niveles sobre el mismo tramo (ej. 3 niveles básicos usan las 3 opciones
/// del tramo 1). Elegir qué opciones se juegan es responsabilidad de Campaign, no
/// de este catálogo: aquí solo vive la geometría.
/// </summary>
public static class MazeCatalog
{
    public static int OptionCount(int tier) => GetTier(tier).Count;

    public static Maze GetMaze(int tier, int optionIndex)
    {
        var options = GetTier(tier);

        if (optionIndex < 0 || optionIndex >= options.Count)
            throw new ArgumentOutOfRangeException(nameof(optionIndex), optionIndex, $"El tramo {tier} solo tiene {options.Count} opciones.");

        return options[optionIndex]();
    }

    private static IReadOnlyList<Func<Maze>> GetTier(int tier) => tier switch
    {
        1 => Tier1,
        2 => Tier2,
        3 => Tier3,
        _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Solo existen los tramos 1, 2 y 3.")
    };

    // Tramo 1 — 8x8, básico. docs/maze_options/first_level/option{1,2,3}.svg
    private static readonly IReadOnlyList<Func<Maze>> Tier1 = new Func<Maze>[]
    {
        BuildLevel1Option1,
        BuildLevel1Option2,
        BuildLevel1Option3,
    };

    // Tramo 2 — 10x10, medio. docs/maze_options/second_level/option{1,2,3}.svg
    private static readonly IReadOnlyList<Func<Maze>> Tier2 = new Func<Maze>[]
    {
        BuildLevel2Option1,
        BuildLevel2Option2,
        BuildLevel2Option3,
    };

    // Tramo 3 — 12x12, difícil. docs/maze_options/third_level/option{2,3}.svg
    // option1 (56 movimientos mínimos) se descartó: desbalanceada frente a sus
    // hermanas (22 y 26). Ver docs/plan.md, sección "Nota de diseño".
    private static readonly IReadOnlyList<Func<Maze>> Tier3 = new Func<Maze>[]
    {
        BuildLevel3Option1,
        BuildLevel3Option2,
    };

    private static Maze BuildLevel1Option1()
    {
        var start = new Position(0, 3);
        var exit = new Position(7, 4);

        var passages = new (Position From, Direction To)[]
        {
            (new Position(0, 0), Direction.Right), (new Position(0, 1), Direction.Down), (new Position(0, 2), Direction.Right), (new Position(0, 2), Direction.Down), (new Position(0, 4), Direction.Right), (new Position(0, 5), Direction.Down), (new Position(0, 6), Direction.Right), (new Position(0, 7), Direction.Down),
            (new Position(1, 0), Direction.Right), (new Position(1, 0), Direction.Down), (new Position(1, 2), Direction.Right), (new Position(1, 3), Direction.Right), (new Position(1, 4), Direction.Right), (new Position(1, 4), Direction.Down), (new Position(1, 5), Direction.Right), (new Position(1, 6), Direction.Right),
            (new Position(2, 0), Direction.Down), (new Position(2, 1), Direction.Right), (new Position(2, 1), Direction.Down), (new Position(2, 2), Direction.Right), (new Position(2, 4), Direction.Right), (new Position(2, 5), Direction.Right), (new Position(2, 6), Direction.Down), (new Position(2, 7), Direction.Down),
            (new Position(3, 0), Direction.Right), (new Position(3, 1), Direction.Right), (new Position(3, 2), Direction.Right), (new Position(3, 3), Direction.Right), (new Position(3, 3), Direction.Down), (new Position(3, 4), Direction.Right), (new Position(3, 4), Direction.Down), (new Position(3, 5), Direction.Right), (new Position(3, 6), Direction.Right),
            (new Position(4, 0), Direction.Right), (new Position(4, 0), Direction.Down), (new Position(4, 1), Direction.Right), (new Position(4, 2), Direction.Down), (new Position(4, 3), Direction.Down), (new Position(4, 4), Direction.Right), (new Position(4, 5), Direction.Down), (new Position(4, 6), Direction.Right), (new Position(4, 6), Direction.Down), (new Position(4, 7), Direction.Down),
            (new Position(5, 0), Direction.Right), (new Position(5, 1), Direction.Down), (new Position(5, 2), Direction.Down), (new Position(5, 3), Direction.Right), (new Position(5, 3), Direction.Down), (new Position(5, 5), Direction.Down), (new Position(5, 6), Direction.Down),
            (new Position(6, 0), Direction.Right), (new Position(6, 0), Direction.Down), (new Position(6, 2), Direction.Down), (new Position(6, 3), Direction.Right), (new Position(6, 4), Direction.Down), (new Position(6, 5), Direction.Down), (new Position(6, 6), Direction.Right), (new Position(6, 7), Direction.Down),
            (new Position(7, 0), Direction.Right), (new Position(7, 2), Direction.Right), (new Position(7, 3), Direction.Right), (new Position(7, 5), Direction.Right), (new Position(7, 6), Direction.Right),
        };

        return MazeBuilder.Build(8, start, exit, passages);
    }

    private static Maze BuildLevel1Option2()
    {
        var start = new Position(0, 3);
        var exit = new Position(7, 4);

        var passages = new (Position From, Direction To)[]
        {
            (new Position(0, 0), Direction.Right), (new Position(0, 0), Direction.Down), (new Position(0, 1), Direction.Right), (new Position(0, 3), Direction.Down), (new Position(0, 4), Direction.Right), (new Position(0, 4), Direction.Down), (new Position(0, 5), Direction.Right), (new Position(0, 6), Direction.Right), (new Position(0, 7), Direction.Down),
            (new Position(1, 0), Direction.Down), (new Position(1, 1), Direction.Right), (new Position(1, 1), Direction.Down), (new Position(1, 2), Direction.Down), (new Position(1, 3), Direction.Right), (new Position(1, 5), Direction.Down), (new Position(1, 6), Direction.Right), (new Position(1, 6), Direction.Down),
            (new Position(2, 0), Direction.Right), (new Position(2, 2), Direction.Right), (new Position(2, 2), Direction.Down), (new Position(2, 3), Direction.Down), (new Position(2, 4), Direction.Right), (new Position(2, 4), Direction.Down), (new Position(2, 5), Direction.Right), (new Position(2, 6), Direction.Right),
            (new Position(3, 0), Direction.Down), (new Position(3, 1), Direction.Right), (new Position(3, 1), Direction.Down), (new Position(3, 3), Direction.Down), (new Position(3, 4), Direction.Right), (new Position(3, 5), Direction.Down), (new Position(3, 6), Direction.Right), (new Position(3, 6), Direction.Down), (new Position(3, 7), Direction.Down),
            (new Position(4, 0), Direction.Down), (new Position(4, 1), Direction.Right), (new Position(4, 2), Direction.Down), (new Position(4, 3), Direction.Right), (new Position(4, 4), Direction.Right), (new Position(4, 4), Direction.Down), (new Position(4, 5), Direction.Right),
            (new Position(5, 0), Direction.Down), (new Position(5, 1), Direction.Right), (new Position(5, 1), Direction.Down), (new Position(5, 3), Direction.Down), (new Position(5, 4), Direction.Right), (new Position(5, 5), Direction.Down), (new Position(5, 6), Direction.Right), (new Position(5, 6), Direction.Down), (new Position(5, 7), Direction.Down),
            (new Position(6, 0), Direction.Right), (new Position(6, 2), Direction.Right), (new Position(6, 2), Direction.Down), (new Position(6, 3), Direction.Right), (new Position(6, 4), Direction.Right), (new Position(6, 7), Direction.Down),
            (new Position(7, 0), Direction.Right), (new Position(7, 1), Direction.Right), (new Position(7, 2), Direction.Right), (new Position(7, 3), Direction.Right), (new Position(7, 4), Direction.Right), (new Position(7, 5), Direction.Right), (new Position(7, 6), Direction.Right),
        };

        return MazeBuilder.Build(8, start, exit, passages);
    }

    private static Maze BuildLevel1Option3()
    {
        var start = new Position(0, 3);
        var exit = new Position(7, 4);

        var passages = new (Position From, Direction To)[]
        {
            (new Position(0, 0), Direction.Right), (new Position(0, 0), Direction.Down), (new Position(0, 1), Direction.Right), (new Position(0, 2), Direction.Down), (new Position(0, 3), Direction.Down), (new Position(0, 4), Direction.Right), (new Position(0, 4), Direction.Down), (new Position(0, 5), Direction.Right), (new Position(0, 6), Direction.Right), (new Position(0, 7), Direction.Down),
            (new Position(1, 0), Direction.Right), (new Position(1, 1), Direction.Down), (new Position(1, 2), Direction.Right), (new Position(1, 5), Direction.Right), (new Position(1, 5), Direction.Down), (new Position(1, 6), Direction.Down), (new Position(1, 7), Direction.Down),
            (new Position(2, 0), Direction.Right), (new Position(2, 0), Direction.Down), (new Position(2, 2), Direction.Right), (new Position(2, 3), Direction.Down), (new Position(2, 4), Direction.Right), (new Position(2, 4), Direction.Down), (new Position(2, 6), Direction.Down), (new Position(2, 7), Direction.Down),
            (new Position(3, 0), Direction.Right), (new Position(3, 1), Direction.Right), (new Position(3, 2), Direction.Down), (new Position(3, 3), Direction.Down), (new Position(3, 4), Direction.Down), (new Position(3, 5), Direction.Right), (new Position(3, 5), Direction.Down), (new Position(3, 6), Direction.Down), (new Position(3, 7), Direction.Down),
            (new Position(4, 0), Direction.Right), (new Position(4, 1), Direction.Right), (new Position(4, 1), Direction.Down), (new Position(4, 3), Direction.Down), (new Position(4, 4), Direction.Down), (new Position(4, 5), Direction.Down), (new Position(4, 6), Direction.Right), (new Position(4, 7), Direction.Down),
            (new Position(5, 0), Direction.Right), (new Position(5, 0), Direction.Down), (new Position(5, 1), Direction.Right), (new Position(5, 2), Direction.Right), (new Position(5, 3), Direction.Right), (new Position(5, 5), Direction.Right), (new Position(5, 6), Direction.Down),
            (new Position(6, 0), Direction.Right), (new Position(6, 1), Direction.Right), (new Position(6, 1), Direction.Down), (new Position(6, 2), Direction.Down), (new Position(6, 3), Direction.Right), (new Position(6, 3), Direction.Down), (new Position(6, 4), Direction.Right), (new Position(6, 5), Direction.Down), (new Position(6, 6), Direction.Right), (new Position(6, 7), Direction.Down),
            (new Position(7, 0), Direction.Right), (new Position(7, 2), Direction.Right), (new Position(7, 4), Direction.Right), (new Position(7, 6), Direction.Right),
        };

        return MazeBuilder.Build(8, start, exit, passages);
    }

    private static Maze BuildLevel2Option1()
    {
        var start = new Position(0, 4);
        var exit = new Position(9, 5);

        var passages = new (Position From, Direction To)[]
        {
            (new Position(0, 0), Direction.Right), (new Position(0, 0), Direction.Down), (new Position(0, 1), Direction.Down), (new Position(0, 2), Direction.Right), (new Position(0, 2), Direction.Down), (new Position(0, 3), Direction.Down), (new Position(0, 4), Direction.Right), (new Position(0, 5), Direction.Down), (new Position(0, 6), Direction.Right), (new Position(0, 6), Direction.Down), (new Position(0, 7), Direction.Right), (new Position(0, 8), Direction.Down), (new Position(0, 9), Direction.Down),
            (new Position(1, 0), Direction.Down), (new Position(1, 1), Direction.Down), (new Position(1, 2), Direction.Down), (new Position(1, 3), Direction.Right), (new Position(1, 4), Direction.Down), (new Position(1, 5), Direction.Right), (new Position(1, 7), Direction.Right), (new Position(1, 7), Direction.Down), (new Position(1, 9), Direction.Down),
            (new Position(2, 0), Direction.Down), (new Position(2, 1), Direction.Right), (new Position(2, 3), Direction.Right), (new Position(2, 5), Direction.Right), (new Position(2, 5), Direction.Down), (new Position(2, 6), Direction.Down), (new Position(2, 7), Direction.Down), (new Position(2, 8), Direction.Right), (new Position(2, 8), Direction.Down),
            (new Position(3, 0), Direction.Right), (new Position(3, 1), Direction.Down), (new Position(3, 2), Direction.Right), (new Position(3, 2), Direction.Down), (new Position(3, 3), Direction.Right), (new Position(3, 4), Direction.Right), (new Position(3, 6), Direction.Down), (new Position(3, 7), Direction.Down), (new Position(3, 8), Direction.Right), (new Position(3, 8), Direction.Down), (new Position(3, 9), Direction.Down),
            (new Position(4, 0), Direction.Right), (new Position(4, 1), Direction.Right), (new Position(4, 2), Direction.Right), (new Position(4, 4), Direction.Right), (new Position(4, 4), Direction.Down), (new Position(4, 5), Direction.Down), (new Position(4, 6), Direction.Down), (new Position(4, 7), Direction.Down), (new Position(4, 8), Direction.Down), (new Position(4, 9), Direction.Down),
            (new Position(5, 0), Direction.Right), (new Position(5, 0), Direction.Down), (new Position(5, 1), Direction.Right), (new Position(5, 2), Direction.Right), (new Position(5, 3), Direction.Right), (new Position(5, 5), Direction.Right), (new Position(5, 7), Direction.Right), (new Position(5, 9), Direction.Down),
            (new Position(6, 0), Direction.Right), (new Position(6, 0), Direction.Down), (new Position(6, 1), Direction.Right), (new Position(6, 2), Direction.Right), (new Position(6, 2), Direction.Down), (new Position(6, 3), Direction.Right), (new Position(6, 3), Direction.Down), (new Position(6, 4), Direction.Down), (new Position(6, 5), Direction.Right), (new Position(6, 5), Direction.Down), (new Position(6, 6), Direction.Right), (new Position(6, 8), Direction.Right), (new Position(6, 8), Direction.Down),
            (new Position(7, 0), Direction.Right), (new Position(7, 1), Direction.Down), (new Position(7, 3), Direction.Down), (new Position(7, 5), Direction.Right), (new Position(7, 6), Direction.Right), (new Position(7, 7), Direction.Right), (new Position(7, 8), Direction.Down), (new Position(7, 9), Direction.Down),
            (new Position(8, 0), Direction.Right), (new Position(8, 0), Direction.Down), (new Position(8, 2), Direction.Right), (new Position(8, 2), Direction.Down), (new Position(8, 4), Direction.Right), (new Position(8, 4), Direction.Down), (new Position(8, 5), Direction.Right), (new Position(8, 5), Direction.Down), (new Position(8, 6), Direction.Right), (new Position(8, 7), Direction.Right), (new Position(8, 9), Direction.Down),
            (new Position(9, 0), Direction.Right), (new Position(9, 2), Direction.Right), (new Position(9, 3), Direction.Right), (new Position(9, 5), Direction.Right), (new Position(9, 6), Direction.Right), (new Position(9, 7), Direction.Right), (new Position(9, 8), Direction.Right),
        };

        return MazeBuilder.Build(10, start, exit, passages);
    }

    private static Maze BuildLevel2Option2()
    {
        var start = new Position(0, 4);
        var exit = new Position(9, 5);

        var passages = new (Position From, Direction To)[]
        {
            (new Position(0, 0), Direction.Right), (new Position(0, 0), Direction.Down), (new Position(0, 1), Direction.Right), (new Position(0, 2), Direction.Right), (new Position(0, 4), Direction.Right), (new Position(0, 5), Direction.Down), (new Position(0, 6), Direction.Right), (new Position(0, 7), Direction.Down), (new Position(0, 8), Direction.Right), (new Position(0, 9), Direction.Down),
            (new Position(1, 0), Direction.Right), (new Position(1, 1), Direction.Right), (new Position(1, 1), Direction.Down), (new Position(1, 2), Direction.Down), (new Position(1, 3), Direction.Right), (new Position(1, 3), Direction.Down), (new Position(1, 5), Direction.Right), (new Position(1, 6), Direction.Down), (new Position(1, 7), Direction.Right), (new Position(1, 7), Direction.Down), (new Position(1, 8), Direction.Down), (new Position(1, 9), Direction.Down),
            (new Position(2, 0), Direction.Right), (new Position(2, 0), Direction.Down), (new Position(2, 2), Direction.Right), (new Position(2, 3), Direction.Down), (new Position(2, 4), Direction.Right), (new Position(2, 4), Direction.Down), (new Position(2, 6), Direction.Right), (new Position(2, 8), Direction.Down), (new Position(2, 9), Direction.Down),
            (new Position(3, 0), Direction.Right), (new Position(3, 1), Direction.Down), (new Position(3, 2), Direction.Right), (new Position(3, 4), Direction.Right), (new Position(3, 5), Direction.Right), (new Position(3, 5), Direction.Down), (new Position(3, 6), Direction.Right), (new Position(3, 8), Direction.Down), (new Position(3, 9), Direction.Down),
            (new Position(4, 0), Direction.Right), (new Position(4, 0), Direction.Down), (new Position(4, 2), Direction.Right), (new Position(4, 2), Direction.Down), (new Position(4, 3), Direction.Right), (new Position(4, 4), Direction.Right), (new Position(4, 6), Direction.Right), (new Position(4, 6), Direction.Down), (new Position(4, 7), Direction.Right), (new Position(4, 9), Direction.Down),
            (new Position(5, 0), Direction.Down), (new Position(5, 1), Direction.Down), (new Position(5, 2), Direction.Right), (new Position(5, 3), Direction.Right), (new Position(5, 4), Direction.Right), (new Position(5, 5), Direction.Right), (new Position(5, 6), Direction.Right), (new Position(5, 7), Direction.Down), (new Position(5, 8), Direction.Down), (new Position(5, 9), Direction.Down),
            (new Position(6, 0), Direction.Down), (new Position(6, 1), Direction.Right), (new Position(6, 2), Direction.Right), (new Position(6, 3), Direction.Right), (new Position(6, 3), Direction.Down), (new Position(6, 4), Direction.Down), (new Position(6, 5), Direction.Right), (new Position(6, 5), Direction.Down), (new Position(6, 6), Direction.Down), (new Position(6, 7), Direction.Right), (new Position(6, 7), Direction.Down), (new Position(6, 8), Direction.Right), (new Position(6, 9), Direction.Down),
            (new Position(7, 0), Direction.Down), (new Position(7, 1), Direction.Down), (new Position(7, 2), Direction.Right), (new Position(7, 2), Direction.Down), (new Position(7, 4), Direction.Right), (new Position(7, 5), Direction.Down), (new Position(7, 6), Direction.Right), (new Position(7, 8), Direction.Down), (new Position(7, 9), Direction.Down),
            (new Position(8, 0), Direction.Right), (new Position(8, 0), Direction.Down), (new Position(8, 1), Direction.Right), (new Position(8, 1), Direction.Down), (new Position(8, 3), Direction.Down), (new Position(8, 4), Direction.Right), (new Position(8, 4), Direction.Down), (new Position(8, 6), Direction.Right), (new Position(8, 7), Direction.Down), (new Position(8, 8), Direction.Right), (new Position(8, 9), Direction.Down),
            (new Position(9, 1), Direction.Right), (new Position(9, 2), Direction.Right), (new Position(9, 4), Direction.Right), (new Position(9, 5), Direction.Right), (new Position(9, 6), Direction.Right), (new Position(9, 8), Direction.Right),
        };

        return MazeBuilder.Build(10, start, exit, passages);
    }

    private static Maze BuildLevel2Option3()
    {
        var start = new Position(0, 4);
        var exit = new Position(9, 5);

        var passages = new (Position From, Direction To)[]
        {
            (new Position(0, 0), Direction.Right), (new Position(0, 0), Direction.Down), (new Position(0, 1), Direction.Right), (new Position(0, 2), Direction.Right), (new Position(0, 2), Direction.Down), (new Position(0, 4), Direction.Down), (new Position(0, 5), Direction.Right), (new Position(0, 5), Direction.Down), (new Position(0, 6), Direction.Right), (new Position(0, 7), Direction.Right), (new Position(0, 7), Direction.Down), (new Position(0, 8), Direction.Right),
            (new Position(1, 0), Direction.Down), (new Position(1, 1), Direction.Down), (new Position(1, 2), Direction.Right), (new Position(1, 3), Direction.Down), (new Position(1, 4), Direction.Down), (new Position(1, 5), Direction.Right), (new Position(1, 7), Direction.Down), (new Position(1, 8), Direction.Right), (new Position(1, 8), Direction.Down), (new Position(1, 9), Direction.Down),
            (new Position(2, 0), Direction.Right), (new Position(2, 1), Direction.Right), (new Position(2, 2), Direction.Down), (new Position(2, 3), Direction.Down), (new Position(2, 4), Direction.Right), (new Position(2, 5), Direction.Right), (new Position(2, 6), Direction.Down), (new Position(2, 7), Direction.Right), (new Position(2, 9), Direction.Down),
            (new Position(3, 0), Direction.Right), (new Position(3, 0), Direction.Down), (new Position(3, 1), Direction.Right), (new Position(3, 2), Direction.Down), (new Position(3, 3), Direction.Right), (new Position(3, 3), Direction.Down), (new Position(3, 4), Direction.Right), (new Position(3, 6), Direction.Right), (new Position(3, 7), Direction.Down), (new Position(3, 8), Direction.Right), (new Position(3, 9), Direction.Down),
            (new Position(4, 0), Direction.Down), (new Position(4, 1), Direction.Right), (new Position(4, 1), Direction.Down), (new Position(4, 3), Direction.Right), (new Position(4, 4), Direction.Right), (new Position(4, 4), Direction.Down), (new Position(4, 5), Direction.Right), (new Position(4, 5), Direction.Down), (new Position(4, 7), Direction.Right), (new Position(4, 8), Direction.Down), (new Position(4, 9), Direction.Down),
            (new Position(5, 0), Direction.Down), (new Position(5, 2), Direction.Right), (new Position(5, 2), Direction.Down), (new Position(5, 3), Direction.Down), (new Position(5, 4), Direction.Down), (new Position(5, 5), Direction.Right), (new Position(5, 6), Direction.Right), (new Position(5, 7), Direction.Right), (new Position(5, 9), Direction.Down),
            (new Position(6, 1), Direction.Right), (new Position(6, 1), Direction.Down), (new Position(6, 3), Direction.Right), (new Position(6, 4), Direction.Right), (new Position(6, 5), Direction.Down), (new Position(6, 6), Direction.Right), (new Position(6, 7), Direction.Right), (new Position(6, 7), Direction.Down), (new Position(6, 9), Direction.Down),
            (new Position(7, 0), Direction.Right), (new Position(7, 0), Direction.Down), (new Position(7, 2), Direction.Down), (new Position(7, 3), Direction.Right), (new Position(7, 3), Direction.Down), (new Position(7, 4), Direction.Down), (new Position(7, 5), Direction.Right), (new Position(7, 6), Direction.Down), (new Position(7, 7), Direction.Down), (new Position(7, 8), Direction.Right), (new Position(7, 8), Direction.Down),
            (new Position(8, 0), Direction.Down), (new Position(8, 1), Direction.Right), (new Position(8, 2), Direction.Down), (new Position(8, 3), Direction.Down), (new Position(8, 4), Direction.Right), (new Position(8, 5), Direction.Right), (new Position(8, 5), Direction.Down), (new Position(8, 6), Direction.Right), (new Position(8, 8), Direction.Right), (new Position(8, 9), Direction.Down),
            (new Position(9, 0), Direction.Right), (new Position(9, 1), Direction.Right), (new Position(9, 3), Direction.Right), (new Position(9, 5), Direction.Right), (new Position(9, 6), Direction.Right), (new Position(9, 7), Direction.Right), (new Position(9, 8), Direction.Right),
        };

        return MazeBuilder.Build(10, start, exit, passages);
    }

    // Fuente: docs/maze_options/third_level/option2.svg
    private static Maze BuildLevel3Option1()
    {
        var start = new Position(0, 5);
        var exit = new Position(11, 6);

        var passages = new (Position From, Direction To)[]
        {
            (new Position(0, 0), Direction.Right), (new Position(0, 1), Direction.Right), (new Position(0, 1), Direction.Down), (new Position(0, 2), Direction.Right), (new Position(0, 2), Direction.Down), (new Position(0, 3), Direction.Right), (new Position(0, 5), Direction.Right), (new Position(0, 6), Direction.Down), (new Position(0, 7), Direction.Right), (new Position(0, 8), Direction.Right), (new Position(0, 9), Direction.Right), (new Position(0, 10), Direction.Right), (new Position(0, 11), Direction.Down),
            (new Position(1, 0), Direction.Right), (new Position(1, 0), Direction.Down), (new Position(1, 2), Direction.Right), (new Position(1, 3), Direction.Right), (new Position(1, 4), Direction.Right), (new Position(1, 5), Direction.Down), (new Position(1, 6), Direction.Right), (new Position(1, 7), Direction.Right), (new Position(1, 8), Direction.Down), (new Position(1, 9), Direction.Right), (new Position(1, 9), Direction.Down), (new Position(1, 11), Direction.Down),
            (new Position(2, 0), Direction.Down), (new Position(2, 1), Direction.Down), (new Position(2, 2), Direction.Right), (new Position(2, 2), Direction.Down), (new Position(2, 3), Direction.Down), (new Position(2, 4), Direction.Right), (new Position(2, 4), Direction.Down), (new Position(2, 5), Direction.Right), (new Position(2, 7), Direction.Right), (new Position(2, 7), Direction.Down), (new Position(2, 9), Direction.Right), (new Position(2, 9), Direction.Down), (new Position(2, 10), Direction.Right),
            (new Position(3, 0), Direction.Down), (new Position(3, 1), Direction.Down), (new Position(3, 2), Direction.Down), (new Position(3, 4), Direction.Right), (new Position(3, 5), Direction.Right), (new Position(3, 6), Direction.Down), (new Position(3, 7), Direction.Right), (new Position(3, 8), Direction.Down), (new Position(3, 9), Direction.Right), (new Position(3, 10), Direction.Right), (new Position(3, 11), Direction.Down),
            (new Position(4, 0), Direction.Right), (new Position(4, 0), Direction.Down), (new Position(4, 1), Direction.Right), (new Position(4, 3), Direction.Right), (new Position(4, 3), Direction.Down), (new Position(4, 4), Direction.Down), (new Position(4, 5), Direction.Right), (new Position(4, 5), Direction.Down), (new Position(4, 6), Direction.Down), (new Position(4, 7), Direction.Right), (new Position(4, 7), Direction.Down), (new Position(4, 9), Direction.Right), (new Position(4, 9), Direction.Down), (new Position(4, 10), Direction.Down), (new Position(4, 11), Direction.Down),
            (new Position(5, 0), Direction.Right), (new Position(5, 2), Direction.Right), (new Position(5, 2), Direction.Down), (new Position(5, 5), Direction.Down), (new Position(5, 6), Direction.Down), (new Position(5, 7), Direction.Right), (new Position(5, 8), Direction.Down), (new Position(5, 9), Direction.Down), (new Position(5, 10), Direction.Down), (new Position(5, 11), Direction.Down),
            (new Position(6, 0), Direction.Right), (new Position(6, 0), Direction.Down), (new Position(6, 1), Direction.Right), (new Position(6, 1), Direction.Down), (new Position(6, 2), Direction.Right), (new Position(6, 3), Direction.Right), (new Position(6, 4), Direction.Down), (new Position(6, 5), Direction.Down), (new Position(6, 6), Direction.Right), (new Position(6, 8), Direction.Down), (new Position(6, 9), Direction.Down), (new Position(6, 10), Direction.Right),
            (new Position(7, 1), Direction.Right), (new Position(7, 2), Direction.Down), (new Position(7, 3), Direction.Down), (new Position(7, 4), Direction.Down), (new Position(7, 5), Direction.Right), (new Position(7, 5), Direction.Down), (new Position(7, 6), Direction.Right), (new Position(7, 7), Direction.Down), (new Position(7, 8), Direction.Down), (new Position(7, 9), Direction.Right), (new Position(7, 10), Direction.Down), (new Position(7, 11), Direction.Down),
            (new Position(8, 0), Direction.Right), (new Position(8, 0), Direction.Down), (new Position(8, 2), Direction.Down), (new Position(8, 3), Direction.Down), (new Position(8, 4), Direction.Right), (new Position(8, 5), Direction.Right), (new Position(8, 6), Direction.Down), (new Position(8, 8), Direction.Right), (new Position(8, 9), Direction.Right), (new Position(8, 9), Direction.Down), (new Position(8, 10), Direction.Right),
            (new Position(9, 0), Direction.Right), (new Position(9, 0), Direction.Down), (new Position(9, 1), Direction.Down), (new Position(9, 2), Direction.Right), (new Position(9, 4), Direction.Right), (new Position(9, 4), Direction.Down), (new Position(9, 5), Direction.Down), (new Position(9, 6), Direction.Down), (new Position(9, 7), Direction.Right), (new Position(9, 7), Direction.Down), (new Position(9, 8), Direction.Right), (new Position(9, 10), Direction.Right), (new Position(9, 11), Direction.Down),
            (new Position(10, 0), Direction.Down), (new Position(10, 1), Direction.Right), (new Position(10, 2), Direction.Right), (new Position(10, 3), Direction.Right), (new Position(10, 4), Direction.Down), (new Position(10, 5), Direction.Right), (new Position(10, 7), Direction.Down), (new Position(10, 8), Direction.Right), (new Position(10, 8), Direction.Down), (new Position(10, 9), Direction.Right), (new Position(10, 10), Direction.Down), (new Position(10, 11), Direction.Down),
            (new Position(11, 0), Direction.Right), (new Position(11, 1), Direction.Right), (new Position(11, 2), Direction.Right), (new Position(11, 4), Direction.Right), (new Position(11, 5), Direction.Right), (new Position(11, 6), Direction.Right), (new Position(11, 7), Direction.Right), (new Position(11, 8), Direction.Right), (new Position(11, 10), Direction.Right),
        };

        return MazeBuilder.Build(12, start, exit, passages);
    }

    // Fuente: docs/maze_options/third_level/option3.svg
    private static Maze BuildLevel3Option2()
    {
        var start = new Position(0, 5);
        var exit = new Position(11, 6);

        var passages = new (Position From, Direction To)[]
        {
            (new Position(0, 0), Direction.Right), (new Position(0, 0), Direction.Down), (new Position(0, 1), Direction.Right), (new Position(0, 2), Direction.Right), (new Position(0, 3), Direction.Right), (new Position(0, 3), Direction.Down), (new Position(0, 4), Direction.Down), (new Position(0, 5), Direction.Down), (new Position(0, 6), Direction.Right), (new Position(0, 7), Direction.Right), (new Position(0, 8), Direction.Right), (new Position(0, 9), Direction.Right), (new Position(0, 10), Direction.Right), (new Position(0, 11), Direction.Down),
            (new Position(1, 0), Direction.Down), (new Position(1, 1), Direction.Right), (new Position(1, 2), Direction.Right), (new Position(1, 4), Direction.Down), (new Position(1, 5), Direction.Right), (new Position(1, 6), Direction.Down), (new Position(1, 7), Direction.Right), (new Position(1, 7), Direction.Down), (new Position(1, 8), Direction.Right), (new Position(1, 9), Direction.Right), (new Position(1, 10), Direction.Down), (new Position(1, 11), Direction.Down),
            (new Position(2, 0), Direction.Right), (new Position(2, 0), Direction.Down), (new Position(2, 1), Direction.Down), (new Position(2, 2), Direction.Down), (new Position(2, 3), Direction.Right), (new Position(2, 3), Direction.Down), (new Position(2, 5), Direction.Down), (new Position(2, 6), Direction.Down), (new Position(2, 7), Direction.Right), (new Position(2, 8), Direction.Down), (new Position(2, 9), Direction.Right), (new Position(2, 10), Direction.Right),
            (new Position(3, 0), Direction.Down), (new Position(3, 1), Direction.Down), (new Position(3, 2), Direction.Down), (new Position(3, 3), Direction.Right), (new Position(3, 4), Direction.Right), (new Position(3, 5), Direction.Down), (new Position(3, 6), Direction.Right), (new Position(3, 7), Direction.Down), (new Position(3, 8), Direction.Right), (new Position(3, 9), Direction.Right), (new Position(3, 10), Direction.Down), (new Position(3, 11), Direction.Down),
            (new Position(4, 0), Direction.Down), (new Position(4, 1), Direction.Right), (new Position(4, 2), Direction.Down), (new Position(4, 3), Direction.Right), (new Position(4, 3), Direction.Down), (new Position(4, 5), Direction.Down), (new Position(4, 6), Direction.Right), (new Position(4, 6), Direction.Down), (new Position(4, 8), Direction.Right), (new Position(4, 8), Direction.Down), (new Position(4, 9), Direction.Down), (new Position(4, 10), Direction.Right), (new Position(4, 10), Direction.Down),
            (new Position(5, 0), Direction.Down), (new Position(5, 1), Direction.Right), (new Position(5, 1), Direction.Down), (new Position(5, 3), Direction.Right), (new Position(5, 4), Direction.Right), (new Position(5, 6), Direction.Right), (new Position(5, 7), Direction.Down), (new Position(5, 8), Direction.Down), (new Position(5, 10), Direction.Right), (new Position(5, 11), Direction.Down),
            (new Position(6, 0), Direction.Down), (new Position(6, 1), Direction.Down), (new Position(6, 2), Direction.Right), (new Position(6, 3), Direction.Right), (new Position(6, 4), Direction.Right), (new Position(6, 5), Direction.Down), (new Position(6, 6), Direction.Down), (new Position(6, 7), Direction.Down), (new Position(6, 8), Direction.Right), (new Position(6, 8), Direction.Down), (new Position(6, 9), Direction.Right), (new Position(6, 9), Direction.Down), (new Position(6, 11), Direction.Down),
            (new Position(7, 1), Direction.Right), (new Position(7, 2), Direction.Right), (new Position(7, 3), Direction.Right), (new Position(7, 3), Direction.Down), (new Position(7, 4), Direction.Right), (new Position(7, 5), Direction.Right), (new Position(7, 6), Direction.Down), (new Position(7, 7), Direction.Down), (new Position(7, 8), Direction.Down), (new Position(7, 9), Direction.Down), (new Position(7, 10), Direction.Right), (new Position(7, 10), Direction.Down),
            (new Position(8, 0), Direction.Right), (new Position(8, 0), Direction.Down), (new Position(8, 1), Direction.Down), (new Position(8, 2), Direction.Right), (new Position(8, 2), Direction.Down), (new Position(8, 4), Direction.Right), (new Position(8, 5), Direction.Right), (new Position(8, 7), Direction.Down), (new Position(8, 8), Direction.Down), (new Position(8, 9), Direction.Right), (new Position(8, 10), Direction.Right), (new Position(8, 11), Direction.Down),
            (new Position(9, 0), Direction.Down), (new Position(9, 1), Direction.Right), (new Position(9, 3), Direction.Right), (new Position(9, 3), Direction.Down), (new Position(9, 4), Direction.Right), (new Position(9, 5), Direction.Right), (new Position(9, 6), Direction.Right), (new Position(9, 8), Direction.Down), (new Position(9, 9), Direction.Down), (new Position(9, 10), Direction.Right), (new Position(9, 10), Direction.Down),
            (new Position(10, 0), Direction.Down), (new Position(10, 1), Direction.Right), (new Position(10, 1), Direction.Down), (new Position(10, 2), Direction.Right), (new Position(10, 2), Direction.Down), (new Position(10, 4), Direction.Right), (new Position(10, 4), Direction.Down), (new Position(10, 5), Direction.Right), (new Position(10, 5), Direction.Down), (new Position(10, 7), Direction.Right), (new Position(10, 7), Direction.Down), (new Position(10, 8), Direction.Down), (new Position(10, 9), Direction.Down), (new Position(10, 10), Direction.Down), (new Position(10, 11), Direction.Down),
            (new Position(11, 0), Direction.Right), (new Position(11, 2), Direction.Right), (new Position(11, 3), Direction.Right), (new Position(11, 5), Direction.Right), (new Position(11, 6), Direction.Right), (new Position(11, 8), Direction.Right), (new Position(11, 10), Direction.Right),
        };

        return MazeBuilder.Build(12, start, exit, passages);
    }
}
