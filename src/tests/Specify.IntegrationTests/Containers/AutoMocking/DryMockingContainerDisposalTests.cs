using System;
using DryIoc;
using AwesomeAssertions;
using NSubstitute;
using Specify.Containers;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Containers.AutoMocking
{
    public abstract class DryMockingApplicationContainerDisposalTestsFor<T>
        where T : IMockFactory, new()
    {
        private DryContainer SUT;

        [Before(Test)]
        public void SetUp()
        {
            SUT = new DryContainer(new DryContainerFactory().Create(new T()));
        }

        [After(Test)]
        public void TearDown()
        {
            SUT.Dispose();
        }

        [Test]
        public void should_give_a_test_container_a_singleton_the_application_container_had_resolved()
        {
            SUT.Set<DisposableDependency>();
            var singleton = SUT.Get<DisposableDependency>();

            var testContainer = SUT.Get<IContainer>();

            testContainer.Get<DisposableDependency>().Should().BeSameAs(singleton);
        }

        [Test]
        public void should_not_dispose_a_resolved_singleton_when_test_containers_are_disposed()
        {
            SUT.Set<DisposableDependency>();
            var singleton = SUT.Get<DisposableDependency>();

            SUT.Get<IContainer>().Dispose();
            SUT.Get<IContainer>().Dispose();

            singleton.IsDisposed.Should().BeFalse();
        }

        [Test]
        public void should_dispose_a_resolved_singleton_once_when_the_application_container_is_disposed()
        {
            var singleton = Substitute.For<IDisposable>();
            SUT.Set(singleton);
            SUT.Get<IDisposable>();
            SUT.Get<IContainer>().Dispose();
            singleton.DidNotReceive().Dispose();

            SUT.Dispose();
            SUT.Dispose();

            singleton.Received(1).Dispose();
        }

        [Test]
        public void should_give_each_test_container_its_own_singleton_and_dispose_it_with_that_container()
        {
            SUT.Set<DisposableDependency>();
            var first = SUT.Get<IContainer>();
            var second = SUT.Get<IContainer>();
            var fromFirst = first.Get<DisposableDependency>();
            var fromSecond = second.Get<DisposableDependency>();

            first.Dispose();

            fromSecond.Should().NotBeSameAs(fromFirst);
            fromFirst.IsDisposed.Should().BeTrue();
            fromSecond.IsDisposed.Should().BeFalse();
        }

        [Test]
        public void should_dispose_an_instance_set_on_a_test_container_with_that_container_and_not_a_sibling()
        {
            var first = SUT.Get<IContainer>();
            var second = SUT.Get<IContainer>();
            var instance = new DisposableDependency();
            second.Set(instance);
            second.Get<DisposableDependency>();

            first.Dispose();
            instance.IsDisposed.Should().BeFalse();
            second.Dispose();

            instance.IsDisposed.Should().BeTrue();
        }

        [Test]
        public void should_not_dispose_a_registered_instance_when_a_test_container_is_disposed()
        {
            var instance = new DisposableDependency();
            SUT.Container.RegisterInstance(instance);
            var testContainer = SUT.Get<IContainer>();
            testContainer.Get<DisposableDependency>().Should().BeSameAs(instance);

            testContainer.Dispose();

            instance.IsDisposed.Should().BeFalse();
        }

        // Right behaviour: a test container does not dispose an instance the application container was given.
        [Test]
        public void should_dispose_an_unresolved_delegate_singleton_that_another_test_container_holds()
        {
            var instance = new DisposableDependency();
            SUT.Set(instance);
            var first = SUT.Get<IContainer>();
            var second = SUT.Get<IContainer>();
            var held = first.Get<DisposableDependency>();
            second.Get<DisposableDependency>();

            second.Dispose();

            held.Should().BeSameAs(instance);
            held.IsDisposed.Should().BeTrue();
        }

        // Right behaviour: only the application container disposes an instance it was given, and only once.
        [Test]
        public void should_dispose_a_delegate_singleton_resolved_after_the_test_container_was_made_with_both_containers()
        {
            var instance = Substitute.For<IDisposable>();
            SUT.Set(instance);
            var testContainer = SUT.Get<IContainer>();
            SUT.Get<IDisposable>();
            testContainer.Get<IDisposable>();

            testContainer.Dispose();
            instance.Received(1).Dispose();
            SUT.Dispose();

            instance.Received(2).Dispose();
        }
    }

    [InheritsTests]
    public class DryNSubstituteMockingApplicationContainerDisposalTests
        : DryMockingApplicationContainerDisposalTestsFor<NSubstituteMockFactory>
    { }
}
