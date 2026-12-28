using System;
using DryIoc;
using AwesomeAssertions;
using NSubstitute;
using Specify.Containers;
using Specify.Exceptions;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    [NotInParallel]
    public abstract class DryMockingContainerForCircularDependencyTestsFor<T>
        where T : IMockFactory, new()
    {
        private MockFactoryRecorder _recorder;
        private IContainer _mockingContainer;
        private IContainer SUT;

        [Before(Test)]
        public void SetUp()
        {
            _recorder = new MockFactoryRecorder(new T());
            _mockingContainer = new DryContainerFactory().Create(_recorder.MockFactory).Resolve<IContainer>();
        }

        [Test]
        public void should_fail_for_two_sealed_classes_that_need_each_other()
        {
            SUT = new ContainerFor<FirstOfSealedCircularPair>(_mockingContainer);

            ShouldFailToResolve(() => _ = SystemUnderTestOf<FirstOfSealedCircularPair>())
                .Message.Should().Contain("Recursive dependency is detected");

            _recorder.MockFactory.DidNotReceive().CreateMock(NSubstitute.Arg.Any<Type>());
        }

        [Test]
        public void should_fail_for_a_sealed_class_that_takes_itself()
        {
            SUT = new ContainerFor<SealedSelfDependentClass>(_mockingContainer);

            ShouldFailToResolve(() => _ = SystemUnderTestOf<SealedSelfDependentClass>())
                .Message.Should().Contain("Unable to resolve resolution root");

            _recorder.MockFactory.DidNotReceive().CreateMock(NSubstitute.Arg.Any<Type>());
        }

        private static ContainerException ShouldFailToResolve(Action resolve)
        {
            var exception = resolve.Should().Throw<InterfaceResolutionException>().Which;
            return exception.InnerException.Should().BeOfType<ContainerException>().Which;
        }

        private TSubject SystemUnderTestOf<TSubject>() where TSubject : class
        {
            return ((ContainerFor<TSubject>)SUT).SystemUnderTest;
        }
    }

    [InheritsTests]
    public class DryNSubstituteContainerForCircularDependencyTests
        : DryMockingContainerForCircularDependencyTestsFor<NSubstituteMockFactory>
    { }

    [InheritsTests]
    public class DryMoqContainerForCircularDependencyTests
        : DryMockingContainerForCircularDependencyTestsFor<MoqMockFactory>
    { }

    [InheritsTests]
    public class DryFakeItEasyContainerForCircularDependencyTests
        : DryMockingContainerForCircularDependencyTestsFor<FakeItEasyMockFactory>
    { }
}
