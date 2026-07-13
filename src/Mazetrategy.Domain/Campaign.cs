using Mazetrategy.Domain.Hazards;

namespace Mazetrategy.Domain;

/// <summary>
/// Encadena los 3 niveles de una partida: decide qué opción de laberinto se juega
/// en cada uno (sorteada una sola vez, al construirse — se mantiene fija durante
/// toda la sesión de navegador, incluso si el jugador huye y vuelve a "Comenzar"),
/// aplica el bono de vida al completar un nivel, y hace el intercambio en runtime
/// de <see cref="IHazardStrategy"/> al avanzar. Esto es lo que en la exposición se
/// muestra como "el patrón Strategy en acción": <see cref="GameSession"/> nunca
/// sabe qué estrategia recibe, solo la usa.
/// </summary>
public sealed class Campaign
{
    private const int LevelCount = 3;

    private static readonly IReadOnlyList<IHazardStrategy> Hazards = new IHazardStrategy[]
    {
        new MildAirStrategy(),
        new ToxicAirStrategy(),
        new LethalAirStrategy(),
    };

    private readonly int[] _mazeOptionIndex;
    private readonly int[] _entryHealth = new int[LevelCount];

    public int CurrentLevel { get; private set; } = 1;
    public GameSession Session { get; private set; } = null!;

    public bool IsCampaignComplete => CurrentLevel == LevelCount && Session.Status == GameStatus.Won;

    public Campaign(Random? random = null)
    {
        var rng = random ?? Random.Shared;

        _mazeOptionIndex = new int[LevelCount];
        for (var level = 1; level <= LevelCount; level++)
            _mazeOptionIndex[level - 1] = rng.Next(MazeCatalog.OptionCount(level));

        StartRun();
    }

    /// <summary>
    /// Empieza (o reinicia) la campaña desde el nivel 1, con vida llena.
    /// No vuelve a sortear los laberintos: esos ya quedaron fijos en el constructor.
    /// </summary>
    public void StartRun()
    {
        CurrentLevel = 1;
        Session = StartLevel(1, Hazards[0].MaxHealth);
    }

    /// <summary>Reintenta el nivel actual tras perder, con la vida que tenías al entrar a él.</summary>
    public void RetryLevel()
    {
        Session = StartLevel(CurrentLevel, _entryHealth[CurrentLevel - 1]);
    }

    /// <summary>
    /// Avanza al siguiente nivel tras ganar, aplicando el bono de vida (la mitad del
    /// máximo del nivel recién completado, sin exceder el máximo del nivel siguiente).
    /// Devuelve false si el nivel actual no se ganó o si ya no quedan niveles.
    /// </summary>
    public bool TryAdvance()
    {
        if (Session.Status != GameStatus.Won || CurrentLevel >= LevelCount) return false;

        var completedHazard = Hazards[CurrentLevel - 1];
        var bonus = completedHazard.MaxHealth / 2;

        CurrentLevel++;
        var nextHazard = Hazards[CurrentLevel - 1];
        var entryHealth = Math.Min(nextHazard.MaxHealth, Session.Health + bonus);

        Session = StartLevel(CurrentLevel, entryHealth);
        return true;
    }

    private GameSession StartLevel(int level, int entryHealth)
    {
        _entryHealth[level - 1] = entryHealth;
        var maze = MazeCatalog.GetMaze(level, _mazeOptionIndex[level - 1]);
        var hazard = Hazards[level - 1];
        return new GameSession(maze, hazard, entryHealth);
    }
}
