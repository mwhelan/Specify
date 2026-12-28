using System;
using AwesomeAssertions;
using Specify.Exceptions;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.ContainerFors
{
    public abstract class ContainerForSetTestsBase
    {
        protected abstract ContainerFor<T> CreateSut<T>() where T : class;

        [Test]
        public void SetType_should_register_type_if_SUT_not_set()
        {
            var sut = CreateSut<ConcreteObjectWithMultipleConstructors>();
            sut.Set<Dependency1>();
            sut.Get<Dependency1>().Should().NotBeNull();
        }

        [Test]
        public void SetService_should_register_service_if_SUT_not_set()
        {
            var sut = CreateSut<ConcreteObjectWithMultipleConstructors>();
            sut.Set<IDependency2, Dependency2>();
            sut.Get<IDependency2>().Should().NotBeNull();
        }

        [Test]
        public void SetInstance_should_register_instance_if_SUT_not_set()
        {
            var sut = CreateSut<ConcreteObjectWithNoConstructor>();
            var instance = new Dependency3();

            sut.Set<IDependency3>(instance);

            sut.Get<IDependency3>().Should().NotBeNull();
            sut.Get<IDependency3>().Should().BeSameAs(instance);
        }

        [Test]
        public void SetInstance_named_should_register_separate_named_instances()
        {
            var sut = CreateSut<ConcreteObjectWithMultipleConstructors>();
            var instance1 = new Dependency3();
            var instance2 = new Dependency3();

            sut.Set<Dependency3>(instance1, "instance1");
            sut.Set<Dependency3>(instance2, "instance2");

            sut.Get<Dependency3>("instance1").Should().BeSameAs(instance1);
            sut.Get<Dependency3>("instance2").Should().BeSameAs(instance2);
        }

        [Test]
        public void SetInstance_unnamed_should_return_unnamed_when_multiple_registrations()
        {
            var sut = CreateSut<ConcreteObjectWithMultipleConstructors>();
            var instance1 = new Dependency3();
            var instance2 = new Dependency3();

            sut.Set<Dependency3>(instance1, "instance1");
            sut.Set<Dependency3>(instance2);

            sut.Get<Dependency3>("instance1").Should().BeSameAs(instance1);
            sut.Get<Dependency3>().Should().BeSameAs(instance2);
        }

        [Test]
        public void SetType_should_register_singleton_lifetime()
        {
            var sut = CreateSut<ConcreteObjectWithMultipleConstructors>();
            sut.Set<Dependency1>();
            sut.Get<Dependency1>().Should().BeSameAs(sut.Get<Dependency1>());
        }

        [Test]
        public void SetService_should_register_singleton_lifetime()
        {
            var sut = CreateSut<ConcreteObjectWithMultipleConstructors>();
            sut.Set<IDependency2, Dependency2>();
            sut.Get<IDependency2>().Should().BeSameAs(sut.Get<IDependency2>());
        }

        [Test]
        public void SetInstance_should_register_singleton_lifetime()
        {
            var sut = CreateSut<ConcreteObjectWithMultipleConstructors>();
            sut.Set<Dependency1>(new Dependency1());
            sut.Get<Dependency1>().Should().BeSameAs(sut.Get<Dependency1>());
        }

    }

    public abstract class ContainerForGetTestsBase
    {
        protected abstract ContainerFor<T> CreateSut<T>() where T : class;

        [Test]
        public void should_use_container_to_create_sut()
        {
            var sut = CreateSut<ConcreteObjectWithNoConstructor>();
            var result = sut.SystemUnderTest;
            result.Should().NotBeNull();
        }

        [Test]
        public void sut_should_be_singleton()
        {
            var sut = CreateSut<ConcreteObjectWithNoConstructor>();
            var result = sut.SystemUnderTest;

            sut.SystemUnderTest.Should().BeSameAs(result);
        }

        [Test]
        public void should_be_able_to_set_sut_independently()
        {
            var instance = new ConcreteObjectWithNoConstructor();
            var sut = CreateSut<ConcreteObjectWithNoConstructor>();
            var original = sut.SystemUnderTest;

            sut.SystemUnderTest = instance;

            sut.SystemUnderTest.Should().BeSameAs(instance);
            sut.SystemUnderTest.Should().NotBeSameAs(original);
        }

        [Test]
        public void should_provide_sut_dependencies()
        {
            var sut = CreateSut<ConcreteObjectWithMultipleConstructors>();

            var result = sut.SystemUnderTest;

            result.Dependency1.Should().NotBeNull();
            result.Dependency2.Should().NotBeNull();
        }

        [Test]
        public void SetType_should_throw_if_SUT_is_set()
        {
            var sut = CreateSut<ConcreteObjectWithMultipleConstructors>();
            var result = sut.SystemUnderTest;
            Action register = () => sut.Set<ConcreteObjectWithNoConstructor>();

            register.Should().Throw<InterfaceRegistrationException>()
                .Which.Message.Should().Be("Cannot register service Specify.Tests.Stubs.ConcreteObjectWithNoConstructor after SUT is created");
        }

        [Test]
        public void SetService_should_throw_if_SUT_is_set()
        {
            var sut = CreateSut<ConcreteObjectWithMultipleConstructors>();
            var result = sut.SystemUnderTest;
            Action register = () => sut.Set<IDependency1,Dependency1>();

            register.Should().Throw<InterfaceRegistrationException>()
                .Which.Message.Should().Be("Cannot register service Specify.Tests.Stubs.Dependency1 after SUT is created");
        }

        [Test]
        public void SetInstance_should_throw_if_SUT_is_set()
        {
            var sut = CreateSut<ConcreteObjectWithMultipleConstructors>();
            var result = sut.SystemUnderTest;
            Action register = () => sut.Set(new ConcreteObjectWithNoConstructor());

            register.Should().Throw<InterfaceRegistrationException>()
                .Which.Message.Should().Be("Cannot register service Specify.Tests.Stubs.ConcreteObjectWithNoConstructor after SUT is created");
        }

        [Test]
        public void Get_generic_should_resolve_service()
        {
            var sut = CreateSut<ConcreteObjectWithNoConstructor>();
            var result = sut.Get<ConcreteObjectWithNoConstructor>();
            result.Should().NotBeNull();
        }

        [Test]
        public void Get_should_resolve_service()
        {
            var sut = CreateSut<ConcreteObjectWithNoConstructor>();
            var result = sut.Get(typeof(ConcreteObjectWithNoConstructor));
            sut.Should().NotBeNull();
        }

        [Test]
        public void CanResolve_generic_should_return_true_if_service_is_registered()
        {
            var sut = CreateSut<ConcreteObjectWithNoConstructor>();
            var result = sut.CanResolve<ConcreteObjectWithNoConstructor>();
            result.Should().BeTrue();
        }

        [Test]
        public void CanResolve_should_return_true_if_service_is_registered()
        {
            var sut = CreateSut<ConcreteObjectWithNoConstructor>();
            var result = sut.CanResolve(typeof(ConcreteObjectWithNoConstructor));
            result.Should().BeTrue();
        }
    }
}