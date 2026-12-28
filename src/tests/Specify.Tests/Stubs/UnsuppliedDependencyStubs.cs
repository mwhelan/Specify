using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using DryIoc;
using Specify.Configuration;

namespace Specify.Tests.Stubs
{
    public static class StaticDependency
    {
    }

    public class SuppliedFoo : IFoo
    {
        public string Bar => "supplied";
    }

    public class ConfiguredFoo : IFoo
    {
        public string Bar => "configured";
    }

    public class ConfiguredMockableDependency : MockableDependency
    {
    }

    internal class ConfiguredContainerBootstrapper : DefaultBootstrapper
    {
        public IContainer BuildContainer()
        {
            return BuildApplicationContainer();
        }

        public override void ConfigureContainer(Container container)
        {
            container.Register<IFoo, ConfiguredFoo>();
            container.Register<MockableDependency, ConfiguredMockableDependency>();
        }
    }

    public class SubjectWithLazyInterfaceDependency
    {
        public Lazy<IFoo> Dependency { get; }

        public SubjectWithLazyInterfaceDependency(Lazy<IFoo> dependency)
        {
            Dependency = dependency;
        }
    }

    public class SubjectWithInterfaceFactoryDependency
    {
        public Func<IFoo> Dependency { get; }

        public SubjectWithInterfaceFactoryDependency(Func<IFoo> dependency)
        {
            Dependency = dependency;
        }
    }

    public class SubjectWithUnsatisfiableGreediestConstructor
    {
        public SubjectWithUnsatisfiableGreediestConstructor(IFoo foo)
        {
        }

        public SubjectWithUnsatisfiableGreediestConstructor(int first, int second)
        {
        }
    }

    public delegate void CustomCallback();

    public class SubjectWithFactoryAndCallback
    {
        public Func<object> Factory { get; }
        public CustomCallback Callback { get; }

        public SubjectWithFactoryAndCallback(Func<object> factory, CustomCallback callback = null)
        {
            Factory = factory;
            Callback = callback;
        }
    }

    public class SubjectWithFactoryItemsAndCallback
    {
        public Func<object> Factory { get; }
        public IEnumerable<object> Items { get; }

        public SubjectWithFactoryItemsAndCallback(Func<object> factory, IEnumerable<object> items, CustomCallback callback = null)
        {
            Factory = factory;
            Items = items.ToList();
        }
    }

    public class DisposableDependency : IDisposable
    {
        public bool IsDisposed { get; private set; }

        public void Dispose()
        {
            IsDisposed = true;
        }
    }

    public class ConstructionCountingDependency
    {
        private static int _constructions;

        public static int Constructions => _constructions;

        public ConstructionCountingDependency()
        {
            Interlocked.Increment(ref _constructions);
        }
    }

    public class SubjectWithConstructionCountingDependency
    {
        public SubjectWithConstructionCountingDependency(ConstructionCountingDependency dependency)
        {
        }
    }
}
