using System.Linq;
using Serilog.Events;
using Serilog.Parsing;

namespace Specify.Tests.Logging
{
    internal static class LogEventText
    {
        public static string TextWithPlainValues(this LogEvent logEvent)
        {
            return string.Concat(logEvent.MessageTemplate.Tokens.Select(token =>
                token is PropertyToken property &&
                logEvent.Properties.TryGetValue(property.PropertyName, out var value) &&
                value is ScalarValue scalar
                    ? scalar.Value?.ToString()
                    : token.ToString()));
        }
    }
}
