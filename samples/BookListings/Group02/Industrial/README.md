The Industrial project pins IoT-Driver.SerialPortRx.Reactive and
IoT-Driver.ModbusRx.Reactive 2.0.0. It runs TCP loopback, the production SerialPortRx
wrapper using InMemoryPortRxPair, MQTT broker roundtrip, Modbus master/slave,
HashTableRx, quaternary secondary indexes, and serial driver lifecycle.
The nested S7/BookListing39.csproj pins IoT-Driver.S7PlcRx.Reactive 2.0.0 and observes
typed logical tags against a managed S7 protocol simulator on loopback port 102.
Copied simulator source comes from ChrisPulman/IoT-DriverCore commit
de14681642929f31f65b555864f2a0f4002d58be, src/MockS7Plc; source files retain
the original MIT attribution, and IoT-DriverCore-LICENSE carries the matching license.
Hardware is optional: SERIAL_PORT opts
into a serial device and PLC_IP opts into a real S7 PLC; these branches require suitable
hardware and their physical communications have not been verified here.

Run each project with dotnet run --project <project> -- --coverage
--coverage-output-format cobertura --coverage-settings <directory>/coverage.runsettings
--results-directory <directory>/TestResults.

Use the commands above to generate test and coverage reports for your checkout.
Industrial passed 7/7 TUnit tests; S7 passed 1/1. Both builds had zero warnings/errors.
Mtpunittestmcp inspected Industrial at 90.48% line / 78.57% branch coverage and
BookListing39 at 60.13% / 47.98% including the general simulator's unused fault paths.
No coverage exclusions or warning suppressions were added.

