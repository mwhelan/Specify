using Specify.Mocks;

namespace Specify.Tests.Mocks
{
    [InheritsTests]
    public class MoqMockFactoryTests : MockFactoryTestsFor<MoqMockFactory>
    {
        protected override string AssemblyName => "Moq";
        protected override IMockFactory CreateSut(IFileSystem fileSystem)
        {
            return new MoqMockFactory(fileSystem);
        }
    }
}