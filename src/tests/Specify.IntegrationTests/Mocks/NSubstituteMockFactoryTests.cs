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
        [Test]
        public void should_return_substitute()
        {
            var sut = CreateSut();
            var substitute = (IDependency1)sut.CreateMock(typeof(IDependency1));
            substitute.Value.Returns(11);

            var result = new ConcreteObjectWithOneInterfaceConstructor(substitute).Dependency1.Value;
            
            result.Should().Be(11);
        }

        [Test]
        public void should_return_full_substitute_not_partial_for_classes()
        {
            var sut = CreateSut();
            var substitute = (ThrowsIfRealCodeRuns)sut.CreateMock(typeof(ThrowsIfRealCodeRuns));

            Action run = () => substitute.Run();

            run.Should().NotThrow();
        }

        public abstract class ThrowsIfRealCodeRuns
        {
            public virtual int Run()
            {
                throw new System.InvalidOperationException("Real implementation ran");
            }
        }
    }
}
