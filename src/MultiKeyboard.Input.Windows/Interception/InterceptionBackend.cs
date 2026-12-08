using System.Text;
using MultiKeyboard.Core.Abstractions;
using MultiKeyboard.Core.Models;
namespace MultiKeyboard.Input.Windows.Interception;

public sealed class InterceptionBackend : IKeyboardCaptureBackend
{
    private nint _context;
    private Thread? _thread;
    private volatile bool _stop;
    private int _selected;
    private int _protected;
    private readonly Native.Predicate _keyboards = id => id is >= 1 and <= 10 ? 1 : 0;
    private HashSet<string> _mapped = [];
    public bool IsAvailable => _context != 0;
    public event EventHandler<KeyboardInputEvent>? InputReceived;
    public event Action<Exception>? Faulted;
    public Task InitializeAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (_context != 0) return Task.CompletedTask;
        _context = Native.interception_create_context();
        if (_context == 0) throw new InvalidOperationException("Driver Interception indisponível ou sem acesso.");
        return Task.CompletedTask;
    }
    public Task<IReadOnlyList<KeyboardDevice>> EnumerateDevicesAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (_context == 0) throw new InvalidOperationException("Inicialize o Interception.");
        var devices = new List<KeyboardDevice>();
        for (int id = 1; id <= 10; id++)
        {
            var buffer = new byte[2048];
            var length = Native.interception_get_hardware_id(_context, id, buffer, (uint)buffer.Length);
            if (length > 0 && length <= buffer.Length)
                devices.Add(new(id.ToString(), $"Teclado {id} — {Encoding.Unicode.GetString(buffer, 0, (int)length).TrimEnd('\0')}",
                    BackendDeviceId: id.ToString()));
        }
        return Task.FromResult<IReadOnlyList<KeyboardDevice>>(devices);
    }
    // IDs are valid only in this context; always identify physically again after hotplug.
    public void Configure(int selected, int protectedDevice, IEnumerable<string> mapped)
    {
        if (_thread != null) throw new InvalidOperationException("Pare a sessão antes de configurar.");
        if (selected == protectedDevice || selected is < 1 or > 10 || protectedDevice is < 1 or > 10)
            throw new InvalidOperationException("Selecione dois teclados diferentes e proteja o principal.");
        _selected = selected; _protected = protectedDevice; _mapped = new(mapped, StringComparer.OrdinalIgnoreCase);
    }
    public Task StartCaptureAsync(string deviceId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (_thread != null || _context == 0) throw new InvalidOperationException("Captura já ativa ou backend indisponível.");
        if (deviceId != "identify" && (deviceId != _selected.ToString() || _selected == _protected))
            throw new InvalidOperationException("Configuração de captura inválida.");
        bool identify = deviceId == "identify";
        _stop = false;
        _thread = new Thread(() => Run(identify)) { IsBackground = true, Name = "MultiKeyboard.Interception" };
        _thread.Start();
        return Task.CompletedTask;
    }
    private void Run(bool identify)
    {
        try
        {
            Native.interception_set_filter(_context, _keyboards, 3);
            while (!_stop)
            {
                int device = Native.interception_wait_with_timeout(_context, 50);
                if (device == 0) continue;
                if (Native.interception_receive(_context, device, out var stroke, 1) != 1)
                    throw new IOException("Falha ao receber entrada Interception.");
                var vk = Native.MapVirtualKey((uint)(stroke.Code | ((stroke.State & 2) != 0 ? 0xE000 : 0)), 3);
                var name = SharedKeyboardCapture.KeyName(vk);
                bool consume = !identify && device == _selected && name != null && _mapped.Contains(name);
                bool sent = false;
                try
                {
                    if (!consume) { Send(device, ref stroke); sent = true; }
                    if (name != null && (identify || device == _selected))
                        InputReceived?.Invoke(this, new(device.ToString(), stroke.Code, name,
                            (stroke.State & 1) != 0 ? KeyState.Up : KeyState.Down, (stroke.State & 2) != 0));
                }
                catch { if (!sent && consume) Send(device, ref stroke); throw; }
            }
        }
        catch (Exception e) { Faulted?.Invoke(e); }
        finally { Native.interception_set_filter(_context, _keyboards, 0); }
    }
    private void Send(int device, ref Native.Stroke stroke)
    {
        if (Native.interception_send(_context, device, ref stroke, 1) != 1)
            throw new IOException("Falha ao encaminhar entrada Interception.");
    }
    public Task StopCaptureAsync(string deviceId, CancellationToken cancellationToken) => StopAllAsync(cancellationToken);
    public Task StopAllAsync(CancellationToken cancellationToken)
    {
        _stop = true;
        if (_thread != null && Thread.CurrentThread != _thread) _thread.Join();
        _thread = null;
        return Task.CompletedTask;
    }
    public async ValueTask DisposeAsync()
    {
        await StopAllAsync(CancellationToken.None);
        if (_context != 0) { Native.interception_destroy_context(_context); _context = 0; }
    }
}
