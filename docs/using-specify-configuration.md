# Configuration

Specify works without any configuration. To change how it behaves, add a configuration class to your test project: a public class that derives from `DefaultBootstrapper`.

```csharp
using Specify.Configuration;

public class SpecifyConfig : DefaultBootstrapper
{
    public SpecifyConfig()
    {
        HtmlReport.ReportHeader = "Contoso University";
        HtmlReport.ReportDescription = "Unit Specifications";
    }
}
```

## How the configuration class is found

Specify looks for it among the public types of the test assembly only. A class counts if it is public, implements `IBootstrapSpecify`, is not abstract or open generic, and has a public parameterless constructor. With none, `DefaultBootstrapper` is used. With two or more, start-up fails and names them. A class in a referenced library is not found; declare a class in the test project that derives from it.

[How Specify starts](how-it-works/start-up.md) describes this in full.

## The default container

The default container is [DryIoc](https://github.com/dadhi/DryIoc). Specify builds one application container for the test assembly, and each test gets a container of its own created from it. Override `ConfigureContainer` to register the services that every test should have.

```csharp
using DryIoc;
using Specify.Configuration;

public interface IClock
{
    System.DateTime Now { get; }
}

public class SystemClock : IClock
{
    public System.DateTime Now => System.DateTime.Now;
}

public class SpecifyConfig : DefaultBootstrapper
{
    public override void ConfigureContainer(Container container)
    {
        container.Register<IClock, SystemClock>(Reuse.Singleton);
    }
}
```

What the container gives the subject for each kind of dependency is described in [System Under Test](concepts-system-under-test.md#what-the-subject-is-given).

## Mocking libraries

Specify looks for a mocking library in this order and uses the first one it finds: NSubstitute, FakeItEasy, Moq. It then supplies a mock for each interface or abstract class that nobody else has supplied.

To choose a different one, for example when another package brings NSubstitute into a project whose tests use Moq, set `MockFactory`:

```csharp
using Specify.Configuration;
using Specify.Mocks;

public class SpecifyConfig : DefaultBootstrapper
{
    public SpecifyConfig()
    {
        MockFactory = new MoqMockFactory();
    }
}
```

For another mocking library, implement `IMockFactory` (`MockProviderName`, `IsProviderAvailable` and `CreateMock`) and set it the same way.

### With no mocking library

Specify works without one. Concrete classes are built for real. An interface or abstract class that nobody has supplied stops the test with an `InterfaceResolutionException` that names it. Set an instance in the test, register an implementation in the configuration class, or add one of the mocking libraries.

## The Autofac add-on

The [Specify.Autofac](https://www.nuget.org/packages/Specify.Autofac/) package uses Autofac as the container. Referencing the package is not enough: declare a public class in the test project that derives from `DefaultAutofacBootstrapper`.

```csharp
using Autofac;
using Specify.Autofac;

public class OrderService
{
}

public class SpecifyConfig : DefaultAutofacBootstrapper
{
    public override ContainerBuilder ConfigureContainerForApplication()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<OrderService>();
        return builder;
    }
}
```

With a mocking library, this container builds concrete classes for real and mocks unregistered interfaces. Without one, register everything the test asks for, including the subject. Autofac containers cannot be changed once built, so `SetThe` is not supported: register what you need in `ConfigureContainerForApplication`.

## Html Report

Configure the BDDfy HTML report with the `HtmlReport` property in the constructor. It extends BDDfy's `DefaultHtmlReportConfiguration`, and adds `ReportType`, which is `Classic` or `Metro`.

```csharp
using Specify.Configuration;

public class SpecifyConfig : DefaultBootstrapper
{
    public SpecifyConfig()
    {
        HtmlReport.ReportType = HtmlReportConfiguration.HtmlReportType.Metro;
        HtmlReport.OutputFileName = "metro.html";
    }
}
```

## Logging

Set `LoggerFactory` to the logger factory your application already uses, and `LoggingEnabled` to `true` to log every scenario and step. See [How logging works](how-it-works/logging.md).

## Per-application actions

An action that runs once for the test assembly: `Before` when Specify starts, `After` when the process unloads. Implement `IPerApplicationAction` and register it in `ConfigureContainer`.

```csharp
using DryIoc;
using Specify.Configuration;

public class RebuildDatabaseAction : IPerApplicationAction
{
    public int Order { get; set; }

    public void Before()
    {
        // rebuild the database
    }

    public void After()
    {
    }
}

public class SpecifyConfig : DefaultBootstrapper
{
    public override void ConfigureContainer(Container container)
    {
        container.Register<IPerApplicationAction, RebuildDatabaseAction>();
    }
}
```

## Per-scenario actions

An action that runs before and after each scenario it applies to. `Before` receives the scenario, whose `Container` is the test's own.

```csharp
using System;
using DryIoc;
using Specify;
using Specify.Configuration;

public class ResetDatabaseAction : IPerScenarioAction
{
    public int Order { get; set; }

    public bool ShouldExecute(Type type) => type.IsStoryScenario();

    public void Before<TSut>(IScenario<TSut> scenario) where TSut : class
    {
        // reset the data
    }

    public void After()
    {
    }
}

public class SpecifyConfig : DefaultBootstrapper
{
    public override void ConfigureContainer(Container container)
    {
        container.Register<IPerScenarioAction, ResetDatabaseAction>();
    }
}
```
