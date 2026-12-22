using System;
using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using Serilog;
using Serilog.Sinks.InMemory;
using Specify.Tests.Logging;
using TestStack.BDDfy;

namespace Specify.Tests.Configuration
{
    [TestFixture]
    public class BootstrapperLoggingTests
    {
        private const string BootstrapperCategory = "Specify.Configuration.BootstrapperBase";

        [Test]
        public void the_logger_factory_defaults_to_the_null_logger_factory()
        {
            var bootstrapper = new LoggingTestBootstrapper();

            bootstrapper.LoggerFactory.Should().BeSameAs(NullLoggerFactory.Instance);
        }

        [Test]
        public void setting_the_logger_factory_to_null_restores_the_default()
        {
            using var capture = LogCapture.Start();
            var bootstrapper = new LoggingTestBootstrapper { LoggerFactory = capture.LoggerFactory };

            bootstrapper.LoggerFactory = null;

            bootstrapper.LoggerFactory.Should().BeSameAs(NullLoggerFactory.Instance);
        }

        [Test]
        public void without_a_logger_factory_specify_runs_and_writes_nothing_anywhere()
        {
            using var bddfy = new BddfyConfigurationScope();
            var globalSink = new InMemorySink();
            var previousGlobalLogger = Log.Logger;
            Log.Logger = new LoggerConfiguration().MinimumLevel.Verbose().WriteTo.Sink(globalSink).CreateLogger();
            try
            {
                var bootstrapper = new LoggingTestBootstrapper { LoggingEnabled = true };

                Action runSpecify = () =>
                {
                    bootstrapper.InitializeSpecify();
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
        public void initialising_writes_the_start_up_lines_to_the_logger_factory_at_debug_level()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            var bootstrapper = new LoggingTestBootstrapper { LoggerFactory = capture.LoggerFactory };

            bootstrapper.InitializeSpecify();

            capture.Sink.ShouldHaveDebug("Bootstrapper: {Bootstrapper}")
                .WithScalarProperty("SourceContext", BootstrapperCategory)
                .WithScalarProperty("Bootstrapper", typeof(LoggingTestBootstrapper).FullName);
            capture.Sink.ShouldHaveDebug("ApplicationContainer: {ApplicationContainer}")
                .WithScalarProperty("SourceContext", BootstrapperCategory);
            capture.Sink.ShouldHaveDebug("Added SpecifyStoryMetadataScanner to BDDfy pipeline.")
                .WithScalarProperty("SourceContext", BootstrapperCategory);
            capture.Sink.ShouldHaveDebug("Logging Enabled = {LoggingEnabled}.")
                .WithScalarProperty("SourceContext", BootstrapperCategory);
        }
    }
}
