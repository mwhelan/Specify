using System;
using AwesomeAssertions;
using Specify.Tests.Stubs;

namespace Specify.Tests.SpecifyRootFolder
{
    public class ScenarioNumberTests
    {
        private IScenario SUT;

        [Test]
        [Arguments(typeof(StubScenarioWithNumberOverridden))]
        [Arguments(typeof(StubScenarioWithNumberSetCtor))]
        public void scenario_number_should_be_able_to_be_set_in_scenario(Type scenarioType)
        {
            SUT = scenarioType.Create<IScenario>();
            SUT.Number.Should().Be(29);
        }
    }
}
