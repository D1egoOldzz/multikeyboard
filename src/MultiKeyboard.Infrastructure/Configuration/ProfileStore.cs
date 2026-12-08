using System.Text.Json;
using System.Text.Json.Serialization;
using MultiKeyboard.Core.Models;

namespace MultiKeyboard.Infrastructure.Configuration;

public sealed class ProfileStore
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };
    public async Task<MappingProfile> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<MappingProfile>(stream, Options, cancellationToken) ?? MappingProfile.PlateUp();
    }
    public async Task SaveAtomicAsync(string path, MappingProfile profile, CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
        Directory.CreateDirectory(directory);
        var temporary = Path.Combine(directory, $".{Path.GetFileName(path)}.{Guid.NewGuid():N}.tmp");
        await File.WriteAllTextAsync(temporary, JsonSerializer.Serialize(profile, Options), cancellationToken);
        File.Move(temporary, path, true);
    }
}
