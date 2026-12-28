using NSubstitute;
using AwesomeAssertions;
using Specify.Mocks;

namespace Specify.Tests.Mocks
{
    public class MockDetectorTests
    {
        private MockDetector SUT;

        [Test]
        public void should_return_NullMockFactory_if_no_mocks_available()
        {
            SUT = CreateSut(false, false, false);
            var result = SUT.FindAvailableMock();
            result.Should().BeOfType<NullMockFactory>();
        }

        [Test]
        public void should_return_NSubstitute_if_available()
        {
            SUT = CreateSut(true, true, true);
            var result = SUT.FindAvailableMock();
            result.Should().BeOfType<NSubstituteMockFactory>();
        }

        [Test]
        public void should_return_FakeItEasy_if_available_and_NSubstitute_not()
        {
            SUT = CreateSut(false, true, true);
            var result = SUT.FindAvailableMock();
            result.Should().BeOfType<FakeItEasyMockFactory>();
        }

        [Test]
        public void should_return_Moq_if_available_and_NSubstitute_and_FakeItEasy_not()
        {
            SUT = CreateSut(false, false, true);
            var result = SUT.FindAvailableMock();
            result.Should().BeOfType<MoqMockFactory>();
        }

        [Test]
        public void should_return_true_if_assembly_available()
        {
            SUT = new MockDetector();
            var result = SUT.FindAvailableMock();
            result.Should().BeOfType<NSubstituteMockFactory>();
        }


        private static MockDetector CreateSut(bool firstReturn, bool secondReturn, bool thirdReturn)
        {
            var fileSystem = Substitute.For<IFileSystem>();
            fileSystem.IsAssemblyAvailable(Arg.Any<string>()).Returns(firstReturn, secondReturn, thirdReturn);
            return new MockDetector(fileSystem);
        }
    }
}
