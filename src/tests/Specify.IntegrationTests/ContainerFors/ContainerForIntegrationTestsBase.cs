using System;
using AwesomeAssertions;
using Specify.Exceptions;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.ContainerFors
{
    public abstract class ContainerForSetTests
    {
        private IContainer SUT;

        protected abstract ContainerFor<T> CreateSut<T>() where T : class;

        [Test]
        public void SetType_should_register_type_if_SUT_not_set()
        {
            SUT = CreateSut<ConcreteObjectWithMultipleConstructors>();
            SUT.Set<Dependency1>();
            SUT.Get<Dependency1>().Should().NotBeNull();
        }

        [Test]
        public void SetService_should_register_service_if_SUT_not_set()
        {
            SUT = CreateSut<ConcreteObjectWithMultipleConstructors>();
            SUT.Set<IDependency2, Dependency2>();
            SUT.Get<IDependency2>().Should().NotBeNull();
        }

        [Test]
        public void SetInstance_should_register_instance_if_SUT_not_set()
        {
            SUT = CreateSut<ConcreteObjectWithNoConstructor>();
            var instance = new Dependency3();

            SUT.Set<IDependency3>(instance);

            SUT.Get<IDependency3>().Should().NotBeNull();
            SUT.Get<IDependency3>().Should().BeSameAs(instance);
        }

        [Test]
        public void SetInstance_named_should_register_separate_named_instances()
        {
            SUT = CreateSut<ConcreteObjectWithMultipleConstructors>();
            var instance1 = new Dependency3();
            var instance2 = new Dependency3();

            SUT.Set<Dependency3>(instance1, "instance1");
            SUT.Set<Dependency3>(instance2, "instance2");

            SUT.Get<Dependency3>("instance1").Should().BeSameAs(instance1);
            SUT.Get<Dependency3>("instance2").Should().BeSameAs(instance2);
        }

        [Test]
        public void SetInstance_unnamed_should_return_unnamed_when_multiple_registrations()
        {
            SUT = CreateSut<ConcreteObjectWithMultipleConstructors>();
            var instance1 = new Dependency3();
            var instance2 = new Dependency3();

            SUT.Set<Dependency3>(instance1, "instance1");
            SUT.Set<Dependency3>(instance2);

            SUT.Get<Dependency3>("instance1").Should().BeSameAs(instance1);
            SUT.Get<Dependency3>().Should().BeSameAs(instance2);
        }

        [Test]
        public void SetType_should_register_singleton_lifetime()
        {
            SUT = CreateSut<ConcreteObjectWithMultipleConstructors>();
            SUT.Set<Dependency1>();
            SUT.Get<Dependency1>().Should().BeSameAs(SUT.Get<Dependency1>());
        }

        [Test]
        public void SetService_should_register_singleton_lifetime()
        {
            SUT = CreateSut<ConcreteObjectWithMultipleConstructors>();
            SUT.Set<IDependency2, Dependency2>();
            SUT.Get<IDependency2>().Should().BeSameAs(SUT.Get<IDependency2>());
        }

        [Test]
        public void SetInstance_should_register_singleton_lifetime()
        {
            SUT = CreateSut<ConcreteObjectWithMultipleConstructors>();
            SUT.Set<Dependency1>(new Dependency1());
            SUT.Get<Dependency1>().Should().BeSameAs(SUT.Get<Dependency1>());
        }
    }

    public abstract class ContainerForGetTests
    {
        private IContainer SUT;

        protected abstract ContainerFor<T> CreateSut<T>() where T : class;

        [Test]
        public void should_use_container_to_create_SUT()
        {
            SUT = CreateSut<ConcreteObjectWithNoConstructor>();
            var result = SystemUnderTestOf<ConcreteObjectWithNoConstructor>();
            result.Should().NotBeNull();
        }

        [Test]
        public void SUT_should_be_singleton()
        {
            SUT = CreateSut<ConcreteObjectWithNoConstructor>();
            var result = SystemUnderTestOf<ConcreteObjectWithNoConstructor>();

            SystemUnderTestOf<ConcreteObjectWithNoConstructor>().Should().BeSameAs(result);
        }

        [Test]
        public void should_be_able_to_set_SUT_independently()
        {
            SUT = CreateSut<ConcreteObjectWithNoConstructor>();
            var instance = new ConcreteObjectWithNoConstructor();
            var original = SystemUnderTestOf<ConcreteObjectWithNoConstructor>();

            ContainerOf<ConcreteObjectWithNoConstructor>().SystemUnderTest = instance;

            SystemUnderTestOf<ConcreteObjectWithNoConstructor>().Should().BeSameAs(instance);
            SystemUnderTestOf<ConcreteObjectWithNoConstructor>().Should().NotBeSameAs(original);
        }

        [Test]
        public void should_provide_SUT_dependencies()
        {
            SUT = CreateSut<ConcreteObjectWithMultipleConstructors>();

            var result = SystemUnderTestOf<ConcreteObjectWithMultipleConstructors>();

            result.Dependency1.Should().NotBeNull();
            result.Dependency2.Should().NotBeNull();
        }

        [Test]
        [NotInParallel]
        public void SetType_should_throw_if_SUT_is_set()
        {
            SUT = CreateSut<ConcreteObjectWithMultipleConstructors>();
            var result = SystemUnderTestOf<ConcreteObjectWithMultipleConstructors>();
            Action register = () => SUT.Set<ConcreteObjectWithNoConstructor>();

            register.Should().Throw<InterfaceRegistrationException>()
                .Which.Message.Should().Be("Cannot register service Specify.Tests.Stubs.ConcreteObjectWithNoConstructor after SUT is created");
        }

        [Test]
        [NotInParallel]
        public void SetService_should_throw_if_SUT_is_set()
        {
            SUT = CreateSut<ConcreteObjectWithMultipleConstructors>();
            var result = SystemUnderTestOf<ConcreteObjectWithMultipleConstructors>();
            Action register = () => SUT.Set<IDependency1,Dependency1>();

            register.Should().Throw<InterfaceRegistrationException>()
                .Which.Message.Should().Be("Cannot register service Specify.Tests.Stubs.Dependency1 after SUT is created");
        }

        [Test]
        [NotInParallel]
        public void SetInstance_should_throw_if_SUT_is_set()
        {
            SUT = CreateSut<ConcreteObjectWithMultipleConstructors>();
            var result = SystemUnderTestOf<ConcreteObjectWithMultipleConstructors>();
            Action register = () => SUT.Set(new ConcreteObjectWithNoConstructor());

            register.Should().Throw<InterfaceRegistrationException>()
                .Which.Message.Should().Be("Cannot register service Specify.Tests.Stubs.ConcreteObjectWithNoConstructor after SUT is created");
        }

        [Test]
        public void Get_generic_should_resolve_service()
        {
            SUT = CreateSut<ConcreteObjectWithNoConstructor>();
            var result = SUT.Get<ConcreteObjectWithNoConstructor>();
            result.Should().NotBeNull();
        }

        [Test]
        public void Get_should_resolve_service()
        {
            SUT = CreateSut<ConcreteObjectWithNoConstructor>();
            var result = SUT.Get(typeof(ConcreteObjectWithNoConstructor));
            SUT.Should().NotBeNull();
        }

        [Test]
        public void CanResolve_generic_should_return_true_if_service_is_registered()
        {
            SUT = CreateSut<ConcreteObjectWithNoConstructor>();
            var result = SUT.CanResolve<ConcreteObjectWithNoConstructor>();
            result.Should().BeTrue();
        }

        [Test]
        public void CanResolve_should_return_true_if_service_is_registered()
        {
            SUT = CreateSut<ConcreteObjectWithNoConstructor>();
            var result = SUT.CanResolve(typeof(ConcreteObjectWithNoConstructor));
            result.Should().BeTrue();
        }

        private ContainerFor<TSubject> ContainerOf<TSubject>() where TSubject : class
        {
            return (ContainerFor<TSubject>)SUT;
        }

        private TSubject SystemUnderTestOf<TSubject>() where TSubject : class
        {
            return ContainerOf<TSubject>().SystemUnderTest;
        }
    }
}
