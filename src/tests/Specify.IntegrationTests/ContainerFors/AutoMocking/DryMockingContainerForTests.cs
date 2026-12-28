using DryIoc;
using Specify.Containers;
using Specify.Mocks;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    [InheritsTests]
    public abstract class DryMockingContainerForGetTests<TMockFactory> : ContainerForGetTestsBase
        where TMockFactory : IMockFactory
    {
        protected override ContainerFor<T> CreateSut<T>()
        {
            var mockFactoryInstance = typeof(TMockFactory).Create<IMockFactory>();
            var container = new DryContainerFactory().Create(mockFactoryInstance);
            var mockingContainer = container.Resolve<IContainer>() as DryMockingContainer;
            return new ContainerFor<T>(mockingContainer);
        }
    }

    [InheritsTests]
    public class DryNSubstituteContainerForGetTests
        : DryMockingContainerForGetTests<NSubstituteMockFactory> { }

    [InheritsTests]
    public class DryMoqContainerForGetTests 
        : DryMockingContainerForGetTests<MoqMockFactory> { }

    [InheritsTests]
    public class DryFakeItEasyContainerForGetTests
        : DryMockingContainerForGetTests<FakeItEasyMockFactory> { }



    [InheritsTests]
    public abstract class DryMockingContainerForSetTests<TMockFactory> : ContainerForSetTestsBase
        where TMockFactory : IMockFactory
    {
        protected override ContainerFor<T> CreateSut<T>()
        {
            var mockFactoryInstance = typeof(TMockFactory).Create<IMockFactory>();
            var container = new DryContainerFactory().Create(mockFactoryInstance);
            var mockingContainer = container.Resolve<IContainer>() as DryMockingContainer;
            return new ContainerFor<T>(mockingContainer);
        }
    }

    [InheritsTests]
    public class DryNSubstituteContainerForSetTests
        : DryMockingContainerForSetTests<NSubstituteMockFactory>
    { }

    [InheritsTests]
    public class DryMoqContainerForSetTests
        : DryMockingContainerForSetTests<MoqMockFactory>
    { }

    [InheritsTests]
    public class DryFakeItEasyContainerForSetTests
        : DryMockingContainerForSetTests<FakeItEasyMockFactory>
    { }
}
