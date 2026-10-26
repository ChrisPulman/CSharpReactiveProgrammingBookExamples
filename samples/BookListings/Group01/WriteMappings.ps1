$ErrorActionPreference = 'Stop'
$groupRoot = $PSScriptRoot
$bookRoot = (Resolve-Path "$groupRoot/../../..").Path
$original = Get-Content "$bookRoot/build/publication-20261001/code-listings.json" -Raw | ConvertFrom-Json
$replacements = [System.Collections.Generic.List[object]]::new()
$validation = [System.Collections.Generic.List[object]]::new()
$streams = Get-Content "$groupRoot/Core/Streams.cs" -Raw
$methodMap = @{1='AlarmTelemetry';2='SearchText';3='SharedTimer';21='EvenValues';23='SubjectValues'}
$testNames = @{1='Listing1_AlarmThreshold';2='Listing2_SearchDebouncesAndNormalizes';3='Listing3_SharedTimerStopsOnDisposal';4='Listing4_SaveGateTracksState';5='Listing5_AsyncCommandShowsBusyAndSuccess';6='Listing6_SwitchCancelsStaleValidation';8='Listing8_DisposalUnsubscribes';9='Listing9_RouteNavigates';10='Listing10_CompositionResolvesSingleton';11='Listing11_OnlineProjectionFiltersAndSorts';12='Listing12_RemovedRowsAreDisposed';19='Listing19_GeneratedCommandClearsDirtyFlag';21='Listing21_EvenRange';23='Listing23_SubjectTerminates'}
foreach ($id in @(1,2,3,4,5,6,8,9,10,11,12,19,21,23)) {
    $file = "Listing$id.cs"
    $notes = 'Complete companion source. ReactiveUI.Reactive 25.1.1, System.Reactive 7.0.0, DynamicData 9.4.33. Behavior verified by TUnit.'
    if ($methodMap.ContainsKey($id)) {
        $file = 'Streams.cs'
        $match = [regex]::Match($streams, '(?s)    public static [^\n]* '+$methodMap[$id]+'\(.*?(?=\n    public static |\n\})')
        $method = $match.Value.TrimEnd()
        $code = "using System.Reactive.Linq;`nusing System.Reactive.Subjects;`nusing System.Reactive.Disposables;`nusing Microsoft.Reactive.Testing;`n`npublic static class Listing$id`n{`n$method`n}"
        $notes = 'Exact companion method wrapped for independent compilation. Invoke with a new TestScheduler for timing examples; deterministic telemetry verifies threshold alarms without random output or interactive input.'
    } elseif ($id -eq 10) {
        $file = 'Composition.cs'; $code = Get-Content "$groupRoot/Core/$file" -Raw
        $notes = 'Complete composition source. Uses ShellViewModel and DeviceListViewModel from Listing9.cs; scoped real Splat resolver avoids shared process registration state.'
    } elseif ($id -in @(11,12)) {
        $file = 'Collections.cs'; $all = Get-Content "$groupRoot/Core/$file" -Raw
        $split = $all.IndexOf('public sealed record DeviceState')
        if ($id -eq 11) {$code = $all.Substring(0,$split)} else {$code = "using DynamicData;`nusing DynamicData.Binding;`nusing System.Collections.ObjectModel;`nusing System.Reactive.Linq;`nnamespace BookListings.Core;`n" + $all.Substring($split)}
    } else { $code = Get-Content "$groupRoot/Core/$file" -Raw }
    $replacements.Add([ordered]@{id=$id;start=($original|Where-Object id -eq $id).start;code=$code.Trim();sourceFile="samples/BookListings/Group01/Core/$file";project='samples/BookListings/Group01/Core/Core.csproj';notes=$notes})
    $validation.Add([ordered]@{id=$id;project='samples/BookListings/Group01/Core/Core.csproj';buildStatus='passed';runStatus='passed';evidence='dotnet build Core.csproj: 0 warnings, 0 errors. dotnet run --project Core.csproj --no-build -- --output Detailed: 14 passed, 0 failed. Mtpunittest MCP inspected MTP Cobertura report; test assembly was not included by collector, so coverage percentage is unverified.';testName=$testNames[$id]})
}
foreach ($slice in @('Primitives','Cache','Views')) {
    $prefix=$slice.ToLowerInvariant()
    foreach($item in (Get-Content "$groupRoot/$slice/$prefix-replacements.json" -Raw | ConvertFrom-Json)) { $replacements.Add($item) }
    foreach($item in (Get-Content "$groupRoot/$slice/$prefix-validation.json" -Raw | ConvertFrom-Json)) { $validation.Add($item) }
}
# Keep the book view examples focused; the companion contains the entire runnable host.
$views=Get-Content "$groupRoot/Views/Program.cs" -Raw
$imports=($views -split "`n"|Where-Object {$_ -match '^using '}) -join "`n"
foreach($id in @(7,20)) {
    $entry=$replacements|Where-Object id -eq $id
    if($id -eq 7) {
        $begin=$views.IndexOf('public sealed class DeviceListView :')
        $end=$views.IndexOf('public sealed class DeviceEditorViewModel')
    } else {
        $begin=$views.IndexOf('public sealed class DeviceEditorView :')
        $end=$views.IndexOf('internal static class Program')
    }
    $entry.code=$imports+"`nnamespace BookListings.Group01.Views;`n`n"+$views.Substring($begin,$end-$begin).Trim()
    $entry.notes='Exact view class from runnable Program.cs. Companion supplies its view model and STA WPF host with WithWpf service initialization. Activating Loaded applies bindings; Unloaded disposes them. Requires Views.csproj Windows target.'
}
$replacements | Sort-Object { [int]$_.id } | ConvertTo-Json -Depth 12 | Set-Content "$groupRoot/group01-replacements.json"
$validation | Sort-Object { [int]$_.id } | ConvertTo-Json -Depth 12 | Set-Content "$groupRoot/group01-validation.json"

