using Specify.Mocks;

namespace Specify.Tests.Mocks
{
    [InheritsTests]
    public class FakeItEasyMockFactoryTests : MockFactoryTestsFor<FakeItEasyMockFactory>
    {
        protected override string AssemblyName => "FakeItEasy";
        protected override IMockFactory CreateSut(IFileSystem fileSystem)
        {
            return new FakeItEasyMockFactory(fileSystem);
        }
    }
}