using NSubstitute;
using NUnit.Framework;
using Specify.Configuration;
using Specify.Tests.Logging;

namespace Specify.Tests.Configuration
{
    [TestFixture]
    public class ScenarioRunnerLoggingTests
    {
        [Test]
        public void before_all_scenarios_is_logged_to_the_bootstrappers_logger_factory()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            var bootstrapper = new LoggingTestBootstrapper { LoggerFactory = capture.LoggerFactory };
            var runner = new ScenarioRunner(bootstrapper, Substitute.For<ITestEngine>());

            runner.BeforeAllScenarios();

            capture.Sink.ShouldHaveDebug("BeforeAllScenarios")
                .WithScalarProperty("SourceContext", typeof(ScenarioRunner).FullName);
        }
    }
}
