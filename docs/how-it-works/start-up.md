# How Specify starts

## When it starts

Specify starts lazily: the first time a test from a test assembly needs it. That is the first `Specify()` call on a scenario, or the first `BaseSetup()` of a `TestsFor<TSut>` test. A test assembly is the assembly that contains the test class being run.

It starts once for each test assembly in a process. Tests that run in parallel and arrive together start it once between them; the others wait.

## How it finds the configuration class

Specify looks only at the public types of the test assembly. A configuration class is a class that:

- implements `IBootstrapSpecify` (usually by deriving from `DefaultBootstrapper`),
- is not abstract or open generic, and
- has a public parameterless constructor.

| Number found | What happens |
|---|---|
| None | `DefaultBootstrapper` is used |
| One | It is used |
| Two or more | Start-up fails, naming all of them |

A configuration class in a library that the test project references is not found. To share one between test projects, put it in the library and declare a class in each test project that derives from it:

```csharp
public class SpecifyConfig : SharedTestConfiguration
{
}
```

`SharedTestConfiguration` must not be sealed, and it can be abstract.

## What it does then

1. Creates the configuration class.
2. Calls `InitializeSpecify()`, which hands the logger factory to Specify, configures BDDfy and builds the application container.
3. Runs the `Before` method of each per-application action, in `Order`.

The per-application `After` methods run when the process unloads, for the assemblies that started successfully.

Once a configuration has been initialised, `Host.Configuration` returns it. Reading that property does not start Specify. It throws an `InvalidOperationException` if Specify has not started, or if it has started for more than one test assembly.

BDDfy's configuration and Specify's logger factory are shared by the whole process, so where several test assemblies run in one process, the one that started last wins for those.

## When start-up fails

Anything that goes wrong while finding, creating or initialising the configuration, or in a per-application `Before` action, is thrown as `Specify.Exceptions.SpecifyStartupException`. The cause is its inner exception. Start-up is not retried: every test in the assembly fails with the same exception.

For example, a `ConfigureContainer` method that throws gives:

```text
Specify.Exceptions.SpecifyStartupException: Specify could not start for the test assembly Shop.Tests. The configuration class is Shop.Tests.SpecifyConfig.
InvalidOperationException: The test database connection string is missing.
 ---> System.InvalidOperationException: The test database connection string is missing.
```

A start-up failure is not written to Specify's log, because the failure can happen before there is a logger.
