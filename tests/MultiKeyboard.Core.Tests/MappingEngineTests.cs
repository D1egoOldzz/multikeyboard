using MultiKeyboard.Core.Mapping;
using MultiKeyboard.Core.Models;
using Xunit;

namespace MultiKeyboard.Core.Tests;

public sealed class MappingEngineTests
{
    [Fact]
    public void PressingWProducesUpAndReleaseIsNeutral()
    {
        var engine = new MappingEngine(MappingProfile.PlateUp());
        var down = engine.Apply(new KeyboardInputEvent("kbd", 0x11, "W", KeyState.Down));
        var up = engine.Apply(new KeyboardInputEvent("kbd", 0x11, "W", KeyState.Up));
        Assert.Equal(short.MaxValue, down.LeftY);
        Assert.Equal((short)0, up.LeftY);
    }

    [Fact]
    public void OppositeDirectionsAreNeutral()
    {
        var engine = new MappingEngine(MappingProfile.PlateUp());
        engine.Apply(new KeyboardInputEvent("kbd", 0, "W", KeyState.Down));
        var state = engine.Apply(new KeyboardInputEvent("kbd", 0, "S", KeyState.Down));
        Assert.Equal((short)0, state.LeftY);
    }

    [Fact]
    public void ButtonsAreIndependent()
    {
        var engine = new MappingEngine(MappingProfile.PlateUp());
        var state = engine.Apply(new KeyboardInputEvent("kbd", 0, "O", KeyState.Down));
        Assert.True(state.Buttons.HasFlag(GamepadButtons.A));
        Assert.False(state.Buttons.HasFlag(GamepadButtons.X));
    }
}
