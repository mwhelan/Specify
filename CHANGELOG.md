# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

_Planned for release as 4.0.0._

### Added

- A `MockingPolicy` setting on `DefaultBootstrapper` for what the default auto-mocking container mocks. `MockingPolicy.AbstractionsOnly` mocks interfaces and abstract classes and builds every other class for real. The default, `MockingPolicy.AbstractionsAndClasses`, also mocks any class that is not sealed. Under `AbstractionsOnly`, a class that is not registered and that the container builds for real as a dependency is one object per test, so `The<T>()` returns the object the system under test was given. As before, the container does not dispose it.

### Changed

- **Breaking:** Specify and Specify.Autofac now target .NET 10 (`net10.0`). .NET Standard 2.0 is no longer supported.
- **Breaking:** TestStack.BDDfy updated from 4.3.2 to 10.0.13.
- **Breaking:** DryIoc is now an ordinary package dependency (`DryIoc.dll` 6.0.0). Previously the DryIoc 4.5.1 source was compiled into `Specify.dll`. DryIoc types used in your bootstrapper, such as `DryIoc.Container` in `ConfigureContainer`, now come from the `DryIoc.dll` assembly.
- **Breaking:** Specify.Autofac now depends on Autofac 9.3.4 (was 6.0.0).
- **Breaking:** when building a scenario title for a nested scenario class, a custom BDDfy humanizer now receives each nesting level separately instead of the whole nested class name. Titles produced by the default humanizer are unchanged ("Parent + Child").
- Microsoft.Extensions.DependencyModel updated from 3.1.6 to 10.0.15.
- Packages now include XML documentation, a readme, an SPDX licence expression (MIT), Source Link and symbol packages.
- Package versions are now derived from git tags.
- Specify is now built with the .NET 11 SDK, and its tests run on both .NET 10 and .NET 11. The packages still target .NET 10 (`net10.0`), so they work in .NET 10 and .NET 11 projects.
- **Breaking:** with the default auto-mocking container, `The<T>()` now returns a mock for an unregistered abstract or non-sealed class. It is the same mock the subject receives for a constructor dependency of that type. Previously, asking for a concrete class before the subject was created built a real instance while the subject was later given a separate mock, and an unregistered abstract class could not be resolved at all. To get a real instance, register it first with `SetThe`.
- **Breaking:** logging now goes through `Microsoft.Extensions.Logging`. Set `LoggerFactory` on your bootstrapper to receive Specify's log output. LibLog and its automatic detection of NLog, Serilog and log4net are gone. `IBootstrapSpecify` has a new `LoggerFactory` member.

### Fixed

- The NSubstitute adapter now selects `Substitute.For<T>` by name. It previously took the first single-type-argument method it found, which could be `Substitute.ForPartsOf<T>`.
- Scenario titles no longer treat a `+` inside generic type arguments, or an escaped character in a type name, as a nesting separator.
- An auto-mocked dependency returned by `The<T>()` is now the same object whether it is requested before or after the subject is created.
- An unkeyed request for a type that has only keyed registrations now gets an auto-mock instead of failing to resolve.
- Sealed classes that need each other, or a sealed class that needs itself, no longer end the test run with a stack overflow; the container reports the error.
- Disposing a scenario's container no longer disposes application-wide singletons or another scenario's objects. The exception is an instance registered on the application container through a singleton delegate: it is still disposed when the first of the scenarios that resolved it is disposed, unless the application container resolved it before the scenario's container was created. Registering it with DryIoc's `RegisterInstance` avoids that.

### Removed

- The ASP.NET Core API sample (`src/Samples/AspNetCoreApi`). It remains available at the `v3.0.0` tag.
- Unused `.nuspec` files and `.pp` content files.
- The LibLog dependency.

### Security

- The Microsoft.Extensions.DependencyModel update removes a transitive dependency on `System.Text.Encodings.Web` 4.7.1, which has a critical-severity advisory (GHSA-ghhp-997w-qr28).

## [3.0.0] - 2020-11-08

- Nested scenario classes now include the parent class names in the scenario title.
- The scenario title is a configurable function, and the scenario number can be overridden.
- Per-application-domain and per-scenario actions were removed from the bootstrapper in favour of actions in the IoC container.
- Specify and Specify.Autofac target .NET Standard 2.0.
- A DryIoc container was added.
- Specify.Autofac was upgraded to Autofac 6.

Summarised from the commit history; see the [commits](https://github.com/mwhelan/Specify/commits/v3.0.0) for detail.

## [2.0.0]


### Scenarios
Added convenience methods to IScenario interface and ScenarioFor implementation that alias the Container:

    void SetThe<T>()
        where T :  class;
    void SetThe<TService, TImplementation>()
        where TService :  class
        where TImplementation :  class, TService;
    T SetThe<T>(T valueToSet, string key = null)
        where T :  class;
    T The<T>(string key = null)
        where T :  class;
    object The(System.Type serviceType, string key = null);

### Extension Methods

Split some of TypeExtensions out into ScenarioExtensions

	public class static ScenarioExtensions
    {
        public static bool IsScenario(this System.Type type) { }
        public static bool IsStoryScenario(this System.Type type) { }
        public static bool IsStoryScenario(this Specify.IScenario specification) { }
        public static bool IsUnitScenario(this System.Type type) { }
        public static bool IsUnitScenario(this Specify.IScenario specification) { }
    }

Added new StringExtensions class.

	public class static StringExtensions
    {
        public static string ToTitleCase(this string input) { }
    }

### Actions

- Renamed IScenarioActions to `IScenarioAction` and IPerAppDomainActions to `IPerApplicationAction`.
- Changed IScenarioAction `Before` method parameter from IContainer to `IScenario<TSut>`. 

### Bootstrapper
Replaced `IBootstrapSpecify` `GetMockFactory` delegate with simple `MockFactory` property.

### Mock Factories
Added the `MockTypeName` property for the name of the type in the mock provider used for creating mocks.

Added the `IsProviderAvailable` and `MockProviderName` properties to the `IMockFactory` interface.

	bool IsProviderAvailable { get; }
    string MockProviderName { get; }

[Unreleased]: https://github.com/mwhelan/Specify/compare/v3.0.0...HEAD
[3.0.0]: https://github.com/mwhelan/Specify/releases/tag/v3.0.0
