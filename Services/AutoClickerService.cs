using System.Diagnostics;
namespace AutoClicker.Services;

public class AutoClickerService {
    
    private readonly IMouseService? _mouseService;
    private CancellationTokenSource? _cancelationTokenSource;

    public bool IsRunning => _cancelationTokenSource != null;

    public AutoClickerService(IMouseService mouseService) {
        _mouseService = mouseService;
    }

    public void Start(int intervalMs) {
        if (IsRunning) return;

        _cancelationTokenSource = new CancellationTokenSource();
        _ = RunAsync(intervalMs, _cancelationTokenSource.Token);

    }

    public void Stop() {
        _cancelationTokenSource?.Cancel();
        _cancelationTokenSource?.Dispose();
        _cancelationTokenSource = null;
    }

    public async Task RunAsync(int intervalMs, CancellationToken cancellationToken) {
        try {
            while (!cancellationToken.IsCancellationRequested) {
                _mouseService!.LeftClick();

                await Task.Delay(intervalMs, cancellationToken);
            }
        }
        catch (OperationCanceledException) {
            Console.WriteLine("Operação cancelada!");
        }
    }
}