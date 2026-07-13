using Mazetrategy.Domain.Hazards;

namespace Mazetrategy.Domain;

/// <summary>
/// Encadena los niveles de una partida, agrupados en 3 tramos de dificultad
/// (básico/medio/difícil), cada uno con su propia <see cref="IHazardStrategy"/> y
/// su propio tamaño de laberinto (ver <see cref="MazeCatalog"/>). Dentro de un
/// tramo, cada nivel usa una opción de laberinto distinta — así se juegan todas
/// las variantes verificadas del catálogo en vez de sortear una y descartar el
/// resto. La opción concreta de cada nivel se decide una sola vez al construirse
/// (se mantiene fija durante toda la sesión de navegador, incluso si el jugador
/// huye y vuelve a "Comenzar"), aplica el bono de vida al completar un nivel, y
/// hace el intercambio en runtime de <see cref="IHazardStrategy"/> al avanzar de
/// tramo. Esto es lo que en la exposición se muestra como "el patrón Strategy en
/// acción": <see cref="GameSession"/> nunca sabe qué estrategia recibe, solo la usa.
/// </summary>
public sealed class Campaign
{
    private sealed record Tier(IHazardStrategy Hazard, int MazeCatalogTier, int LevelCount);

    // 3 niveles básicos (Aire Leve, 8x8) + 2 medios (Aire Tóxico, 10x10) + 1 difícil
    // (Aire Letal, 12x12) = 6 niveles en total, usando todas las opciones válidas
    // del catálogo salvo una de cada tramo medio/difícil (para dejar variedad entre
    // sesiones: cuáles 2 de 3, o cuál 1 de 2, se sortea por sesión más abajo).
    private static readonly Tier[] Tiers =
    {
        new(new MildAirStrategy(), MazeCatalogTier: 1, LevelCount: 3),
        new(new ToxicAirStrategy(), MazeCatalogTier: 2, LevelCount: 2),
        new(new LethalAirStrategy(), MazeCatalogTier: 3, LevelCount: 1),
    };

    private readonly IHazardStrategy[] _hazardByLevel;
    private readonly int[] _mazeCatalogTierByLevel;
    private readonly int[] _mazeOptionByLevel;
    private readonly int[] _entryHealth;

    public int LevelCount { get; }
    public int CurrentLevel { get; private set; } = 1;
    public GameSession Session { get; private set; } = null!;

    public bool IsCampaignComplete => CurrentLevel == LevelCount && Session.Status == GameStatus.Won;

    public Campaign(Random? random = null)
    {
        var rng = random ?? Random.Shared;

        var hazards = new List<IHazardStrategy>();
        var catalogTiers = new List<int>();
        var mazeOptions = new List<int>();

        foreach (var tier in Tiers)
        {
            var shuffledOptions = Enumerable.Range(0, MazeCatalog.OptionCount(tier.MazeCatalogTier))
                .OrderBy(_ => rng.Next())
                .Take(tier.LevelCount);

            foreach (var optionIndex in shuffledOptions)
            {
                hazards.Add(tier.Hazard);
                catalogTiers.Add(tier.MazeCatalogTier);
                mazeOptions.Add(optionIndex);
            }
        }

        _hazardByLevel = hazards.ToArray();
        _mazeCatalogTierByLevel = catalogTiers.ToArray();
        _mazeOptionByLevel = mazeOptions.ToArray();
        LevelCount = _hazardByLevel.Length;
        _entryHealth = new int[LevelCount];

        StartRun();
    }

    /// <summary>
    /// Empieza (o reinicia) la campaña desde el nivel 1, con vida llena.
    /// No vuelve a sortear los laberintos: esos ya quedaron fijos en el constructor.
    /// </summary>
    public void StartRun()
    {
        CurrentLevel = 1;
        Session = StartLevel(1, _hazardByLevel[0].MaxHealth);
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

        var completedHazard = _hazardByLevel[CurrentLevel - 1];
        var bonus = completedHazard.MaxHealth / 2;

        CurrentLevel++;
        var nextHazard = _hazardByLevel[CurrentLevel - 1];
        var entryHealth = Math.Min(nextHazard.MaxHealth, Session.Health + bonus);

        Session = StartLevel(CurrentLevel, entryHealth);
        return true;
    }

    private GameSession StartLevel(int level, int entryHealth)
    {
        _entryHealth[level - 1] = entryHealth;
        var maze = MazeCatalog.GetMaze(_mazeCatalogTierByLevel[level - 1], _mazeOptionByLevel[level - 1]);
        var hazard = _hazardByLevel[level - 1];
        return new GameSession(maze, hazard, entryHealth);
    }
}
