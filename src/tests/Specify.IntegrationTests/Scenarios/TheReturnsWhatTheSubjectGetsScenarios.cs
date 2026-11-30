using NSubstitute;
using NUnit.Framework;
using Shouldly;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Scenarios
{
    public abstract class NUnitScenarioFor<TSut> : ScenarioFor<TSut> where TSut : class
    {
        [Test]
        public override void Specify()
        {
            base.Specify();
        }
    }

    public class SubstituteForInterfaceDependency : NUnitScenarioFor<FooSubject>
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
            _result.ShouldBe("Bar");
        }
    }

    public class SubstituteForClassDependency : NUnitScenarioFor<FooSubject>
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
            _result.ShouldBe("Bar");
        }
    }
}
