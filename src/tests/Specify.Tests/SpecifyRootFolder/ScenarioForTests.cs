using System;
using NSubstitute;
using AwesomeAssertions;
using Specify.Exceptions;
using Specify.Tests.Stubs;
using TestStack.BDDfy;

namespace Specify.Tests.SpecifyRootFolder
{
    [NotInParallel]
    public class ScenarioForTests
    {
        private UnitScenarioWithAllSupportedStepsInRandomOrder SUT;

        [Before(Test)]
        public void SetUp()
        {
            var container = new ContainerFor<ConcreteObjectWithNoConstructor>(Substitute.For<IContainer>());
            SUT = new UnitScenarioWithAllSupportedStepsInRandomOrder { Container = container };
        }

        [Test]
        public void specify_steps_should_wrap_standard_BDDfy_conventions()
        {
            SUT.BDDfy();

            SUT.Steps[0].Should().Be("Constructor");
            SUT.Steps[1].Should().Be("Setup");
            SUT.Steps[2].Should().Be("EstablishContext");
            SUT.Steps[3].Should().Be("GivenSomePrecondition");
            SUT.Steps[4].Should().Be("AndGivenSomeOtherPrecondition");
            SUT.Steps[5].Should().Be("WhenAction");
            SUT.Steps[6].Should().Be("AndWhenAnotherAction");
            SUT.Steps[7].Should().Be("ThenAnExpectation");
            SUT.Steps[8].Should().Be("AndThenAnotherExpectation");
            SUT.Steps[9].Should().Be("TearDown");
        }

        [Test]
        public void should_use_context_to_create_SUT()
        {
            var result = SUT.SUT;
            SUT.Container.SourceContainer.Received<IContainer>().Get<ConcreteObjectWithNoConstructor>();
        }

        [Test]
        public void SUT_should_be_singleton()
        {
            var result = SUT.SUT;

            SUT.SUT.Should().BeSameAs(result);
            SUT.Container.SourceContainer.Received<IContainer>(1).Get<ConcreteObjectWithNoConstructor>();
        }

        [Test]
        public void should_be_able_to_set_SUT_independently()
        {
            var instance = new ConcreteObjectWithNoConstructor();
            var original = SUT.SUT;

            SUT.SUT = instance;

            SUT.SUT.Should().BeSameAs(instance);
            SUT.SUT.Should().NotBeSameAs(original);
        }

        [Test]
        public void Container_RegisterType_should_call_container_to_register_type_if_SUT_not_set()
        {
            SUT.Container.Set<ConcreteObjectWithNoConstructor>();
            SUT.Container.SourceContainer.Received<IContainer>().Set<ConcreteObjectWithNoConstructor>();
        }

        [Test]
        public void Container_RegisterType_should_throw_if_SUT_is_set()
        {
            var result = SUT.SUT;
            Action register = () => SUT.Container.Set<ConcreteObjectWithNoConstructor>();

            register.Should().Throw<InterfaceRegistrationException>()
                .Which.Message.Should().Be("Cannot register service Specify.Tests.Stubs.ConcreteObjectWithNoConstructor after SUT is created");
        }

        [Test]
        public void Container_RegisterInstance_should_call_container_to_register_instance_if_SUT_not_set()
        {
            var instance = new ConcreteObjectWithNoConstructor();

            SUT.Container.Set(instance);

            SUT.Container.SourceContainer.Received<IContainer>().Set(instance);
        }

        [Test]
        public void Container_RegisterInstance_should_throw_if_SUT_is_set()
        {
            var result = SUT.SUT;
            Action register = () => SUT.Container.Set(new ConcreteObjectWithNoConstructor());

            register.Should().Throw<InterfaceRegistrationException>()
                .Which.Message.Should().Be("Cannot register service Specify.Tests.Stubs.ConcreteObjectWithNoConstructor after SUT is created");
        }

        [Test]
        public void Container_Get_should_call_container_resolve()
        {
            SUT.Container.Get<ConcreteObjectWithNoConstructor>();
            SUT.Container.SourceContainer.Received<IContainer>().Get<ConcreteObjectWithNoConstructor>();
        }
    }
}
