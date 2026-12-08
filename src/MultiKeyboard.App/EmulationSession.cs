using System.Threading.Channels;
using System.IO;
using MultiKeyboard.Core.Mapping;
using MultiKeyboard.Core.Models;
using MultiKeyboard.Gamepad.ViGEm;

namespace MultiKeyboard.App;
internal sealed class EmulationSession : IAsyncDisposable
{
    private readonly Channel<KeyboardInputEvent> _events = Channel.CreateBounded<KeyboardInputEvent>(256);
    private readonly List<VirtualGamepadBackend> _pads = [];
    private readonly List<MappingEngine> _engines = [];
    private Task? _worker;
    public event Action<Exception>? Faulted;
    public event Action<int, GamepadState>? Reported;
    public async Task StartAsync(IEnumerable<MappingProfile> profiles)
    {
        try
        {
            foreach (var profile in profiles)
            {
                var pad = new VirtualGamepadBackend();
                _pads.Add(pad);
                await pad.ConnectAsync(CancellationToken.None);
                _engines.Add(new(profile));
            }
            _worker = Task.Run(async () =>
            {
                try
                {
                    await foreach (var input in _events.Reader.ReadAllAsync())
                        for (int i = 0; i < _pads.Count; i++)
                        {
                            var state = _engines[i].Apply(input);
                            await _pads[i].UpdateAsync(state, CancellationToken.None);
                            Reported?.Invoke(i, state);
                        }
                }
                catch (Exception e) { Faulted?.Invoke(e); }
                finally
                {
                    foreach (var pad in _pads)
                        try { await pad.NeutralizeAsync(CancellationToken.None); } catch { /* Disconnection follows during stop. */ }
                }
            });
        }
        catch { await DisposeAsync(); throw; }
    }
    public void Enqueue(KeyboardInputEvent input)
    {
        if (!_events.Writer.TryWrite(input)) throw new IOException("Fila de entrada cheia; sessão interrompida para evitar teclas presas.");
    }
    public async ValueTask DisposeAsync()
    {
        _events.Writer.TryComplete();
        if (_worker != null) await _worker;
        foreach (var pad in _pads)
            try { await pad.DisposeAsync(); } catch (Exception e) { Faulted?.Invoke(e); }
        _pads.Clear(); _engines.Clear();
    }
}
