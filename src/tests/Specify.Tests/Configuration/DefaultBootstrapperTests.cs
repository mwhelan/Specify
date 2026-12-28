using AwesomeAssertions;
using Specify.Configuration;
using Specify.Tests.Logging;

namespace Specify.Tests.Configuration
{
    public class DefaultBootstrapperTests
    {
        private DefaultBootstrapper SUT;

        [Before(Test)]
        public void SetUp()
        {
            SUT = new DefaultBootstrapper();
        }

        [Test]
        public void MockingPolicy_should_default_to_AbstractionsAndClasses()
        {
            SUT.MockingPolicy.Should().Be(MockingPolicy.AbstractionsAndClasses);
        }

        [Test]
        [NotInParallel]
        public void InitializeSpecify_should_write_the_active_MockingPolicy_to_the_logger_factory()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            capture.ConnectTo(SUT);
            SUT.MockingPolicy = MockingPolicy.AbstractionsOnly;

            SUT.InitializeSpecify();

            capture.Sink.ShouldHaveDebug("MockingPolicy: {MockingPolicy}")
                .WithScalarProperty("MockingPolicy", MockingPolicy.AbstractionsOnly);
        }
    }
}
