using Autofac;
using Autofac.Features.ResolveAnything;
using Microsoft.Extensions.Logging;
using Specify.Mocks;

namespace Specify.Autofac
{
    public static class ContainerBuilderExtensions
    {
        public static void RegisterSpecify(this ContainerBuilder builder, IMockFactory mockFactory = null)
        {
            if (builder == null)
            {
                builder = new ContainerBuilder();
            }

            if (mockFactory == null)
            {
                mockFactory = new NullMockFactory();
            }

            RegisterScenarioContainer(builder, mockFactory);
        }

        private static void RegisterScenarioContainer(ContainerBuilder builder, IMockFactory mockFactory)
        {
            if (mockFactory.GetType() == typeof(NullMockFactory))
            {
                builder.Register<IContainer>(c => new AutofacContainer(c.Resolve<ILifetimeScope>().BeginLifetimeScope()));
                nameof(ContainerBuilderExtensions).Log().LogDebug("Registered {ScenarioContainer} for IContainer", "AutofacContainer");
            }
            else
            {
                builder.Register<IContainer>(c => new AutofacContainer(c.Resolve<ILifetimeScope>().BeginLifetimeScope()));
                builder.RegisterSource(new AnyConcreteTypeNotAlreadyRegisteredSource());
                builder.RegisterSource(new AutofacMockRegistrationHandler(mockFactory));

                nameof(ContainerBuilderExtensions).Log().LogDebug("Registered {ScenarioContainer} for IContainer with mock factory {MockFactory}", "AutofacMockingContainer", mockFactory.MockProviderName);
            }
        }
    }
}