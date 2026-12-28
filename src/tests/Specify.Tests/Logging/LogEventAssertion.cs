#nullable enable
using System;
using AwesomeAssertions;
using Serilog.Events;

namespace Specify.Tests.Logging
{
    public sealed class LogEventAssertion(string description, LogEvent subject)
    {
        public LogEvent Subject { get; } = subject;

        public LogEventAssertion And => this;

        public LogEventAssertion WithScalarProperty<T>(string propertyName, T expectedValue)
        {
            if (!TryGetPropertyValue(propertyName, out var actual))
            {
                throw new LogAssertionException(
                    $"Expected log '{description}' to have property '{propertyName}', but it was not found.");
            }

            actual.Should().Be(expectedValue!.ToString());
            return this;
        }

        private bool TryGetPropertyValue(string propertyName, out string propertyValue)
        {
            if (Subject.Properties.TryGetValue(propertyName, out var value))
            {
                propertyValue = value.ToString().Trim('"');
                return true;
            }

            propertyValue = string.Empty;
            return false;
        }
    }

    public sealed class LogAssertionException(string message) : Exception(message);
}
