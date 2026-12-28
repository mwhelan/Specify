using System;
using Autofac;
using DryIoc;
using NSubstitute;
using AwesomeAssertions;
using Specify.Autofac;
using Specify.Containers;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Containers.Ioc
{
    public abstract class ScenarioConstructorInjectionTestsFor<T> where T : IContainer
    {
        private ScenarioWithConstuctorParmeters SUT;

        protected abstract T CreateContainer();

        [Before(Test)]
        public void SetUp()
        {
            var container = CreateContainer();
            SUT = container.Get<ScenarioWithConstuctorParmeters>();
            SUT.SetContainer(container);
            SUT.BeginTestCase();
        }

        [Test]
        public void should_inject_the_dependencies()
        {
            SUT.Dependency1.Should().NotBeNull();
            SUT.Dependency2.Should().NotBeNull();
        }

        [Test]
        public void should_share_a_dependency_on_a_per_test_basis()
        {
            SUT.Dependency1.Should().BeSameAs(SUT.SUT.Dependency1);
        }
    }

    [InheritsTests]
    public class AutofacScenarioConstructorInjectionTests : ScenarioConstructorInjectionTestsFor<AutofacContainer>
    {
        protected override AutofacContainer CreateContainer()
        {
            Action<ContainerBuilder> registrations = builder =>
            {
                builder.RegisterType<ScenarioWithConstuctorParmeters>();
                builder.RegisterType<ConcreteObjectWithOneInterfaceConstructor>();
                builder.RegisterType<Dependency1>().As<IDependency1>().SingleInstance();
                builder.Register(c => Substitute.For<IDependency2>()).As<IDependency2>();
            };

            return ContainerFactory.CreateAutofacContainer<NullMockFactory>(registrations);
        }
    }

    [InheritsTests]
    public class DryScenarioConstructorInjectionTests : ScenarioConstructorInjectionTestsFor<DryContainer>
    {
        protected override DryContainer CreateContainer()
        {
            Action<Container> registrations = container =>
            {
                container.Register<ScenarioWithConstuctorParmeters>(Reuse.Singleton);
                container.Register<ConcreteObjectWithOneInterfaceConstructor>(Reuse.Singleton);
                container.Register<IDependency1, Dependency1>(Reuse.Singleton);
                container.RegisterDelegate<IDependency2>(r => Substitute.For<IDependency2>(), Reuse.Singleton);
            };

            return ContainerFactory.CreateDryContainer<NullMockFactory>(registrations);
        }
    }

    public class ScenarioWithConstuctorParmeters : ScenarioFor<ConcreteObjectWithOneInterfaceConstructor>
    {
        public IDependency1 Dependency1 { get; }
        public IDependency2 Dependency2 { get; }

        public ScenarioWithConstuctorParmeters(IDependency1 dependency1, IDependency2 dependency2)
        {
            Dependency1 = dependency1;
            Dependency2 = dependency2;
        }
    }
}