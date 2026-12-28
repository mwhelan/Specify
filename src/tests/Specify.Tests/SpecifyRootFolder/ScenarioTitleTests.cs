using AwesomeAssertions;
using NSubstitute;
using Specify.Tests.Stubs;

namespace Specify.Tests.SpecifyRootFolder
{
    [NotInParallel]
    public class ScenarioTitleTests
    {
        private IScenario SUT;

        [Test]
        public void should_be_full_class_name_including_parent_class_names()
        {
            SUT = new ParentScenario.ChildScenario.GrandChildScenario();
            SUT.Title.Should().Be("Parent Scenario + Child Scenario + Grand Child Scenario");
        }

        [Test]
        public void should_only_split_on_own_nesting_not_on_nested_generic_type_arguments()
        {
            SUT = new GenericParentScenario.NestedGenericScenario<GenericParentScenario.NestedTypeArgument>();
            var title = SUT.Title;

            var genericArgumentsStart = title.IndexOf('[');
            genericArgumentsStart.Should().BeGreaterThan(0);
            title.Substring(0, genericArgumentsStart).Should().Be("Generic Parent Scenario + Nested Generic Scenario`1");
            title.Substring(genericArgumentsStart).Should().NotContainEquivalentOf(" + ");
        }

        [Test]
        public void should_be_class_name_for_a_unit_specification()
        {
            SUT = new UnitScenarioWithAllSupportedStepsInRandomOrder { Container = CreateContainer() };
            SUT.Title.Should().Be("Unit Scenario With All Supported Steps In Random Order");
        }

        [Test]
        public void should_be_class_name_only_if_scenario_is_zero()
        {
            SUT = new UserStoryScenarioWithAllSupportedStepsInRandomOrder { Container = CreateContainer() };
            SUT.Title.Should().Be("User Story Scenario With All Supported Steps In Random Order");
        }

        [Test]
        public void should_be_number_and_class_name_if_number_greater_than_zero()
        {
            SUT = new UserStoryScenarioWithAllSupportedStepsInRandomOrder { Container = CreateContainer(), Number = 3 };
            SUT.Title.Should().Be("03: User Story Scenario With All Supported Steps In Random Order");
        }

        [Test]
        public void should_be_able_to_be_overridden_in_config()
        {
            SUT = new UserStoryScenarioWithAllSupportedStepsInRandomOrder { Container = CreateContainer(), Number = 3 };
            var originalTitle = Config.ScenarioTitle;
            Config.ScenarioTitle = scenario => $"Scenario {scenario.Number:00}";

            SUT.Title.Should().Be("Scenario 03");
            Config.ScenarioTitle = originalTitle;
        }

        private static ContainerFor<ConcreteObjectWithNoConstructor> CreateContainer()
        {
            return new ContainerFor<ConcreteObjectWithNoConstructor>(Substitute.For<IContainer>());
        }
    }
}
