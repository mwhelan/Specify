using System;
using System.Collections.Generic;
using System.Linq;
using DryIoc;

namespace Specify.Containers
{
    /// <summary>
    /// Adapter for the DryIoc container.
    /// </summary>
    public class DryContainer : IContainer, IExplainResolutionFailures
    {
        private readonly HashSet<Type> _registeredAutomatically = new HashSet<Type>();
        private readonly HashSet<Type> _instancesSetByUser = new HashSet<Type>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DryContainer"/> class.
        /// </summary>
        /// <param name="container">The container.</param>
        public DryContainer(DryIoc.IContainer container)
        {
            Container = container;
        }

        /// <summary>
        /// The DryIoc container.
        /// </summary>
        public DryIoc.IContainer Container { get; }

        /// <summary>
        /// True for the container of a single test, which keeps one instance of each concrete class it is asked for.
        /// False for the application container, so that nothing is shared between tests by being asked for there.
        /// </summary>
        internal bool RegistersConcreteClasses { get; set; }

        /// <inheritdoc />
        public void Set<T>() where T : class
        {
            Container.Register<T>(Reuse.Singleton, ifAlreadyRegistered:IfAlreadyRegistered.Replace);
            OnRegisteredByUser(typeof(T));
        }

        /// <inheritdoc />
        public void Set<TService, TImplementation>()
            where TService : class
            where TImplementation : class, TService
        {
            Container.Register<TService, TImplementation>(Reuse.Singleton, ifAlreadyRegistered:IfAlreadyRegistered.Replace);
            OnRegisteredByUser(typeof(TService));
        }

        /// <inheritdoc />
        public T Set<T>(T valueToSet, string key = null) where T : class
        {
            Container.RegisterDelegate(_ => valueToSet, Reuse.Singleton, ifAlreadyRegistered: IfAlreadyRegistered.Replace,
                serviceKey:key);
            OnRegisteredByUser(typeof(T));
            if (key == null)
            {
                _instancesSetByUser.Add(typeof(T));
            }
            return valueToSet;
        }

        /// <summary>
        /// Register multiple implementations of a type.
        /// </summary>
        /// <param name="serviceType">The type that each implementation implements.</param>
        /// <param name="implementationTypes">Types that implement T.</param>
        public void SetMultiple(Type serviceType, IEnumerable<Type> implementationTypes)
        {
            foreach (var implementationType in implementationTypes)
            {
                Container.Register(serviceType, implementationType, Reuse.Singleton);
                OnRegisteredByUser(serviceType);
            }
        }

        /// <summary>
        /// Register multiple implementations of a type.
        /// </summary>
        /// <typeparam name="T">The type that each implementation implements.</typeparam>
        /// <param name="implementationTypes">Types that implement T.</param>
        public void SetMultiple<T>(IEnumerable<Type> implementationTypes)
        {
            SetMultiple(typeof(T), implementationTypes);
        }

        /// <summary>
        /// Gets all implementations of a type.
        /// </summary>
        /// <param name="serviceType">The type that each implementation implements.</param>
        /// <returns>IEnumerable&lt;TInterface&gt;.</returns>
        public virtual IEnumerable<object> GetMultiple(Type serviceType)
        {
            return Container.ResolveMany(serviceType);
        }

        /// <summary>
        /// Gets all implementations of a type.
        /// </summary>
        /// <typeparam name="T">The type that each implementation implements.</typeparam>
        /// <returns>IEnumerable&lt;TInterface&gt;.</returns>
        public IEnumerable<T> GetMultiple<T>() where T : class
        {
            return Container.ResolveMany<T>();
        }

        /// <inheritdoc />
        public T Get<T>(string key = null) where T : class
        {
            return (T)Get(typeof(T), key);
        }

        /// <inheritdoc />
        public virtual object Get(Type serviceType, string key = null)
        {
            if (RegistersConcreteClasses && !_registeredAutomatically.Contains(serviceType))
            {
                RegisterIfNecessary(serviceType, new HashSet<Type>());
            }

            if (key == null)
            {
                return Container.Resolve(serviceType);
            }
            else
            {
                return Container.Resolve(serviceType, key);
            }
        }

        /// <inheritdoc />
        public bool CanResolve<T>() where T : class
        {
            return CanResolve(typeof(T));
        }

        /// <inheritdoc />
        public virtual bool CanResolve(Type type)
        {
            // This is the preferred approach as it doesn't actually resolve the item from the container
            var isResolvable = Container.Resolve<Func<object>>(requiredServiceType: type, ifUnresolved: IfUnresolved.ReturnDefault) != null;
            return isResolvable;
        }

        // Registers what is needed to supply the type: a registration for an unregistered concrete class, so that
        // there is one instance of it per container, and whatever its constructor parameters need by the same rule.
        private void RegisterIfNecessary(Type serviceType, HashSet<Type> visited)
        {
            if (!visited.Add(serviceType) || _instancesSetByUser.Contains(serviceType))
            {
                return;
            }

            if (serviceType.IsMockable())
            {
                if (!HasRegistrationForUnkeyedRequest(serviceType))
                {
                    SupplyMissingAbstraction(serviceType);
                }
                return;
            }

            if (!serviceType.IsBuildableClass())
            {
                return;
            }

            var constructor = serviceType.GreediestConstructor();
            if (constructor == null)
            {
                return;
            }

            if (!HasRegistrationForUnkeyedRequest(serviceType))
            {
                Container.Register(serviceType, Reuse.Singleton);
                _registeredAutomatically.Add(serviceType);
            }

            foreach (var parameterInfo in constructor.GetParameters())
            {
                if (!HasRegistrationForUnkeyedRequest(parameterInfo.ParameterType))
                {
                    RegisterIfNecessary(parameterInfo.ParameterType, visited);
                }
            }
        }

        /// <summary>
        /// Called for an unregistered interface or abstract class. There is nothing to supply without a mocking library.
        /// </summary>
        /// <param name="serviceType">The interface or abstract class.</param>
        private protected virtual void SupplyMissingAbstraction(Type serviceType)
        {
        }

        private protected void RegisterAutomatically(Type serviceType, object instance)
        {
            Container.RegisterDelegate(serviceType, _ => instance, ifAlreadyRegistered: IfAlreadyRegistered.Replace);
            _registeredAutomatically.Add(serviceType);
        }

        private protected bool HasRegistrationForUnkeyedRequest(Type type)
        {
            // Wrapper check also covers the wrapper's generic definition (Lazy<>, Func<>, IResolver and the other container interfaces).
            return Container.IsRegistered(type, factoryType: FactoryType.Wrapper)
                   || Container.IsRegistered(type, DefaultKey.Value)
                   || (type.IsConstructedGenericType
                       && Container.IsRegistered(type.GetGenericTypeDefinition(), DefaultKey.Value));
        }

        private void OnRegisteredByUser(Type serviceType)
        {
            _registeredAutomatically.Remove(serviceType);
            _instancesSetByUser.Remove(serviceType);
        }

        /// <inheritdoc />
        ResolutionGap IExplainResolutionFailures.FindGap(Type serviceType)
        {
            return FindGap(serviceType, null, null, new HashSet<Type>());
        }

        // Follows the constructor parameters that cannot be supplied down to the first type that is missing.
        private ResolutionGap FindGap(Type type, Type declaringClass, string parameterName, HashSet<Type> path)
        {
            var implementationType = RegisteredImplementationOf(type) ?? type;

            if (implementationType.IsBuildableClass() && path.Add(implementationType))
            {
                var constructor = implementationType.GreediestConstructor();
                var parameter = constructor?.GetParameters().FirstOrDefault(x => !CanResolve(x.ParameterType));
                if (parameter != null)
                {
                    return FindGap(parameter.ParameterType, implementationType, parameter.Name, path);
                }
            }

            return new ResolutionGap(type, declaringClass, parameterName);
        }

        private Type RegisteredImplementationOf(Type serviceType)
        {
            return Container.GetServiceRegistrations()
                .Where(x => x.ServiceType == serviceType && !(x.OptionalServiceKey is string))
                .Select(x => x.Factory.ImplementationType)
                .FirstOrDefault(x => x != null);
        }

        /// <inheritdoc />
        public void Dispose()
        {
            Container.Dispose();
        }
    }
}
