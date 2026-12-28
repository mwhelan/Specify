using AwesomeAssertions;
using Specify.Mocks;

namespace Specify.IntegrationTests.Mocks
{
    public class FileSystemTests
    {
        [Test]
        public void should_return_true_if_assembly_available()
        {
            var sut = new FileSystem();
            sut.IsAssemblyAvailable("NSubstitute")
                .Should().BeTrue();
        }

        [Test]
        public void should_return_false_if_assembly_not_available()
        {
            var sut = new FileSystem();
            sut.IsAssemblyAvailable("blah")
                .Should().BeFalse();
        }
    }
}