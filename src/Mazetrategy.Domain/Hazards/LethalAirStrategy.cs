namespace Mazetrategy.Domain.Hazards;

/// <summary>
/// Nivel 6. El aire es letal por la ceguera y por el tiempo: respirar cura poco y
/// casi no alivia la vista, así que cada segundo que gastas respirando pesa más
/// de lo que sana.
/// </summary>
public sealed class LethalAirStrategy : IHazardStrategy
{
    public string Name => "Aire Letal";
    public string Description => "Casi no se puede respirar sin perder la vista, y respirar cura muy poco. La oscuridad llega antes que el tiempo.";

    public int MaxHealth => 36;
    public int HealthCostPerMove => 1;
    public int HealthGainOnBreathe => 2;
    public TimeSpan BreatheDuration => TimeSpan.FromSeconds(5);
    public double OpacityReliefOnBreathe => 0.01;
    public double OpacityPerTick => 0.25;
    public TimeSpan LevelDuration => TimeSpan.FromSeconds(65);
}
