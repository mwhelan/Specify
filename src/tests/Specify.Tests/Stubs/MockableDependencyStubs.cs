namespace Specify.Tests.Stubs
{
    public interface IFoo
    {
        string Bar { get; }
    }

    public class Foo
    {
        public virtual string Bar { get; }
    }

    public class FooSubject
    {
        public string DoSomethingWithInterface(IFoo foo) => foo.Bar;
        public string DoSomethingWithClass(Foo foo) => foo.Bar;
    }

    public class MockableDependency
    {
        public virtual string Name => "real";
    }

    public abstract class AbstractMockableDependency
    {
        public abstract string Name { get; }
    }

    public sealed class SealedMockableDependency
    {
    }

    public class SubjectWithClassDependency
    {
        public MockableDependency Dependency { get; }

        public SubjectWithClassDependency(MockableDependency dependency)
        {
            Dependency = dependency;
        }
    }

    public class SubjectWithAbstractDependency
    {
        public AbstractMockableDependency Dependency { get; }

        public SubjectWithAbstractDependency(AbstractMockableDependency dependency)
        {
            Dependency = dependency;
        }
    }

    public class SubjectWithConstructorFoo
    {
        private readonly Foo _foo;

        public SubjectWithConstructorFoo(Foo foo)
        {
            _foo = foo;
        }

        public string ReadFooBar() => _foo.Bar;
    }

    public class Order { }

    public interface IRepository<T>
    {
    }

    public class Repository<T> : IRepository<T>
    {
    }

    public class SubjectWithRepositoryDependency
    {
        public IRepository<Order> Dependency { get; }

        public SubjectWithRepositoryDependency(IRepository<Order> dependency)
        {
            Dependency = dependency;
        }
    }

    public class SubjectWithInterfaceDependency
    {
        public IFoo Dependency { get; }

        public SubjectWithInterfaceDependency(IFoo dependency)
        {
            Dependency = dependency;
        }
    }

    public class SubjectWithLazyDependency
    {
        public System.Lazy<MockableDependency> Dependency { get; }

        public SubjectWithLazyDependency(System.Lazy<MockableDependency> dependency)
        {
            Dependency = dependency;
        }
    }

    public class NeedsArgs
    {
        public NeedsArgs(string required)
        {
        }
    }

    public class ClassWithGreedyConstructor
    {
        public ClassWithGreedyConstructor()
        {
        }

        public ClassWithGreedyConstructor(NeedsArgs needsArgs)
        {
        }
    }

    public class ConcreteWithInterfaceDependency
    {
        public IFoo Dependency { get; }

        public ConcreteWithInterfaceDependency(IFoo dependency)
        {
            Dependency = dependency;
        }
    }

    public class RealAfterMock
    {
        public IFoo Dependency { get; }

        public RealAfterMock()
        {
        }

        public RealAfterMock(IFoo dependency)
        {
            Dependency = dependency;
        }
    }

    public class SubjectWithSealedDependency
    {
        public SealedMockableDependency Dependency { get; }

        public SubjectWithSealedDependency(SealedMockableDependency dependency)
        {
            Dependency = dependency;
        }
    }

    public abstract class AbstractDependencyWithConstructorArgument
    {
        protected AbstractDependencyWithConstructorArgument(int argument)
        {
        }
    }

    public class ClassWithIntAndParameterlessConstructors
    {
        public bool BuiltWithParameterlessConstructor { get; }

        public ClassWithIntAndParameterlessConstructors()
        {
            BuiltWithParameterlessConstructor = true;
        }

        public ClassWithIntAndParameterlessConstructors(int number)
        {
        }
    }
}
