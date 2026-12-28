using System;
using System.Collections.Generic;
using System.Linq;
using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Serilog;
using Serilog.Events;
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

        private const string _scenarioTemplate =
            "Scenario: {ScenarioTitle} Result: {ScenarioResult} Duration: {DurationMilliseconds} milliseconds.";

        private const string _stepTemplate =
            "Step: {StepTitle} Result: {StepResult} Duration: {DurationMilliseconds} milliseconds.";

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

        [Test]
        public void InitializeSpecify_should_write_scenario_and_step_lines_when_a_scenario_runs_with_logging_enabled()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            SUT.LoggingEnabled = true;
            capture.ConnectTo(SUT);
            SUT.InitializeSpecify();

            new ScenarioWithOnePassingStep().BDDfy();

            RenderedLines(capture).Should().ContainSingle(line => line.StartsWith("Scenario: "));
            RenderedLines(capture).Should().ContainSingle(line => line.StartsWith("Step: "));
        }

        [Test]
        public void InitializeSpecify_should_write_no_scenario_or_step_lines_when_a_scenario_runs_with_logging_disabled()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            SUT.LoggingEnabled = false;
            capture.ConnectTo(SUT);
            SUT.InitializeSpecify();

            new ScenarioWithOnePassingStep().BDDfy();

            RenderedLines(capture).Should().NotBeEmpty("the start-up lines are still written");
            RenderedLines(capture).Should().NotContain(line => line.StartsWith("Scenario:") || line.StartsWith("Step:"));
        }

        [Test]
        public void InitializeSpecify_should_write_the_start_up_lines_when_a_bootstrapper_is_initialised()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            capture.ConnectTo(SUT);

            SUT.InitializeSpecify();

            capture.Sink
                .ShouldHaveDebug(new RenderedMessage("Added SpecifyStoryMetadataScanner to BDDfy pipeline."))
                .WithScalarProperty("SourceContext", _bootstrapperCategory);
            capture.Sink
                .ShouldHaveDebug(new RenderedMessage("Bootstrapper: \"Specify.Tests.Stubs.LoggingTestBootstrapper\""))
                .WithScalarProperty("SourceContext", _bootstrapperCategory);
            capture.Sink
                .ShouldHaveDebug(new RenderedMessage("ApplicationContainer: \"Specify.Containers.DryContainer\""))
                .WithScalarProperty("SourceContext", _bootstrapperCategory);
            capture.Sink
                .ShouldHaveDebug(new RenderedMessage("Logging Enabled = False."))
                .WithScalarProperty("SourceContext", _bootstrapperCategory);
        }

        [Test]
        public void InitializeSpecify_should_log_one_information_entry_and_one_debug_entry_per_step_for_a_passing_scenario()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            SUT.LoggerFactory = capture.LoggerFactory;
            SUT.LoggingEnabled = true;
            SUT.InitializeSpecify();

            new ScenarioWithOnePassingStep().BDDfy("One passing step");

            capture.Sink.ShouldHaveInformation(_scenarioTemplate)
                .WithScalarProperty("SourceContext", "Specify")
                .WithScalarProperty("ScenarioTitle", "One passing step")
                .WithScalarProperty("ScenarioResult", "Passed");
            capture.Sink.ShouldHaveCount(LogEventLevel.Information, 1);

            capture.Sink.ShouldHaveDebug(_stepTemplate)
                .WithScalarProperty("SourceContext", "Specify")
                .WithScalarProperty("StepTitle", "Then it passes")
                .WithScalarProperty("StepResult", "Passed");
            capture.Sink.LogEvents.Where(logEvent => logEvent.MessageTemplate.Text == _stepTemplate)
                .Should().ContainSingle();
        }

        [Test]
        public void InitializeSpecify_should_log_an_error_that_carries_its_exception_for_a_failing_step()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            SUT.LoggerFactory = capture.LoggerFactory;
            SUT.LoggingEnabled = true;
            SUT.InitializeSpecify();

            Action runScenario = () => new ScenarioWithOneFailingStep().BDDfy();

            var thrown = runScenario.Should().Throw<InvalidOperationException>().Which;
            var error = capture.Sink.ShouldHaveError(new RenderedMessage(ScenarioWithOneFailingStep.FailureMessage), thrown)
                .WithScalarProperty("SourceContext", "Specify");
            error.Subject.Exception.Should().BeSameAs(thrown);
            error.Subject.RenderMessage().Should().Be(thrown.Message);
        }

        [Test]
        public void InitializeSpecify_should_log_the_message_text_unchanged_for_a_failing_step_whose_message_has_braces()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            SUT.LoggerFactory = capture.LoggerFactory;
            SUT.LoggingEnabled = true;
            SUT.InitializeSpecify();

            Action runScenario = () => new ScenarioWithOneFailingStepWhoseMessageHasBraces().BDDfy();

            var thrown = runScenario.Should().Throw<InvalidOperationException>().Which;
            thrown.Message.Should().Be("Invalid {{OrderId}} and {Customer}.");
            var error = capture.Sink.ShouldHaveError(new RenderedMessage(thrown.Message), thrown)
                .WithScalarProperty("SourceContext", "Specify");
            error.Subject.Exception.Should().BeSameAs(thrown);
        }

        [Test]
        public void InitializeSpecify_should_log_no_scenario_or_step_entries_with_logging_disabled()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            SUT.LoggerFactory = capture.LoggerFactory;
            SUT.LoggingEnabled = false;
            SUT.InitializeSpecify();

            new ScenarioWithOnePassingStep().BDDfy();

            capture.Sink.ShouldHaveDebug("Bootstrapper: {Bootstrapper}");
            capture.Sink.LogEvents.Should().NotContain(logEvent =>
                logEvent.MessageTemplate.Text.StartsWith("Scenario:") ||
                logEvent.MessageTemplate.Text.StartsWith("Step:"));
        }

        private static List<string> RenderedLines(LogCapture capture)
        {
            return capture.Sink.LogEvents.Select(logEvent => logEvent.RenderMessage()).ToList();
        }
    }
}
