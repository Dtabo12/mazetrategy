using Mazetrategy.Domain.Hazards;

namespace Mazetrategy.Domain;

/// <summary>
/// El Contexto del patrón Strategy: coordina un intento de nivel delegando en
/// <see cref="IHazardStrategy"/> todas las reglas sobre cómo el aire contaminado
/// afecta al jugador. No conoce ninguna estrategia concreta, solo la interfaz —
/// por eso puede jugar el nivel 1, el 2 o el 3 sin cambiar una sola línea.
/// </summary>
public sealed class GameSession
{
    private static readonly TimeSpan OpacityTickInterval = TimeSpan.FromSeconds(5);

    private TimeSpan _opacityAccumulator = TimeSpan.Zero;

    public Maze Maze { get; }
    public IHazardStrategy Hazard { get; private set; }
    public Position Position { get; private set; }
    public int Health { get; private set; }
    public TimeSpan Elapsed { get; private set; } = TimeSpan.Zero;
    public double Opacity { get; private set; }
    public GameStatus Status { get; private set; } = GameStatus.Playing;
    public bool IsBreathing { get; private set; }
    public TimeSpan BreatheRemaining { get; private set; } = TimeSpan.Zero;

    public GameSession(Maze maze, IHazardStrategy hazard, int startingHealth)
    {
        ArgumentNullException.ThrowIfNull(maze);
        ArgumentNullException.ThrowIfNull(hazard);

        if (startingHealth <= 0 || startingHealth > hazard.MaxHealth)
            throw new ArgumentOutOfRangeException(nameof(startingHealth), startingHealth,
                $"La vida de entrada debe estar entre 1 y {hazard.MaxHealth}.");

        Maze = maze;
        Hazard = hazard;
        Position = maze.Start;
        Health = startingHealth;
    }

    public void Move(Direction direction)
    {
        if (Status != GameStatus.Playing || IsBreathing) return;
        if (!Maze.CanMove(Position, direction)) return;

        Position = Maze.Move(Position, direction);
        Health = Math.Max(0, Health - Hazard.HealthCostPerMove);

        if (Position == Maze.Exit)
            Status = GameStatus.Won;
        else if (Health <= 0)
            Status = GameStatus.Lost;
    }

    public void Breathe()
    {
        if (Status != GameStatus.Playing || IsBreathing) return;

        Health = Math.Min(Hazard.MaxHealth, Health + Hazard.HealthGainOnBreathe);
        Opacity = Math.Max(0.0, Opacity - Hazard.OpacityReliefOnBreathe);
        IsBreathing = true;
        BreatheRemaining = Hazard.BreatheDuration;
    }

    public void Tick(TimeSpan delta)
    {
        if (Status != GameStatus.Playing) return;

        Elapsed += delta;

        if (IsBreathing)
        {
            BreatheRemaining -= delta;
            if (BreatheRemaining <= TimeSpan.Zero)
            {
                BreatheRemaining = TimeSpan.Zero;
                IsBreathing = false;
            }
        }

        _opacityAccumulator += delta;
        while (_opacityAccumulator >= OpacityTickInterval)
        {
            _opacityAccumulator -= OpacityTickInterval;
            Opacity = Math.Min(1.0, Opacity + Hazard.OpacityPerTick);
        }

        if (Status == GameStatus.Playing && Elapsed >= Hazard.LevelDuration)
            Status = GameStatus.Lost;
    }

    /// <summary>
    /// Intercambia la estrategia activa EN CALIENTE, sin tocar la posición ni el
    /// laberinto: es el punto donde el patrón Strategy se ve funcionando en vivo.
    /// La vida se recorta si excede el máximo de la nueva estrategia, y la ceguera
    /// se reinicia — así cada estrategia se puede observar desde cero, en vez de
    /// arrastrar la opacidad acumulada de la anterior.
    /// </summary>
    public void SetHazard(IHazardStrategy hazard)
    {
        ArgumentNullException.ThrowIfNull(hazard);

        Hazard = hazard;
        Health = Math.Min(Health, hazard.MaxHealth);
        Opacity = 0.0;
        _opacityAccumulator = TimeSpan.Zero;
    }

    public void Pause()
    {
        if (Status == GameStatus.Playing) Status = GameStatus.Paused;
    }

    public void Resume()
    {
        if (Status == GameStatus.Paused) Status = GameStatus.Playing;
    }
}
