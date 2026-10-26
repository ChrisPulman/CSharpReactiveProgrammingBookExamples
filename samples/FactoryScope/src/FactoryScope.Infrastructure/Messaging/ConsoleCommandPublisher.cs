using FactoryScope.Application.Services;
using Microsoft.Extensions.Logging;

namespace FactoryScope.Infrastructure.Messaging;

public sealed class ConsoleCommandPublisher : ICommandPublisher
{
    private readonly ILogger<ConsoleCommandPublisher> logger;

    public ConsoleCommandPublisher(ILogger<ConsoleCommandPublisher> logger)
    {
        this.logger = logger;
    }

    public Task PublishRestartAsync(string deviceId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Publishing restart command for {DeviceId}", deviceId);
        return Task.CompletedTask;
    }

    public Task AcknowledgeAlarmAsync(string alarmId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Acknowledging alarm {AlarmId}", alarmId);
        return Task.CompletedTask;
    }
}
