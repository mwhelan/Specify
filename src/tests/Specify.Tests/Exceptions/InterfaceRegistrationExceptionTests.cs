using AwesomeAssertions;
using Specify.Exceptions;
using Specify.Tests.Logging;
using Specify.Tests.Stubs;

namespace Specify.Tests.Exceptions
{
    [NotInParallel]
    public class InterfaceRegistrationExceptionTests
    {
        private LogCapture _capture;
        private InterfaceRegistrationException SUT;

        [Before(Test)]
        public void SetUp()
        {
            Host.Configuration.Should().NotBeNull();
            _capture = LogCapture.Start();
            _capture.ConnectToGateway();
            SUT = new InterfaceRegistrationException(typeof(ConcreteObjectWithNoConstructor));
        }

        [After(Test)]
        public void DisposeTheCapture()
        {
            _capture.Dispose();
        }

        [Test]
        public void should_log_an_error_naming_the_type_as_its_message_does()
        {
            var type = typeof(ConcreteObjectWithNoConstructor);

            var error = _capture.Sink.ShouldHaveError("Cannot register service {ServiceName} after SUT is created")
                .WithScalarProperty("SourceContext", "Specify.Exceptions.InterfaceRegistrationException")
                .WithScalarProperty("ServiceName", type.FullName);
            error.Subject.TextWithPlainValues().Should().Be(SUT.Message);
        }
    }
}
