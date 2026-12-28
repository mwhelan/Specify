using System;
using AwesomeAssertions;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Containers.AutoMocking
{
    [InheritsTests]
    public abstract class MockingContainerSetTestsFor<T> : ContainerSpecsFor<T>
        where T : IContainer
    {
        public T SUT { get; set; }

        [Before(Test)]
        public void SetUp()
        {
            SUT = CreateSut();
        }

        [Test]
        public void Set_should_register_service_by_type()
        {
            SUT.Set<IDependency1, Dependency1>();
            SUT.CanResolve<IDependency1>().Should().BeTrue();
        }

        [Test]
        public void Set_should_register_singleton_lifetime()
        {
            SUT.Set<IDependency2, Dependency2>();
            SUT.Get<IDependency2>().Should().BeSameAs(SUT.Get<IDependency2>());
        }
    }

    public abstract class MockingContainerGetTestsFor<T>// : ContainerSpecsFor<T> 
        where T : IContainer
    {
        protected abstract T CreateSut();

        public T SUT { get; set; }

        [Before(Test)]
        public void SetUp()
        {
            SUT = CreateSut();
        }

        [Test]
        public void CanResolve_should_return_true_if_service_not_registered_and_dependency_chains_are_resolvable()
        {
            SUT.CanResolve<ConcreteObjectWithOneInterfaceConstructor>().Should().BeTrue();
            SUT.CanResolve<ConcreteObjectWithOneInterfaceCollectionConstructor>().Should().BeTrue();
            SUT.CanResolve<ConcreteObjectWithOneConcreteConstructor>().Should().BeTrue();
            SUT.CanResolve<ConcreteObjectWithMultipleConstructors>().Should().BeTrue();
            SUT.CanResolve<ConcreteObjectWithOneSealedConstructorHavingNoConstructor>().Should().BeTrue();
            SUT.CanResolve<ConcreteObjectWithOneSealedConstructorHavingOneInterfaceConstructor>().Should().BeTrue();
        }

        [Test]
        public virtual void CanResolve_should_return_false_if_service_not_registered_and_dependency_chains_are_not_resolvable()
        {
            SUT.CanResolve<ConcreteObjectWithPrivateConstructor>().Should().BeFalse();
            SUT.CanResolve<ConcreteObjectWithOneConcreteConstructorHavingPrivateConstructor>().Should().BeFalse();
            SUT.CanResolve<ConcreteObjectWithOneSealedConstructorHavingPrivateConstructor>().Should().BeFalse();
        }

        [Test]
        public void Get_should_resolve_for_all_concrete_types_where_dependency_chains_are_resolvable()
        {
            SUT.Get<SealedDependencyWithNoConstructor>().Should().NotBeNull();
            SUT.Get<SealedDependencyWithOneInterfaceConstructor>().Should().NotBeNull();

            SUT.Get<ConcreteObjectWithOneInterfaceConstructor>().Should().NotBeNull();
            SUT.Get<ConcreteObjectWithOneInterfaceCollectionConstructor>().Should().NotBeNull();
            SUT.Get<ConcreteObjectWithOneConcreteConstructor>().Should().NotBeNull();
            SUT.Get<ConcreteObjectWithMultipleConstructors>().Should().NotBeNull();

            var resolvedConcreteObjectWithOneSealedConstructorHavingNoConstructor = SUT.Get<ConcreteObjectWithOneSealedConstructorHavingNoConstructor>();
            resolvedConcreteObjectWithOneSealedConstructorHavingNoConstructor.Should().NotBeNull();
            resolvedConcreteObjectWithOneSealedConstructorHavingNoConstructor.SealedDependencyWithNoConstructor.Should().NotBeNull();

            var resolvedConcreteObjectWithOneSealedConstructorHavingOneInterfaceConstructor = SUT.Get<ConcreteObjectWithOneSealedConstructorHavingOneInterfaceConstructor>();
            resolvedConcreteObjectWithOneSealedConstructorHavingOneInterfaceConstructor.Should().NotBeNull();
            resolvedConcreteObjectWithOneSealedConstructorHavingOneInterfaceConstructor.SealedDependencyWithOneInterfaceConstructor.Should().NotBeNull();
        }

        [Test]
        public virtual void Get_should_not_resolve_for_any_concrete_types_where_dependency_chains_are_not_resolvable()
        {
            ShouldNotResolve<ConcreteObjectWithPrivateConstructor>();
            ShouldNotResolve<ConcreteObjectWithOneConcreteConstructorHavingPrivateConstructor>();
            ShouldNotResolve<ConcreteObjectWithOneSealedConstructorHavingPrivateConstructor>();
        }

        private void ShouldNotResolve<TService>() where TService : class
        {
            Action resolve = () => SUT.Get<TService>();

            resolve.Should().Throw<Exception>($"{SUT.GetType().Name} should not have resolved {typeof(TService).Name}");
        }
    }
}