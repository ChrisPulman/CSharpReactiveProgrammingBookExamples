using ReactiveUI;

namespace FactoryScope.Application.ViewModels;

public sealed class DashboardShellViewModel : ReactiveObject, IScreen
{
    public RoutingState Router { get; } = new();
}
