using System;
using Specify.Configuration;
using Specify.Containers;

namespace Specify.Tests.Logging
{
    /// <summary>
    /// A bootstrapper for the logging tests. It derives from <see cref="BootstrapperBase"/> directly so that
    /// the configuration scanners, which look for subclasses of the default bootstrappers, never pick it.
    /// </summary>
    internal class LoggingTestBootstrapper : BootstrapperBase
    {
        protected override IContainer BuildApplicationContainer()
        {
            return new DryContainer(new DryContainerFactory().Create(MockFactory));
        }
    }

    /// <summary>
    /// A BDDfy scenario with one step that passes.
    /// </summary>
    public class ScenarioWithOnePassingStep
    {
        public void ThenItPasses()
        {
        }
    }

    /// <summary>
    /// A BDDfy scenario with one step that throws.
    /// </summary>
    public class ScenarioWithOneFailingStep
    {
        public const string FailureMessage = "The step failed on purpose.";

        public void ThenItFails()
        {
            throw new InvalidOperationException(FailureMessage);
        }
    }

    /// <summary>
    /// A BDDfy scenario with one step that throws an exception whose message contains braces,
    /// which a message template would read as placeholders or escapes.
    /// </summary>
    public class ScenarioWithOneFailingStepWhoseMessageHasBraces
    {
        public const string FailureMessage = "Invalid {{OrderId}} and {Customer}.";

        public void ThenItFails()
        {
            throw new InvalidOperationException(FailureMessage);
        }
    }
}
