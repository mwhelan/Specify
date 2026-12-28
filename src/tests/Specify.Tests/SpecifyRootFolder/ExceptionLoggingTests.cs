using System;
using System.Linq;
using AwesomeAssertions;
using Serilog.Events;
using Serilog.Parsing;
using Specify.Exceptions;
using Specify.Tests.Logging;
using Specify.Tests.Stubs;

namespace Specify.Tests.SpecifyRootFolder
{
    [NotInParallel]
    public class ExceptionLoggingTests
    {
        [Before(Test)]
        public void StartSpecify()
        {
            Host.Configuration.Should().NotBeNull();
        }

        [Test]
        public void InterfaceResolutionException_should_log_an_error_naming_the_type_as_its_message_does()
        {
            using var capture = LogCapture.Start();
            LoggingGateway.LoggerFactory = capture.LoggerFactory;
            var type = typeof(ConcreteObjectWithNoConstructor);

            var exception = new InterfaceResolutionException(new Exception(), type);

            var error = capture.Sink.ShouldHaveError("Failed to resolve an implementation of {InterfaceName}.")
                .WithScalarProperty("SourceContext", "Specify.Exceptions.InterfaceResolutionException")
                .WithScalarProperty("InterfaceName", type.FullName);
            TextWithPlainValues(error.Subject).Should().Be(FirstLineOf(exception.Message));
        }

        [Test]
        public void InterfaceRegistrationException_should_log_an_error_naming_the_type_as_its_message_does()
        {
            using var capture = LogCapture.Start();
            LoggingGateway.LoggerFactory = capture.LoggerFactory;
            var type = typeof(ConcreteObjectWithNoConstructor);

            var exception = new InterfaceRegistrationException(type);

            var error = capture.Sink.ShouldHaveError("Cannot register service {ServiceName} after SUT is created")
                .WithScalarProperty("SourceContext", "Specify.Exceptions.InterfaceRegistrationException")
                .WithScalarProperty("ServiceName", type.FullName);
            TextWithPlainValues(error.Subject).Should().Be(exception.Message);
        }

        private static string TextWithPlainValues(LogEvent logEvent)
        {
            return string.Concat(logEvent.MessageTemplate.Tokens.Select(token =>
                token is PropertyToken property &&
                logEvent.Properties.TryGetValue(property.PropertyName, out var value) &&
                value is ScalarValue scalar
                    ? scalar.Value?.ToString()
                    : token.ToString()));
        }

        private static string FirstLineOf(string text)
        {
            return text.Split(new[] { Environment.NewLine }, StringSplitOptions.None)[0];
        }
    }
}
