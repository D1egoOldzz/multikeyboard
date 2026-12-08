namespace MultiKeyboard.Core.Models;

public enum CaptureMode { MappedKeysOnly, AllKeys }
public enum OppositeDirectionPolicy { Neutral, LastPressed }

public sealed class MappingProfile
{
    public int SchemaVersion { get; set; } = 1;
    public string Name { get; set; } = "PlateUp!";
    public string ControllerType { get; set; } = "Xbox360";
    public CaptureMode CaptureMode { get; set; } = CaptureMode.MappedKeysOnly;
    public OppositeDirectionPolicy OppositeDirectionPolicy { get; set; } = OppositeDirectionPolicy.Neutral;
    public Dictionary<string, string> Bindings { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public static MappingProfile PlateUp() => new()
    {
        Bindings = new(StringComparer.OrdinalIgnoreCase)
        {
            ["W"] = "LeftStickUp", ["A"] = "LeftStickLeft", ["S"] = "LeftStickDown", ["D"] = "LeftStickRight",
            ["O"] = "A", ["P"] = "X", ["Enter"] = "Start"
        }
    };
}
