#nullable enable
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
            Subject.Properties.Should().ContainKey(propertyName, "{0}",
                $"Expected log '{description}' to have property '{propertyName}', but it was not found.");

            var actual = Subject.Properties[propertyName].ToString().Trim('"');
            actual.Should().Be(expectedValue!.ToString());
            return this;
        }
    }
}
