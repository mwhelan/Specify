using System;
using System.Collections.Generic;
using System.Linq;
using AwesomeAssertions;
using NUnit.Framework;
using Specify.Configuration;
using Specify.Exceptions;
using Specify.Tests.Logging;
using Specify.Tests.Stubs;
using TestStack.BDDfy;

namespace Specify.Tests.Configuration
{
    /// <summary>
    /// Pins the text Specify writes to its log, so that a change to how Specify logs can be shown not to
    /// change what it logs. These tests assert on the rendered text, the level and the exception.
    /// </summary>
    [TestFixture]
    public class LoggingOutputTests
    {
        private const string BootstrapperCategory = "Specify.Configuration.BootstrapperBase";

        [Test]
        public void scenario_logging_writes_the_scenario_line_and_the_step_line_for_a_passing_step()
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
        public void scenario_logging_writes_an_error_with_the_exception_for_a_failing_step()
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
        public void running_a_scenario_with_logging_enabled_writes_scenario_and_step_lines()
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
        public void running_a_scenario_with_logging_disabled_writes_no_scenario_or_step_lines()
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
        public void initialising_a_bootstrapper_writes_the_start_up_lines()
        {
            using var bddfy = new BddfyConfigurationScope();
            using var capture = LogCapture.Start();
            var bootstrapper = new LoggingTestBootstrapper();
            capture.ConnectTo(bootstrapper);

            bootstrapper.InitializeSpecify();

            capture.Sink
                .ShouldHaveDebug(new RenderedMessage("Added SpecifyStoryMetadataScanner to BDDfy pipeline."))
                .WithScalarProperty("SourceContext", BootstrapperCategory);
            capture.Sink
                .ShouldHaveDebug(new RenderedMessage("Bootstrapper: \"Specify.Tests.Logging.LoggingTestBootstrapper\""))
                .WithScalarProperty("SourceContext", BootstrapperCategory);
            capture.Sink
                .ShouldHaveDebug(new RenderedMessage("ApplicationContainer: \"Specify.Containers.DryContainer\""))
                .WithScalarProperty("SourceContext", BootstrapperCategory);
            capture.Sink
                .ShouldHaveDebug(new RenderedMessage("Logging Enabled = False."))
                .WithScalarProperty("SourceContext", BootstrapperCategory);
        }

        [Test]
        public void constructing_an_InterfaceResolutionException_writes_an_error_naming_the_type()
        {
            // The exception's message includes the configuration when Specify has started. Start it before
            // capturing so that the test sees the same message however the tests are ordered.
            Host.Start(GetType().Assembly).Should().NotBeNull();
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
