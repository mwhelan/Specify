using AwesomeAssertions;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Mocks
{
    public abstract class MockFactoryTestsFor<T> where T : IMockFactory, new()
    {
        public IMockFactory CreateSut()
        {
            return new T();
        }

        [Test]
        public void should_mock_interfaces()
        {
            var sut = this.CreateSut();
            var result = sut.CreateMock(typeof (IDependency1));

            result.Should().NotBeNull();
            result.Should().BeAssignableTo<IDependency1>();
        }

        [Test]
        public void should_mock_concrete()
        {
            var sut = this.CreateSut();
            var result = sut.CreateMock(typeof(Dependency1));

            result.Should().NotBeNull();
            result.Should().BeAssignableTo<Dependency1>();
        }
    }
}