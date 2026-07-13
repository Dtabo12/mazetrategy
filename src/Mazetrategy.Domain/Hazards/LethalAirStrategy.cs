namespace Mazetrategy.Domain.Hazards;

/// <summary>
/// Nivel 3. El aire es letal por la ceguera, no por el ahogo: te quedas sin ver mucho
/// antes de que se acabe el reloj, y respirar apenas alivia esa ceguera.
/// </summary>
public sealed class LethalAirStrategy : IHazardStrategy
{
    public string Name => "Aire Letal";
    public string Description => "Casi no se puede respirar sin perder la vista. La oscuridad llega antes que el tiempo.";

    public int MaxHealth => 44;
    public int HealthCostPerMove => 1;
    public int HealthGainOnBreathe => 4;
    public TimeSpan BreatheDuration => TimeSpan.FromSeconds(5);
    public double OpacityReliefOnBreathe => 0.03;
    public double OpacityPerTick => 0.25;
    public TimeSpan LevelDuration => TimeSpan.FromSeconds(90);
}
