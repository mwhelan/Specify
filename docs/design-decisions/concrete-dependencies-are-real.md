# Concrete dependencies are real

## Context

The auto-mocking container replaced a concrete dependency with a mock unless the class was sealed.

## Decision

Interfaces and abstract classes are mocked. A concrete class, sealed or not, is built for real, with its constructor parameters filled by the same rule. There is one instance per test. What a test sets always wins. Value types and strings are not supplied.

## Why

A real concrete class is what production gives the subject, so the test exercises real behaviour. A mock of a concrete class silently skips that behaviour and only works for virtual members. Sealed classes were already built for real, so the old rule depended on a keyword that has nothing to do with testing.

## Alternatives considered

- Mock every class that is not sealed (the previous rule).
- Mock nothing automatically.

## Consequences

A test that wants a mock of a concrete class sets one. A concrete class that needs a primitive or a string must be set. Real disposable instances are disposed with the test's container.
