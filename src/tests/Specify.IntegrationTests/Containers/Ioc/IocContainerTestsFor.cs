using System.Linq;
using AwesomeAssertions;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Containers.Ioc
{
    public abstract class IocContainerGetTestsFor<T> 
        where T : IContainer
    {
        private T SUT;

        protected abstract T CreateSut();

        [Before(Test)]
        public void SetUp()
        {
            SUT = CreateSut();
        }

        [Test]
        public void CanResolve_should_return_false_if_service_not_registered()
        {
            SUT.CanResolve<ConcreteObjectWithNoConstructor>().Should().BeFalse();
            SUT.CanResolve<IDependency1>().Should().BeFalse();
        }

        [Test]
        public void GetMultiple_generic_should_return_an_IEnumerable_with_no_items_if_no_types_are_registered()
        {
            var result = SUT.GetMultiple<IDependency3>();
            result.Should().BeEmpty();
            result.Count().Should().Be(0);
        }

        [Test]
        public void GetMultiple_type_should_return_an_IEnumerable_with_no_items_if_no_types_are_registered()
        {
            var result = SUT.GetMultiple(typeof(IDependency3));
            result.Should().BeEmpty();
            result.Count().Should().Be(0);
        }
    }

    [InheritsTests]
    public abstract class IocContainerSetTestsFor<T> : ContainerSpecsTestsFor<T>
        where T : IContainer
    {
        [Test]
        public void CanResolve_should_return_true_if_service_is_registered()
        {
            SystemUnderTest().Set<ConcreteObjectWithNoConstructor>();
            SystemUnderTest().CanResolve<ConcreteObjectWithNoConstructor>().Should().BeTrue();
        }

        [Test]
        public void CanResolve_should_return_false_if_class_is_registered_but_dependency_is_not()
        {
            SystemUnderTest().Set<ConcreteObjectWithOneInterfaceConstructor>();
            SystemUnderTest().CanResolve<ConcreteObjectWithOneInterfaceConstructor>().Should().BeFalse();
        }

        [Test]
        public void CanResolve_should_return_true_if_class_and_all_dependencies_registered()
        {
            SystemUnderTest().Set<ConcreteObjectWithOneInterfaceConstructor>();
            SystemUnderTest().Set<IDependency1, Dependency1>();

            SystemUnderTest().CanResolve<ConcreteObjectWithOneInterfaceConstructor>().Should().BeTrue();
        }

        [Test]
        public void Set_should_register_service_implementation()
        {
            SystemUnderTest().Set<IDependency1, Dependency1>();
            SystemUnderTest().CanResolve<IDependency1>().Should().BeTrue();
        }

        [Test]
        public void Set_should_register_singleton_lifetime()
        {
            SystemUnderTest().Set<IDependency2, Dependency2>();
            SystemUnderTest().Get<IDependency2>().Should().BeSameAs(SystemUnderTest().Get<IDependency2>());
        }

        [Test]
        public void SetMultiple_generic_should_set_multiple_implementations()
        {
            SystemUnderTest().SetMultiple<IDependency3>(new[] { typeof(Dependency3), typeof(Dependency4) });

            var result = SystemUnderTest().GetMultiple(typeof(IDependency3)).ToList();
            result.Count.Should().Be(2);
            result.Should().AllBeAssignableTo<IDependency3>();
        }

        [Test]
        public void SetMultiple_type_should_set_multiple_implementations()
        {
            SystemUnderTest().SetMultiple(typeof(IDependency3), new[] { typeof(Dependency3), typeof(Dependency4) });

            var result = SystemUnderTest().GetMultiple<IDependency3>().ToList();
            result.Count.Should().Be(2);
            result.Should().AllBeAssignableTo<IDependency3>();
        }

        [Test]
        public void GetMultiple_generic_should_get_multiple_implementations()
        {
            SystemUnderTest().SetMultiple<IDependency3>(new[] { typeof(Dependency3), typeof(Dependency4) });

            var result = SystemUnderTest().GetMultiple<IDependency3>().ToList();
            result.Count.Should().Be(2);
            result.Should().AllBeAssignableTo<IDependency3>();
        }

        [Test]
        public void GetMultiple_type_should_get_multiple_implementations()
        {
            SystemUnderTest().SetMultiple<IDependency3>(new[] { typeof(Dependency3), typeof(Dependency4) });

            var result = SystemUnderTest().GetMultiple(typeof(IDependency3)).ToList();
            result.Count.Should().Be(2);
            result.Should().AllBeAssignableTo<IDependency3>();
        }
    }
}
