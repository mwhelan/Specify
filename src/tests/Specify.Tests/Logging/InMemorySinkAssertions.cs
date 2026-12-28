#nullable enable
using System;
using System.Linq;
using AwesomeAssertions;
using Serilog.Events;
using Serilog.Sinks.InMemory;

namespace Specify.Tests.Logging
{
    public static class InMemorySinkAssertions
    {
        public static LogEventAssertion ShouldHaveInformation(this InMemorySink sink, string messageTemplate) =>
            ShouldHaveLogMessage(sink, LogEventLevel.Information, messageTemplate);

        public static LogEventAssertion ShouldHaveWarning(this InMemorySink sink, string messageTemplate, int nthItem = 1) =>
            ShouldHaveLogMessage(sink, LogEventLevel.Warning, messageTemplate, nthItem);

        public static LogEventAssertion ShouldHaveError(this InMemorySink sink, string messageTemplate, Exception? expectedException = null) =>
            ShouldHaveLogMessage(sink, LogEventLevel.Error, messageTemplate, expectedException: expectedException);

        public static LogEventAssertion ShouldHaveDebug(this InMemorySink sink, string messageTemplate) =>
            ShouldHaveLogMessage(sink, LogEventLevel.Debug, messageTemplate);

        public static LogEventAssertion ShouldHaveInformation(this InMemorySink sink, RenderedMessage message) =>
            ShouldHaveRenderedMessage(sink, LogEventLevel.Information, message);

        public static LogEventAssertion ShouldHaveWarning(this InMemorySink sink, RenderedMessage message, int nthItem = 1) =>
            ShouldHaveRenderedMessage(sink, LogEventLevel.Warning, message, nthItem);

        public static LogEventAssertion ShouldHaveError(this InMemorySink sink, RenderedMessage message, Exception? expectedException = null) =>
            ShouldHaveRenderedMessage(sink, LogEventLevel.Error, message, expectedException: expectedException);

        public static LogEventAssertion ShouldHaveDebug(this InMemorySink sink, RenderedMessage message) =>
            ShouldHaveRenderedMessage(sink, LogEventLevel.Debug, message);

        public static void ShouldHaveCount(this InMemorySink sink, int count) =>
            sink.LogEvents.Should().HaveCount(count);

        public static void ShouldHaveCount(this InMemorySink sink, LogEventLevel level, int count) =>
            sink.LogEvents.Where(logEvent => logEvent.Level == level).Should().HaveCount(count);

        public static void ShouldNotHaveLevel(this InMemorySink sink, LogEventLevel level) =>
            sink.LogEvents.Where(logEvent => logEvent.Level == level).Should().BeEmpty();

        private static LogEventAssertion ShouldHaveLogMessage(
            InMemorySink sink,
            LogEventLevel level,
            string messageTemplate,
            int nthItem = 1,
            Exception? expectedException = null) =>
            ShouldHaveMatch(
                sink,
                level,
                logEvent => logEvent.MessageTemplate.Text == messageTemplate,
                logEvent => $"Template \"{logEvent.MessageTemplate.Text}\"",
                $"template '{messageTemplate}'",
                messageTemplate,
                nthItem,
                expectedException);

        private static LogEventAssertion ShouldHaveRenderedMessage(
            InMemorySink sink,
            LogEventLevel level,
            RenderedMessage message,
            int nthItem = 1,
            Exception? expectedException = null) =>
            ShouldHaveMatch(
                sink,
                level,
                logEvent => logEvent.RenderMessage() == message.Text,
                logEvent => $"Rendered \"{logEvent.RenderMessage()}\"",
                $"rendered text '{message.Text}'",
                message.Text,
                nthItem,
                expectedException);

        private static LogEventAssertion ShouldHaveMatch(
            InMemorySink sink,
            LogEventLevel level,
            Func<LogEvent, bool> isMatch,
            Func<LogEvent, string> describe,
            string expectation,
            string description,
            int nthItem,
            Exception? expectedException)
        {
            var matching = sink.LogEvents
                .Where(logEvent => logEvent.Level == level && isMatch(logEvent))
                .Where(logEvent => expectedException is null ||
                                   (logEvent.Exception is not null &&
                                    logEvent.Exception.GetType() == expectedException.GetType() &&
                                    logEvent.Exception.Message == expectedException.Message))
                .ToList();

            if (matching.Count < nthItem)
            {
                var allLogs = string.Join(Environment.NewLine, sink.LogEvents
                    .Where(logEvent => logEvent.Level == level)
                    .Select(logEvent => $"{logEvent.Level}: {describe(logEvent)}"));

                throw new LogAssertionException(
                    $"Expected log with level {level} and {expectation}" +
                    $"{(expectedException is not null ? " containing an equivalent exception" : string.Empty)}," +
                    $" but none was found. All logs at this level:{Environment.NewLine}{allLogs}");
            }

            return new LogEventAssertion(description, matching[nthItem - 1]);
        }
    }
}
