using System;
using System.Collections.Generic;
using AwesomeAssertions;
using Specify.Configuration;
using Specify.Tests.Logging;
using Specify.Tests.Stubs;
using TestStack.BDDfy;

namespace Specify.Tests.Configuration
{
    [NotInParallel]
    public class ScenarioLoggingProcessorTests
    {
        private ScenarioLoggingProcessor SUT;

        [Before(Test)]
        public void SetUp()
        {
            SUT = new ScenarioLoggingProcessor();
        }

        [Test]
        public void should_write_the_scenario_line_and_the_step_line_for_a_passing_step()
        {
            using var capture = LogCapture.Start();
            capture.ConnectToGateway();
            var story = StoryWith(new Scenario(typeof(ScenarioWithOnePassingStep),
                new List<Step> { StepWith("Given a passing step", Result.Passed) },
                "Passing scenario", new List<string>()));

            SUT.Process(story);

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

            SUT.Process(story);

            capture.Sink
                .ShouldHaveInformation(new RenderedMessage("Scenario: \"Failing scenario\" Result: \"Failed\" Duration: 5 milliseconds."));
            capture.Sink
                .ShouldHaveDebug(new RenderedMessage("Step: \"Then it fails\" Result: \"Failed\" Duration: 5 milliseconds."));
            var error = capture.Sink
                .ShouldHaveError(new RenderedMessage("The step failed."), exception)
                .WithScalarProperty("SourceContext", "Specify");
            error.Subject.Exception.Should().BeSameAs(exception);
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
    }
}
