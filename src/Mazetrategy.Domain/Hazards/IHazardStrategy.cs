namespace Mazetrategy.Domain.Hazards;

/// <summary>
/// Define cómo el aire contaminado afecta al jugador dentro de un nivel: cuánta vida
/// cuesta moverse, cuánto alivia respirar y qué tan rápido se pierde la visión.
/// Cada nivel usa una implementación distinta; <see cref="GameSession"/> (el Contexto)
/// solo conoce esta interfaz, nunca la estrategia concreta.
/// </summary>
public interface IHazardStrategy
{
    string Name { get; }
    string Description { get; }

    int MaxHealth { get; }
    int HealthCostPerMove { get; }
    int HealthGainOnBreathe { get; }
    TimeSpan BreatheDuration { get; }
    double OpacityReliefOnBreathe { get; }
    double OpacityPerTick { get; }
    TimeSpan LevelDuration { get; }
}
