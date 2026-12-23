namespace Specify.NoMockingLibrary.Tests
{
    public class SubjectWithNoDependencies
    {
        public int Double(int value) => value * 2;
    }

    public class Calculator
    {
    }

    public class SubjectWithConcreteDependency
    {
        public Calculator Calculator { get; }

        public SubjectWithConcreteDependency(Calculator calculator)
        {
            Calculator = calculator;
        }
    }

    public interface IFoo
    {
    }

    public class Foo : IFoo
    {
    }

    public class SubjectWithInterfaceDependency
    {
        public IFoo Foo { get; }

        public SubjectWithInterfaceDependency(IFoo foo)
        {
            Foo = foo;
        }
    }

    public abstract class Shape
    {
    }

    public class SubjectWithAbstractDependency
    {
        public SubjectWithAbstractDependency(Shape shape)
        {
        }
    }
}
