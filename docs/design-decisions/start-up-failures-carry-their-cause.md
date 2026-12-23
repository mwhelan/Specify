# Start-up failures carry their cause

## Context

Start-up ran in a static constructor.

## Decision

Specify starts lazily, once per test assembly. A failure is thrown as `SpecifyStartupException`, with the cause as its inner exception, to every test in the assembly. Nothing is retried.

## Why

A static constructor wraps any failure in `TypeInitializationException`, and every later test shows the wrapper. A lazy start reports the cause each time.

## Alternatives considered

- Keeping the static constructor.
- Retrying start-up for each test, which would repeat side effects such as per-application actions.

## Consequences

`Host.Configuration` no longer starts Specify.
