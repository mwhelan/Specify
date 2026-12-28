using Specify.IntegrationTests.Containers;
using Specify.Mocks;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    [InheritsTests]
    public abstract class AutofacMockingContainerForGetTestsFor<TMockFactory> : ContainerForGetTests
        where TMockFactory : IMockFactory
    {
        protected override ContainerFor<T> CreateSut<T>()
        {
            var container = ContainerFactory.CreateAutofacContainer<TMockFactory>();
            return new ContainerFor<T>(container);
        }
    }

    [InheritsTests]
    public class AutofacNSubstituteContainerForGetTests
        : AutofacMockingContainerForGetTestsFor<NSubstituteMockFactory> { }

    [InheritsTests]
    public class AutofacMoqContainerForGetTests
        : AutofacMockingContainerForGetTestsFor<MoqMockFactory> { }

    [InheritsTests]
    public class AutofacFakeItEasyContainerForGetTests
        : AutofacMockingContainerForGetTestsFor<FakeItEasyMockFactory> { }

}