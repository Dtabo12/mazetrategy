namespace Mazetrategy.Domain.Hazards;

/// <summary>Niveles 4-5. El aire aprieta: poca vida de sobra y respirar cura poco.</summary>
public sealed class ToxicAirStrategy : IHazardStrategy
{
    public string Name => "Aire Tóxico";
    public string Description => "El aire pesa más. Respirar apenas alcanza para cubrir lo que gastas moviéndote.";

    public int MaxHealth => 32;
    public int HealthCostPerMove => 1;
    public int HealthGainOnBreathe => 3;
    public TimeSpan BreatheDuration => TimeSpan.FromSeconds(5);
    public double OpacityReliefOnBreathe => 0.01;
    public double OpacityPerTick => 0.17;
    public TimeSpan LevelDuration => TimeSpan.FromSeconds(55);
}
