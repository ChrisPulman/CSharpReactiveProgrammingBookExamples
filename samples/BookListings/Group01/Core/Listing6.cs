using System;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using ReactiveUI.Reactive;
namespace BookListings.Listing6;

public interface INameValidator
{
    Task<string> ValidateAsync(string candidate, CancellationToken cancellationToken);
}

public sealed class RegistrationViewModel : ReactiveObject, IDisposable
{
    private readonly CompositeDisposable disposables = new();
    private string userName = "";
    private string validationMessage = "";
    private Exception? validationError;

    public RegistrationViewModel(INameValidator validator, System.Reactive.Concurrency.IScheduler scheduler)
    {
        var validations = this.WhenAnyValue(vm => vm.UserName)
            .Throttle(TimeSpan.FromMilliseconds(250), scheduler)
            .DistinctUntilChanged()
            .Select(name => Observable.Defer(() =>
            {
                ValidationError = null;
                return Observable.FromAsync(
                    cancellationToken => validator.ValidateAsync(name, cancellationToken), scheduler)
                    .Catch<string, Exception>(error =>
                    {
                        ValidationError = error;
                        return Observable.Return("Validation unavailable");
                    });
            }));
        disposables.Add(Observable.Switch(validations)
            .ObserveOn(scheduler)
            .Subscribe(message => ValidationMessage = message));
    }

    public string UserName
    {
        get => userName;
        set => this.RaiseAndSetIfChanged(ref userName, value);
    }

    public string ValidationMessage
    {
        get => validationMessage;
        private set => this.RaiseAndSetIfChanged(ref validationMessage, value);
    }

    public Exception? ValidationError
    {
        get => validationError;
        private set => this.RaiseAndSetIfChanged(ref validationError, value);
    }

    public void Dispose() => disposables.Dispose();
}




