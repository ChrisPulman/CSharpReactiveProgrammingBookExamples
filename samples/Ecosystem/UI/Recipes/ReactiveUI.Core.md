# ReactiveUI.Core

Install `ReactiveUI.Core` at `26.0.1`. Track: lean.

```xml
<PackageReference Include="ReactiveUI.Core" Version="26.0.1" />
```

Standalone: Observe model state. Combined: Bind an activated registration screen.

Shipped target frameworks: net10.0, net11.0, net462, net472, net481, net8.0, net9.0. Choose a compatible application TFM; a neutral example does not verify mobile or desktop lifecycle behavior.

Producer: `src/ReactiveUI.Core/ReactiveUI.Core.csproj` from [26.0.1](https://github.com/reactiveui/ReactiveUI/releases/tag/26.0.1).

Evidence:

- [src/ReactiveUI.Core/ReactiveUI.Core.csproj](https://github.com/reactiveui/ReactiveUI/blob/26.0.1/src/ReactiveUI.Core/ReactiveUI.Core.csproj)
- [src/Directory.Build.props](https://github.com/reactiveui/ReactiveUI/blob/26.0.1/src/Directory.Build.props)
- https://www.nuget.org/packages/ReactiveUI.Core/26.0.1

Concrete example: `samples/Ecosystem/UI/Lifecycle/Registration.cs`.

Read companion-book chapter 27 and the [platform examples](../Platforms/README.md) for the ownership, startup sequence and verification limits.

Concrete Core-only composition: ../BindingRecipes/Core/Standalone.csproj implements the shipped IReactiveObject contract, composes AccountNamePolicy, and demonstrates a real PropertyChanged result in CoreComposition.Rename. See ../BindingRecipes/README.md for both-track binding composition.
