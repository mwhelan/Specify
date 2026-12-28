using AwesomeAssertions;
using Specify.Mocks;

namespace Specify.IntegrationTests.Mocks
{
    public class FileSystemTests
    {
        private FileSystem SUT;

        [Before(Test)]
        public void SetUp()
        {
            SUT = new FileSystem();
        }

        [Test]
        public void should_return_true_if_assembly_available()
        {
            SUT.IsAssemblyAvailable("NSubstitute")
                .Should().BeTrue();
        }

        [Test]
        public void should_return_false_if_assembly_not_available()
        {
            SUT.IsAssemblyAvailable("blah")
                .Should().BeFalse();
        }
    }
}