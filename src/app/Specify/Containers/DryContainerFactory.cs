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
            }

            RegisterScenarios(container);
            RegisterScenarioContainer(container, mockFactory, policy);
            return container;
        }

        private DryIoc.IContainer CreateChildContainer(Container parent)
        {
            var child = parent.With(
                parent.Rules,
                parent.ScopeContext,
                RegistrySharing.CloneAndDropCache,
                parent.SingletonScope.Clone(withDisposables: false));
            return child;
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

        private void RegisterScenarioContainer(Container container, IMockFactory mockFactory, MockingPolicy policy)
        {
            if (mockFactory.GetType() == typeof(NullMockFactory))
            {
                container.RegisterDelegate<IContainer>(r => 
                    new DryContainer(CreateChildContainer(container)));
                
                this.Log()
                    .LogDebug("Registered {ScenarioContainer} for IContainer", "DryContainer");
            }
            else
            {
                container.RegisterDelegate<IContainer>(r =>
                    new DryMockingContainer(mockFactory, policy, CreateChildContainer(container)));
                
                this.Log()
                    .LogDebug("Registered {ScenarioContainer} for IContainer with mock factory {MockFactory}", "DryMockingContainer", mockFactory.MockProviderName);
            }
        }
    }
}
