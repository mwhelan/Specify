using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.Loader;
using System.Threading;
using Specify.Configuration;

namespace Specify
{
    /// <summary>
    /// Starts Specify, lazily and once for each test assembly, and runs scenarios.
    /// </summary>
    public static class Host
    {
        private static readonly ConcurrentDictionary<Assembly, TestAssemblyStartup> Startups =
            new ConcurrentDictionary<Assembly, TestAssemblyStartup>();

        private static int _unloadingHooked;

        /// <summary>
        /// The configuration of the test assembly that Specify has started. Reading it does not start Specify.
        /// </summary>
        /// <exception cref="System.InvalidOperationException">
        /// Specify has not started, or it has started for more than one test assembly.
        /// </exception>
        public static IBootstrapSpecify Configuration => ConfigurationRegistry.Shared.Single();

        internal static void Specify<TSut>(IScenario<TSut> testObject, string scenarioTitle = null) where TSut : class
        {
            Start(testObject.GetType().Assembly).Execute(testObject, scenarioTitle);
        }

        internal static ScenarioRunner Start(Assembly testAssembly)
        {
            HookUnloading();
            return Startups
                .GetOrAdd(testAssembly, assembly => new TestAssemblyStartup(
                    assembly.GetName().Name, assembly.GetExportedTypes, ConfigurationRegistry.Shared))
                .Runner;
        }

        private static void HookUnloading()
        {
            if (Interlocked.Exchange(ref _unloadingHooked, 1) == 0)
            {
                AssemblyLoadContext.Default.Unloading += context => AfterAllScenarios();
            }
        }

        private static void AfterAllScenarios()
        {
            foreach (var startup in Startups.Values)
            {
                if (startup.HasStarted)
                {
                    startup.Runner.AfterAllScenarios();
                }
            }
        }
    }
}
