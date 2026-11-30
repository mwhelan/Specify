using System;
using System.Linq;
using System.Text.RegularExpressions;
using TestStack.BDDfy.Configuration;

namespace Specify
{
    public static class Config
    {
        public static Func<IScenario, string> ScenarioTitle = scenario =>
        {
            var className = scenario.GetType().FullName
                .Replace(scenario.GetType().Namespace + ".", string.Empty);
            // Only the declaring-type chain (text before the generic argument list) is split on '+';
            // a '+' inside the generic arguments, or escaped as "\+", is not a nesting separator.
            var genericArgumentsStart = className.IndexOf('[');
            var chain = genericArgumentsStart < 0 ? className : className.Substring(0, genericArgumentsStart);
            var genericArguments = genericArgumentsStart < 0 ? string.Empty : className.Substring(genericArgumentsStart);
            var parts = Regex.Split(chain, @"(?<!\\)\+");
            parts[parts.Length - 1] += genericArguments;
            var title = string.Join(" + ", parts
                .Select(part => Configurator.Humanizer.Humanize(part).ToTitleCase()));
            if (scenario.Number != 0)
            {
                title = $"{scenario.Number:00}: {title}";
            }
            return title;
        };
    }
}
