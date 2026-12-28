using DryIoc;
using Specify.Containers;
using Specify.Mocks;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    [InheritsTests]
    public abstract class DryMockingContainerForGetTestsFor<TMockFactory> : ContainerForGetTests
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
        : DryMockingContainerForGetTestsFor<NSubstituteMockFactory> { }

    [InheritsTests]
    public class DryMoqContainerForGetTests 
        : DryMockingContainerForGetTestsFor<MoqMockFactory> { }

    [InheritsTests]
    public class DryFakeItEasyContainerForGetTests
        : DryMockingContainerForGetTestsFor<FakeItEasyMockFactory> { }



    [InheritsTests]
    public abstract class DryMockingContainerForSetTestsFor<TMockFactory> : ContainerForSetTests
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
        : DryMockingContainerForSetTestsFor<NSubstituteMockFactory>
    { }

    [InheritsTests]
    public class DryMoqContainerForSetTests
        : DryMockingContainerForSetTestsFor<MoqMockFactory>
    { }

    [InheritsTests]
    public class DryFakeItEasyContainerForSetTests
        : DryMockingContainerForSetTestsFor<FakeItEasyMockFactory>
    { }
}
