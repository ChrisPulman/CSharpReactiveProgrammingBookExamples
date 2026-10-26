using Hosting.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ReactiveMarbles.Extensions.Hosting.Identity.EntityFrameworkCore;
using ReactiveMarbles.Extensions.Logging;

var builder = Host.CreateApplicationBuilder();
builder.Logging.ClearProviders();
builder.Logging.AddLog4Net(Path.Combine(AppContext.BaseDirectory, "log4net.config"));
new DevicePlugin().ConfigureHost(builder, builder.Services);
builder.Services.AddSqliteDbContextWithConnectionString<ReadingContext>(
    "Data Source=:memory:", static (_, options) => new ReadingContext(options));
using var host = builder.Build();
await host.StartAsync();
await using (var scope = host.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ReadingContext>();
    await db.Database.OpenConnectionAsync();
    await db.Database.EnsureCreatedAsync();
    var state = host.Services.GetRequiredService<DeviceSession>().Read(85);
    db.Readings.Add(new Reading { Value = 85, Status = state.StatusText });
    await db.SaveChangesAsync();
    Console.WriteLine($"Persisted={await db.Readings.CountAsync()}; status={state.StatusText}");
    host.Services.GetRequiredService<ILogger<ReadingContext>>().LogInformation("Reading persisted");
}
await host.StopAsync();

public sealed class Reading
{
    public int Id { get; set; }
    public double Value { get; set; }
    public string Status { get; set; } = string.Empty;
}
// DbContext inheritance is required by EF Core; application services remain composed.
public sealed class ReadingContext(DbContextOptions<ReadingContext> options) : DbContext(options)
{
    public DbSet<Reading> Readings => Set<Reading>();
}
