using Microsoft.Extensions.Logging;
using TestStack.BDDfy;
using TestStack.BDDfy.Configuration;

namespace Specify.Configuration
{
    /// <summary>
    /// A BDDfy processor that logs scenario results to the bootstrapper's logger factory.
    /// </summary>
    public class ScenarioLoggingProcessor : IProcessor
    {
        /// <summary>
        /// Logs scenario results for the current story.
        /// </summary>
        /// <param name="story">The story.</param>
        public void Process(Story story)
        {
            var logger = "Specify".Log();
            var scenarios = story.Scenarios;

            foreach (var scenario in scenarios)
            {
                var scenarioResult = Configurator.Humanizer.Humanize(scenario.Result.ToString());
                logger.LogInformation("Scenario: {ScenarioTitle} Result: {ScenarioResult} Duration: {DurationMilliseconds} milliseconds.",
                    scenario.Title, scenarioResult, scenario.Duration.Milliseconds);

                foreach (var step in scenario.Steps)
                {
                    var stepResult = Configurator.Humanizer.Humanize(step.Result.ToString());
                    logger.LogDebug("Step: {StepTitle} Result: {StepResult} Duration: {DurationMilliseconds} milliseconds.",
                        step.Title, stepResult, step.Duration.Milliseconds);

                    if (step.Result == Result.Failed)
                    {
                        // The message is a value, not the template, so braces in it are kept as text.
                        // ":l" stops Serilog putting quotes round it; other providers ignore it.
                        logger.LogError(step.Exception, "{StepErrorMessage:l}", step.Exception.Message);
                    }
                }
            }
        }

        /// <summary>
        /// Specifies the BDDfy processor type as Report.
        /// </summary>
        /// <value>The type of the process.</value>
        public ProcessType ProcessType => ProcessType.Report;
    }
}
