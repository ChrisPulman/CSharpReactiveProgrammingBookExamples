# ReactiveUI.Testing

Install `ReactiveUI.Testing` at `26.0.1`. Track: lean.

```xml
<PackageReference Include="ReactiveUI.Testing" Version="26.0.1" />
```

Standalone: Control execution context. Combined: Test the activated screen.

Shipped target frameworks: net10.0, net11.0, net462, net472, net481, net8.0, net9.0. Choose a compatible application TFM; a neutral example does not verify mobile or desktop lifecycle behavior.

Producer: `src/ReactiveUI.Testing/ReactiveUI.Testing.csproj` from [26.0.1](https://github.com/reactiveui/ReactiveUI/releases/tag/26.0.1).

Evidence:

- [src/ReactiveUI.Testing/ReactiveUI.Testing.csproj](https://github.com/reactiveui/ReactiveUI/blob/26.0.1/src/ReactiveUI.Testing/ReactiveUI.Testing.csproj)
- [src/Directory.Build.props](https://github.com/reactiveui/ReactiveUI/blob/26.0.1/src/Directory.Build.props)
- https://www.nuget.org/packages/ReactiveUI.Testing/26.0.1

Concrete example: `samples/Ecosystem/UI/Lifecycle.Tests/RegistrationTests.cs`.

Read companion-book chapter 27 and the [platform examples](../Platforms/README.md) for the ownership, startup sequence and verification limits.
