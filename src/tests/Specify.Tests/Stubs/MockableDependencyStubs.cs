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

    public class SubjectWithSealedDependency
    {
        public SealedMockableDependency Dependency { get; }

        public SubjectWithSealedDependency(SealedMockableDependency dependency)
        {
            Dependency = dependency;
        }
    }
}
