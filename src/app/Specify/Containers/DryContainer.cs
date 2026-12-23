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
                OnInstanceSetByUser(typeof(T));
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

        /// <summary>
        /// Called after the user registers a service type, so a derived container can drop anything it tracked for that type.
        /// </summary>
        /// <param name="serviceType">The service type that was registered.</param>
        private protected virtual void OnRegisteredByUser(Type serviceType)
        {
        }

        private protected virtual void OnInstanceSetByUser(Type serviceType)
        {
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
