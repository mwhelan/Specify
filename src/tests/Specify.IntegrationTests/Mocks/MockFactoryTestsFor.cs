using AwesomeAssertions;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Mocks
{
    public abstract class MockFactoryTestsFor<T> where T : IMockFactory, new()
    {
        private IMockFactory SUT;

        [Before(Test)]
        public void SetUp()
        {
            SUT = new T();
        }

        [Test]
        public void should_mock_interfaces()
        {
            var result = SUT.CreateMock(typeof (IDependency1));

            result.Should().NotBeNull();
            result.Should().BeAssignableTo<IDependency1>();
        }

        [Test]
        public void should_mock_concrete()
        {
            var result = SUT.CreateMock(typeof(Dependency1));

            result.Should().NotBeNull();
            result.Should().BeAssignableTo<Dependency1>();
        }

        protected IMockFactory SystemUnderTest()
        {
            return SUT;
        }
    }
}