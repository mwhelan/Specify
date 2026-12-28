using System;
using System.Linq;
using System.Text.RegularExpressions;
using Autofac;
using DryIoc;
using AwesomeAssertions;
using Specify.Autofac;
using Specify.Configuration;
using Specify.Configuration.StepScanners;
using Specify.Containers;
using Specify.Mocks;
using Specify.Tests.Stubs;
using TestStack.BDDfy;
using TestStack.BDDfy.Configuration;

namespace Specify.IntegrationTests.Containers.Ioc
{
    [InheritsTests]
    public class AutofacExamplesLifecycleTests : ExamplesLifecycleTestsFor<AutofacContainer>
    {
        protected override AutofacContainer CreateContainer()
        {
            Action<ContainerBuilder> registrations = builder =>
            {
                builder.RegisterType<UnitScenarioWithAllSupportedStepsInRandomOrderWithExamples>();
                builder.RegisterType<ExampleLifecycleAction1>().As<IPerScenarioAction>();
                builder.RegisterType<ExampleLifecycleAction2>().As<IPerScenarioAction>();
            };

            return ContainerFactory.CreateAutofacContainer<NullMockFactory>(registrations);
        }
    }
    [InheritsTests]
    public class DryExamplesLifecycleTests : ExamplesLifecycleTestsFor<DryContainer>
    {
        protected override DryContainer CreateContainer()
        {
            Action<Container> registrations = container =>
            {
                container.Register<UnitScenarioWithAllSupportedStepsInRandomOrderWithExamples>(Reuse.ScopedOrSingleton);
                container.Register<IPerScenarioAction, ExampleLifecycleAction1>(Reuse.ScopedOrSingleton);
                container.Register<IPerScenarioAction, ExampleLifecycleAction2>(Reuse.ScopedOrSingleton);
            };

            return ContainerFactory.CreateDryContainer<NullMockFactory>(registrations);
        }
    }
    [NotInParallel]
    public abstract class ExamplesLifecycleTestsFor<T> where T : IContainer
    {
        private UnitScenarioWithAllSupportedStepsInRandomOrderWithExamples SUT;

        protected abstract T CreateContainer();

        [Before(Test)]
        public void SetUp()
        {
            var container = CreateContainer();
            SUT = container.Get<UnitScenarioWithAllSupportedStepsInRandomOrderWithExamples>();
            SUT.SetContainer(container);
        }

        [Test]
        public void specify_steps_should_wrap_standard_BDDfy_conventions_with_examples()
        {
            Configurator.Scanners.ExecutableAttributeScanner.Disable();
            Configurator.Scanners.Add(() => new SpecifyExecutableAttributeStepScanner());

            SUT
                .WithExamples(SUT.Examples)
                .BDDfy(SUT.Title);

            var expected = Enumerable.Range(1, SUT.Examples.Count)
                .SelectMany(StepsOfTestCase)
                .Prepend("Constructor")
                .ToList();
            SUT.Steps.Take(expected.Count).Should().Equal(expected);
        }

        private static string[] StepsOfTestCase(int testCaseNumber)
        {
            return new[]
            {
                $"Begin test case {testCaseNumber}",
                "Action ExampleLifecycleAction1 - Before",
                "Action ExampleLifecycleAction2 - Before",
                "Setup",
                "EstablishContext",
                "GivenSomePrecondition",
                "AndGivenSomeOtherPrecondition",
                "WhenAction",
                "AndWhenAnotherAction",
                "ThenAnExpectation",
                "AndThenAnotherExpectation",
                "TearDown",
                "Action ExampleLifecycleAction2 - After",
                "Action ExampleLifecycleAction1 - After"
            };
        }
    }
    class ExampleLifecycleAction1 : ExampleLifecycleAction
    {
        public ExampleLifecycleAction1() : base(1) { }
    }
    class ExampleLifecycleAction2 : ExampleLifecycleAction
    {
        public ExampleLifecycleAction2() : base(2) { }
    }
    abstract class ExampleLifecycleAction : IPerScenarioAction
    {
        private UnitScenarioWithAllSupportedStepsInRandomOrderWithExamples _scenario;

        protected ExampleLifecycleAction(int order)
        {
            Order = order;
        }

        public void Before<TSut>(IScenario<TSut> scenario) where TSut : class
        {
            _scenario = (UnitScenarioWithAllSupportedStepsInRandomOrderWithExamples)scenario;
            if (Order == 1)
            {
                _scenario.Steps.Add($"Begin test case {_scenario.TestCaseNumber}");
            }
            _scenario.Steps.Add($"Action {GetType().Name} - Before");
        }

        public void After()
        {
            _scenario.Steps.Add($"Action {GetType().Name} - After");
        }

        public bool ShouldExecute(Type type)
        {
            return type.Name == "UnitScenarioWithAllSupportedStepsInRandomOrderWithExamples";
        }

        public int Order { get; set; }
    }

}
