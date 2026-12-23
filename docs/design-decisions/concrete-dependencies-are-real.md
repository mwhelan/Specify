# Concrete dependencies are real

## Context

The auto-mocking container replaced a concrete dependency with a mock unless the class was sealed.

## Decision

Interfaces are mocked, and so are abstract classes with a public or protected parameterless constructor, because a mock is created with no constructor arguments. A concrete class, sealed or not, is built for real by the public constructor with the most parameters that can all be supplied by these rules. What a test sets always wins. Value types and strings are not supplied.

There is one instance per test, however it is first reached. The test's container registers, owns and disposes what it builds automatically; the application container never holds it. Asking whether a type can be supplied, preparing its mocks and building it all use the same constructor. A parameter with a default value can always be supplied.

A type that a test registers by type follows the same rule: DryIoc is told which constructor to use, its dependencies are prepared however it is reached, including in a collection, and the test's container disposes it. A registration in the application container, and one made with an instance or a delegate, keeps DryIoc's own behaviour.

## Why

A real concrete class is what production gives the subject, so the test exercises real behaviour. A mock of a concrete class silently skips that behaviour and only works for virtual members. Sealed classes were already built for real, so the old rule depended on a keyword that has nothing to do with testing.

## Alternatives considered

- Mock every class that is not sealed (the previous rule).
- Mock nothing automatically.

## Consequences

A test that wants a mock of a concrete class sets one. A concrete class that needs a primitive or a string in every constructor must be set, and so must one with no public constructor. Real disposable instances are disposed with the test's container. The container disposes them itself, because the singleton scope that DryIoc clones for each test shares its list of disposables between tests. A class that the test's own code resolves straight from DryIoc is outside the one-instance rule.
