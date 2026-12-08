using System.Runtime.InteropServices;
using System.Text;
using System.ComponentModel;
using MultiKeyboard.Core.Abstractions;
using MultiKeyboard.Core.Models;

namespace MultiKeyboard.Input.Windows.RawInput;

#pragma warning disable CS0067
public sealed class RawInputBackend : IKeyboardCaptureBackend
{
    public bool IsAvailable => OperatingSystem.IsWindows();
    public event EventHandler<KeyboardInputEvent>? InputReceived;
    public Task InitializeAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task StartCaptureAsync(string deviceId, CancellationToken cancellationToken) => throw new NotSupportedException("Raw Input aqui é somente enumeração. Use Interception para captura individual.");
    public Task StopCaptureAsync(string deviceId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task StopAllAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task<IReadOnlyList<KeyboardDevice>> EnumerateDevicesAsync(CancellationToken cancellationToken)
    {
        if (!IsAvailable) return Task.FromResult<IReadOnlyList<KeyboardDevice>>(Array.Empty<KeyboardDevice>());
        uint count = 0;
        if (GetRawInputDeviceList(null, ref count, (uint)Marshal.SizeOf<RAWINPUTDEVICELIST>()) == uint.MaxValue)
            throw new Win32Exception(Marshal.GetLastWin32Error());
        var native = new RAWINPUTDEVICELIST[count];
        if (count > 0 && GetRawInputDeviceList(native, ref count, (uint)Marshal.SizeOf<RAWINPUTDEVICELIST>()) == uint.MaxValue)
            throw new Win32Exception(Marshal.GetLastWin32Error());
        var result = new List<KeyboardDevice>();
        foreach (var item in native.Take((int)count))
        {
            if (item.dwType != RIM_TYPEKEYBOARD) continue;
            var name = GetDeviceName(item.hDevice);
            var id = $"raw:{item.hDevice.ToInt64():X}";
            result.Add(new KeyboardDevice(id, string.IsNullOrWhiteSpace(name) ? "Keyboard" : name, DevicePath: name, BackendDeviceId: id));
        }
        return Task.FromResult<IReadOnlyList<KeyboardDevice>>(result);
    }

    private static string? GetDeviceName(IntPtr handle)
    {
        uint size = 0;
        GetRawInputDeviceInfo(handle, RIDI_DEVICENAME, null, ref size);
        if (size == 0) return null;
        var buffer = new StringBuilder((int)size);
        return GetRawInputDeviceInfo(handle, RIDI_DEVICENAME, buffer, ref size) != uint.MaxValue ? buffer.ToString() : null;
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    private const uint RIM_TYPEKEYBOARD = 1, RIDI_DEVICENAME = 0x20000007;
    [StructLayout(LayoutKind.Sequential)] private struct RAWINPUTDEVICELIST { public IntPtr hDevice; public uint dwType; }
    [DllImport("user32.dll", SetLastError = true)] private static extern uint GetRawInputDeviceList([Out] RAWINPUTDEVICELIST[]? pRawInputDeviceList, ref uint puiNumDevices, uint cbSize);
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern uint GetRawInputDeviceInfo(IntPtr hDevice, uint uiCommand, StringBuilder? pData, ref uint pcbSize);
}
#pragma warning restore CS0067
