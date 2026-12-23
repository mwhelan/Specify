# Working without a mocking library

## Context

A test project that referenced no mocking library could not run a single scenario.

## Decision

Concrete classes are built for real, by the same rule as with a mocking library, with no interface or abstract class treated as mockable. An interface or abstract class that nobody supplied stops the test with a message naming it, the subject, the ways out and the configuration in use.

## Why

A library should run with its minimum dependencies, and should fail by saying what is missing.

## Alternatives considered

- A built-in do-nothing stand-in for interfaces. Rejected: a test could pass or fail for reasons nobody can see, and the stand-in cannot be configured or checked.
- Leaving the container's raw error.

## Consequences

The same rule holds in both modes for concrete classes. A test project without a mocking library supplies its own interfaces. A test project that references no mocking library (`Specify.NoMockingLibrary.Tests`) guards this.
