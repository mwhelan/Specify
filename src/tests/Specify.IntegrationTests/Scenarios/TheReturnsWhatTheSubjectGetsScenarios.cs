using NSubstitute;
using AwesomeAssertions;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Scenarios
{
    [NotInParallel]
    public abstract class TUnitScenarioFor<TSut> : ScenarioFor<TSut> where TSut : class
    {
        [Test]
        public override void Specify()
        {
            base.Specify();
        }
    }

    [InheritsTests]
    public class SubstituteForInterfaceDependency : TUnitScenarioFor<FooSubject>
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
    public class SubstituteForClassDependency : TUnitScenarioFor<FooSubject>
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
    public class SubstituteForConstructorClassDependency : TUnitScenarioFor<SubjectWithConstructorFoo>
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
