# Logical tag simulator

Run `dotnet run --project IoT.csproj` from this directory. The example uses published `IoT-Driver.Core` 2.0.0 and no equipment. It writes/reads 1450 rpm through a typed logical key, then reports a scripted read failure.

`PumpSimulator` composes a memory image, explicitly little-endian Int32 codec, transport address and transfer planner. Swap the logical client at an application boundary to commission a real driver; the codec/address of this simulator is deliberately its own memory format.

Run tests with `dotnet run --project ../IoT.Tests/IoT.Tests.csproj -- --coverage --coverage-output-format cobertura`. TUnit verifies round trips, fault preservation and unknown-name errors. Cancel async observations and dispose driver subscriptions when the owning application component stops.
