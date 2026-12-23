using System;
using System.Collections.Generic;
using System.Linq;
using DryIoc;
using Specify.Mocks;

namespace Specify.Containers
{
    /// <summary>
    /// Adapter for the DryIoc container with auto mocking using the specified mocking provider.
    /// </summary>
    public class DryMockingContainer : DryContainer
    {
        private readonly IMockFactory _mockFactory;
        private readonly HashSet<Type> _registeredAutomatically = new HashSet<Type>();
        private readonly HashSet<Type> _instancesSetByUser = new HashSet<Type>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DryMockingContainer"/> class.
        /// </summary>
        /// <param name="mockFactory">The mock factory.</param>
        /// <param name="container">The container.</param>
        public DryMockingContainer(IMockFactory mockFactory, DryIoc.IContainer container)
            : base(container)
        {
            _mockFactory = mockFactory;
        }

        /// <summary>
        /// Determines whether <see cref="Get(Type, string)"/> would succeed for the type. Interfaces and abstract
        /// classes can always be supplied, as mocks. A concrete class can be supplied if its constructor parameters can.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns><c>true</c> if an instance of the type can be supplied; otherwise, <c>false</c>.</returns>
        public override bool CanResolve(Type type)
        {
            return CanSupply(type, new HashSet<Type>());
        }

        /// <inheritdoc />
        public override object Get(Type serviceType, string key = null)
        {
            if (serviceType.IsCollection() && !serviceType.IsBuildableClass())
            {
                return GetMultiple(serviceType);
            }

            if (!_registeredAutomatically.Contains(serviceType))
            {
                RegisterIfNecessary(serviceType, new HashSet<Type>());
            }

            return base.Get(serviceType, key);
        }

        private protected override void OnRegisteredByUser(Type serviceType)
        {
            _registeredAutomatically.Remove(serviceType);
            _instancesSetByUser.Remove(serviceType);
        }

        private protected override void OnInstanceSetByUser(Type serviceType)
        {
            _instancesSetByUser.Add(serviceType);
        }

        // Registers what is needed to supply the type: a mock for an unregistered interface or abstract class,
        // and a registration for an unregistered concrete class so that there is one instance of it per container.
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
                    RegisterMock(serviceType);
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

        // Answers what Get would do, without creating or registering anything.
        private bool CanSupply(Type type, HashSet<Type> path)
        {
            if (base.CanResolve(type))
            {
                return true;
            }

            if (type.IsMockable())
            {
                return !HasRegistrationForUnkeyedRequest(type);
            }

            if (!type.IsBuildableClass() || !path.Add(type))
            {
                return false;
            }

            var registeredByGet = type.GreediestConstructor()?.GetParameters().Select(x => x.ParameterType).ToList()
                                  ?? new List<Type>();
            var canSupply = type.GetConstructors().Any(constructor => constructor.GetParameters()
                .All(x => registeredByGet.Contains(x.ParameterType)
                    ? CanSupply(x.ParameterType, path)
                    : base.CanResolve(x.ParameterType)));
            path.Remove(type);
            return canSupply;
        }

        /// <inheritdoc />
        public override IEnumerable<object> GetMultiple(Type baseType)
        {
            if (!baseType.IsCollection())
            {
                throw new ArgumentException(
                    $"Only IEnumerable<T> types can be passed to the GetMultiple method.  {baseType.AssemblyQualifiedName} is invalid");
            }
            return base.GetMultiple(baseType);
        }

        private bool HasRegistrationForUnkeyedRequest(Type type)
        {
            // Wrapper check also covers the wrapper's generic definition (Lazy<>, Func<>, IResolver and the other container interfaces).
            return Container.IsRegistered(type, factoryType: FactoryType.Wrapper)
                   || Container.IsRegistered(type, DefaultKey.Value)
                   || (type.IsConstructedGenericType
                       && Container.IsRegistered(type.GetGenericTypeDefinition(), DefaultKey.Value));
        }

        private void RegisterMock(Type serviceType)
        {
            var mockInstance = _mockFactory.CreateMock(serviceType);
            Container.RegisterDelegate(serviceType, _ => mockInstance, ifAlreadyRegistered: IfAlreadyRegistered.Replace);
            _registeredAutomatically.Add(serviceType);
        }
    }
}
