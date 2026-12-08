using MultiKeyboard.Core.Models;

namespace MultiKeyboard.Core.Abstractions;

public interface IKeyboardCaptureBackend : IAsyncDisposable
{
    bool IsAvailable { get; }
    Task InitializeAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<KeyboardDevice>> EnumerateDevicesAsync(CancellationToken cancellationToken);
    Task StartCaptureAsync(string deviceId, CancellationToken cancellationToken);
    Task StopCaptureAsync(string deviceId, CancellationToken cancellationToken);
    Task StopAllAsync(CancellationToken cancellationToken);
    event EventHandler<KeyboardInputEvent>? InputReceived;
}
