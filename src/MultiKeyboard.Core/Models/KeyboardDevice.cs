namespace MultiKeyboard.Core.Models;

public sealed record KeyboardDevice(
    string Id,
    string FriendlyName,
    string? Manufacturer = null,
    string? DevicePath = null,
    string? HardwareId = null,
    string? InstanceId = null,
    string? ContainerId = null,
    string? SerialNumber = null,
    string? BackendDeviceId = null,
    string? ConnectionType = null,
    bool IsConnected = true,
    bool IsPrimary = false,
    bool IsAssigned = false);
