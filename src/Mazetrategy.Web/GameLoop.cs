using Mazetrategy.Domain;

namespace Mazetrategy.Web;

/// <summary>
/// Impulsa el reloj real del juego: llama a <see cref="GameSession.Tick"/> a un ritmo
/// fijo mientras está activo. Vive en la capa Web porque es el único punto que toca
/// un reloj de pared; el dominio solo recibe TimeSpan delta, nunca DateTime.Now.
/// </summary>
public sealed class GameLoop : IAsyncDisposable
{
    private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(100);

    private readonly Func<Campaign?> _getCampaign;
    private readonly Func<Task> _onTick;
    private readonly PeriodicTimer _timer = new(Interval);
    private readonly CancellationTokenSource _cts = new();
    private readonly Task _loopTask;

    public GameLoop(Func<Campaign?> getCampaign, Func<Task> onTick)
    {
        _getCampaign = getCampaign;
        _onTick = onTick;
        _loopTask = RunAsync();
    }

    private async Task RunAsync()
    {
        try
        {
            while (await _timer.WaitForNextTickAsync(_cts.Token))
            {
                _getCampaign()?.Session.Tick(Interval);
                await _onTick();
            }
        }
        catch (OperationCanceledException)
        {
            // Esperado al detener el loop.
        }
    }

    public async ValueTask DisposeAsync()
    {
        _cts.Cancel();
        _timer.Dispose();
        try
        {
            await _loopTask;
        }
        catch (OperationCanceledException)
        {
        }

        _cts.Dispose();
    }
}
