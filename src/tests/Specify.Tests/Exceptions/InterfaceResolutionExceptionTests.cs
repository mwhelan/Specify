using System;
using AwesomeAssertions;
using Specify.Exceptions;
using Specify.Tests.Logging;
using Specify.Tests.Stubs;

namespace Specify.Tests.Exceptions
{
    [NotInParallel]
    public class InterfaceResolutionExceptionTests
    {
        private LogCapture _capture;
        private InterfaceResolutionException SUT;

        [Before(Test)]
        public void SetUp()
        {
            Host.Configuration.Should().NotBeNull();
            _capture = LogCapture.Start();
            _capture.ConnectToGateway();
            SUT = new InterfaceResolutionException(new Exception(), typeof(ConcreteObjectWithNoConstructor));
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

            var error = _capture.Sink.ShouldHaveError("Failed to resolve an implementation of {InterfaceName}.")
                .WithScalarProperty("SourceContext", "Specify.Exceptions.InterfaceResolutionException")
                .WithScalarProperty("InterfaceName", type.FullName);
            error.Subject.TextWithPlainValues().Should().Be(FirstLineOf(SUT.Message));
        }

        [Test]
        public void should_write_an_error_naming_the_type_when_an_InterfaceResolutionException_is_constructed()
        {
            _capture.Sink
                .ShouldHaveError(new RenderedMessage(
                    "Failed to resolve an implementation of \"Specify.Tests.Stubs.ConcreteObjectWithNoConstructor\"."))
                .WithScalarProperty("SourceContext", "Specify.Exceptions.InterfaceResolutionException");
        }

        private static string FirstLineOf(string text)
        {
            return text.Split(new[] { Environment.NewLine }, StringSplitOptions.None)[0];
        }
    }
}
