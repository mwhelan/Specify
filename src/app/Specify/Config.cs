using System;
using System.Collections.Generic;
using System.Linq;
using TestStack.BDDfy.Configuration;

namespace Specify
{
    public static class Config
    {
        public static Func<IScenario, string> ScenarioTitle = scenario =>
        {
            var className = scenario.GetType().FullName
                .Replace(scenario.GetType().Namespace + ".", string.Empty);
            var title = string.Join(" + ", SplitNestingLevels(className)
                .Select(level => Configurator.Humanizer.Humanize(level).ToTitleCase()));
            if (scenario.Number != 0)
            {
                title = $"{scenario.Number:00}: {title}";
            }
            return title;
        };

        // Splits a namespace-free Type.FullName into the scenario's own nesting levels.
        // A backslash escapes the next character, so an escaped '+' or '[' is part of a name.
        // Everything from the first unescaped '[' (the generic argument list) stays attached to the last level.
        internal static IList<string> SplitNestingLevels(string className)
        {
            var levels = new List<string>();
            var start = 0;
            for (var i = 0; i < className.Length; i++)
            {
                var c = className[i];
                if (c == '\\')
                {
                    i++;
                    continue;
                }
                if (c == '[')
                {
                    break;
                }
                if (c == '+')
                {
                    levels.Add(className.Substring(start, i - start));
                    start = i + 1;
                }
            }
            levels.Add(className.Substring(start));
            return levels;
        }
    }
}
