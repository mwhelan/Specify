using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using Specify.Exceptions;

namespace Specify.Configuration
{
    /// <summary>
    /// Starts Specify for one test assembly, once, the first time it is asked for. A failure is kept and thrown to
    /// every caller.
    /// </summary>
    internal class TestAssemblyStartup
    {
        private readonly string _testAssemblyName;
        private readonly ConfigurationRegistry _registry;
        private readonly Lazy<ScenarioRunner> _runner;

        /// <summary>
        /// Starts with the configuration class found among the candidate types.
        /// </summary>
        public TestAssemblyStartup(string testAssemblyName, Func<IEnumerable<Type>> candidateTypes,
            ConfigurationRegistry registry)
        {
            _testAssemblyName = testAssemblyName;
            _registry = registry;
            _runner = new Lazy<ScenarioRunner>(() => Start(candidateTypes),
                LazyThreadSafetyMode.ExecutionAndPublication);
        }

        /// <summary>
        /// Starts with the given configuration.
        /// </summary>
        public TestAssemblyStartup(string testAssemblyName, IBootstrapSpecify configuration,
            ConfigurationRegistry registry)
        {
            _testAssemblyName = testAssemblyName;
            _registry = registry;
            _runner = new Lazy<ScenarioRunner>(() => Initialise(configuration),
                LazyThreadSafetyMode.ExecutionAndPublication);
        }

        public ScenarioRunner Runner => _runner.Value;

        public bool HasStarted => _runner.IsValueCreated;

        /// <summary>
        /// The one public, constructible implementation of <see cref="IBootstrapSpecify"/> among the types,
        /// or <see cref="DefaultBootstrapper"/> when there is none.
        /// </summary>
        public static Type FindConfigurationType(IEnumerable<Type> candidateTypes)
        {
            var found = candidateTypes
                .Where(IsConfigurationClass)
                .OrderBy(x => x.FullName, StringComparer.Ordinal)
                .ToList();

            if (found.Count > 1)
            {
                throw new InvalidOperationException(
                    $"Only one configuration class is allowed in a test assembly, but {found.Count} were found: " +
                    $"{string.Join(", ", found.Select(x => x.FullName))}.");
            }

            return found.SingleOrDefault() ?? typeof(DefaultBootstrapper);
        }

        private static bool IsConfigurationClass(Type type)
        {
            return type.IsClass()
                   && type.IsConcrete()
                   && !type.ContainsGenericParameters
                   && type.CanBeCastTo<IBootstrapSpecify>()
                   && type.GetConstructor(Type.EmptyTypes) != null;
        }

        private ScenarioRunner Start(Func<IEnumerable<Type>> candidateTypes)
        {
            Type configurationType = null;
            IBootstrapSpecify configuration;
            try
            {
                configurationType = FindConfigurationType(candidateTypes());
                configuration = configurationType.Create<IBootstrapSpecify>();
            }
            catch (TargetInvocationException ex) when (ex.InnerException != null)
            {
                throw new SpecifyStartupException(_testAssemblyName, configurationType, ex.InnerException);
            }
            catch (Exception ex)
            {
                throw new SpecifyStartupException(_testAssemblyName, configurationType, ex);
            }

            return Initialise(configuration);
        }

        private ScenarioRunner Initialise(IBootstrapSpecify configuration)
        {
            try
            {
                var runner = new ScenarioRunner(configuration, new BddfyTestEngine());
                // Registered before the Before actions run, so that they can read the configuration.
                runner.BeforeAllScenarios(() => _registry.Add(configuration));
                return runner;
            }
            catch (Exception ex)
            {
                _registry.Remove(configuration);
                throw new SpecifyStartupException(_testAssemblyName, configuration.GetType(), ex);
            }
        }
    }
}
