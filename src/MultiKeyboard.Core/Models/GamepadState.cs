namespace MultiKeyboard.Core.Models;

[Flags]
public enum GamepadButtons { None = 0, A = 1, B = 2, X = 4, Y = 8, Start = 16, Back = 32, LeftShoulder = 64, RightShoulder = 128 }

public sealed record GamepadState(short LeftX = 0, short LeftY = 0, short RightX = 0, short RightY = 0, byte LeftTrigger = 0, byte RightTrigger = 0, GamepadButtons Buttons = GamepadButtons.None);
