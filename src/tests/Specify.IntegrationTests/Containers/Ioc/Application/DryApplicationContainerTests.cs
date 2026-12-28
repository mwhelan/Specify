using Specify.Containers;
using Specify.Mocks;

namespace Specify.IntegrationTests.Containers.Ioc.Application
{
    [InheritsTests]
    public class DryApplicationContainerTests : ApplicationContainerTestsFor<DryContainer>
    {
        protected override DryContainer CreateSut()
        {
            var container = new DryContainerFactory().Create(new NullMockFactory());
            return new DryContainer(container);
        }
    }
}