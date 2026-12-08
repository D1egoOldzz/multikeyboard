using MultiKeyboard.Core.Models;
namespace MultiKeyboard.Core.Mapping;

public sealed class MappingEngine(MappingProfile profile)
{
    private readonly Dictionary<string, long> _pressed = new(StringComparer.OrdinalIgnoreCase);
    private long _sequence;
    public GamepadState Apply(KeyboardInputEvent input)
    {
        if (input.State == KeyState.Down) _pressed.TryAdd(input.Key, ++_sequence);
        else _pressed.Remove(input.Key);
        long Held(string action) => profile.Bindings.Where(b => b.Value.Equals(action, StringComparison.OrdinalIgnoreCase))
            .Select(b => _pressed.GetValueOrDefault(b.Key)).DefaultIfEmpty().Max();
        int Axis(string positive, string negative)
        {
            var p = Held(positive); var n = Held(negative);
            if (p > 0 && n > 0)
                return profile.OppositeDirectionPolicy == OppositeDirectionPolicy.LastPressed ? Math.Sign(p - n) : 0;
            return p > 0 ? 1 : n > 0 ? -1 : 0;
        }
        var x = Axis("LeftStickRight", "LeftStickLeft");
        var y = Axis("LeftStickUp", "LeftStickDown");
        var scale = x != 0 && y != 0 ? 32767 / Math.Sqrt(2) : 32767;
        var buttons = GamepadButtons.None;
        foreach (var b in Enum.GetValues<GamepadButtons>())
            if (b != GamepadButtons.None && (Held(b.ToString()) > 0 || Held("Button" + b) > 0)) buttons |= b;
        return new GamepadState((short)Math.Round(x * scale), (short)Math.Round(y * scale),
            LeftTrigger: Held("LeftTrigger") > 0 ? (byte)255 : (byte)0,
            RightTrigger: Held("RightTrigger") > 0 ? (byte)255 : (byte)0, Buttons: buttons);
    }
    public void Reset() => _pressed.Clear();
}
