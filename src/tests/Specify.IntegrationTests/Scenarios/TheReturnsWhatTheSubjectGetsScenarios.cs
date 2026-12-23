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

    public class RealClassDependency : NUnitScenarioFor<SubjectWithConstructorFoo>
    {
        private Foo _result;

        public void Given_nothing_has_been_set_for_a_class_dependency()
        {
        }

        public void When_the_subject_is_created()
        {
            _result = SUT.Dependency;
        }

        public void Then_the_subject_holds_a_real_instance()
        {
            _result.GetType().ShouldBe(typeof(Foo));
        }

        public void AndThen_The_returns_that_instance()
        {
            The<Foo>().ShouldBeSameAs(_result);
        }
    }

    public class SubstituteSetForClassDependency : NUnitScenarioFor<SubjectWithConstructorFoo>
    {
        private string _result;

        public void Given_a_substitute_is_set_for_a_class_dependency_before_the_subject_exists()
        {
            SetThe(Substitute.For<Foo>()).Bar.Returns("Bar");
        }

        public void When_the_subject_reads_the_constructor_injected_class()
        {
            _result = SUT.ReadFooBar();
        }

        public void Then_the_stubbed_value_is_returned()
        {
            _result.ShouldBe("Bar");
        }
    }
}
