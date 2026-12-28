using System.Linq;
using AwesomeAssertions;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Containers.Ioc
{
    public abstract class IocContainerGetTestsFor<T> 
        where T : IContainer
    {
        protected abstract T CreateSut();

        [Test]
        public void CanResolve_should_return_false_if_service_not_registered()
        {
            var sut = CreateSut();

            sut.CanResolve<ConcreteObjectWithNoConstructor>().Should().BeFalse();
            sut.CanResolve<IDependency1>().Should().BeFalse();
        }

        [Test]
        public void GetMultiple_generic_NoTypesRegistered_ReturnsIEnumerableWithNoItems()
        {
            var sut = CreateSut();
            var result = sut.GetMultiple<IDependency3>();
            result.Should().BeEmpty();
            result.Count().Should().Be(0);
        }

        [Test]
        public void GetMultiple_type_NoTypesRegistered_ReturnsIEnumerableWithNoItems()
        {
            var sut = CreateSut();
            var result = sut.GetMultiple(typeof(IDependency3));
            result.Should().BeEmpty();
            result.Count().Should().Be(0);
        }
    }

    [InheritsTests]
    public abstract class IocContainerSetTestsFor<T> : ContainerSpecsFor<T>
        where T : IContainer
    {
        [Test]
        public void CanResolve_should_return_true_if_service_is_registered()
        {
            var sut = CreateSut();
            sut.Set<ConcreteObjectWithNoConstructor>();
            sut.CanResolve<ConcreteObjectWithNoConstructor>().Should().BeTrue();
        }

        [Test]
        public void CanResolve_should_return_false_if_class_is_registered_but_dependency_is_not()
        {
            var sut = CreateSut();
            sut.Set<ConcreteObjectWithOneInterfaceConstructor>();
            sut.CanResolve<ConcreteObjectWithOneInterfaceConstructor>().Should().BeFalse();
        }

        [Test]
        public void CanResolve_should_return_true_if_class_and_all_dependencies_registered()
        {
            var sut = CreateSut();

            sut.Set<ConcreteObjectWithOneInterfaceConstructor>();
            sut.Set<IDependency1, Dependency1>();

            sut.CanResolve<ConcreteObjectWithOneInterfaceConstructor>().Should().BeTrue();
        }

        [Test]
        public void can_register_service_implementation()
        {
            var sut = CreateSut();
            sut.Set<IDependency1, Dependency1>();
            sut.CanResolve<IDependency1>().Should().BeTrue();
        }

        [Test]
        public void Set_should_register_singleton_lifetime()
        {
            var sut = CreateSut();
            sut.Set<IDependency2, Dependency2>();
            sut.Get<IDependency2>().Should().BeSameAs(sut.Get<IDependency2>());
        }

        [Test]
        public void SetMultiple_generic_should_set_multiple_implementations()
        {
            var sut = CreateSut();

            sut.SetMultiple<IDependency3>(new[] { typeof(Dependency3), typeof(Dependency4) });

            var result = sut.GetMultiple(typeof(IDependency3)).ToList();
            result.Count.Should().Be(2);
            result.ForEach(x => x.Should().BeAssignableTo<IDependency3>());
        }

        [Test]
        public void SetMultiple_type_should_set_multiple_implementations()
        {
            var sut = CreateSut();

            sut.SetMultiple(typeof(IDependency3), new[] { typeof(Dependency3), typeof(Dependency4) });

            var result = sut.GetMultiple<IDependency3>().ToList();
            result.Count.Should().Be(2);
            result.ForEach(x => x.Should().BeAssignableTo<IDependency3>());
        }

        [Test]
        public void GetMultiple_generic_should_get_multiple_implementations()
        {
            var sut = CreateSut();
            sut.SetMultiple<IDependency3>(new[] { typeof(Dependency3), typeof(Dependency4) });

            var result = sut.GetMultiple<IDependency3>().ToList();
            result.Count.Should().Be(2);
            result.ForEach(x => x.Should().BeAssignableTo<IDependency3>());
        }

        [Test]
        public void GetMultiple_type_should_get_multiple_implementations()
        {
            var sut = CreateSut();
            sut.SetMultiple<IDependency3>(new[] { typeof(Dependency3), typeof(Dependency4) });

            var result = sut.GetMultiple(typeof(IDependency3)).ToList();
            result.Count.Should().Be(2);
            result.ForEach(x => x.Should().BeAssignableTo<IDependency3>());
        }
    }
}
