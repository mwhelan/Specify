using System;
using DryIoc;
using AwesomeAssertions;
using Specify.Configuration;
using Specify.Containers;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Containers.AutoMocking
{
    public abstract class DryMockingContainerMockingPolicyTestsFor<T>
        where T : IMockFactory, new()
    {
        private MockFactoryRecorder _recorder;
        private Container _container;
        private DryMockingContainer SUT;

        [Before(Test)]
        public void SetUp()
        {
            _recorder = new MockFactoryRecorder(new T());
            _container = new DryContainerFactory().Create(_recorder.MockFactory, MockingPolicy.AbstractionsOnly);
        }

        [Test]
        public void should_mock_a_class_dependency_when_constructed_without_a_policy()
        {
            SUT = new DryMockingContainer(_recorder.MockFactory, _container);

            var result = SUT.Get<SubjectWithClassDependency>();

            result.Dependency.Should().BeSameAs(_recorder.TheMockCreatedFor(typeof(MockableDependency)));
        }

        [Test]
        public void should_mock_a_class_dependency_when_constructed_with_AbstractionsAndClasses()
        {
            SUT = new DryMockingContainer(_recorder.MockFactory, MockingPolicy.AbstractionsAndClasses, _container);

            var result = SUT.Get<SubjectWithClassDependency>();

            result.Dependency.Should().BeSameAs(_recorder.TheMockCreatedFor(typeof(MockableDependency)));
        }

        [Test]
        public void should_build_a_real_class_dependency_when_constructed_with_AbstractionsOnly()
        {
            SUT = new DryMockingContainer(_recorder.MockFactory, MockingPolicy.AbstractionsOnly, _container);

            var result = SUT.Get<SubjectWithClassDependency>();

            result.Dependency.GetType().Should().Be(typeof(MockableDependency));
        }
    }

    [InheritsTests]
    public class DryNSubstituteMockingContainerMockingPolicyTests
        : DryMockingContainerMockingPolicyTestsFor<NSubstituteMockFactory>
    { }

    [InheritsTests]
    public class DryMoqMockingContainerMockingPolicyTests
        : DryMockingContainerMockingPolicyTestsFor<MoqMockFactory>
    { }

    [InheritsTests]
    public class DryFakeItEasyMockingContainerMockingPolicyTests
        : DryMockingContainerMockingPolicyTestsFor<FakeItEasyMockFactory>
    { }

    public abstract class DefaultBootstrapperMockingPolicyTestsFor<T>
        where T : IMockFactory, new()
    {
        private BuildableBootstrapper SUT;

        [Before(Test)]
        public void SetUp()
        {
            SUT = new BuildableBootstrapper { MockFactory = new T() };
        }

        [Test]
        public void should_mock_a_class_dependency_when_MockingPolicy_is_not_set()
        {
            var testContainer = SUT.BuildContainer().Get<IContainer>();

            var result = testContainer.Get<SubjectWithClassDependency>();

            result.Dependency.GetType().Should().NotBe(typeof(MockableDependency));
        }

        [Test]
        public void should_pass_MockingPolicy_to_every_test_container()
        {
            SUT.MockingPolicy = MockingPolicy.AbstractionsOnly;
            var application = SUT.BuildContainer();

            var first = application.Get<IContainer>().Get<SubjectWithClassDependency>();
            var second = application.Get<IContainer>().Get<SubjectWithClassDependency>();

            first.Dependency.GetType().Should().Be(typeof(MockableDependency));
            second.Dependency.GetType().Should().Be(typeof(MockableDependency));
        }

        [Test]
        public void should_not_see_a_MockingPolicy_set_after_the_container_is_built()
        {
            var application = SUT.BuildContainer();
            SUT.MockingPolicy = MockingPolicy.AbstractionsOnly;

            var result = application.Get<IContainer>().Get<SubjectWithClassDependency>();

            result.Dependency.GetType().Should().NotBe(typeof(MockableDependency));
        }
    }

    [InheritsTests]
    public class DryNSubstituteDefaultBootstrapperMockingPolicyTests
        : DefaultBootstrapperMockingPolicyTestsFor<NSubstituteMockFactory>
    { }

    [InheritsTests]
    public class DryMoqDefaultBootstrapperMockingPolicyTests
        : DefaultBootstrapperMockingPolicyTestsFor<MoqMockFactory>
    { }

    [InheritsTests]
    public class DryFakeItEasyDefaultBootstrapperMockingPolicyTests
        : DefaultBootstrapperMockingPolicyTestsFor<FakeItEasyMockFactory>
    { }

    public class DefaultBootstrapperWithoutAMockingLibraryTests
    {
        private BuildableBootstrapper SUT;

        [Before(Test)]
        public void SetUp()
        {
            SUT = new BuildableBootstrapper { MockFactory = new NullMockFactory() };
        }

        [Test]
        [Arguments(MockingPolicy.AbstractionsOnly)]
        [Arguments(MockingPolicy.AbstractionsAndClasses)]
        public void should_give_test_containers_that_do_not_mock(MockingPolicy policy)
        {
            SUT.MockingPolicy = policy;

            var testContainer = SUT.BuildContainer().Get<IContainer>();

            testContainer.Should().BeOfType<DryContainer>();
        }

        [Test]
        [Arguments(MockingPolicy.AbstractionsOnly)]
        [Arguments(MockingPolicy.AbstractionsAndClasses)]
        public void should_not_build_an_unregistered_class(MockingPolicy policy)
        {
            SUT.MockingPolicy = policy;
            var testContainer = SUT.BuildContainer().Get<IContainer>();

            Action get = () => testContainer.Get<MockableDependency>();

            get.Should().Throw<ContainerException>();
        }
    }
}
