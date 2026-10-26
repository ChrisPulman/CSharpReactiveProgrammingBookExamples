using System.Text.Json.Serialization;
namespace BookListings.Cache;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(DeviceDto))]
public partial class DeviceJsonContext : JsonSerializerContext;

