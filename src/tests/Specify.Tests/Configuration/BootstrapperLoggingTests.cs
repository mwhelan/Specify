using System;
using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Serilog;
using Serilog.Sinks.InMemory;
using Specify.Tests.Logging;
using Specify.Tests.Stubs;
using TestStack.BDDfy;

namespace Specify.Tests.Configuration
{
    [NotInParallel]
    public class BootstrapperLoggingTests
    {
        private const string _bootstrapperCategory = "Specify.Configuration.BootstrapperBase";

        private LoggingTestBootstrapper SUT;

        [Before(Test)]
        public void SetUp()
        {
            SUT = new LoggingTestBootstrapper();
        }

        [Test]
        public void LoggerFactory_should_default_to_the_null_logger_factory()
        {
            SUT.LoggerFactory.Should().BeSameAs(NullLoggerFactory.Instance);
        }

        [Test]
        public void LoggerFactory_should_restore_the_default_when_set_to_null()
        {
            using var capture = LogCapture.Start();
            SUT.LoggerFactory = capture.LoggerFactory;

            SUT.LoggerFactory = null;

            SUT.LoggerFactory.Should().BeSameAs(NullLoggerFactory.Instance);
        }

        [Test]
        public void InitializeSpecify_should_run_and_write_nothing_anywhere_without_a_logger_factory()
        {
            using var bddfy = new BddfyConfigurationScope();
            var globalSink = new InMemorySink();
            var previousGlobalLogger = Log.Logger;
            Log.Logger = new LoggerConfiguration().MinimumLevel.Verbose().WriteTo.Sink(globalSink).CreateLogger();
            try
            {
                SUT.LoggingEnabled = true;

                Action runSpecify = () =>
                {
                    SUT.InitializeSpecify();
                    new ScenarioWithOnePassingStep().BDDfy();
                };

                runSpecify.Should().NotThrow();
                LoggingGateway.LoggerFactory.Should().BeSameAs(NullLoggerFactory.Instance);
                globalSink.LogEvents.Should().BeEmpty();
            }
            finally
            {
                Log.Logger = previousGlobalLogger;
            }
        }

        [Test]
        public void InitializeSpecify_should_write_the_start_up_lines_to_the_logger_factory_at_debug_level()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            SUT.LoggerFactory = capture.LoggerFactory;

            SUT.InitializeSpecify();

            capture.Sink.ShouldHaveDebug("Bootstrapper: {Bootstrapper}")
                .WithScalarProperty("SourceContext", _bootstrapperCategory)
                .WithScalarProperty("Bootstrapper", typeof(LoggingTestBootstrapper).FullName);
            capture.Sink.ShouldHaveDebug("ApplicationContainer: {ApplicationContainer}")
                .WithScalarProperty("SourceContext", _bootstrapperCategory);
            capture.Sink.ShouldHaveDebug("Added SpecifyStoryMetadataScanner to BDDfy pipeline.")
                .WithScalarProperty("SourceContext", _bootstrapperCategory);
            capture.Sink.ShouldHaveDebug("Logging Enabled = {LoggingEnabled}.")
                .WithScalarProperty("SourceContext", _bootstrapperCategory);
        }
    }
}
