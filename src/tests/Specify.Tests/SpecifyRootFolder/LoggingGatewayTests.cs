using System;
using AwesomeAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Specify.Tests.SpecifyRootFolder
{
    [NotInParallel]
    public class LoggingGatewayTests
    {
        [After(Test)]
        public void RestoreTheDefaultLoggerFactory()
        {
            LoggingGateway.LoggerFactory = NullLoggerFactory.Instance;
        }

        [Test]
        public void LoggerFactory_should_start_as_the_null_logger_factory()
        {
            LoggingGateway.LoggerFactory.Should().BeSameAs(NullLoggerFactory.Instance);
            var logger = "Anything".Log();
            logger.Should().BeSameAs(NullLogger.Instance);
        }

        [Test]
        public void Log_should_use_the_full_type_name_of_an_object_as_the_category()
        {
            var factory = Substitute.For<ILoggerFactory>();
            LoggingGateway.LoggerFactory = factory;

            this.Log();

            factory.Received(1).CreateLogger(typeof(LoggingGatewayTests).FullName);
        }

        [Test]
        public void Log_should_use_a_string_as_the_category()
        {
            var factory = Substitute.For<ILoggerFactory>();
            LoggingGateway.LoggerFactory = factory;

            "Host".Log();

            factory.Received(1).CreateLogger("Host");
        }

        [Test]
        public void Log_should_ask_the_factory_for_a_logger_on_every_call()
        {
            var factory = Substitute.For<ILoggerFactory>();
            LoggingGateway.LoggerFactory = factory;

            "Host".Log();
            "Host".Log();

            factory.Received(2).CreateLogger("Host");
        }

        [Test]
        public void Log_should_not_wrap_a_failure_in_the_factory()
        {
            var factory = Substitute.For<ILoggerFactory>();
            factory.CreateLogger(Arg.Any<string>()).Returns(_ => throw new InvalidOperationException("factory failed"));
            LoggingGateway.LoggerFactory = factory;

            Action getLogger = () => "Host".Log();

            getLogger.Should().Throw<InvalidOperationException>().WithMessage("factory failed");
        }
    }
}
