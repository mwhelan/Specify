# Working on Specify

Specify is a .NET testing library built on BDDfy. It runs one class per scenario and creates the class under test, with its dependencies, from a DryIoc or Autofac container, using a mocking library when the test project has one.

This repository is public.

## Layout of `src`

- `app/Specify` and `app/Specify.Autofac`: the two packages.
- `tests/Specify.Tests`: unit tests. `tests/Specify.IntegrationTests`: container and mocking library tests.
- `tests/Specify.NoMockingLibrary.Tests`: tests of a project with no mocking library. It must never reference one, directly or through another project.
- `Samples/Specify.Samples`: example specifications, also run as tests.
- `Specify.slnx`: the solution.

## Build and test

Run from the repository root. See `docs/how-it-works/building-and-testing.md` for the SDKs needed.

```text
dotnet restore src/Specify.slnx
dotnet build src/Specify.slnx -c Release --no-restore
dotnet test src/Specify.slnx -c Release --no-build
```

## Changing behaviour

Before changing behaviour, read `docs/design-decisions/`.

A behaviour change comes with:

1. a failing test first,
2. an entry in `CHANGELOG.md` (mark breaking changes, and add them to the migration guide),
3. the user documentation page it affects, under `docs/`,
4. a new or updated design decision page.

## Files

Keep each file's line endings. `.gitattributes` sets them: C#, Markdown, project and text files are CRLF in the working tree.
