using NSubstitute;
using AwesomeAssertions;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Scenarios
{
    [NotInParallel]
    public abstract class ScenarioTestsFor<TSut> : ScenarioFor<TSut> where TSut : class
    {
        [Test]
        public void should_pass_every_step_of_the_scenario()
        {
            Specify();
        }
    }

    [InheritsTests]
    public class SubstituteForInterfaceDependencyTests : ScenarioTestsFor<FooSubject>
    {
        private string _result;

        public void Given_an_interface_dependency_returns_a_value()
        {
            The<IFoo>().Bar.Returns("Bar");
        }

        public void When_the_subject_uses_the_interface()
        {
            _result = SUT.DoSomethingWithInterface(The<IFoo>());
        }

        public void Then_the_configured_value_is_returned()
        {
            _result.Should().Be("Bar");
        }
    }

    [InheritsTests]
    public class SubstituteForClassDependencyTests : ScenarioTestsFor<FooSubject>
    {
        private string _result;

        public void Given_a_class_dependency_returns_a_value()
        {
            The<Foo>().Bar.Returns("Bar");
        }

        public void When_the_subject_uses_the_class()
        {
            _result = SUT.DoSomethingWithClass(The<Foo>());
        }

        public void Then_the_configured_value_is_returned()
        {
            _result.Should().Be("Bar");
        }
    }

    [InheritsTests]
    public class SubstituteForConstructorClassDependencyTests : ScenarioTestsFor<SubjectWithConstructorFoo>
    {
        private string _result;

        public void Given_a_class_dependency_returns_a_value_before_the_subject_is_touched()
        {
            The<Foo>().Bar.Returns("Bar");
        }

        public void When_the_subject_reads_the_constructor_injected_class()
        {
            _result = SUT.ReadFooBar();
        }

        public void Then_the_stubbed_value_is_returned()
        {
            _result.Should().Be("Bar");
        }
    }
}
