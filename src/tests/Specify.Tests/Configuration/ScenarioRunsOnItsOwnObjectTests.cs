using NUnit.Framework;
using Shouldly;
using Specify.Tests.Stubs;

namespace Specify.Tests.Configuration
{
    [TestFixture]
    public class ScenarioRunsOnItsOwnObjectTests
    {
        [Test]
        public void steps_see_a_field_set_on_the_object_before_Specify_is_called()
        {
            var scenario = new ScenarioWithFieldSetByTheRunner { ValueSetBeforeSpecify = "set by the runner" };

            scenario.Specify();

            scenario.ValueSeenByStep.ShouldBe("set by the runner");
        }

        [Test]
        public void the_scenario_constructor_runs_once()
        {
            ScenarioCountingItsConstructions.Constructions = 0;

            new ScenarioCountingItsConstructions().Specify();

            ScenarioCountingItsConstructions.Constructions.ShouldBe(1);
        }

        public class ScenarioWithFieldSetByTheRunner : ScenarioFor<Dependency1>
        {
            public string ValueSetBeforeSpecify;
            public string ValueSeenByStep;

            public void WhenTheStepRuns()
            {
                ValueSeenByStep = ValueSetBeforeSpecify;
            }
        }

        public class ScenarioCountingItsConstructions : ScenarioFor<Dependency1>
        {
            public static int Constructions;

            public ScenarioCountingItsConstructions()
            {
                Constructions++;
            }

            public void ThenNothingHappens()
            {
            }
        }
    }
}
