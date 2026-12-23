# Scenarios run on the test runner's object

## Context

`Specify()` resolved a second object of the scenario's class from the application container and ran that one.

## Decision

The object the test runner created is the one that runs.

## Why

There is one object per test, state the runner put on it is seen, the constructor runs once, and newer test frameworks that build test objects themselves keep working.

## Alternatives considered

Keeping the copy.

## Consequences

Specify used to build a second scenario object from its container, which allowed a scenario's constructor to be filled from the container: constructor injection into the scenario class. That was a deliberate feature, and this decision removes it.

Instead, ask for what the scenario needs inside it, with `The<T>()` or `Container.Get<T>()` in a step.

The feature may return, most likely through the test framework's own way of constructing test classes where it has one, or with a parameterless constructor alongside.
