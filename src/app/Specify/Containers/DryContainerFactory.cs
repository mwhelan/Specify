using DryIoc;
using Microsoft.Extensions.Logging;
using Specify.Mocks;

namespace Specify.Containers
{
    internal class DryContainerFactory
    {
        public Container Create(IMockFactory mockFactory)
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

            RegisterScenarioContainer(container, mockFactory);
            return container;
        }

        private DryIoc.IContainer CreateChildContainer(Container parent)
        {
            var child = parent.With(
                parent.Rules,
                parent.ScopeContext,
                RegistrySharing.CloneAndDropCache,
                parent.SingletonScope.Clone());
            return child;
        }

        private void RegisterScenarioContainer(Container container, IMockFactory mockFactory)
        {
            if (mockFactory.GetType() == typeof(NullMockFactory))
            {
                container.RegisterDelegate<IContainer>(r => 
                    new DryContainer(CreateChildContainer(container)) { RegistersConcreteClasses = true });
                
                this.Log()
                    .LogDebug("Registered {ScenarioContainer} for IContainer", "DryContainer");
            }
            else
            {
                container.RegisterDelegate<IContainer>(r =>
                    new DryMockingContainer(mockFactory, CreateChildContainer(container)));
                
                this.Log()
                    .LogDebug("Registered {ScenarioContainer} for IContainer with mock factory {MockFactory}", "DryMockingContainer", mockFactory.MockProviderName);
            }
        }
    }
}
