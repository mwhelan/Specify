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
        public void UnitScenario_instance_should_return_true_if_UnitScenario()
        {
            new StubUnitScenario()
                .IsUnitScenario()
                .Should().BeTrue();
        }

        [Test]
        public void UnitScenario_type_should_return_true_if_UnitScenario()
        {
            typeof(StubUnitScenario)
                .IsUnitScenario()
                .Should().BeTrue();
        }

        [Test]
        public void StoryScenario_instance_should_return_false_if_not_UnitScenario()
        {
            new StubUserStoryScenario()
                .IsUnitScenario()
                .Should().BeFalse();;
        }

        [Test]
        public void StoryScenario_type_should_return_false_if_not_UnitScenario()
        {
            typeof (StubUserStoryScenario)
                .IsUnitScenario()
                .Should().BeFalse();
        }

        [Test]
        public void NonScenario_type_should_return_false_if_not_UnitScenario()
        {
            typeof(Dependency1)
                .IsUnitScenario()
                .Should().BeFalse();
        }

        [Test]
        public void StoryScenario_instance_should_return_true_if_StoryScenario()
        {
            new StubUserStoryScenario()
                .IsStoryScenario()
                .Should().BeTrue();
        }

        [Test]
        public void StoryScenario_type_should_return_true_if_StoryScenario()
        {
            new StubUserStoryScenario()
                .IsStoryScenario()
                .Should().BeTrue();
        }

        [Test]
        public void StoryScenario_instance_should_return_false_if_not_StoryScenario()
        {
            new StubUnitScenario()
                .IsStoryScenario()
                .Should().BeFalse();;
        }

        [Test]
        public void StoryScenario_type_should_return_false_if__not_StoryScenario()
        {
            typeof (StubUnitScenario)
                .IsStoryScenario()
                .Should().BeFalse();
        }

        [Test]
        public void NonScenario_type_should_return_false_if_not_StoryScenario()
        {
            typeof(Dependency1)
                .IsStoryScenario()
                .Should().BeFalse();
        }

        [Test]
        public void Nested_StoryScenario_instance_should_return_true_if_StoryScenario()
        {
            new UserStoryScenarioWithAllSupportedStepsInRandomOrder()
                .IsStoryScenario()
                .Should().BeTrue(); ;
        }

        [Test]
        public void Nested_StoryScenario_type_should_return_true_if_StoryScenario()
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