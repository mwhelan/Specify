This is a term from the book [xUnit Patterns](http://xunitpatterns.com/), by Gerard Meszaros.

> The "system under test". It is short for "whatever thing we are testing" and is always defined from the perspective of the test. When we are writing unit tests the system under test (SUT) is whatever class (a.k.a. CUT), object (a.k.a. OUT) or method(s) (a.k.a. MUT) we are testing; when we are writing customer tests, the SUT is probably the entire application (a.k.a. AUT) or at least a major subsystem of it. The parts of the application that we are not verifying in this particular test may still be involved as a depended-on component (DOC).

Also known as 

- Application Under Test (AUT)
- Method Under Test (MUT)
- Class Under Test (CUT)

Erik Dietrich describes the SUT as [Target](http://www.daedtech.com/test-readability-best-of-all-worlds/).

## What the subject is given

Specify creates the subject the first time you use `SUT`. For each constructor parameter, and for anything you ask for with `The<T>()`, the default DryIoc container gives:

| The type asked for | With a mocking library | With no mocking library |
|---|---|---|
| Interface | A mock | An error, unless you supply one |
| Abstract class with a public or protected parameterless constructor | A mock | An error, unless you supply one |
| Any other abstract class | An error, unless you supply one | An error, unless you supply one |
| Concrete class, sealed or not | A real instance, built by the container | A real instance, built by the container |
| Value type or `string` | Not supplied | Not supplied |

A real instance has its own constructor parameters filled by the same rules. Specify uses the public constructor with the most parameters among those it can supply in full, so a class with a shorter constructor that can be supplied is still built. A parameter with a default value can always be supplied: it gets the default if nothing else is available. A class with no public constructor is not built.

The same rules apply to a type you register for the test with `SetThe<TService, TImplementation>()`, `SetThe<T>()` or `SetMultiple`, including when it is reached in a collection. A registration in your configuration class keeps DryIoc's own behaviour.

Each test has one instance of each concrete class: `The<Foo>()` returns the object the subject was given, whether you ask before or after the subject is created, and so does a `Lazy<Foo>`, a `Func<Foo>` or a class you registered that takes a `Foo`. The next test gets a new one. Real instances that are disposable are disposed with the test's container. This covers what Specify can see from constructors: it does not cover a class that your own code asks the DryIoc container for, through `IResolver` or in a delegate registration.

When no constructor can be supplied, for example because one needs a value type or a `string`, the error names the class and the parameter; set an instance of the class.

To override any of this, set what you want before the subject is first used. What you set always wins, and so does a registration in your configuration class.

```csharp
using NSubstitute;
using Specify;

public class Publisher
{
    public virtual void Publish(string message) { }
}

public interface IClock { }

public class Clock : IClock { }

public class OrderProcessor
{
    public OrderProcessor(Publisher publisher, IClock clock) { }
}

public class ProcessingAnOrder : ScenarioFor<OrderProcessor>
{
    public void GivenASubstitutePublisherAndARealClock()
    {
        SetThe(Substitute.For<Publisher>());   // an instance
        SetThe<IClock, Clock>();               // an implementation for the container to build
    }
}
```

A concrete class is only mocked when you set a mock for it, as above. The [Autofac add-on](using-specify-configuration.md#the-autofac-add-on) has its own container, which does not support `SetThe`.
