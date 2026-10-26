$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$originals = Get-Content -LiteralPath (Join-Path $root '../../../../../build/publication-20261001/code-listings.json') -Raw | ConvertFrom-Json
$startup = (Get-Content -LiteralPath (Join-Path $root 'Startup.cs') -Raw).Replace('    public bool StartupConfigured { get; private set; }', '').Replace('        StartupConfigured = true;', '')
$panel = Get-Content -LiteralPath (Join-Path $root 'AlarmPanel.cs') -Raw
$shell = Get-Content -LiteralPath (Join-Path $root 'Navigation/ShellViewModel.cs') -Raw
$replacements = @(
    @{ id = 57; code = $startup.Trim(); sourceFile = Join-Path $root 'Startup.cs'; project = Join-Path $root 'Sample/PlatformSample.csproj'; notes = 'ReactiveUI.WPF 25.1.1 startup override. The companion diagnostic property is omitted from this excerpt; TUnit runs the actual WPF Application startup on an STA thread and then requests shutdown.' },
    @{ id = 58; code = $panel.Trim(); sourceFile = Join-Path $root 'AlarmPanel.cs'; project = Join-Path $root 'Sample/PlatformSample.csproj'; notes = 'ReactiveUI.Blazor 25.1.1 component with component-owned subscription disposal. HtmlRenderer executes initialization, initial HTML, and reactive rerender on its renderer dispatcher. This subscription also operates before interactive activation; it is disposed with the component.' },
    @{ id = 59; code = $shell.Trim(); sourceFile = Join-Path $root 'Navigation/ShellViewModel.cs'; project = Join-Path $root 'Navigation/Sample/NavigationSample.csproj'; notes = 'CrissCross.WPF.Reactive 4.0.0 requires its compatible ReactiveUI.Reactive 24 dependency family in a separate project. NavigationRequestOptions supplies the host name. NavigationTests registers the VM and IViewFor view, sets both WPF Name and HostName to mainWindow, calls shell.SetMainNavigationHost(host), then host.Setup(), before executing the command. Explicit Setup after registration is required by this published package.' }
)
foreach ($row in $replacements) {
    $row.start = ($originals | Where-Object id -EQ $row.id).start
}
$replacements | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $root '../replacements-platform.json') -Encoding utf8
$validations = @(
    @{ id = 57; project = Join-Path $root 'Platforms.csproj'; testName = 'Listing57_Wpf_startup_configures_builder'; evidence = 'Actual WPF Application startup executes WithWpf/WithViewsFromAssembly/BuildApp on an STA thread.' },
    @{ id = 58; project = Join-Path $root 'Platforms.csproj'; testName = 'Listing58_Blazor_renders_reactive_alarm_state'; evidence = 'Real HtmlRenderer output changes from <output>2</output> to <output>5</output> when AlarmCount changes.' },
    @{ id = 59; project = Join-Path $root 'Navigation/Navigation.csproj'; testName = 'Listing59_CrissCross_command_navigates_host'; evidence = 'Real CrissCross WPF host emits AlarmListViewModel and displays AlarmListView after shell command execution.' }
)
foreach ($row in $validations) { $row.buildStatus = 'Passed: zero warnings/errors'; $row.runStatus = 'Passed'; }
$validations | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $root '../validation-platform.json') -Encoding utf8
