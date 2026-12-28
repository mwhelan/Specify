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
        public void scenario_title_should_be_full_class_name_including_parent_class_names()
        {
            SUT = new ParentScenario.ChildScenario.GrandChildScenario();
            SUT.Title.Should().Be("Parent Scenario + Child Scenario + Grand Child Scenario");
        }

        [Test]
        public void scenario_title_should_only_split_on_own_nesting_not_on_nested_generic_type_arguments()
        {
            SUT = new GenericParentScenario.NestedGenericScenario<GenericParentScenario.NestedTypeArgument>();
            var title = SUT.Title;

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
            SUT = new UnitScenarioWithAllSupportedStepsInRandomOrder { Container = CreateContainer() };
            SUT.Title.Should().Be("Unit Scenario With All Supported Steps In Random Order");
        }

        [Test]
        public void scenario_title_should_be_class_name_only_if_scenario_is_zero()
        {
            SUT = new UserStoryScenarioWithAllSupportedStepsInRandomOrder { Container = CreateContainer() };
            SUT.Title.Should().Be("User Story Scenario With All Supported Steps In Random Order");
        }

        [Test]
        public void scenario_title_should_be_number_and_class_name_if_number_greater_than_zero()
        {
            SUT = new UserStoryScenarioWithAllSupportedStepsInRandomOrder { Container = CreateContainer(), Number = 3 };
            SUT.Title.Should().Be("03: User Story Scenario With All Supported Steps In Random Order");
        }

        [Test]
        public void scenario_title_should_be_able_to_be_overridden_in_config()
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
