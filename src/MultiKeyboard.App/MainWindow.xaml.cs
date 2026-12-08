using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using Microsoft.Win32;
using MultiKeyboard.Core.Models;
using MultiKeyboard.Gamepad.ViGEm;
using MultiKeyboard.Input.Windows;
using MultiKeyboard.Input.Windows.Interception;
using MultiKeyboard.Input.Windows.RawInput;
namespace MultiKeyboard.App;

public partial class MainWindow : Window
{
    private SharedKeyboardCapture? _shared;
    private InterceptionBackend? _physical;
    private EmulationSession? _session;
    private int _primary, _secondary;
    private bool _busy, _closing, _hotkey;
    private nint _handle;
    private TaskCompletionSource<int>? _identify;
    private readonly System.Windows.Threading.DispatcherTimer _display = new() { Interval = TimeSpan.FromMilliseconds(100) };
    private readonly string[] _reports = ["", ""];
    public MainWindow()
    {
        InitializeComponent();
        SourceInitialized += (_, _) =>
        {
            _handle = new WindowInteropHelper(this).Handle;
            HwndSource.FromHwnd(_handle).AddHook(Messages);
            _hotkey = RegisterHotKey(_handle, 77, 0x4003, 0x7B);
            var keyboard = new[] { new RawRegistration { Page = 1, Usage = 6, Flags = 0x2100, Target = _handle } };
            if (!RegisterRawInputDevices(keyboard, 1, (uint)Marshal.SizeOf<RawRegistration>()))
            {
                _hotkey = false;
                UnregisterHotKey(_handle, 77);
            }
            if (!_hotkey) Status.Text = "Ctrl+Alt+F12 indisponível. Feche o programa que usa esse atalho antes de iniciar.";
        };
        SystemEvents.PowerModeChanged += PowerChanged;
        SystemEvents.SessionSwitch += SessionChanged;
        _display.Tick += (_, _) => Report.Text = string.Join("\n", _reports.Where(s => s.Length > 0));
        _display.Start();
        Closing += async (_, e) =>
        {
            if (_closing) return;
            e.Cancel = true;
            await StopAsync("Encerrando");
            _closing = true;
            SystemEvents.PowerModeChanged -= PowerChanged;
            SystemEvents.SessionSwitch -= SessionChanged;
            UnregisterHotKey(_handle, 77);
            _display.Stop();
            _ = Dispatcher.BeginInvoke(new Action(Close));
        };
    }
    private nint Messages(nint hwnd, int msg, nint w, nint l, ref bool handled)
    {
        if (msg == 0x0312 && w == 77) { handled = true; RequestStop("Parada de emergência"); }
        if (msg == 0x00FE)
        {
            _primary = _secondary = 0;
            _identify?.TrySetCanceled();
            Identity.Text = "Dispositivos alterados; identifique novamente.";
            if (_session != null) RequestStop("Teclados alterados. Sessão encerrada.");
        }
        return 0;
    }
    private void PowerChanged(object sender, PowerModeChangedEventArgs e)
    { if (e.Mode == PowerModes.Suspend) RequestStop("Windows suspenso"); }
    private void SessionChanged(object sender, SessionSwitchEventArgs e)
    { if (e.Reason != SessionSwitchReason.SessionUnlock) RequestStop("Sessão do Windows alterada"); }
    private void RequestStop(string reason) => Dispatcher.BeginInvoke(new Action(async () => await StopAsync(reason)));
    private void ModeChanged(object sender, SelectionChangedEventArgs e)
    { if (PhysicalPanel != null) PhysicalPanel.Visibility = Mode.SelectedIndex == 1 ? Visibility.Visible : Visibility.Collapsed; }
    private static MappingProfile First() => new() { Name = "Jogador 1 WASD", Bindings = new()
    { ["W"]="LeftStickUp", ["S"]="LeftStickDown", ["A"]="LeftStickLeft", ["D"]="LeftStickRight", ["F"]="A", ["G"]="X", ["1"]="Start" } };
    private static MappingProfile Second() => new() { Name = "Jogador 2 Setinhas", Bindings = new()
    { ["Up"]="LeftStickUp", ["Down"]="LeftStickDown", ["Left"]="LeftStickLeft", ["Right"]="LeftStickRight", ["O"]="A", ["P"]="X", ["Enter"]="Start" } };
    private async void StartClicked(object sender, RoutedEventArgs e)
    {
        if (_busy || _session != null) return;
        if (!_hotkey) { Status.Text = "Atalho de emergência indisponível; reinicie após liberá-lo."; return; }
        bool split = Mode.SelectedIndex == 0;
        if (!split && (_primary == 0 || _secondary == 0 || _primary == _secondary))
        { Status.Text = "Identifique dois teclados diferentes."; return; }
        if (MessageBox.Show("Ativar a captura das teclas mapeadas? Ctrl+Alt+F12 encerra a sessão. Solte todas as teclas antes de confirmar.", "Iniciar sessão", MessageBoxButton.OKCancel) != MessageBoxResult.OK) return;
        _busy = true; StartButton.IsEnabled = false; Mode.IsEnabled = false;
        try
        {
            MappingProfile[] profiles = split ? [First(), Second()] : [MappingProfile.PlateUp()];
            var session = new EmulationSession();
            _session = session;
            session.Faulted += ex => RequestStop(ex.Message);
            session.Reported += (i, state) => _reports[i] = $"Controle {i + 1}: X={state.LeftX} Y={state.LeftY} Botões={state.Buttons} (relatório enviado)";
            await session.StartAsync(profiles);
            if (split)
            {
                _shared = new SharedKeyboardCapture(profiles.SelectMany(p => p.Bindings.Keys));
                _shared.Input += session.Enqueue;
                _shared.Emergency += () => RequestStop("Parada de emergência");
                _shared.Faulted += ex => RequestStop(ex.Message);
                _shared.Start();
            }
            else
            {
                _physical = new InterceptionBackend();
                await _physical.InitializeAsync(CancellationToken.None);
                var devices = await _physical.EnumerateDevicesAsync(CancellationToken.None);
                if (!devices.Any(d => d.Id == _primary.ToString()) || !devices.Any(d => d.Id == _secondary.ToString()))
                    throw new InvalidOperationException("Teclado desconectado. Identifique novamente.");
                _physical.Configure(_secondary, _primary, profiles[0].Bindings.Keys);
                _physical.InputReceived += (_, input) => session.Enqueue(input);
                _physical.Faulted += ex => RequestStop(ex.Message);
                await _physical.StartCaptureAsync(_secondary.ToString(), CancellationToken.None);
            }
            Status.Text = split ? "Ativo · dois controles virtuais · WASD e setinhas" : "Ativo · secundário convertido · principal preservado";
        }
        catch (Exception ex) { await StopAsync("Não foi possível iniciar: " + ex.Message); }
        finally { _busy = false; if (_session == null) StartButton.IsEnabled = true; }
    }
    private async Task StopAsync(string reason)
    {
        _identify?.TrySetCanceled();
        _shared?.Dispose(); _shared = null;
        var physical = _physical; _physical = null;
        if (physical != null) await physical.DisposeAsync();
        var session = _session; _session = null;
        if (session != null) await session.DisposeAsync();
        Array.Fill(_reports, "");
        Status.Text = reason;
        Mode.IsEnabled = true; StartButton.IsEnabled = !_busy;
    }
    private async void StopClicked(object sender, RoutedEventArgs e) => await StopAsync("Sessão parada; teclas liberadas.");
    private async void CheckClicked(object sender, RoutedEventArgs e)
    {
        if (_session != null || _busy) return;
        try
        {
            await using var raw = new RawInputBackend();
            var devices = await raw.EnumerateDevicesAsync(CancellationToken.None);
            await using var pad = new VirtualGamepadBackend();
            try { await pad.InitializeAsync(CancellationToken.None); }
            catch { /* Status reports the actual connection failure below. */ }
            Status.Text = $"Raw Input: {devices.Count} endpoints (não necessariamente teclados físicos).\n{pad.Status}";
            if (Mode.SelectedIndex == 1)
            {
                await using var interception = new InterceptionBackend();
                try { await interception.InitializeAsync(CancellationToken.None); Status.Text += "\nInterception conectado."; }
                catch (Exception ex) { Status.Text += "\nInterception: " + ex.Message; }
            }
        }
        catch (Exception ex) { Status.Text = ex.Message; }
    }
    private async void IdentifyPrimary(object sender, RoutedEventArgs e) => await IdentifyAsync(true);
    private async void IdentifySecondary(object sender, RoutedEventArgs e) => await IdentifyAsync(false);
    private async Task IdentifyAsync(bool primary)
    {
        if (_session != null || _busy) return;
        _busy = true; StartButton.IsEnabled = false; Mode.IsEnabled = false;
        try
        {
            await using var backend = new InterceptionBackend();
            await backend.InitializeAsync(CancellationToken.None);
            var completion = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
            _identify = completion;
            backend.InputReceived += (_, input) => { if (input.State == KeyState.Down) completion.TrySetResult(int.Parse(input.DeviceId)); };
            backend.Faulted += ex => completion.TrySetException(ex);
            Status.Text = "Pressione uma letra no teclado " + (primary ? "principal" : "secundário") + " (15 segundos). Entrada encaminhada normalmente.";
            await backend.StartCaptureAsync("identify", CancellationToken.None);
            int id = await completion.Task.WaitAsync(TimeSpan.FromSeconds(15));
            if ((primary ? _secondary : _primary) == id) throw new InvalidOperationException("Esse teclado já está atribuído ao outro jogador.");
            if (primary) _primary = id; else _secondary = id;
            Identity.Text = $"Principal: {_primary} · Secundário: {_secondary}";
            Status.Text = "Teclado identificado.";
        }
        catch (Exception ex) { Status.Text = "Identificação interrompida: " + ex.Message; }
        finally { _identify = null; _busy = false; StartButton.IsEnabled = true; Mode.IsEnabled = true; }
    }
    private void OpenControls(object sender, RoutedEventArgs e)
    {
        try { Process.Start(new ProcessStartInfo("control.exe", "joy.cpl") { UseShellExecute = true }); }
        catch (Exception ex) { Status.Text = ex.Message; }
    }
    [DllImport("user32.dll", SetLastError=true)] private static extern bool RegisterHotKey(nint hwnd, int id, uint modifiers, uint vk);
    [DllImport("user32.dll")] private static extern bool UnregisterHotKey(nint hwnd, int id);
    [StructLayout(LayoutKind.Sequential)] private struct RawRegistration { public ushort Page, Usage; public uint Flags; public nint Target; }
    [DllImport("user32.dll", SetLastError=true)] private static extern bool RegisterRawInputDevices(RawRegistration[] devices, uint count, uint size);
}
