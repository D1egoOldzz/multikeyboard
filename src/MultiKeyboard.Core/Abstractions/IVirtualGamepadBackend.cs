using MultiKeyboard.Core.Models;

namespace MultiKeyboard.Core.Abstractions;

public interface IVirtualGamepadBackend : IAsyncDisposable
{
    bool IsAvailable { get; }
    string Status { get; }
    Task InitializeAsync(CancellationToken cancellationToken);
    Task ConnectAsync(CancellationToken cancellationToken);
    Task UpdateAsync(GamepadState state, CancellationToken cancellationToken);
    Task NeutralizeAsync(CancellationToken cancellationToken);
    Task DisconnectAsync(CancellationToken cancellationToken);
}
