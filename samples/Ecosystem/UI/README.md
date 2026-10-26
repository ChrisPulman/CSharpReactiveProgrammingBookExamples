# ReactiveUI platform and generator examples

The family solution pins ReactiveUI 26.0.1, ReactiveUI.Binding 9.1.0, ReactiveUI.SourceGenerators 4.2.0, ReactiveUI.Validation 8.1.0 and ReactiveUI.Avalonia 12.1.6, choosing the lean or Reactive variant for each example.

```powershell
dotnet restore UI.slnx --locked-mode --disable-parallel
dotnet build UI.slnx --configuration Release --no-restore -warnaserror -m:1 --disable-build-servers
dotnet test --solution UI.slnx --configuration Release --max-parallel-test-modules 1
```

`Platforms` contains paired WPF, Windows Forms, Blazor, Avalonia, Drawing and Blend library examples. `BindingRecipes` isolates binding-platform packages in standalone projects and combines them with the corresponding counter view models in its Combined projects. `Generators` demonstrates generated properties, commands and bindings. Registration form tests cover validation state and disposal. Package-specific Recipes record startup, ownership and the host needed to execute each variant.

Native MAUI, Uno, WinUI and Android fragments use `.cs.txt` to keep workload-dependent source distinct from the desktop solution. They must be added to a compatible native host before execution. A successful desktop library build establishes compilation, not live GUI rendering or mobile execution.
