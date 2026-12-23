# Finding the configuration class

## Context

Specify searched every library the test project depended on for a configuration class.

## Decision

Only the public types of the test assembly are examined. A class counts if it implements `IBootstrapSpecify`, is not abstract or open generic, and has a public parameterless constructor. None means `DefaultBootstrapper`; two or more is an error.

## Why

Scanning every referenced library is slow, depends on load order, needed an extra package, and let a class in an unrelated library change how tests run. The test assembly is known from the test object.

## Alternatives considered

- An assembly-level attribute naming the class: explicit, but one more thing to write. It may be added later.
- A source generator.
- Keeping the scan.

## Consequences

The Autofac add-on and shared configuration classes need a one-line class in the test project.
