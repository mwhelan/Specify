# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

_Planned for release as 4.0.0._

### Changed

- **Breaking:** Specify and Specify.Autofac now target .NET 10 (`net10.0`). .NET Standard 2.0 is no longer supported.
- **Breaking:** TestStack.BDDfy updated from 4.3.2 to 10.0.13.
- **Breaking:** DryIoc is now an ordinary package dependency (`DryIoc.dll` 6.0.0). Previously the DryIoc 4.5.1 source was compiled into `Specify.dll`. DryIoc types used in your bootstrapper, such as `DryIoc.Container` in `ConfigureContainer`, now come from the `DryIoc.dll` assembly.
- **Breaking:** Specify.Autofac now depends on Autofac 9.3.4 (was 6.0.0).
- **Breaking:** when building a scenario title for a nested scenario class, a custom BDDfy humanizer now receives each nesting level separately instead of the whole nested class name. Titles produced by the default humanizer are unchanged ("Parent + Child").
- Packages now include XML documentation, a readme, an SPDX licence expression (MIT), Source Link and symbol packages.
- Package versions are now derived from git tags.
- Specify is now built with the .NET 11 SDK, and its tests run on both .NET 10 and .NET 11. The packages still target .NET 10 (`net10.0`), so they work in .NET 10 and .NET 11 projects.
- **Breaking:** the default auto-mocking container now builds an unregistered concrete class for real, sealed or not. Interfaces are mocked, and so are abstract classes that have a public or protected parameterless constructor. A concrete class is built with the public constructor that has the most parameters Specify can supply, and one with no public constructor is no longer built. There is one instance for each test, and `The<T>()` returns the object the subject receives, whether it is asked for before or after the subject is created. Real instances that are disposable are disposed with the test's container. To mock a concrete class, set a mock yourself with `SetThe`. A class whose constructors all need something that cannot be supplied, such as a value type or a `string`, cannot be built; the exception names the class and the parameter.
- **Breaking:** in a test's container, the dependencies of a type registered with `Set<TService, TImplementation>()`, `Set<T>()` or `SetMultiple` are now mocked or built by the same rule as the subject's, and its constructor is chosen by that rule. A parameter with a default value gets the default when it cannot be supplied.
- **Breaking:** logging now goes through `Microsoft.Extensions.Logging`. Set `LoggerFactory` on your bootstrapper to receive Specify's log output. LibLog and its automatic detection of NLog, Serilog and log4net are gone. `IBootstrapSpecify` has a new `LoggerFactory` member.
- **Breaking:** the configuration class is looked for only in the test assembly, so a class in a referenced library is not found. To use one, declare a one-line public class in the test project that derives from it. Any public class that implements `IBootstrapSpecify`, is not abstract or open generic, and has a public parameterless constructor is now found, not only subclasses of `DefaultBootstrapper`. Two in one assembly is an error.
- **Breaking:** Specify.Autofac is used only when the test assembly declares a class that derives from `DefaultAutofacBootstrapper`.
- **Breaking:** a scenario now runs on the object the test runner created, not on a second copy resolved from the container, so scenario constructors are no longer filled from the container.
- **Breaking:** `AutoMockerFor<TSut>` takes the test assembly: `new AutoMockerFor<TSut>(GetType().Assembly)`.
- `Host.Configuration` is now a property and no longer starts Specify. It throws if Specify has not started, or has started for more than one test assembly.
- Specify now starts the first time a test in an assembly needs it, and a start-up failure is reported as `SpecifyStartupException` with its cause.

### Fixed

- The NSubstitute adapter now selects `Substitute.For<T>` by name. It previously took the first single-type-argument method it found, which could be `Substitute.ForPartsOf<T>`.
- Scenario titles no longer treat a `+` inside generic type arguments, or an escaped character in a type name, as a nesting separator.
- A dependency returned by `The<T>()` is now the same object whether it is requested before or after the subject is created.
- An unkeyed request for a type that has only keyed registrations now gets a mock, or a real instance of a concrete class, instead of failing to resolve.
- A disposable type registered by type in one test is no longer disposed when another test ends, and is disposed only once.
- A test project with no mocking library can now run scenarios. An interface or abstract class that nobody supplied gives a message that names it and lists the ways out.

### Removed

- The ASP.NET Core API sample (`src/Samples/AspNetCoreApi`). It remains available at the `v3.0.0` tag.
- Unused `.nuspec` files and `.pp` content files.
- The LibLog dependency.
- **Breaking:** `IConfigScanner`.
- **Breaking:** `ConfigScanner`.
- **Breaking:** `ConfigScannerFactory`.
- **Breaking:** `SpecifyConfigScanner`.
- **Breaking:** `SpecifyAutofacConfigScanner`.
- **Breaking:** `Specify.lib.AssemblyTypeResolver`.
- **Breaking:** `IFileSystem.GetAllTypesFromAppDomain`.
- **Breaking:** `FileSystem.GetAllTypesFromAppDomain`.
- **Breaking:** the `registerScenarios` parameter of `RegisterSpecify`.
- **Breaking:** the Microsoft.Extensions.DependencyModel dependency.

### Security

- Removing the Microsoft.Extensions.DependencyModel dependency also removes a transitive dependency on `System.Text.Encodings.Web` 4.7.1, which has a critical-severity advisory (GHSA-ghhp-997w-qr28).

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
