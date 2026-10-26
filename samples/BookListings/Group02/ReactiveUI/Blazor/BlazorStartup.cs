using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI.Builder;
namespace BookListings.BlazorExamples;
public static class BlazorStartup
{
    public static WebApplication Build(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        RxAppBuilder.CreateReactiveUIBuilder().WithBlazor().BuildApp();
        builder.Services.AddSingleton<ISearchService, SearchService>();
        builder.Services.AddScoped<SearchViewModel>();
        builder.Services.AddRazorComponents().AddInteractiveServerComponents();
        var app = builder.Build();
        app.UseAntiforgery();
        app.MapRazorComponents<Search>().AddInteractiveServerRenderMode();
        return app;
    }
}



