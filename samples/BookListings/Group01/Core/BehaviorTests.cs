using System.Reactive.Threading.Tasks;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using Microsoft.Reactive.Testing;
using BookListings.Core;
using TUnit.Core;
using TUnit.Assertions;

namespace BookListings.Tests;

public class StreamsTests
{
    [Test] public async Task Listing1_AlarmThreshold() => await Assert.That(Streams.AlarmTelemetry(new TestScheduler()).SequenceEqual(new[] {90.0,95.0})).IsTrue();
    [Test] public async Task Listing2_SearchDebouncesAndNormalizes() => await Assert.That(Streams.SearchText(new TestScheduler()).SequenceEqual(new[] {"reactive"})).IsTrue();
    [Test] public async Task Listing3_SharedTimerStopsOnDisposal() => await Assert.That(Streams.SharedTimer(new TestScheduler()).SequenceEqual(new[] {"A:0","B:0","A:1","B:1"})).IsTrue();
    [Test] public async Task Listing21_EvenRange() => await Assert.That(Streams.EvenValues().SequenceEqual(Enumerable.Range(1,16).Select(x=>x*2))).IsTrue();
    [Test] public async Task Listing23_SubjectTerminates() => await Assert.That(Streams.SubjectValues().SequenceEqual(new[] {42})).IsTrue();
}

public class DeviceEditorViewModelTests
{
    [Test] public async Task Listing4_SaveGateTracksState()
    {
        using var vm = new BookListings.Listing4.DeviceEditorViewModel();
        await Assert.That(vm.CanSave).IsFalse();
        vm.DeviceName="press-1"; vm.IsConnected=true;
        await Assert.That(vm.CanSave).IsTrue();
        await Assert.That(vm.StatusText).IsEqualTo("Online");
        await vm.Save.Execute();
    }
    [Test] public async Task Listing19_GeneratedCommandClearsDirtyFlag()
    {
        var vm = new BookListings.Listing19.DeviceEditorViewModel {DeviceName="press-1",IsDirty=true};
        await vm.SaveCommand.Execute();
        await Assert.That(vm.IsDirty).IsFalse();
        vm.SaveCommand.Dispose();
    }
}

public class TestConnectionViewModelTests
{
    private sealed class Tester : BookListings.Listing5.IConnectionTester
    {
        public TaskCompletionSource Completion { get; } = new();
        public Task TestAsync(string host) => Completion.Task;
    }
    [Test] public async Task Listing5_AsyncCommandShowsBusyAndSuccess()
    {
        var tester = new Tester();
        using var vm = new BookListings.Listing5.TestConnectionViewModel(tester) {Host="localhost"};
        var pending=vm.TestConnection.Execute().ToTask();
        await Assert.That(vm.IsBusy).IsTrue();
        tester.Completion.SetResult(); await pending;
        await Assert.That(vm.Status).IsEqualTo("Connected");
        await Assert.That(vm.IsBusy).IsFalse();
    }
}

public class RegistrationViewModelTests
{
    private sealed class Validator : BookListings.Listing6.INameValidator
    {
        public List<(string Name, CancellationToken Token, TaskCompletionSource<string> Result)> Requests {get;} = new();
        public Task<string> ValidateAsync(string candidate, CancellationToken token)
        {
            var result=new TaskCompletionSource<string>(); Requests.Add((candidate,token,result)); return result.Task;
        }
    }
    [Test] public async Task Listing6_SwitchCancelsStaleValidation()
    {
        var clock=new TestScheduler(); var validator=new Validator();
        using var vm=new BookListings.Listing6.RegistrationViewModel(validator,clock);
        vm.UserName="old"; clock.AdvanceBy(TimeSpan.FromMilliseconds(300).Ticks);
        vm.UserName="new"; clock.AdvanceBy(TimeSpan.FromMilliseconds(249).Ticks);
        await Assert.That(validator.Requests[0].Token.IsCancellationRequested).IsFalse();
        clock.AdvanceBy(TimeSpan.FromMilliseconds(51).Ticks);
        await Assert.That(validator.Requests[0].Token.IsCancellationRequested).IsTrue();
        validator.Requests[1].Result.SetResult("Available");
        clock.AdvanceBy(10);
        await Assert.That(vm.ValidationMessage).IsEqualTo("Available");
        validator.Requests[0].Result.SetResult("Taken"); clock.AdvanceBy(10);
        await Assert.That(vm.ValidationMessage).IsEqualTo("Available");
    }

    /// <summary>Verifies a validator failure is reported without terminating later validation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Listing6_InnerFailureIsReportedAndNextNameIsValidated()
    {
        var clock = new TestScheduler();
        var validator = new Validator();
        using var vm = new BookListings.Listing6.RegistrationViewModel(validator, clock);
        vm.UserName = "unavailable";
        clock.AdvanceBy(TimeSpan.FromMilliseconds(300).Ticks);
        var failure = new IOException("Validation service offline");
        validator.Requests[0].Result.SetException(failure);
        clock.AdvanceBy(10);
        await Assert.That(vm.ValidationError).IsEqualTo(failure);
        await Assert.That(vm.ValidationMessage).IsEqualTo("Validation unavailable");
        vm.UserName = "next";
        clock.AdvanceBy(TimeSpan.FromMilliseconds(300).Ticks);
        await Assert.That(vm.ValidationError).IsNull();
        validator.Requests[1].Result.SetResult("Available");
        clock.AdvanceBy(10);
        await Assert.That(vm.ValidationMessage).IsEqualTo("Available");
        await Assert.That(vm.ValidationError).IsNull();
    }
}

public class ConnectionMonitorTests
{
    [Test] public async Task Listing8_DisposalUnsubscribes()
    {
        using var source=new Subject<bool>();
        var reports=new List<bool>();
        var monitor=new BookListings.Listing8.ConnectionMonitor(source,reports.Add);
        await Assert.That(source.HasObservers).IsTrue();
        source.OnNext(true); source.OnNext(true);
        monitor.Dispose(); source.OnNext(false);
        await Assert.That(reports.SequenceEqual(new[]{true})).IsTrue();
        await Assert.That(source.HasObservers).IsFalse();
    }
}

public class ShellViewModelTests
{
    [Test] public async Task Listing9_RouteNavigates()
    {
        using var shell=new BookListings.Listing9.ShellViewModel();
        var destination=await shell.ShowDevices.Execute();
        await Assert.That(destination.UrlPathSegment).IsEqualTo("devices");
        await Assert.That(shell.Router.NavigationStack.Count).IsEqualTo(1);
        shell.Dispose();
    }
    [Test] public async Task Listing10_CompositionResolvesSingleton()
    {
        using var result=Composition.RegisterAndResolve();
        await Assert.That(ReferenceEquals(result.First,result.Second)).IsTrue();
        await Assert.That(result.First.Read()).IsEqualTo("sensor online");
        await Assert.That(result.ViewModel.HostScreen).IsNotNull();
    }
}

public class DeviceRowsTests
{
    [Test] public async Task Listing11_OnlineProjectionFiltersAndSorts()
    {
        using var projection=new OnlineDeviceProjection(); var now=DateTimeOffset.UtcNow;
        projection.AddOrUpdate(new("old",true,now)); projection.AddOrUpdate(new("offline",false,now));
        projection.AddOrUpdate(new("new",true,now.AddMinutes(1)));
        await Assert.That(projection.OnlineDevices.Select(x=>x.DeviceId).SequenceEqual(new[]{"new","old"})).IsTrue();
        projection.AddOrUpdate(new("old",false,now)); await Assert.That(projection.OnlineDevices.Count).IsEqualTo(1);
    }
    [Test] public async Task Listing12_RemovedRowsAreDisposed()
    {
        using var rows=new DeviceRows(); rows.Add(new("press-1")); var row=rows.Rows[0];
        rows.Remove("press-1"); await Assert.That(row.IsDisposed).IsTrue();
        await Assert.That(rows.Rows.Count).IsEqualTo(0);
    }
}




