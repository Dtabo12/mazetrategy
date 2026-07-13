namespace Mazetrategy.Domain.Hazards;

/// <summary>Nivel 2. El aire aprieta: la ceguera llega justo cuando se acaba el tiempo.</summary>
public sealed class ToxicAirStrategy : IHazardStrategy
{
    public string Name => "Aire Tóxico";
    public string Description => "El aire pesa más. La visión se apaga bastante antes de que se acabe el reloj.";

    public int MaxHealth => 38;
    public int HealthCostPerMove => 1;
    public int HealthGainOnBreathe => 5;
    public TimeSpan BreatheDuration => TimeSpan.FromSeconds(5);
    public double OpacityReliefOnBreathe => 0.02;
    public double OpacityPerTick => 0.17;
    public TimeSpan LevelDuration => TimeSpan.FromSeconds(75);
}
