using NUnit.Framework;
using Shouldly;
using Specify.Exceptions;

namespace Specify.NoMockingLibrary.Tests
{
    [TestFixture]
    public class RunningWithoutAMockingLibraryTests
    {
        [Test]
        public void a_scenario_whose_subject_has_no_dependencies_passes()
        {
            var scenario = new DoublingANumber();

            scenario.Specify();

            scenario.Result.ShouldBe(4);
        }

        [Test]
        public void a_concrete_dependency_is_a_real_instance_and_the_one_The_returns()
        {
            var scenario = new UsingAConcreteDependency();

            scenario.Specify();

            scenario.Received.ShouldBeOfType<Calculator>();
            scenario.ReturnedByTheBefore.ShouldBeSameAs(scenario.Received);
            scenario.ReturnedByTheAfter.ShouldBeSameAs(scenario.Received);
        }

        [Test]
        public void each_test_gets_its_own_concrete_instance()
        {
            var first = new UsingAConcreteDependency();
            var second = new UsingAConcreteDependency();

            first.Specify();
            second.Specify();

            first.Received.ShouldNotBeSameAs(second.Received);
        }

        [Test]
        public void an_unsupplied_interface_stops_with_the_ways_out()
        {
            var scenario = new UsingAnInterfaceNobodySupplied();

            var exception = Should.Throw<InterfaceResolutionException>(() => scenario.Specify());

            exception.InnerException.ShouldNotBeNull();
            exception.InnerException.GetType().FullName.ShouldBe("DryIoc.ContainerException");
            exception.Message.ShouldContain("the interface " + typeof(IFoo).FullName);
            exception.Message.ShouldContain("subject under test is " + typeof(SubjectWithInterfaceDependency).FullName);
            exception.Message.ShouldContain("Set an instance of " + typeof(IFoo).FullName + " in the test before the subject is first used");
            exception.Message.ShouldContain("Register an implementation of it in the project's configuration class");
            exception.Message.ShouldContain("Install a mocking library (NSubstitute, Moq or FakeItEasy) so Specify can supply a mock");
            exception.Message.ShouldContain("Bootstrapper: DefaultBootstrapper");
            exception.Message.ShouldContain("Application Container: DryContainer");
            exception.Message.ShouldContain("Mock Provider: No mock factory detected");
        }

        [Test]
        public void a_missing_type_that_is_not_an_interface_is_called_a_type()
        {
            var scenario = new UsingAnAbstractClassNobodySupplied();

            var exception = Should.Throw<InterfaceResolutionException>(() => scenario.Specify());

            exception.Message.ShouldContain("the type " + typeof(Shape).FullName);
            exception.Message.ShouldNotContain("interface");
        }

        [Test]
        public void an_instance_set_before_the_subject_is_created_is_used()
        {
            var scenario = new UsingAnInterfaceTheTestSupplied();

            scenario.Specify();

            scenario.Received.ShouldBeSameAs(scenario.Supplied);
        }
    }

    public class DoublingANumber : ScenarioFor<SubjectWithNoDependencies>
    {
        public int Result;

        public void WhenTheNumberIsDoubled()
        {
            Result = SUT.Double(2);
        }
    }

    public class UsingAConcreteDependency : ScenarioFor<SubjectWithConcreteDependency>
    {
        public Calculator ReturnedByTheBefore;
        public Calculator Received;
        public Calculator ReturnedByTheAfter;

        public void GivenTheDependencyIsAskedFor()
        {
            ReturnedByTheBefore = The<Calculator>();
        }

        public void WhenTheSubjectIsCreated()
        {
            Received = SUT.Calculator;
        }

        public void ThenItCanBeAskedForAgain()
        {
            ReturnedByTheAfter = The<Calculator>();
        }
    }

    public class UsingAnInterfaceNobodySupplied : ScenarioFor<SubjectWithInterfaceDependency>
    {
        public void WhenTheSubjectIsCreated()
        {
            SUT.ShouldNotBeNull();
        }
    }

    public class UsingAnAbstractClassNobodySupplied : ScenarioFor<SubjectWithAbstractDependency>
    {
        public void WhenTheSubjectIsCreated()
        {
            SUT.ShouldNotBeNull();
        }
    }

    public class UsingAnInterfaceTheTestSupplied : ScenarioFor<SubjectWithInterfaceDependency>
    {
        public IFoo Supplied = new Foo();
        public IFoo Received;

        public void GivenAnInstanceIsSet()
        {
            SetThe<IFoo>(Supplied);
        }

        public void WhenTheSubjectIsCreated()
        {
            Received = SUT.Foo;
        }
    }
}
