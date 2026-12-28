using Specify.IntegrationTests.Containers;
using Specify.Mocks;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    [InheritsTests]
    public abstract class AutofacMockingContainerForGetTests<TMockFactory> : ContainerForGetTestsBase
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
        : AutofacMockingContainerForGetTests<NSubstituteMockFactory> { }

    [InheritsTests]
    public class AutofacMoqContainerForGetTests
        : AutofacMockingContainerForGetTests<MoqMockFactory> { }

    [InheritsTests]
    public class AutofacFakeItEasyContainerForGetTests
        : AutofacMockingContainerForGetTests<FakeItEasyMockFactory> { }

}