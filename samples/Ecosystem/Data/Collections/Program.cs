using Book.Data;

Console.WriteLine($"DynamicData valid unique tags: {CollectionLessons.DynamicCache()}");
Console.WriteLine($"ReactiveList lean append count: {CollectionLessons.LeanList()}");
Console.WriteLine($"ReactiveList Rx append count: {CollectionLessons.ReactiveList()}");
Console.WriteLine($"Integrated replacement latest value: {CollectionLessons.Telemetry().Single().Value}");
