using Specify.Configuration;

namespace Specify.Tests.Stubs
{
    internal class BuildableBootstrapper : DefaultBootstrapper
    {
        public IContainer BuildContainer()
        {
            return BuildApplicationContainer();
        }
    }

    public class FirstOfCircularPair
    {
        public FirstOfCircularPair(SecondOfCircularPair second)
        {
        }
    }

    public class SecondOfCircularPair
    {
        public SecondOfCircularPair(FirstOfCircularPair first)
        {
        }
    }

    public class SelfDependentClass
    {
        public SelfDependentClass(SelfDependentClass other)
        {
        }
    }

    public sealed class FirstOfSealedCircularPair
    {
        public FirstOfSealedCircularPair(SecondOfSealedCircularPair second)
        {
        }
    }

    public sealed class SecondOfSealedCircularPair
    {
        public SecondOfSealedCircularPair(FirstOfSealedCircularPair first)
        {
        }
    }

    public sealed class SealedSelfDependentClass
    {
        public SealedSelfDependentClass(SealedSelfDependentClass other)
        {
        }
    }

    public class SubjectWithNestedInterfaceDependency
    {
        public ConcreteWithInterfaceDependency Dependency { get; }

        public SubjectWithNestedInterfaceDependency(ConcreteWithInterfaceDependency dependency)
        {
            Dependency = dependency;
        }
    }

    public sealed class SealedWithInterfaceDependency
    {
        public IFoo Dependency { get; }

        public SealedWithInterfaceDependency(IFoo dependency)
        {
            Dependency = dependency;
        }
    }

    public class SubjectWithNestedSealedInterfaceDependency
    {
        public SealedWithInterfaceDependency Dependency { get; }

        public SubjectWithNestedSealedInterfaceDependency(SealedWithInterfaceDependency dependency)
        {
            Dependency = dependency;
        }
    }

    public class SubjectWithOptionalStringDependency
    {
        public string Dependency { get; }

        public SubjectWithOptionalStringDependency(string dependency = "the default")
        {
            Dependency = dependency;
        }
    }

    public struct StructWithInterfaceDependency
    {
        public StructWithInterfaceDependency(IFoo foo)
        {
            Dependency = foo;
        }

        public IFoo Dependency { get; }
    }

    public class SubjectWithStructDependency
    {
        public StructWithInterfaceDependency Dependency { get; }

        public SubjectWithStructDependency(StructWithInterfaceDependency dependency)
        {
            Dependency = dependency;
        }
    }

    public class SubjectWithByRefDependency
    {
        public SubjectWithByRefDependency(ref IFoo dependency)
        {
        }
    }
}
