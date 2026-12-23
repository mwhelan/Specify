using System;
using System.Collections.Generic;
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
        /// Determines whether <see cref="DryContainer.Get(Type, string)"/> would succeed for the type. Interfaces can
        /// be supplied as mocks, and so can abstract classes with a public or protected parameterless constructor.
        /// A concrete class can be supplied if the parameters of one of its public constructors can.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns><c>true</c> if an instance of the type can be supplied; otherwise, <c>false</c>.</returns>
        public override bool CanResolve(Type type)
        {
            return base.CanResolve(type);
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

        private protected override bool BuildsUnregisteredClassesFromArguments => true;

        private protected override bool CanMock(Type serviceType)
        {
            return serviceType.CanBeMocked();
        }

        private protected override void SupplyMissingAbstraction(Type serviceType)
        {
            RegisterAutomatically(serviceType, _mockFactory.CreateMock(serviceType));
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
