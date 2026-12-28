using Specify.Mocks;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    [NotInParallel]
    [InheritsTests]
    public class AutoMockerContainerForGetTests : ContainerForGetTestsBase
    {
        protected override ContainerFor<T> CreateSut<T>()
        {
            return new AutoMockerFor<T>();
        }
    }

    [NotInParallel]
    [InheritsTests]
    public class AutoMockerContainerForSetTests : ContainerForSetTestsBase
    {
        protected override ContainerFor<T> CreateSut<T>()
        {
            return new AutoMockerFor<T>();
        }
    }
}