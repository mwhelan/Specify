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

        /// <summary>
        /// Initializes a new instance of the <see cref="DryMockingContainer"/> class.
        /// </summary>
        /// <param name="mockFactory">The mock factory.</param>
        /// <param name="container">The container.</param>
        public DryMockingContainer(IMockFactory mockFactory, DryIoc.IContainer container)
            : base(container)
        {
            _mockFactory = mockFactory;
            RegistersConcreteClasses = true;
        }

        /// <summary>
        /// Determines whether <see cref="DryContainer.Get(Type, string)"/> would succeed for the type. Interfaces and
        /// abstract classes can always be supplied, as mocks. A concrete class can be if its constructor parameters can.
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

            return base.Get(serviceType, key);
        }

        private protected override void SupplyMissingAbstraction(Type serviceType)
        {
            RegisterAutomatically(serviceType, _mockFactory.CreateMock(serviceType));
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
    }
}
