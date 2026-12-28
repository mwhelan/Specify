using Specify.Mocks;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    [NotInParallel]
    [InheritsTests]
    public class AutoMockerContainerForGetTests : ContainerForGetTests
    {
        protected override ContainerFor<T> CreateSut<T>()
        {
            return new AutoMockerFor<T>();
        }
    }

    [NotInParallel]
    [InheritsTests]
    public class AutoMockerContainerForSetTests : ContainerForSetTests
    {
        protected override ContainerFor<T> CreateSut<T>()
        {
            return new AutoMockerFor<T>();
        }
    }
}