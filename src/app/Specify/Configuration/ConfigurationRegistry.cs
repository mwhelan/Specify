using System;
using System.Collections.Generic;
using System.Linq;

namespace Specify.Configuration
{
    /// <summary>
    /// The configurations Specify has started with. Reading it never starts Specify.
    /// </summary>
    internal class ConfigurationRegistry
    {
        private readonly List<IBootstrapSpecify> _configurations = new List<IBootstrapSpecify>();

        /// <summary>
        /// The registry for this process.
        /// </summary>
        public static ConfigurationRegistry Shared { get; } = new ConfigurationRegistry();

        public void Add(IBootstrapSpecify configuration)
        {
            lock (_configurations)
            {
                _configurations.Add(configuration);
            }
        }

        public void Remove(IBootstrapSpecify configuration)
        {
            lock (_configurations)
            {
                _configurations.Remove(configuration);
            }
        }

        public IList<IBootstrapSpecify> All()
        {
            lock (_configurations)
            {
                return _configurations.ToList();
            }
        }

        /// <summary>
        /// The configuration, when exactly one test assembly has started.
        /// </summary>
        public IBootstrapSpecify Single()
        {
            var configurations = All();
            if (configurations.Count == 1)
            {
                return configurations[0];
            }

            throw new InvalidOperationException(configurations.Count == 0
                ? "Specify has not started, so there is no configuration to return. It starts when the first scenario or TestsFor test in a test assembly runs."
                : "Specify has started for more than one test assembly, so there is no single configuration to return.");
        }
    }
}
