using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using DryIoc;
using Specify.Configuration;
using Specify.Mocks;

namespace Specify.Containers
{
    /// <summary>
    /// Adapter for the DryIoc container with auto mocking using the specified mocking provider.
    /// </summary>
    public class DryMockingContainer : DryContainer, IMockDependencies
    {
        private readonly IMockFactory _mockFactory;
        private readonly MockingPolicy _policy;
        private readonly HashSet<Type> _autoMocked = new HashSet<Type>();
        // ContainerFor can be constructed over one container from several threads.
        private readonly ConcurrentDictionary<Type, bool> _subjectTypes = new ConcurrentDictionary<Type, bool>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DryMockingContainer"/> class.
        /// </summary>
        /// <param name="mockFactory">The mock factory.</param>
        /// <param name="container">The container.</param>
        public DryMockingContainer(IMockFactory mockFactory, DryIoc.IContainer container)
            : this(mockFactory, MockingPolicy.AbstractionsAndClasses, container)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DryMockingContainer"/> class.
        /// </summary>
        /// <param name="mockFactory">The mock factory.</param>
        /// <param name="policy">What to mock when a type that nobody registered is needed.</param>
        /// <param name="container">The container.</param>
        public DryMockingContainer(IMockFactory mockFactory, MockingPolicy policy, DryIoc.IContainer container)
            : base(container)
        {
            _mockFactory = mockFactory;
            _policy = policy;
        }

        internal bool IsSubjectType(Type type)
        {
            return _subjectTypes.ContainsKey(type);
        }

        /// <inheritdoc />
        void IMockDependencies.AddSubjectType(Type subjectType)
        {
            // Only AbstractionsOnly shares what it builds, so only it needs to know what not to share.
            if (_policy == MockingPolicy.AbstractionsOnly)
            {
                _subjectTypes.TryAdd(subjectType, true);
            }
        }

        /// <inheritdoc />
        public override bool CanResolve(Type type)
        {
            var canResolve = type.CanBeResolvedUsingContainer(x => x.IsInterface() || base.CanResolve(x), false);
            return canResolve;
        }

        /// <inheritdoc />
        public override object Get(Type serviceType, string key = null)
        {
            if (serviceType.IsCollection())
            {
                return GetMultiple(serviceType);
            }

            if (!_autoMocked.Contains(serviceType))
            {
                RegisterMocksIfNecessary(serviceType, new HashSet<Type>());
            }

            return base.Get(serviceType, key);
        }

        private protected override void OnRegisteredByUser(Type serviceType)
        {
            _autoMocked.Remove(serviceType);
        }

        private void RegisterMocksIfNecessary(Type serviceType, HashSet<Type> visited)
        {
            if (serviceType.IsInterface())
            {
                if (!HasRegistrationForUnkeyedRequest(serviceType))
                {
                    RegisterMock(serviceType);
                }
            }

            if (serviceType.IsClass())
            {
                var constructor = serviceType.GreediestConstructor();

                if (constructor == null)
                {
                    return;
                }

                foreach (var parameterInfo in constructor.GetParameters())
                {
                    if (!HasRegistrationForUnkeyedRequest(parameterInfo.ParameterType))
                    {
                        if (ShouldMock(parameterInfo.ParameterType))
                        {
                            RegisterMock(parameterInfo.ParameterType);
                        }
                        else if (CanBeScanned(parameterInfo.ParameterType) && visited.Add(parameterInfo.ParameterType))
                        {
                            RegisterMocksIfNecessary(parameterInfo.ParameterType, visited);
                        }
                    }
                }
            }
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

        /// <inheritdoc />
        void IMockDependencies.MockIfUnregistered(Type dependencyType)
        {
            if (dependencyType.IsCollection()
                || dependencyType.IsValueType
                || !ShouldMock(dependencyType)
                || HasRegistrationForUnkeyedRequest(dependencyType))
            {
                return;
            }

            RegisterMock(dependencyType);
        }

        private bool ShouldMock(Type type)
        {
            if (type.IsSealed()) return false; // also excludes static classes and value types
            return type.IsInterface()
                   || type.IsTypeAbstract()
                   || _policy == MockingPolicy.AbstractionsAndClasses;
        }

        private bool CanBeScanned(Type type)
        {
            if (_policy == MockingPolicy.AbstractionsAndClasses) return true;
            return !(type.IsValueType || type == typeof(string) || type.IsArray
                     || type.IsPointer || type.IsByRef || typeof(Delegate).IsAssignableFrom(type));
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
            _autoMocked.Add(serviceType);
        }
    }
}
