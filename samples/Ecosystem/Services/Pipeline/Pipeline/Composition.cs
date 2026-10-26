using Akavache.Reactive;
using Refit;
using Splat;

namespace Services.Pipeline;

public static class Composition
{
    /// <summary>Registers explicit instances in an independent resolver without changing AppLocator.</summary>
    public static InstanceGenericFirstDependencyResolver Create(HttpClient http, IBlobCache cache, Func<DateTimeOffset> now)
    {
        var resolver = new InstanceGenericFirstDependencyResolver();
        var api = RestService.ForGenerated<ICatalogApi>(http, new RefitSettings(new SystemTextJsonContentSerializer()));
        resolver.RegisterConstant<ICatalogApi>(api);
        resolver.RegisterConstant<IBlobCache>(cache);
        resolver.Register(() => new CatalogPipeline(api, cache, now));
        return resolver;
    }
}
