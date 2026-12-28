using System;
using NSubstitute;
using AwesomeAssertions;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Mocks
{
    [InheritsTests]
    public class NSubstituteMockFactoryTests : MockFactoryTestsFor<NSubstituteMockFactory>
    {
        private IMockFactory SUT;

        [Test]
        public void should_return_substitute()
        {
            SUT = CreateSut();
            var substitute = (IDependency1)SUT.CreateMock(typeof(IDependency1));
            substitute.Value.Returns(11);

            var result = new ConcreteObjectWithOneInterfaceConstructor(substitute).Dependency1.Value;
            
            result.Should().Be(11);
        }

        [Test]
        public void should_return_full_substitute_not_partial_for_classes()
        {
            SUT = CreateSut();
            var substitute = (ThrowsIfRealCodeRuns)SUT.CreateMock(typeof(ThrowsIfRealCodeRuns));

            Action run = () => substitute.Run();

            run.Should().NotThrow();
        }
    }
}
