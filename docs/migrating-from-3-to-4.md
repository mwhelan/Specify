# Migrating from 3 to 4

Each section here is one breaking change in 4.0.0: what changed, and what to do. The [changelog](https://github.com/mwhelan/Specify/blob/master/CHANGELOG.md) lists everything else.

## .NET 10

Specify and Specify.Autofac target `net10.0` only. .NET Standard 2.0 is no longer supported.

**What to do:** move your test projects to .NET 10 or later.

## BDDfy 10

TestStack.BDDfy was updated from 4.3.2 to 10.0.13.

**What to do:** update any code of yours that uses BDDfy types directly.

## DryIoc is a package

DryIoc was compiled into `Specify.dll`; it is now the `DryIoc.dll` package, version 6.0.0.

**What to do:** rebuild. If your configuration class uses DryIoc types, check it against DryIoc 6.

## Autofac 9

Specify.Autofac depends on Autofac 9.3.4 (was 6.0.0).

**What to do:** update your Autofac registrations if Autofac's own changes affect them.

## Nested scenario titles and custom humanizers

A custom BDDfy humanizer now receives each nesting level of a scenario class separately.

**What to do:** check a custom humanizer. The default humanizer gives the same titles as before.

## Concrete classes are built for real

The auto-mocking container used to mock some concrete classes. Now it mocks only interfaces and abstract classes, and builds concrete classes for real with a public constructor. A class whose constructors are all private or internal is no longer built, and neither is a mock of an abstract class that has no public or protected parameterless constructor. Real disposable instances are disposed with the test's container.

**What to do:** where a test relied on a mock of a concrete class, set one before the subject is first used:

```csharp
SetThe(Substitute.For<Publisher>());
```

If a concrete class has no public constructor, or each of them needs a value type or a `string`, set an instance of it. Do the same for an abstract class that cannot be mocked.

## Types you register by type

This covers `SetThe<TService, TImplementation>()`, `SetThe<T>()` and `SetMultiple` in a test. The dependencies of the registered type are now mocked or built by the same rules as the subject's: a concrete dependency is the same object `The<T>()` returns. Its constructor is chosen by those rules too, so it is the public constructor with the most parameters that can all be supplied, which may not be the one that ran before. A parameter with a default value gets the default when it cannot be supplied. Registrations in your configuration class are not affected.

**What to do:** where a test relied on a particular constructor, or on a dependency of its own for the registered type, build the object in the test and set the instance with `SetThe`.

## Logging

Logging goes through `Microsoft.Extensions.Logging`. LibLog and its automatic detection of NLog, Serilog and log4net are gone, and `IBootstrapSpecify` has a new `LoggerFactory` member.

**What to do:** set `LoggerFactory` in your configuration class. See [How logging works](how-it-works/logging.md).

## The configuration class must be in the test assembly

Specify no longer searches the libraries your test project references. In the test assembly, any public class that implements `IBootstrapSpecify`, is not abstract or open generic, and has a public parameterless constructor is found. Two is an error.

**What to do:** if your configuration class lives in a shared library, declare a class in the test project that derives from it: `public class SpecifyConfig : SharedConfiguration { }`. If a test assembly has two, keep one.

## The Autofac add-on must be asked for

Referencing Specify.Autofac no longer selects it.

**What to do:** declare a public class in the test project that derives from `DefaultAutofacBootstrapper`.

## A scenario runs on the test runner's object

Specify used to resolve a second copy of the scenario class from the container. It now runs the object the test runner created.

**What to do:** remove constructor parameters from scenario classes, and ask for what you need with `The<T>()` in a step.

## `AutoMockerFor<TSut>` takes the test assembly

The parameterless constructor is gone, because the configuration to use depends on the assembly.

**What to do:** write `new AutoMockerFor<TSut>(GetType().Assembly)`. `TestsFor<TSut>` already does.

## The configuration scanners are removed

`IConfigScanner`, `ConfigScanner`, `ConfigScannerFactory`, `SpecifyConfigScanner`, `SpecifyAutofacConfigScanner`, `Specify.lib.AssemblyTypeResolver`, `IFileSystem.GetAllTypesFromAppDomain` and `FileSystem.GetAllTypesFromAppDomain` are gone.

**What to do:** delete code that used them. To choose a configuration, declare the class in the test project.

## `registerScenarios` is removed

`RegisterSpecify` no longer registers scenario classes, so it has no `registerScenarios` parameter.

**What to do:** remove the argument. If your own code resolves a scenario class from the container, register that class yourself.

## Microsoft.Extensions.DependencyModel is no longer a dependency

**What to do:** nothing, unless your project relied on receiving it through Specify. If it did, reference the package yourself.

## Also worth knowing

These are not listed as breaking changes, but you may notice them.

- `Host.Configuration` is a property that no longer starts Specify, and throws if no test assembly, or more than one, has started. Code compiled against 3.x must be rebuilt.
- A start-up failure is a `SpecifyStartupException` rather than a `TypeInitializationException`. See [How Specify starts](how-it-works/start-up.md).
