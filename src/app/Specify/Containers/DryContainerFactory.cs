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

            // Concrete classes are built without being registered, in both modes, one instance per container.
            var container = new Container(rules => rules
                .WithConcreteTypeDynamicRegistrations(reuse: Reuse.Singleton)
                .WithoutThrowOnRegisteringDisposableTransient()
                .With(FactoryMethod.ConstructorWithResolvableArguments)); // handle multiple constructors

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
