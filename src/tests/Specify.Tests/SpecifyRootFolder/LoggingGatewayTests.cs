using System;
using AwesomeAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NUnit.Framework;

namespace Specify.Tests.SpecifyRootFolder
{
    [TestFixture]
    public class LoggingGatewayTests
    {
        [TearDown]
        public void RestoreTheDefaultLoggerFactory()
        {
            LoggingGateway.LoggerFactory = NullLoggerFactory.Instance;
        }

        [Test]
        public void the_gateway_starts_with_the_null_logger_factory()
        {
            LoggingGateway.LoggerFactory.Should().BeSameAs(NullLoggerFactory.Instance);
            object logger = "Anything".Log();
            logger.Should().BeSameAs(NullLogger.Instance);
        }

        [Test]
        public void a_logger_for_an_object_uses_its_full_type_name_as_the_category()
        {
            var factory = Substitute.For<ILoggerFactory>();
            LoggingGateway.LoggerFactory = factory;

            this.Log();

            factory.Received(1).CreateLogger(typeof(LoggingGatewayTests).FullName);
        }

        [Test]
        public void a_logger_for_a_string_uses_the_string_as_the_category()
        {
            var factory = Substitute.For<ILoggerFactory>();
            LoggingGateway.LoggerFactory = factory;

            "Host".Log();

            factory.Received(1).CreateLogger("Host");
        }

        [Test]
        public void the_gateway_asks_the_factory_for_a_logger_on_every_call()
        {
            var factory = Substitute.For<ILoggerFactory>();
            LoggingGateway.LoggerFactory = factory;

            "Host".Log();
            "Host".Log();

            factory.Received(2).CreateLogger("Host");
        }

        [Test]
        public void a_failure_in_the_factory_is_not_wrapped()
        {
            var factory = Substitute.For<ILoggerFactory>();
            factory.CreateLogger(Arg.Any<string>()).Returns(_ => throw new InvalidOperationException("factory failed"));
            LoggingGateway.LoggerFactory = factory;

            Action getLogger = () => "Host".Log();

            getLogger.Should().Throw<InvalidOperationException>().WithMessage("factory failed");
        }
    }
}
