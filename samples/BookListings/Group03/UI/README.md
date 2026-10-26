# UI listings 57–65

Each project is independently runnable with `dotnet run --project <project>`; the executable is a TUnit teaching harness. Use SDK 10.0.401 from `samples/BookListings/global.json` by running commands under this directory.

Core demonstrates generated ReactiveUI/Binding properties, live bounded DynamicData state, the generated Refit HTTP boundary, an actual Akavache SQLite cache, and a lean signal subscription adapted and owned by the UI. Its handler is a deterministic in-process HTTP transport, with successful, rejected and malformed JSON responses.

Validation uses ReactiveUI.Validation 8.1.0 and ReactiveUI 26.0.1. Its separate teaching harness registers core services and demonstrates invalid → valid → invalid transitions.

The Platform projects document their specific WPF, Blazor and CrissCross version choices in their listing sources. The tests are executable companion context; manuscript replacements contain teaching code, not test scaffolding.
