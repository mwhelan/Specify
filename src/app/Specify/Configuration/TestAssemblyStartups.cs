using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Specify.Configuration
{
    /// <summary>
    /// The start-up of each test assembly, so that each one is started once however many tests ask for it.
    /// </summary>
    internal class TestAssemblyStartups
    {
        private readonly ConcurrentDictionary<Assembly, TestAssemblyStartup> _startups =
            new ConcurrentDictionary<Assembly, TestAssemblyStartup>();

        private readonly ConfigurationRegistry _registry;
        private readonly Func<Assembly, IEnumerable<Type>> _candidateTypes;

        public TestAssemblyStartups(ConfigurationRegistry registry,
            Func<Assembly, IEnumerable<Type>> candidateTypes)
        {
            _registry = registry;
            _candidateTypes = candidateTypes;
        }

        public TestAssemblyStartup For(Assembly testAssembly)
        {
            // A startup that loses the race to be added is discarded before it has started anything.
            return _startups.GetOrAdd(testAssembly, assembly => new TestAssemblyStartup(
                assembly.GetName().Name, () => _candidateTypes(assembly), _registry));
        }

        public IEnumerable<TestAssemblyStartup> Started()
        {
            return _startups.Values.Where(x => x.HasStarted);
        }
    }
}
