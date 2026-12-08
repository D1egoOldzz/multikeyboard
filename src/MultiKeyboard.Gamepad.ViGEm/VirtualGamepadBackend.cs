using MultiKeyboard.Core.Abstractions;
using MultiKeyboard.Core.Models;
using Nefarius.ViGEm.Client;
using Nefarius.ViGEm.Client.Targets;
using Nefarius.ViGEm.Client.Targets.Xbox360;
namespace MultiKeyboard.Gamepad.ViGEm;

public sealed class VirtualGamepadBackend : IVirtualGamepadBackend
{
    private ViGEmClient? _client;
    private IXbox360Controller? _pad;
    public bool IsAvailable => _client != null;
    public string Status { get; private set; } = "Ainda não verificado";
    public Task InitializeAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (_client != null) return Task.CompletedTask;
        try { _client = new ViGEmClient(); Status = "ViGEmBus conectado"; }
        catch (Exception e) { Status = $"ViGEm indisponível: {e.GetType().Name}: {e.Message}"; throw new InvalidOperationException(Status, e); }
        return Task.CompletedTask;
    }
    public async Task ConnectAsync(CancellationToken cancellationToken)
    {
        await InitializeAsync(cancellationToken);
        if (_pad != null) return;
        var pad = _client!.CreateXbox360Controller();
        pad.AutoSubmitReport = false;
        try { pad.Connect(); _pad = pad; }
        catch { (pad as IDisposable)?.Dispose(); throw; }
    }
    public Task UpdateAsync(GamepadState state, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var pad = _pad ?? throw new InvalidOperationException("Controle não conectado");
        pad.SetAxisValue(Xbox360Axis.LeftThumbX, state.LeftX);
        pad.SetAxisValue(Xbox360Axis.LeftThumbY, state.LeftY);
        pad.SetAxisValue(Xbox360Axis.RightThumbX, state.RightX);
        pad.SetAxisValue(Xbox360Axis.RightThumbY, state.RightY);
        pad.SetSliderValue(Xbox360Slider.LeftTrigger, state.LeftTrigger);
        pad.SetSliderValue(Xbox360Slider.RightTrigger, state.RightTrigger);
        foreach (var pair in Buttons) pad.SetButtonState(pair.Native, state.Buttons.HasFlag(pair.Core));
        pad.SubmitReport();
        return Task.CompletedTask;
    }
    private static readonly (GamepadButtons Core, Xbox360Button Native)[] Buttons =
    [ (GamepadButtons.A, Xbox360Button.A), (GamepadButtons.B, Xbox360Button.B),
      (GamepadButtons.X, Xbox360Button.X), (GamepadButtons.Y, Xbox360Button.Y),
      (GamepadButtons.Start, Xbox360Button.Start), (GamepadButtons.Back, Xbox360Button.Back),
      (GamepadButtons.LeftShoulder, Xbox360Button.LeftShoulder), (GamepadButtons.RightShoulder, Xbox360Button.RightShoulder) ];
    public Task NeutralizeAsync(CancellationToken cancellationToken) => _pad == null ? Task.CompletedTask : UpdateAsync(new(), cancellationToken);
    public Task DisconnectAsync(CancellationToken cancellationToken)
    {
        var pad = _pad;
        try { if (pad != null) { try { NeutralizeAsync(CancellationToken.None).GetAwaiter().GetResult(); } finally { pad.Disconnect(); } } }
        finally { _pad = null; (pad as IDisposable)?.Dispose(); }
        return Task.CompletedTask;
    }
    public async ValueTask DisposeAsync()
    {
        try { await DisconnectAsync(CancellationToken.None); }
        finally { _client?.Dispose(); _client = null; }
    }
}
