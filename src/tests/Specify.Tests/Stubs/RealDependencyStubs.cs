using System;

namespace Specify.Tests.Stubs
{
    public class SubjectWithLazyAndFactoryDependency
    {
        public Lazy<MockableDependency> LazyDependency { get; }
        public Func<MockableDependency> DependencyFactory { get; }

        public SubjectWithLazyAndFactoryDependency(Lazy<MockableDependency> lazyDependency,
            Func<MockableDependency> dependencyFactory)
        {
            LazyDependency = lazyDependency;
            DependencyFactory = dependencyFactory;
        }
    }

    public class SubjectWithLazyConstructionCountingDependency
    {
        public Lazy<ConstructionCountingDependency> Dependency { get; }

        public SubjectWithLazyConstructionCountingDependency(Lazy<ConstructionCountingDependency> dependency)
        {
            Dependency = dependency;
        }
    }

    public class SubjectWithDependency<TDependency>
    {
        public TDependency Dependency { get; }

        public SubjectWithDependency(TDependency dependency)
        {
            Dependency = dependency;
        }
    }

    public class DisposalCountingDependency : IDisposable
    {
        public int Disposals { get; private set; }

        public void Dispose()
        {
            Disposals++;
        }
    }
}
