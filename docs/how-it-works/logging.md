# How logging works

Specify writes its log output through `Microsoft.Extensions.Logging`. It never chooses a logging framework itself: it writes to the `ILoggerFactory` you give it, and if you give it none, nothing is logged anywhere.

## Giving Specify a logger

Set the `LoggerFactory` property on your bootstrapper. Any `ILoggerFactory` works, so you can pass the one your application already builds for Serilog, NLog, the console or anything else.

This example writes to the console, so it needs the `Microsoft.Extensions.Logging.Console` package. Most of what Specify logs is at Debug level, so it sets the minimum level to Debug; without that, the console logger shows only Information and above.

```csharp
using Microsoft.Extensions.Logging;
using Specify.Configuration;

public class SpecifyConfig : DefaultBootstrapper
{
    public SpecifyConfig()
    {
        LoggerFactory = Microsoft.Extensions.Logging.LoggerFactory.Create(builder => builder
            .AddConsole()
            .SetMinimumLevel(LogLevel.Debug));
        LoggingEnabled = true;
    }
}
```

Inside the bootstrapper, `LoggerFactory` on its own means the property, so the `Create` call names the `Microsoft.Extensions.Logging.LoggerFactory` class in full.

The property starts as `NullLoggerFactory.Instance`, and setting it to `null` puts that default back.

Inside Specify, every class gets its logger from one internal logging gateway. When Specify starts, the first thing the bootstrapper does is hand its `LoggerFactory` to that gateway. From then on, each log call asks the factory for a logger, so the factory decides what is kept and where it goes.

## What Specify logs

- **Debug, while starting:** which bootstrapper, application container and scenario container it is using, the per-application and per-scenario actions it found, and whether `LoggingEnabled` is on. It also logs each action as it runs. These entries use the full type name of the class that wrote them as their category, such as `Specify.Configuration.BootstrapperBase`.
- **Error, when a type cannot be resolved or registered:** the message names the type, the same way the exception's message does.

## What LoggingEnabled adds

`LoggingEnabled` is off by default. When it is on, Specify adds a step to BDDfy's pipeline that logs each scenario after it runs, in the category `Specify`:

- one **Information** entry per scenario, with its title, result and duration;
- one **Debug** entry per step, with its title, result and duration;
- one **Error** entry per failed step, carrying the step's exception, with the exception's message as its text.

The entries are structured: the values arrive as named properties, such as `ScenarioTitle`, `StepTitle` and `DurationMilliseconds`, so a structured logging framework can filter and query them.

## Start-up and logging

Specify [starts](start-up.md) when the first test in a test assembly needs it, and handing the configuration's `LoggerFactory` to the logging gateway is one of the first things it does. A failure before that, while finding or creating the configuration class, is not logged: it reaches you as a `SpecifyStartupException`.
