using System.Runtime.InteropServices;
using MultiKeyboard.Core.Models;
using MultiKeyboard.Gamepad.ViGEm;

// Explicit integration test. No keyboard capture. Controls are removed in finally.
if (!args.Contains("--test-virtual-pads"))
{
    Console.WriteLine("Use --test-virtual-pads to connect two temporary controllers and verify XInput.");
    return 2;
}
await using var first = new VirtualGamepadBackend();
await using var second = new VirtualGamepadBackend();
var baseline = Enumerable.Range(0, 4).Where(i => Native.Read((uint)i, out _) == 0).ToHashSet();
try
{
    await first.ConnectAsync(default);
    await second.ConnectAsync(default);
    int[] added = [];
    for (int attempt = 0; attempt < 40; attempt++)
    {
        added = Enumerable.Range(0, 4).Where(i => !baseline.Contains(i) && Native.Read((uint)i, out _) == 0).ToArray();
        if (added.Length == 2) break;
        await Task.Delay(100);
    }
    if (added.Length != 2) throw new Exception("Windows did not expose two new XInput controllers.");
    await first.UpdateAsync(new(LeftX: 12345, Buttons: GamepadButtons.A), default);
    await second.UpdateAsync(new(LeftY: -23456, Buttons: GamepadButtons.X), default);
    await Task.Delay(150);
    var states = added.Select(i => { Native.Read((uint)i, out var state); return state; }).ToArray();
    if (!states.Any(s => s.X == 12345 && s.Y == 0 && s.Buttons == 0x1000) ||
        !states.Any(s => s.X == 0 && s.Y == -23456 && s.Buttons == 0x4000))
        throw new Exception("Independent reports did not match XInput.");
    Console.WriteLine("PASS: two independent Xbox 360 controllers recognized by XInput.");
    await first.NeutralizeAsync(default); await second.NeutralizeAsync(default);
    await Task.Delay(100);
    foreach (int i in added)
    {
        if (Native.Read((uint)i, out var s) != 0 || s.Buttons != 0 || s.X != 0 || s.Y != 0)
            throw new Exception("Neutral state was not confirmed.");
    }
    Console.WriteLine("PASS: both controllers returned to neutral.");
    await first.DisconnectAsync(default); await second.DisconnectAsync(default);
    await Task.Delay(300);
    if (added.Any(i => Native.Read((uint)i, out _) == 0)) throw new Exception("Controller remained connected.");
    Console.WriteLine("PASS: clean disconnection.");
    return 0;
}
catch (Exception e) { Console.Error.WriteLine(e); return 1; }

internal static class Native
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct State
    {
        public uint Packet;
        public ushort Buttons;
        public byte LeftTrigger, RightTrigger;
        public short X, Y, RightX, RightY;
    }
    [DllImport("xinput1_4.dll", EntryPoint="XInputGetState")]
    internal static extern uint Read(uint index, out State state);
}
