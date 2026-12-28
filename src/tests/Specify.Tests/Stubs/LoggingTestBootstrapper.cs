using System;
using Specify.Configuration;
using Specify.Containers;

namespace Specify.Tests.Stubs
{
    internal class LoggingTestBootstrapper : BootstrapperBase
    {
        protected override IContainer BuildApplicationContainer()
        {
            return new DryContainer(new DryContainerFactory().Create(MockFactory));
        }
    }

    public class ScenarioWithOnePassingStep
    {
        public void ThenItPasses()
        {
        }
    }

    public class ScenarioWithOneFailingStep
    {
        public const string FailureMessage = "The step failed on purpose.";

        public void ThenItFails()
        {
            throw new InvalidOperationException(FailureMessage);
        }
    }

    public class ScenarioWithOneFailingStepWhoseMessageHasBraces
    {
        public const string FailureMessage = "Invalid {{OrderId}} and {Customer}.";

        public void ThenItFails()
        {
            throw new InvalidOperationException(FailureMessage);
        }
    }
}
