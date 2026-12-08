using MultiKeyboard.Input.Windows.RawInput;
using MultiKeyboard.Infrastructure.Configuration;

var command = args.FirstOrDefault()?.ToLowerInvariant() ?? "help";
switch (command)
{
    case "devices":
        await using (var backend = new RawInputBackend())
        {
            var devices = await backend.EnumerateDevicesAsync(CancellationToken.None);
            Console.WriteLine($"[INFO] {devices.Count} teclado(s) Raw Input detectado(s).");
            foreach (var device in devices) Console.WriteLine($"[DEVICE] {device.Id} | {device.FriendlyName}");
        }
        break;
    case "profile" when args.Length >= 3 && args[1].Equals("show", StringComparison.OrdinalIgnoreCase):
        var profile = await new ProfileStore().LoadAsync(args[2]);
        Console.WriteLine($"[PROFILE] {profile.Name} | {profile.Bindings.Count} bindings | {profile.CaptureMode}");
        foreach (var binding in profile.Bindings) Console.WriteLine($"  {binding.Key} -> {binding.Value}");
        break;
    default:
        Console.WriteLine("MultiKeyboard CLI\n\n  devices                 enumera teclados via Raw Input\n  profile show <arquivo>  exibe um perfil JSON");
        break;
}
