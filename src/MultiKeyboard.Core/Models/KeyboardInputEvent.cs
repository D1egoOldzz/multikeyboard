namespace MultiKeyboard.Core.Models;

public enum KeyState { Down, Up }

public sealed record KeyboardInputEvent(
    string DeviceId,
    ushort ScanCode,
    string Key,
    KeyState State,
    bool IsExtended = false,
    long Timestamp = 0);
