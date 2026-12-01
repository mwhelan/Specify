using System;
using System.Linq;
using AwesomeAssertions;
using NUnit.Framework;
using Serilog.Events;
using Specify.Tests.Logging;
using TestStack.BDDfy;

namespace Specify.Tests.Configuration
{
    [TestFixture]
    public class LoggingProcessorTests
    {
        private const string ScenarioTemplate =
            "Scenario: {ScenarioTitle} Result: {ScenarioResult} Duration: {DurationMilliseconds} milliseconds.";

        private const string StepTemplate =
            "Step: {StepTitle} Result: {StepResult} Duration: {DurationMilliseconds} milliseconds.";

        [Test]
        public void a_passing_scenario_logs_one_information_entry_and_one_debug_entry_per_step()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            var bootstrapper = new LoggingTestBootstrapper
            {
                LoggerFactory = capture.LoggerFactory,
                LoggingEnabled = true
            };
            bootstrapper.InitializeSpecify();

            new ScenarioWithOnePassingStep().BDDfy("One passing step");

            capture.Sink.ShouldHaveInformation(ScenarioTemplate)
                .WithScalarProperty("SourceContext", "Specify")
                .WithScalarProperty("ScenarioTitle", "One passing step")
                .WithScalarProperty("ScenarioResult", "Passed");
            capture.Sink.ShouldHaveCount(LogEventLevel.Information, 1);

            capture.Sink.ShouldHaveDebug(StepTemplate)
                .WithScalarProperty("SourceContext", "Specify")
                .WithScalarProperty("StepTitle", "Then it passes")
                .WithScalarProperty("StepResult", "Passed");
            capture.Sink.LogEvents.Where(logEvent => logEvent.MessageTemplate.Text == StepTemplate)
                .Should().ContainSingle();
        }

        [Test]
        public void a_failing_step_logs_an_error_that_carries_its_exception()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            var bootstrapper = new LoggingTestBootstrapper
            {
                LoggerFactory = capture.LoggerFactory,
                LoggingEnabled = true
            };
            bootstrapper.InitializeSpecify();

            Action runScenario = () => new ScenarioWithOneFailingStep().BDDfy();

            var thrown = runScenario.Should().Throw<InvalidOperationException>().Which;
            var error = capture.Sink.ShouldHaveError(new RenderedMessage(ScenarioWithOneFailingStep.FailureMessage), thrown)
                .WithScalarProperty("SourceContext", "Specify");
            error.Subject.Exception.Should().BeSameAs(thrown);
            error.Subject.RenderMessage().Should().Be(thrown.Message);
        }

        [Test]
        public void a_failing_step_whose_message_has_braces_logs_the_message_text_unchanged()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            var bootstrapper = new LoggingTestBootstrapper
            {
                LoggerFactory = capture.LoggerFactory,
                LoggingEnabled = true
            };
            bootstrapper.InitializeSpecify();

            Action runScenario = () => new ScenarioWithOneFailingStepWhoseMessageHasBraces().BDDfy();

            var thrown = runScenario.Should().Throw<InvalidOperationException>().Which;
            thrown.Message.Should().Be("Invalid {{OrderId}} and {Customer}.");
            var error = capture.Sink.ShouldHaveError(new RenderedMessage(thrown.Message), thrown)
                .WithScalarProperty("SourceContext", "Specify");
            error.Subject.Exception.Should().BeSameAs(thrown);
        }

        [Test]
        public void with_logging_disabled_no_scenario_or_step_entries_are_logged()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            var bootstrapper = new LoggingTestBootstrapper
            {
                LoggerFactory = capture.LoggerFactory,
                LoggingEnabled = false
            };
            bootstrapper.InitializeSpecify();

            new ScenarioWithOnePassingStep().BDDfy();

            capture.Sink.ShouldHaveDebug("Bootstrapper: {Bootstrapper}");
            capture.Sink.LogEvents.Should().NotContain(logEvent =>
                logEvent.MessageTemplate.Text.StartsWith("Scenario:") ||
                logEvent.MessageTemplate.Text.StartsWith("Step:"));
        }
    }
}
