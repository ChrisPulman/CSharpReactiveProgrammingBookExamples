namespace FactoryScope.Application.Services;

public interface ICommandPublisher
{
    Task PublishRestartAsync(string deviceId, CancellationToken cancellationToken = default);
    Task AcknowledgeAlarmAsync(string alarmId, CancellationToken cancellationToken = default);
}
