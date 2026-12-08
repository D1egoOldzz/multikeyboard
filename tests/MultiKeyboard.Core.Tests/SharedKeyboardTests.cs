using MultiKeyboard.Core.Mapping;
using MultiKeyboard.Core.Models;
using Xunit;
namespace MultiKeyboard.Core.Tests;

public class SharedKeyboardTests
{
    private static KeyboardInputEvent Key(string key, KeyState state = KeyState.Down) => new("shared", 0, key, state);
    [Fact] public void WasdAndArrowsStayIndependentOnSameDevice()
    {
        var a = new MappingEngine(new() { Bindings = new() { ["W"]="LeftStickUp" } });
        var b = new MappingEngine(new() { Bindings = new() { ["Up"]="LeftStickUp" } });
        foreach (var e in new[] { Key("W"), Key("Up") }) { a.Apply(e); b.Apply(e); }
        Assert.Equal(0, a.Apply(Key("W", KeyState.Up)).LeftY);
        Assert.Equal(short.MaxValue, b.Apply(Key("W", KeyState.Up)).LeftY);
        Assert.Equal(0, b.Apply(Key("Up", KeyState.Up)).LeftY);
    }
    [Fact] public void DiagonalIsNormalized()
    {
        var engine = new MappingEngine(MappingProfile.PlateUp());
        engine.Apply(Key("W"));
        var result = engine.Apply(Key("D"));
        Assert.InRange(Math.Sqrt((double)result.LeftX * result.LeftX + (double)result.LeftY * result.LeftY), 32766, 32768);
    }
    [Fact] public void CustomBindingAndReleaseWork()
    {
        var engine = new MappingEngine(new() { Bindings = new() { ["F"]="A", ["G"]="LeftTrigger" } });
        Assert.Equal(GamepadButtons.None, engine.Apply(Key("O")).Buttons);
        Assert.Equal(GamepadButtons.A, engine.Apply(Key("F")).Buttons);
        Assert.Equal(255, engine.Apply(Key("G")).LeftTrigger);
        Assert.Equal(GamepadButtons.None, engine.Apply(Key("F", KeyState.Up)).Buttons);
    }
    [Fact] public void RepeatsDoNotStealLastPressedPriority()
    {
        var p = MappingProfile.PlateUp(); p.OppositeDirectionPolicy = OppositeDirectionPolicy.LastPressed;
        var engine = new MappingEngine(p);
        engine.Apply(Key("W")); engine.Apply(Key("S"));
        Assert.Equal(-32767, engine.Apply(Key("W")).LeftY);
        Assert.Equal(32767, engine.Apply(Key("S", KeyState.Up)).LeftY);
    }
    [Fact] public void ResetReleasesAllActions()
    {
        var engine = new MappingEngine(MappingProfile.PlateUp());
        engine.Apply(Key("W")); engine.Apply(Key("O")); engine.Reset();
        Assert.Equal(new GamepadState(), engine.Apply(Key("Z")));
    }
}
