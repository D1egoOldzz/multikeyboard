using System.ComponentModel;
using System.Runtime.InteropServices;
using MultiKeyboard.Core.Models;
namespace MultiKeyboard.Input.Windows;

// Aggregate capture ONLY for the explicitly selected shared-keyboard mode.
// Install/dispose on the WPF dispatcher thread, which provides the message pump.
public sealed class SharedKeyboardCapture : IDisposable
{
    private readonly HookProc _callback;
    private nint _hook;
    private readonly HashSet<uint> _down = [];
    private readonly HashSet<string> _keys;
    public event Action<KeyboardInputEvent>? Input;
    public event Action? Emergency;
    public event Action<Exception>? Faulted;
    public SharedKeyboardCapture(IEnumerable<string> keys) { _keys = new(keys, StringComparer.OrdinalIgnoreCase); _callback = Handle; }
    public void Start()
    {
        if (_hook != 0) return;
        _hook = SetWindowsHookEx(13, _callback, GetModuleHandle(null), 0);
        if (_hook == 0) throw new Win32Exception(Marshal.GetLastWin32Error());
    }
    private nint Handle(int code, nint message, nint data)
    {
        if (code < 0) return CallNextHookEx(_hook, code, message, data);
        var k = Marshal.PtrToStructure<KeyData>(data);
        if ((k.Flags & 0x10) != 0) return CallNextHookEx(_hook, code, message, data);
        bool up = (k.Flags & 0x80) != 0;
        if (up) _down.Remove(k.Vk); else _down.Add(k.Vk);
        try
        {
            if (!up && k.Vk == 0x7B && (_down.Contains(0xA2) || _down.Contains(0xA3)) &&
                (_down.Contains(0xA4) || _down.Contains(0xA5)))
            { Dispose(); Emergency?.Invoke(); return CallNextHookEx(0, code, message, data); }
            var key = KeyName(k.Vk);
            if (key != null && _keys.Contains(key))
            {
                Input?.Invoke(new("shared", (ushort)k.Scan, key, up ? KeyState.Up : KeyState.Down, (k.Flags & 1) != 0));
                return 1;
            }
        }
        catch (Exception e) { Dispose(); Faulted?.Invoke(e); }
        return CallNextHookEx(_hook, code, message, data);
    }
    public static string? KeyName(uint vk) => vk switch
    {
        >= 0x41 and <= 0x5A => ((char)vk).ToString(),
        >= 0x30 and <= 0x39 => ((char)vk).ToString(),
        0x25 => "Left", 0x26 => "Up", 0x27 => "Right", 0x28 => "Down",
        0x0D => "Enter", 0x20 => "Space", 0x09 => "Tab", 0x1B => "Escape", _ => null
    };
    public void Dispose()
    {
        if (_hook != 0) { UnhookWindowsHookEx(_hook); _hook = 0; }
        _down.Clear();
    }
    [StructLayout(LayoutKind.Sequential)] private struct KeyData { public uint Vk, Scan, Flags, Time; public nuint Extra; }
    private delegate nint HookProc(int code, nint message, nint data);
    [DllImport("user32.dll", SetLastError=true)] private static extern nint SetWindowsHookEx(int id, HookProc proc, nint module, uint thread);
    [DllImport("user32.dll")] private static extern bool UnhookWindowsHookEx(nint hook);
    [DllImport("user32.dll")] private static extern nint CallNextHookEx(nint hook, int code, nint message, nint data);
    [DllImport("kernel32.dll", CharSet=CharSet.Unicode)] private static extern nint GetModuleHandle(string? module);
}
