using System.Linq;
using NSubstitute;
using AwesomeAssertions;
using Specify.Configuration.StepScanners;
using Specify.Tests.Stubs;
using TestStack.BDDfy;
using TestStack.BDDfy.Configuration;

namespace Specify.Tests.SpecifyRootFolder
{
    [NotInParallel]
    public class ScenarioForExamplesTests
    {
        private static readonly string[] _stepsOfOneExample =
        {
            "Setup",
            "EstablishContext",
            "GivenSomePrecondition",
            "AndGivenSomeOtherPrecondition",
            "WhenAction",
            "AndWhenAnotherAction",
            "ThenAnExpectation",
            "AndThenAnotherExpectation",
            "TearDown"
        };

        private UnitScenarioWithAllSupportedStepsInRandomOrderWithExamples SUT;

        [Before(Test)]
        public void SetUp()
        {
            var container = new ContainerFor<ConcreteObjectWithNoConstructor>(Substitute.For<IContainer>());
            SUT = new UnitScenarioWithAllSupportedStepsInRandomOrderWithExamples { Container = container };
        }

        [Test]
        public void specify_steps_should_wrap_standard_BDDfy_conventions_with_examples()
        {
            Configurator.Scanners.ExecutableAttributeScanner.Disable();
            Configurator.Scanners.Add(() => new SpecifyExecutableAttributeStepScanner());

            SUT
                .WithExamples(SUT.Examples)
                .BDDfy(SUT.Title);

            var expected = Enumerable.Repeat(_stepsOfOneExample, SUT.Examples.Count)
                .SelectMany(steps => steps)
                .Prepend("Constructor")
                .ToList();
            SUT.Steps.Take(expected.Count).Should().Equal(expected);
        }
    }
}
