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

There is no constructor injection into scenarios from the container.
