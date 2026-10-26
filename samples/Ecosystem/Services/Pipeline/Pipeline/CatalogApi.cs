using Refit;

namespace Services.Pipeline;

public sealed record CatalogItem(int Id, string Name);

public interface ICatalogApi
{
    [Get("/items/{id}")]
    Task<CatalogItem> GetAsync(int id, CancellationToken cancellationToken);
}
