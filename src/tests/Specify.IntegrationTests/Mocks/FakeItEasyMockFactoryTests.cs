using System;
using System.IO;
using System.Reflection;
using FakeItEasy;
using NSubstitute;
using AwesomeAssertions;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Mocks
{
    [InheritsTests]
    public class FakeItEasyMockFactoryTests : MockFactoryTestsFor<FakeItEasyMockFactory>
    {
        private IMockFactory SUT;

        [Test]
        public void should_return_fake()
        {
            SUT = CreateSut();
            var fake = (IDependency1)SUT.CreateMock(typeof(IDependency1));

            A.CallTo(() => fake.Value).Returns(11);

            var result = new ConcreteObjectWithOneInterfaceConstructor(fake).Dependency1.Value;

            result.Should().Be(11);
        }
    }
}