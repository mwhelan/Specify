using System;
using DryIoc;
using NUnit.Framework;
using Shouldly;
using Specify.Containers;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Containers.Ioc
{
    public class DryContainerGetTests : IocContainerGetTestsFor<DryContainer>
    {
        [Test]
        public void CanResolve_should_return_true_for_an_unregistered_concrete_class()
        {
            // The container of a test, not the application container, which builds nothing that is not registered.
            var sut = CreateSut().Get<IContainer>();

            sut.CanResolve<ConcreteObjectWithNoConstructor>().ShouldBe(true);
            sut.Get<ConcreteObjectWithNoConstructor>().ShouldNotBeNull();
        }

        protected override DryContainer CreateSut()
        {
            Action<Container> registrations = container => container.Register<ConcreteObjectWithOneInterfaceConstructor>();
            return ContainerFactory.CreateDryContainer<NullMockFactory>(registrations);
        }
    }

    public class DryContainerSetTests : IocContainerSetTestsFor<DryContainer>
    {
        protected override DryContainer CreateSut()
        {
            Action<Container> registrations = container => container.Register<ConcreteObjectWithOneInterfaceConstructor>();
            return ContainerFactory.CreateDryContainer<NullMockFactory>(registrations);
        }
    }

}
