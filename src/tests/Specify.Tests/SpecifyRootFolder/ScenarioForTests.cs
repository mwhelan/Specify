using System;
using NSubstitute;
using AwesomeAssertions;
using Specify.Configuration.StepScanners;
using Specify.Exceptions;
using Specify.Tests.Stubs;
using TestStack.BDDfy;
using TestStack.BDDfy.Configuration;

namespace Specify.Tests.SpecifyRootFolder
{
    [NotInParallel]
    public class ScenarioForTests
    {
        [Test]
        public void specify_steps_should_wrap_standard_BDDfy_conventions_with_examples()
        {
            Configurator.Scanners.ExecutableAttributeScanner.Disable();
            Configurator.Scanners.Add(() => new SpecifyExecutableAttributeStepScanner());

            var container = new ContainerFor<ConcreteObjectWithNoConstructor>(Substitute.For<IContainer>());
            var sut = new UnitScenarioWithAllSupportedStepsInRandomOrderWithExamples() { Container = container };

            sut
                .WithExamples(sut.Examples)
                .BDDfy(sut.Title);

            sut.Steps[0].Should().Be("Constructor");

            for (int i = 0; i < sut.Examples.Count; i++)
            {
                //sut.Steps[(i*11)+1].Should().Be("BeginTestCase");             // Specify begin test case method
                sut.Steps[(i*9)+1].Should().Be("Setup");
                sut.Steps[(i*9)+2].Should().Be("EstablishContext");
                sut.Steps[(i*9)+3].Should().Be("GivenSomePrecondition");
                sut.Steps[(i*9)+4].Should().Be("AndGivenSomeOtherPrecondition");
                sut.Steps[(i*9)+5].Should().Be("WhenAction");
                sut.Steps[(i*9)+6].Should().Be("AndWhenAnotherAction");
                sut.Steps[(i*9)+7].Should().Be("ThenAnExpectation");
                sut.Steps[(i*9)+8].Should().Be("AndThenAnotherExpectation");
                sut.Steps[(i*9)+9].Should().Be("TearDown");
                //sut.Steps[(i*11)+11].Should().Be("EndTestCase");              // Specify end test case method
            }
        }

        [Test]
        public void specify_steps_should_wrap_standard_BDDfy_conventions()
        {
            var container = new ContainerFor<ConcreteObjectWithNoConstructor>(Substitute.For<IContainer>());
            var sut = new UnitScenarioWithAllSupportedStepsInRandomOrder() {Container = container};

            sut.BDDfy();

            sut.Steps[0].Should().Be("Constructor");

            //sut.Steps[1].Should().Be("BeginTestCase"); // Specify begin test case method
            sut.Steps[1].Should().Be("Setup");
            sut.Steps[2].Should().Be("EstablishContext");
            sut.Steps[3].Should().Be("GivenSomePrecondition");
            sut.Steps[4].Should().Be("AndGivenSomeOtherPrecondition");
            sut.Steps[5].Should().Be("WhenAction");
            sut.Steps[6].Should().Be("AndWhenAnotherAction");
            sut.Steps[7].Should().Be("ThenAnExpectation");
            sut.Steps[8].Should().Be("AndThenAnotherExpectation");
            sut.Steps[9].Should().Be("TearDown");
            //sut.Steps[11].Should().Be("EndTestCase"); // Specify end test case method

        }

        [Test]
        public void should_use_context_to_create_sut()
        {
            var sut = CreateSut();
            var result = sut.SUT;
            sut.Container.SourceContainer.Received<IContainer>().Get<ConcreteObjectWithNoConstructor>();
        }

        [Test]
        public void sut_should_be_singleton()
        {
            var sut = CreateSut();
            var result = sut.SUT;

            sut.SUT.Should().BeSameAs(result);
            sut.Container.SourceContainer.Received<IContainer>(1).Get<ConcreteObjectWithNoConstructor>();
        }
        [Test]
        public void should_be_able_to_set_sut_independently()
        {
            var instance = new ConcreteObjectWithNoConstructor();
            var sut = CreateSut();
            var original = sut.SUT;

            sut.SUT = instance;

            sut.SUT.Should().BeSameAs(instance);
            sut.SUT.Should().NotBeSameAs(original);
        }

        [Test]
        public void Container_RegisterType_should_call_container_to_register_type_if_SUT_not_set()
        {
            var sut = CreateSut();
            sut.Container.Set<ConcreteObjectWithNoConstructor>();
            sut.Container.SourceContainer.Received<IContainer>().Set<ConcreteObjectWithNoConstructor>();
        }

        [Test]
        public void Container_RegisterType_should_throw_if_SUT_is_set()
        {
            var sut = CreateSut();
            var result = sut.SUT;
            Action register = () => sut.Container.Set<ConcreteObjectWithNoConstructor>();

            register.Should().Throw<InterfaceRegistrationException>()
                .Which.Message.Should().Be("Cannot register service Specify.Tests.Stubs.ConcreteObjectWithNoConstructor after SUT is created");
        }

        [Test]
        public void Container_RegisterInstance_should_call_container_to_register_instance_if_SUT_not_set()
        {
            var instance = new ConcreteObjectWithNoConstructor();
            var sut = CreateSut();

            sut.Container.Set(instance);

            sut.Container.SourceContainer.Received<IContainer>().Set(instance);
        }

        [Test]
        public void Container_RegisterInstance_should_throw_if_SUT_is_set()
        {
            var sut = CreateSut();
            var result = sut.SUT;
            Action register = () => sut.Container.Set(new ConcreteObjectWithNoConstructor());

            register.Should().Throw<InterfaceRegistrationException>()
                .Which.Message.Should().Be("Cannot register service Specify.Tests.Stubs.ConcreteObjectWithNoConstructor after SUT is created");
        }    
    
        [Test]
        public void Container_Get_should_call_container_resolve()
        {
            var sut = CreateSut();
            sut.Container.Get<ConcreteObjectWithNoConstructor>();
            sut.Container.SourceContainer.Received<IContainer>().Get<ConcreteObjectWithNoConstructor>();
        }

        [Test]
        public void scenario_title_should_be_full_class_name_including_parent_class_names()
        {
            var sut = new ParentScenario.ChildScenario.GrandChildScenario();
            sut.Title.Should().Be("Parent Scenario + Child Scenario + Grand Child Scenario");
        }

        [Test]
        public void scenario_title_should_only_split_on_own_nesting_not_on_nested_generic_type_arguments()
        {
            var sut = new GenericParentScenario.NestedGenericScenario<GenericParentScenario.NestedTypeArgument>();
            var title = sut.Title;

            var genericArgumentsStart = title.IndexOf('[');
            genericArgumentsStart.Should().BeGreaterThan(0);
            title.Substring(0, genericArgumentsStart).Should().Be("Generic Parent Scenario + Nested Generic Scenario`1");
            title.Substring(genericArgumentsStart).Should().NotContainEquivalentOf(" + ");
        }

        [Test]
        [Arguments(@"Scenario", @"Scenario")]
        [Arguments(@"Parent+Child+GrandChild", @"Parent|Child|GrandChild")]
        [Arguments(@"Odd\+Name+Child", @"Odd\+Name|Child")]
        [Arguments(@"Ends\\+Child", @"Ends\\|Child")]
        [Arguments(@"Odd\[Name+Child", @"Odd\[Name|Child")]
        [Arguments(@"Parent+Generic`1[[Outer+Arg, Asm, Version=1.0.0.0]]", @"Parent|Generic`1[[Outer+Arg, Asm, Version=1.0.0.0]]")]
        [Arguments(@"Trailing\", @"Trailing\")]
        public void nesting_levels_should_split_only_on_unescaped_plus_before_generic_arguments(string input, string expected)
        {
            string.Join("|", Config.SplitNestingLevels(input)).Should().Be(expected);
        }

		[Test]
        public void unit_specification_title_should_be_class_name()
        {
            var sut = CreateSut();
            sut.Title.Should().Be("Unit Scenario With All Supported Steps In Random Order");
        }

        [Test]
        public void scenario_title_should_be_class_name_only_if_scenario_is_zero()
        {
            var container = new ContainerFor<ConcreteObjectWithNoConstructor>(Substitute.For<IContainer>());
            var sut = new UserStoryScenarioWithAllSupportedStepsInRandomOrder {Container = container};
            sut.Title.Should().Be("User Story Scenario With All Supported Steps In Random Order");
        }
        [Test]
        public void scenario_title_should_be_number_and_class_name_if_number_greater_than_zero()
        {
            var container = new ContainerFor<ConcreteObjectWithNoConstructor>(Substitute.For<IContainer>());
            var sut = new UserStoryScenarioWithAllSupportedStepsInRandomOrder {Container = container, Number = 3};
            sut.Title.Should().Be("03: User Story Scenario With All Supported Steps In Random Order");
        }

        [Test]
        public void scenario_title_can_be_overridden_in_config()
        {
            var originalTitle = Config.ScenarioTitle;
            Config.ScenarioTitle = scenario => $"Scenario {scenario.Number:00}";
            var container = new ContainerFor<ConcreteObjectWithNoConstructor>(Substitute.For<IContainer>());

            var sut = new UserStoryScenarioWithAllSupportedStepsInRandomOrder { Container = container, Number = 3 };

            sut.Title.Should().Be("Scenario 03");
            Config.ScenarioTitle = originalTitle;
        }

        [Test]
        [Arguments(typeof(StubScenarioWithNumberOverridden))]
        [Arguments(typeof(StubScenarioWithNumberSetCtor))]
        public void scenario_number_can_be_set_in_scenario(Type scenarioType)
        {
            scenarioType.Create<IScenario>().Number.Should().Be(29);
        }

        private static UnitScenarioWithAllSupportedStepsInRandomOrder CreateSut()
        {
            var container = new ContainerFor<ConcreteObjectWithNoConstructor>(Substitute.For<IContainer>());
            var sut = new UnitScenarioWithAllSupportedStepsInRandomOrder { Container = container };
            return sut;
        }
    }
}