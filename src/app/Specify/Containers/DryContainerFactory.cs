using System;
using System.Collections.Concurrent;
using System.Linq;
using DryIoc;
using Microsoft.Extensions.Logging;
using Specify.Configuration;
using Specify.lib;
using Specify.Mocks;

namespace Specify.Containers
{
    internal class DryContainerFactory
    {
        public Container Create(IMockFactory mockFactory)
        {
            return Create(mockFactory, MockingPolicy.AbstractionsAndClasses);
        }

        public Container Create(IMockFactory mockFactory, MockingPolicy policy)
        {
            if (mockFactory == null)
            {
                mockFactory = new NullMockFactory();
            }

            Container container;
            Rules.DynamicRegistrationProvider concreteTypeRule = null;

            if (mockFactory is NullMockFactory)
            {
                container = new Container(rules => rules
                    .WithoutThrowOnRegisteringDisposableTransient()
                    .With(FactoryMethod.ConstructorWithResolvableArguments)); // handle multiple constructors
            }
            else
            {
                container = new Container(rules => rules
                    .WithConcreteTypeDynamicRegistrations()
                    .WithoutThrowOnRegisteringDisposableTransient()
                    .With(FactoryMethod.ConstructorWithResolvableArguments)); // handle multiple constructors
                concreteTypeRule = container.Rules.DynamicRegistrationProviders.Single();
            }

            RegisterScenarios(container);
            RegisterScenarioContainer(container, mockFactory, policy, concreteTypeRule);
            return container;
        }

        private DryIoc.IContainer CreateChildContainer(Container parent, Rules rules)
        {
            var child = parent.With(
                rules,
                parent.ScopeContext,
                RegistrySharing.CloneAndDropCache,
                parent.SingletonScope.Clone(withDisposables: false));
            return child;
        }

        private DryMockingContainer CreateMockingContainer(Container parent, IMockFactory mockFactory,
            MockingPolicy policy, Rules.DynamicRegistrationProvider concreteTypeRule)
        {
            if (policy != MockingPolicy.AbstractionsOnly || concreteTypeRule == null)
            {
                return new DryMockingContainer(mockFactory, policy, CreateChildContainer(parent, parent.Rules));
            }

            // The system under test is not known yet: ContainerFor names it before it asks for anything.
            DryMockingContainer testContainer = null;
            var rules = WithRealClassesOncePerTest(
                    parent.Rules.WithoutDynamicRegistration(concreteTypeRule),
                    (type, key) => !testContainer.IsSubjectType(type))
                .WithConcreteTypeDynamicRegistrations((type, key) => testContainer.IsSubjectType(type), Reuse.Transient);

            testContainer = new DryMockingContainer(mockFactory, policy, CreateChildContainer(parent, rules));
            return testContainer;
        }

        // DryIoc's rule for concrete classes, changed in two ways: one object is kept for the test container,
        // and the container does not dispose it, just as it does not dispose a transient.
        private static Rules WithRealClassesOncePerTest(Rules rules, Func<Type, object, bool> condition)
        {
            var reuse = new OncePerTestContainerReuse();
            var find = Rules.ConcreteTypeDynamicRegistrations(condition, reuse);
            var factories = new ConcurrentDictionary<Factory, Factory>();

            Rules.DynamicRegistrationProvider findUndisposed = (serviceType, serviceKey) =>
                find(serviceType, serviceKey)?.Select(found => new DynamicRegistration(
                    factories.GetOrAdd(found.Factory, factory => KeptAndNotDisposed(factory, reuse)),
                    found.IfAlreadyRegistered, found.ServiceKey));

            return rules.WithDynamicRegistrations(
                DynamicRegistrationFlags.Service
                | DynamicRegistrationFlags.AsFallback
                | DynamicRegistrationFlags.ExcludeFromCollectionWrapper,
                findUndisposed);
        }

        private static Factory KeptAndNotDisposed(Factory factory, OncePerTestContainerReuse reuse)
        {
            var kept = ReflectionFactory.Of(factory.ImplementationType, factory.Reuse, factory.Made,
                Setup.With(condition: factory.Setup.Condition, preventDisposal: true));
            reuse.Keep(kept);
            return kept;
        }

        private void RegisterScenarios(Container container)
        {
            var scenarioTypes = AssemblyTypeResolver
                .GetAllTypesFromAppDomain()
                .Where(type => type.IsScenario())
                .ToList();

            scenarioTypes.Each(scenario => 
                container.Register(typeof(IScenario), scenario, Reuse.Scoped));

            this.Log().LogDebug("Registered {RegisteredScenarioCount} Scenarios", scenarioTypes.Count);
        }

        private void RegisterScenarioContainer(Container container, IMockFactory mockFactory, MockingPolicy policy,
            Rules.DynamicRegistrationProvider concreteTypeRule)
        {
            if (mockFactory.GetType() == typeof(NullMockFactory))
            {
                container.RegisterDelegate<IContainer>(r => 
                    new DryContainer(CreateChildContainer(container, container.Rules)));
                
                this.Log()
                    .LogDebug("Registered {ScenarioContainer} for IContainer", "DryContainer");
            }
            else
            {
                container.RegisterDelegate<IContainer>(r =>
                    CreateMockingContainer(container, mockFactory, policy, concreteTypeRule));
                
                this.Log()
                    .LogDebug("Registered {ScenarioContainer} for IContainer with mock factory {MockFactory}", "DryMockingContainer", mockFactory.MockProviderName);
            }
        }
    }
}
