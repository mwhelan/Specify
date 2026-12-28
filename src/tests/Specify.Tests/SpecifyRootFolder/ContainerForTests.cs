using System;
using NSubstitute;
using AwesomeAssertions;
using Specify.Exceptions;
using Specify.Tests.Stubs;

namespace Specify.Tests.SpecifyRootFolder
{
    public class ContainerForTests
    {
        private IContainer _sourceContainer;
        private IContainer SUT;

        [Before(Test)]
        public void SetUp()
        {
            _sourceContainer = Substitute.For<IContainer>();
        }

        [Test]
        public void should_use_container_to_create_SUT()
        {
            SUT = new ContainerFor<ConcreteObjectWithNoConstructor>(_sourceContainer);
            var result = SystemUnderTestOf<ConcreteObjectWithNoConstructor>();
            _sourceContainer.Received<IContainer>().Get<ConcreteObjectWithNoConstructor>();
        }

        [Test]
        public void SUT_should_be_singleton()
        {
            SUT = new ContainerFor<ConcreteObjectWithNoConstructor>(_sourceContainer);

            var result = SystemUnderTestOf<ConcreteObjectWithNoConstructor>();

            SystemUnderTestOf<ConcreteObjectWithNoConstructor>().Should().BeSameAs(result);
            _sourceContainer.Received<IContainer>(1).Get<ConcreteObjectWithNoConstructor>();
        }

        [Test]
        public void should_be_able_to_set_SUT_independently()
        {
            SUT = new ContainerFor<ConcreteObjectWithNoConstructor>(_sourceContainer);
            var instance = new ConcreteObjectWithNoConstructor();
            var original = SystemUnderTestOf<ConcreteObjectWithNoConstructor>();

            ContainerOf<ConcreteObjectWithNoConstructor>().SystemUnderTest = instance;

            SystemUnderTestOf<ConcreteObjectWithNoConstructor>().Should().BeSameAs(instance);
            SystemUnderTestOf<ConcreteObjectWithNoConstructor>().Should().NotBeSameAs(original);
        }

        [Test]
        public void SetType_should_register_type_if_SUT_not_set()
        {
            SUT = new ContainerFor<ConcreteObjectWithNoConstructor>(_sourceContainer);
            SUT.Set<ConcreteObjectWithNoConstructor>();
            _sourceContainer.Received<IContainer>().Set<ConcreteObjectWithNoConstructor>();
        }

        [Test]
        [NotInParallel]
        public void SetType_should_throw_if_SUT_is_set()
        {
            SUT = new ContainerFor<ConcreteObjectWithMultipleConstructors>(_sourceContainer);
            var result = SystemUnderTestOf<ConcreteObjectWithMultipleConstructors>();
            Action register = () => SUT.Set<ConcreteObjectWithNoConstructor>();

            register.Should().Throw<InterfaceRegistrationException>()
                .Which.Message.Should().Be("Cannot register service Specify.Tests.Stubs.ConcreteObjectWithNoConstructor after SUT is created");
        }

        [Test]
        public void SetService_should_register_service_if_SUT_not_set()
        {
            SUT = new ContainerFor<ConcreteObjectWithNoConstructor>(_sourceContainer);
            SUT.Set<IDependency1, Dependency1>();
            _sourceContainer.Received<IContainer>().Set<IDependency1, Dependency1>();
        }

        [Test]
        [NotInParallel]
        public void SetService_should_throw_if_SUT_is_set()
        {
            SUT = new ContainerFor<ConcreteObjectWithMultipleConstructors>(_sourceContainer);
            var result = SystemUnderTestOf<ConcreteObjectWithMultipleConstructors>();
            Action register = () => SUT.Set<IDependency1, Dependency1>();

            register.Should().Throw<InterfaceRegistrationException>()
                .Which.Message.Should().Be("Cannot register service Specify.Tests.Stubs.Dependency1 after SUT is created");
        }

        [Test]
        public void SetInstance_should_register_instance_if_SUT_not_set()
        {
            SUT = new ContainerFor<ConcreteObjectWithMultipleConstructors>(_sourceContainer);
            var instance = new ConcreteObjectWithNoConstructor();

            SUT.Set(instance);

            _sourceContainer.Received<IContainer>().Set(instance);
        }

        [Test]
        [NotInParallel]
        public void SetInstance_should_throw_if_SUT_is_set()
        {
            SUT = new ContainerFor<ConcreteObjectWithMultipleConstructors>(_sourceContainer);
            var result = SystemUnderTestOf<ConcreteObjectWithMultipleConstructors>();
            Action register = () => SUT.Set(new ConcreteObjectWithNoConstructor());

            register.Should().Throw<InterfaceRegistrationException>()
                .Which.Message.Should().Be("Cannot register service Specify.Tests.Stubs.ConcreteObjectWithNoConstructor after SUT is created");
        }

        [Test]
        public void Get_generic_should_resolve_service()
        {
            SUT = new ContainerFor<ConcreteObjectWithNoConstructor>(_sourceContainer);
            SUT.Get<ConcreteObjectWithNoConstructor>();
            _sourceContainer.Received<IContainer>().Get<ConcreteObjectWithNoConstructor>();
        }

        [Test]
        [NotInParallel]
        public void Get_generic_should_throw_InterfaceResolutionException_if_container_throws()
        {
            SUT = new ContainerFor<ConcreteObjectWithNoConstructor>(_sourceContainer);
            _sourceContainer.Get<ConcreteObjectWithNoConstructor>(null)
                .Returns(x => { throw new Exception(); });

            Action action = () => SUT.Get<ConcreteObjectWithNoConstructor>();

            action.Should().Throw<InterfaceResolutionException>()
                .Which.Message.Should().StartWithEquivalentOf("Failed to resolve an implementation of Specify.Tests.Stubs.ConcreteObjectWithNoConstructor.");
        }

        [Test]
        public void Get_should_resolve_service()
        {
            SUT = new ContainerFor<ConcreteObjectWithNoConstructor>(_sourceContainer);
            SUT.Get(typeof(ConcreteObjectWithNoConstructor));
            _sourceContainer.Received<IContainer>().Get(typeof(ConcreteObjectWithNoConstructor));
        }

        [Test]
        [NotInParallel]
        public void Get_should_throw_InterfaceResolutionException_if_container_throws()
        {
            SUT = new ContainerFor<ConcreteObjectWithNoConstructor>(_sourceContainer);
            _sourceContainer.Get(typeof(ConcreteObjectWithNoConstructor), null)
                .Returns(x => { throw new Exception(); });

            Action action = () => SUT.Get(typeof(ConcreteObjectWithNoConstructor));

            action.Should().Throw<InterfaceResolutionException>()
                .Which.Message.Should().StartWithEquivalentOf("Failed to resolve an implementation of Specify.Tests.Stubs.ConcreteObjectWithNoConstructor.");
        }

        [Test]
        public void CanResolve_generic_should_call_container_CanResolve_generic()
        {
            SUT = new ContainerFor<ConcreteObjectWithNoConstructor>(_sourceContainer);
            SUT.CanResolve<ConcreteObjectWithNoConstructor>();
            _sourceContainer.Received<IContainer>().CanResolve<ConcreteObjectWithNoConstructor>();
        }

        [Test]
        public void CanResolve_should_call_container_CanResolve()
        {
            SUT = new ContainerFor<ConcreteObjectWithNoConstructor>(_sourceContainer);
            SUT.CanResolve(typeof(ConcreteObjectWithNoConstructor));
            _sourceContainer.Received<IContainer>().CanResolve(typeof(ConcreteObjectWithNoConstructor));
        }

        [Test]
        public void should_dispose_container_when_disposed()
        {
            SUT = new ContainerFor<ConcreteObjectWithNoConstructor>(_sourceContainer);
            SUT.Dispose();
            _sourceContainer.Received<IContainer>().Dispose();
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
