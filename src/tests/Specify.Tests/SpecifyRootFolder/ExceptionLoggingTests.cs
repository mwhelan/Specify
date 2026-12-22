using System;
using System.Linq;
using AwesomeAssertions;
using NUnit.Framework;
using Serilog.Events;
using Serilog.Parsing;
using Specify.Exceptions;
using Specify.Tests.Logging;
using Specify.Tests.Stubs;

namespace Specify.Tests.SpecifyRootFolder
{
    [TestFixture]
    public class ExceptionLoggingTests
    {
        [SetUp]
        public void StartSpecify()
        {
            // The exceptions read Specify's configuration while they build their messages, which starts
            // Specify the first time and gives the gateway the start-up bootstrapper's logger factory.
            // Start it before each test connects its own factory.
            Host.Configuration.Should().NotBeNull();
        }

        [Test]
        public void an_InterfaceResolutionException_logs_an_error_naming_the_type_as_its_message_does()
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
        public void an_InterfaceRegistrationException_logs_an_error_naming_the_type_as_its_message_does()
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

        // Serilog's rendered text puts quotes round string values. The exception message does not, so
        // compare against the template with each value written out plainly.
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
