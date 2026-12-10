using System.Text.Json.Serialization;
using Refit;

namespace BookListings.UI;

public sealed record DeviceDto(string Id, string Name);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(DeviceDto))]
public sealed partial class DeviceJsonContext : JsonSerializerContext { }

public interface IDeviceApi
{
    [Get("/api/devices/{id}")]
    Task<IApiResponse<DeviceDto>> GetDeviceAsync(string id, CancellationToken cancellationToken);
}
public sealed class DeviceService(IDeviceApi api, Action<string> log)
{
    public async Task<DeviceDto?> TryGetDeviceAsync(string id, CancellationToken cancellationToken)
    {
        using IApiResponse<DeviceDto> response = await api.GetDeviceAsync(id, cancellationToken);
        if (response.IsSuccessful) return response.Content;
        if (response.IsSuccessStatusCode)
            log($"Device API returned invalid content for {id}");
        else if (response.HasResponseError(out _))
            log($"Device API rejected {id}: {response.StatusCode}");
        return null;
    }
}



