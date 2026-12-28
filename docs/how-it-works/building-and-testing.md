# How building and testing work

## What you need installed

To build and test Specify you need the .NET 11 SDK and the .NET 10 runtime. The repository's `global.json` selects the .NET 11 SDK, which builds both .NET 10 and .NET 11 projects. The .NET 10 SDK cannot build a `net11.0` project, so it is not enough on its own. The .NET 10 runtime is needed to run the tests that target .NET 10; the .NET 11 SDK includes the .NET 11 runtime.

## What targets what

The two libraries, Specify and Specify.Autofac, target .NET 10 (`net10.0`) only. A .NET 10 library works in .NET 10 and .NET 11 projects, and Specify uses nothing that is new in .NET 11, so a separate .NET 11 build would ship the same code twice.

The test projects (`Specify.Tests`, `Specify.IntegrationTests` and the `Specify.Samples` project) target both `net10.0` and `net11.0`. The same tests therefore run once on each version, which shows that Specify works in a project on either one.

## Commands

Run these from the repository root.

```text
dotnet restore src/Specify.slnx
dotnet build src/Specify.slnx -c Release --no-restore
dotnet test src/Specify.slnx -c Release --no-build
dotnet pack src/Specify.slnx -c Release --no-build -o artifacts
```

`dotnet test` runs each test project twice, so its output shows every project once for `net10.0` and once for `net11.0`. `dotnet pack` produces the Specify and Specify.Autofac packages, each with a `lib/net10.0` folder.

The test projects use TUnit, which runs on Microsoft.Testing.Platform. `global.json` selects that platform as the test runner, and the samples project turns on NUnit's support for it, so one `dotnet test` command runs all three projects. The options are the platform's: `--report-trx` writes a TRX result file for each project and framework, and `--results-directory` says where to put them. The VSTest options `--logger` and `--filter` are not accepted.

To run some of the tests, name one test project and give TUnit a filter in the form `/assembly/namespace/class/test`, where `*` matches anything:

```text
dotnet test --project src/tests/Specify.Tests --treenode-filter "/*/*/UserStoryTests/*"
```

## What CI runs

The CI workflow runs on every pull request and on pushes to the main branches. It runs on both `ubuntu-latest` and `windows-latest`. Each job installs the SDK from `global.json` and the .NET 10 runtime, then restores, builds, tests and packs with the commands above. The test step adds `--report-trx --results-directory TestResults`, and the job uploads that folder.
