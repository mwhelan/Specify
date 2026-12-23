using System;
using Autofac;
using NUnit.Framework;
using Shouldly;
using Specify.Autofac;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Containers.Ioc
{
    public class AutofacContainerTests : IocContainerGetTestsFor<AutofacContainer>
    {
        [Test]
        public void CanResolve_should_return_false_for_an_unregistered_concrete_class()
        {
            CreateSut().CanResolve<ConcreteObjectWithNoConstructor>().ShouldBe(false);
        }

        protected override AutofacContainer CreateSut()
        {
            Action<ContainerBuilder> registrations = builder => builder.RegisterType<ConcreteObjectWithOneInterfaceConstructor>();
            return ContainerFactory.CreateAutofacContainer<NullMockFactory>(registrations);
        }
    }
}