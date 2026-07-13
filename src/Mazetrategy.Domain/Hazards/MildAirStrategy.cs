namespace Mazetrategy.Domain.Hazards;

/// <summary>Nivel 1. El aire apenas está contaminado: enseña las mecánicas sin castigar.</summary>
public sealed class MildAirStrategy : IHazardStrategy
{
    public string Name => "Aire Leve";
    public string Description => "El aire está apenas contaminado. Tienes margen para explorar y aprender a moverte.";

    public int MaxHealth => 30;
    public int HealthCostPerMove => 1;
    public int HealthGainOnBreathe => 6;
    public TimeSpan BreatheDuration => TimeSpan.FromSeconds(5);
    public double OpacityReliefOnBreathe => 0.0;
    public double OpacityPerTick => 0.13;
    public TimeSpan LevelDuration => TimeSpan.FromSeconds(60);
}
