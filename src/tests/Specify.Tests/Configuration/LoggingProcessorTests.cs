using System;
using System.Linq;
using AwesomeAssertions;
using Serilog.Events;
using Specify.Tests.Logging;
using Specify.Tests.Stubs;
using TestStack.BDDfy;

namespace Specify.Tests.Configuration
{
    [NotInParallel]
    public class LoggingProcessorTests
    {
        private const string _scenarioTemplate =
            "Scenario: {ScenarioTitle} Result: {ScenarioResult} Duration: {DurationMilliseconds} milliseconds.";

        private const string _stepTemplate =
            "Step: {StepTitle} Result: {StepResult} Duration: {DurationMilliseconds} milliseconds.";

        [Test]
        public void should_log_one_information_entry_and_one_debug_entry_per_step_for_a_passing_scenario()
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
        public void should_log_an_error_that_carries_its_exception_for_a_failing_step()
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
        public void should_log_the_message_text_unchanged_for_a_failing_step_whose_message_has_braces()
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
        public void should_log_no_scenario_or_step_entries_with_logging_disabled()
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
