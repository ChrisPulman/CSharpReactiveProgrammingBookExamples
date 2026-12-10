using System.Text.Json.Serialization;

namespace Services.Pipeline;

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(CatalogItem))]
internal sealed partial class CatalogJsonContext : JsonSerializerContext
{
}
