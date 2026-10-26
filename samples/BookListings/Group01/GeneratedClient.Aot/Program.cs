using System.Net;
using System.Text.Json.Serialization;
using Refit;

using var http = new HttpClient(new DeviceResponseHandler()) { BaseAddress = new Uri("https://devices.example") };
var api = RestService.ForGenerated<IDeviceApi>(http, DeviceJsonContext.Default);
var device = await api.GetAsync("42");
Console.WriteLine($"Generated client: {device.DeviceId}, {device.DisplayName}, {device.Area}");

public interface IDeviceApi
{
    [Get("/api/devices/{id}")]
    Task<DeviceDto> GetAsync(string id, CancellationToken cancellationToken = default);
}
public sealed record DeviceDto(string DeviceId, string DisplayName, string Area);
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(DeviceDto))]
public partial class DeviceJsonContext : JsonSerializerContext;

public sealed class DeviceResponseHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"deviceId\":\"42\",\"displayName\":\"Pump\",\"area\":\"North\"}",
                System.Text.Encoding.UTF8, "application/json")
        });
    }
}

