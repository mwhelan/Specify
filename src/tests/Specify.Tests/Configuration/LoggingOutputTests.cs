using System;
using System.Collections.Generic;
using System.Linq;
using AwesomeAssertions;
using Specify.Configuration;
using Specify.Exceptions;
using Specify.Tests.Logging;
using Specify.Tests.Stubs;
using TestStack.BDDfy;

namespace Specify.Tests.Configuration
{
    [NotInParallel]
    public class LoggingOutputTests
    {
        private const string _bootstrapperCategory = "Specify.Configuration.BootstrapperBase";

        [Test]
        public void should_write_the_scenario_line_and_the_step_line_for_a_passing_step()
        {
            using var capture = LogCapture.Start();
            capture.ConnectToGateway();
            var story = StoryWith(new Scenario(typeof(ScenarioWithOnePassingStep),
                new List<Step> { StepWith("Given a passing step", Result.Passed) },
                "Passing scenario", new List<string>()));

            new ScenarioLoggingProcessor().Process(story);

            capture.Sink
                .ShouldHaveInformation(new RenderedMessage("Scenario: \"Passing scenario\" Result: \"Passed\" Duration: 5 milliseconds."))
                .WithScalarProperty("SourceContext", "Specify");
            capture.Sink
                .ShouldHaveDebug(new RenderedMessage("Step: \"Given a passing step\" Result: \"Passed\" Duration: 5 milliseconds."))
                .WithScalarProperty("SourceContext", "Specify");
        }

        [Test]
        public void should_write_an_error_with_the_exception_for_a_failing_step()
        {
            using var capture = LogCapture.Start();
            capture.ConnectToGateway();
            var exception = new InvalidOperationException("The step failed.");
            var failingStep = StepWith("Then it fails", Result.Failed);
            failingStep.Exception = exception;
            var story = StoryWith(new Scenario(typeof(ScenarioWithOneFailingStep),
                new List<Step> { failingStep }, "Failing scenario", new List<string>()));

            new ScenarioLoggingProcessor().Process(story);

            capture.Sink
                .ShouldHaveInformation(new RenderedMessage("Scenario: \"Failing scenario\" Result: \"Failed\" Duration: 5 milliseconds."));
            capture.Sink
                .ShouldHaveDebug(new RenderedMessage("Step: \"Then it fails\" Result: \"Failed\" Duration: 5 milliseconds."));
            var error = capture.Sink
                .ShouldHaveError(new RenderedMessage("The step failed."), exception)
                .WithScalarProperty("SourceContext", "Specify");
            error.Subject.Exception.Should().BeSameAs(exception);
        }

        [Test]
        public void should_write_scenario_and_step_lines_when_a_scenario_runs_with_logging_enabled()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            var bootstrapper = new LoggingTestBootstrapper { LoggingEnabled = true };
            capture.ConnectTo(bootstrapper);
            bootstrapper.InitializeSpecify();

            new ScenarioWithOnePassingStep().BDDfy();

            RenderedLines(capture).Should().ContainSingle(line => line.StartsWith("Scenario: "));
            RenderedLines(capture).Should().ContainSingle(line => line.StartsWith("Step: "));
        }

        [Test]
        public void should_write_no_scenario_or_step_lines_when_a_scenario_runs_with_logging_disabled()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            var bootstrapper = new LoggingTestBootstrapper { LoggingEnabled = false };
            capture.ConnectTo(bootstrapper);
            bootstrapper.InitializeSpecify();

            new ScenarioWithOnePassingStep().BDDfy();

            RenderedLines(capture).Should().NotBeEmpty("the start-up lines are still written");
            RenderedLines(capture).Should().NotContain(line => line.StartsWith("Scenario:") || line.StartsWith("Step:"));
        }

        [Test]
        public void should_write_the_start_up_lines_when_a_bootstrapper_is_initialised()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            var bootstrapper = new LoggingTestBootstrapper();
            capture.ConnectTo(bootstrapper);

            bootstrapper.InitializeSpecify();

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
        public void should_write_an_error_naming_the_type_when_an_InterfaceResolutionException_is_constructed()
        {
            Host.Configuration.Should().NotBeNull();
            using var capture = LogCapture.Start();
            capture.ConnectToGateway();

            new InterfaceResolutionException(new Exception(), typeof(ConcreteObjectWithNoConstructor));

            capture.Sink
                .ShouldHaveError(new RenderedMessage(
                    "Failed to resolve an implementation of \"Specify.Tests.Stubs.ConcreteObjectWithNoConstructor\"."))
                .WithScalarProperty("SourceContext", "Specify.Exceptions.InterfaceResolutionException");
        }

        private static Story StoryWith(Scenario scenario)
        {
            return new Story(null, scenario);
        }

        private static Step StepWith(string title, Result result)
        {
            return new Step(null, new StepTitle(title), true, ExecutionOrder.Assertion, true, new List<StepArgument>())
            {
                Duration = TimeSpan.FromMilliseconds(5),
                Result = result
            };
        }

        private static List<string> RenderedLines(LogCapture capture)
        {
            return capture.Sink.LogEvents.Select(logEvent => logEvent.RenderMessage()).ToList();
        }
    }
}
