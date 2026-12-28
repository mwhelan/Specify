using NSubstitute;
using Specify.Configuration;
using Specify.Tests.Logging;
using Specify.Tests.Stubs;

namespace Specify.Tests.Configuration
{
    [NotInParallel]
    public class ScenarioRunnerLoggingTests
    {
        private LoggingTestBootstrapper _bootstrapper;
        private ScenarioRunner SUT;

        [Before(Test)]
        public void SetUp()
        {
            _bootstrapper = new LoggingTestBootstrapper();
            SUT = new ScenarioRunner(_bootstrapper, Substitute.For<ITestEngine>());
        }

        [Test]
        public void BeforeAllScenarios_should_be_logged_to_the_bootstrappers_logger_factory()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            _bootstrapper.LoggerFactory = capture.LoggerFactory;

            SUT.BeforeAllScenarios();

            capture.Sink.ShouldHaveDebug("BeforeAllScenarios")
                .WithScalarProperty("SourceContext", typeof(ScenarioRunner).FullName);
        }
    }
}
