using AwesomeAssertions;
using Specify.Tests.Stubs;

namespace Specify.Tests.SpecifyRootFolder
{
    public class ScenarioExtensionsTests
    {
        [Test]
        public void IsScenario_type_should_return_true_if_concrete_scenario()
        {
            typeof(StubUnitScenario).IsScenario().Should().BeTrue();
            typeof(StubUserStoryScenario).IsScenario().Should().BeTrue();
        }

        [Test]
        public void IsScenario_type_should_return_false_if_not_concrete_scenario()
        {
            typeof(Dependency1).IsScenario().Should().BeFalse();
            typeof(IScenario).IsScenario().Should().BeFalse();
        }

        [Test]
        public void IsUnitScenario_should_return_true_for_a_UnitScenario_instance()
        {
            new StubUnitScenario()
                .IsUnitScenario()
                .Should().BeTrue();
        }

        [Test]
        public void IsUnitScenario_should_return_true_for_a_UnitScenario_type()
        {
            typeof(StubUnitScenario)
                .IsUnitScenario()
                .Should().BeTrue();
        }

        [Test]
        public void IsUnitScenario_should_return_false_for_a_StoryScenario_instance()
        {
            new StubUserStoryScenario()
                .IsUnitScenario()
                .Should().BeFalse();;
        }

        [Test]
        public void IsUnitScenario_should_return_false_for_a_StoryScenario_type()
        {
            typeof (StubUserStoryScenario)
                .IsUnitScenario()
                .Should().BeFalse();
        }

        [Test]
        public void IsUnitScenario_should_return_false_for_a_non_scenario_type()
        {
            typeof(Dependency1)
                .IsUnitScenario()
                .Should().BeFalse();
        }

        [Test]
        public void IsStoryScenario_should_return_true_for_a_StoryScenario_instance()
        {
            new StubUserStoryScenario()
                .IsStoryScenario()
                .Should().BeTrue();
        }

        [Test]
        public void IsStoryScenario_should_return_true_for_a_StoryScenario_type()
        {
            new StubUserStoryScenario()
                .IsStoryScenario()
                .Should().BeTrue();
        }

        [Test]
        public void IsStoryScenario_should_return_false_for_a_UnitScenario_instance()
        {
            new StubUnitScenario()
                .IsStoryScenario()
                .Should().BeFalse();;
        }

        [Test]
        public void IsStoryScenario_should_return_false_for_a_UnitScenario_type()
        {
            typeof (StubUnitScenario)
                .IsStoryScenario()
                .Should().BeFalse();
        }

        [Test]
        public void IsStoryScenario_should_return_false_for_a_non_scenario_type()
        {
            typeof(Dependency1)
                .IsStoryScenario()
                .Should().BeFalse();
        }

        [Test]
        public void IsStoryScenario_should_return_true_for_a_nested_StoryScenario_instance()
        {
            new UserStoryScenarioWithAllSupportedStepsInRandomOrder()
                .IsStoryScenario()
                .Should().BeTrue(); ;
        }

        [Test]
        public void IsStoryScenario_should_return_true_for_a_nested_StoryScenario_type()
        {
            typeof(UserStoryScenarioWithAllSupportedStepsInRandomOrder)
                .IsStoryScenario()
                .Should().BeTrue(); ;
        }

        [Test]
        public void SutType_should_return_type_of_SUT()
        {
            new StubUnitScenario()
                .SutType()
                .Should().Be(typeof(ConcreteObjectWithMultipleConstructors));
        }
    }
}