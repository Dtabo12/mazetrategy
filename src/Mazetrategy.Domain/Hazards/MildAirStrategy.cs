namespace Mazetrategy.Domain.Hazards;

/// <summary>Niveles 1-3. El aire apenas está contaminado: enseña las mecánicas sin ser trivial.</summary>
public sealed class MildAirStrategy : IHazardStrategy
{
    public string Name => "Aire Leve";
    public string Description => "El aire está apenas contaminado. Tienes algo de margen para explorar, pero no de sobra.";

    public int MaxHealth => 28;
    public int HealthCostPerMove => 1;
    public int HealthGainOnBreathe => 4;
    public TimeSpan BreatheDuration => TimeSpan.FromSeconds(5);
    public double OpacityReliefOnBreathe => 0.0;
    public double OpacityPerTick => 0.13;
    public TimeSpan LevelDuration => TimeSpan.FromSeconds(50);
}
