namespace MultiKeyboard.Core.Safety;

public sealed class SafetySession
{
    public const string EmergencyShortcut = "Ctrl+Alt+F12";
    public bool IsActive { get; private set; }
    public string? ProtectedDeviceId { get; private set; }
    public void Start(string protectedDeviceId) { ProtectedDeviceId = protectedDeviceId; IsActive = true; }
    public void Stop() { IsActive = false; }
    public bool CanCapture(string deviceId) => IsActive && !string.Equals(deviceId, ProtectedDeviceId, StringComparison.OrdinalIgnoreCase);
}
