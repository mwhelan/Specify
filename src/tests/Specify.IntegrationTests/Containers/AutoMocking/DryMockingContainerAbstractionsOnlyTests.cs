using System;
using DryIoc;
using AwesomeAssertions;
using NSubstitute;
using Specify.Configuration;
using Specify.Containers;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Containers.AutoMocking
{
    public abstract class DryMockingContainerAbstractionsOnlyTestsFor<T>
        where T : IMockFactory, new()
    {
        private MockFactoryRecorder _recorder;
        private DryMockingContainer SUT;

        [Before(Test)]
        public void SetUp()
        {
            _recorder = new MockFactoryRecorder(new T());
            SUT = (DryMockingContainer)new DryContainerFactory()
                .Create(_recorder.MockFactory, MockingPolicy.AbstractionsOnly)
                .Resolve<IContainer>();
        }

        [Test]
        public void Get_should_return_the_same_mock_each_time_for_an_unregistered_interface()
        {
            var result = SUT.Get<IFoo>();

            result.Should().NotBeNull();
            result.Should().BeSameAs(_recorder.TheMockCreatedFor(typeof(IFoo)));
            SUT.Get<IFoo>().Should().BeSameAs(result);
        }

        [Test]
        public void Get_should_build_the_real_class_for_an_unregistered_concrete_class()
        {
            var result = SUT.Get<MockableDependency>();

            result.GetType().Should().Be(typeof(MockableDependency));
        }

        [Test]
        public void Get_should_build_a_new_object_each_time_for_an_unregistered_concrete_class()
        {
            var first = SUT.Get<MockableDependency>();

            SUT.Get<MockableDependency>().Should().NotBeSameAs(first);
        }

        [Test]
        public void Get_should_build_a_real_object_for_a_concrete_class_dependency()
        {
            var result = SUT.Get<SubjectWithClassDependency>();

            result.Dependency.GetType().Should().Be(typeof(MockableDependency));
            _recorder.MockFactory.DidNotReceive().CreateMock(NSubstitute.Arg.Any<Type>());
        }

        [Test]
        public void Get_should_throw_for_an_unregistered_abstract_class()
        {
            Action get = () => SUT.Get<AbstractMockableDependency>();

            get.Should().Throw<ContainerException>();
        }

        [Test]
        public void Get_without_a_key_should_throw_for_a_concrete_class_with_only_a_keyed_registration()
        {
            SUT.Set(new MockableDependency(), "named");

            Action get = () => SUT.Get<MockableDependency>();

            get.Should().Throw<ContainerException>();
        }

        [Test]
        public void CanResolve_should_return_true_for_unregistered_classes_it_can_build()
        {
            SUT.CanResolve<ConstructionCountingDependency>().Should().BeTrue();
            SUT.CanResolve<SubjectWithConstructionCountingDependency>().Should().BeTrue();
            SUT.CanResolve<ConcreteWithInterfaceDependency>().Should().BeTrue();
        }

        [Test]
        [NotInParallel]
        public void CanResolve_should_create_nothing()
        {
            var constructionsBefore = ConstructionCountingDependency.Constructions;

            SUT.CanResolve<ConstructionCountingDependency>();
            SUT.CanResolve<SubjectWithConstructionCountingDependency>();
            SUT.CanResolve<ConcreteWithInterfaceDependency>();

            ConstructionCountingDependency.Constructions.Should().Be(constructionsBefore);
            SUT.GetMultiple<IFoo>().Should().BeEmpty();
        }

        [Test]
        public void CanResolve_should_return_false_for_an_abstract_class_with_a_protected_constructor()
        {
            SUT.CanResolve<AbstractMockableDependency>().Should().BeFalse();
        }

        [Test]
        public void CanResolve_should_return_true_for_a_private_parameterless_constructor_that_Get_uses()
        {
            SUT.CanResolve<ConcreteObjectWithPrivateConstructor>().Should().BeTrue();

            SUT.Get<ConcreteObjectWithPrivateConstructor>().GetType().Should().Be(typeof(ConcreteObjectWithPrivateConstructor));
        }

        [Test]
        public void CanResolve_should_return_false_for_a_class_that_Get_builds_with_a_smaller_constructor()
        {
            SUT.CanResolve<ClassWithIntAndParameterlessConstructors>().Should().BeFalse();

            SUT.Get<ClassWithIntAndParameterlessConstructors>().BuiltWithParameterlessConstructor.Should().BeTrue();
        }
    }

    [InheritsTests]
    public class DryNSubstituteMockingContainerAbstractionsOnlyTests
        : DryMockingContainerAbstractionsOnlyTestsFor<NSubstituteMockFactory>
    { }

    [InheritsTests]
    public class DryMoqMockingContainerAbstractionsOnlyTests
        : DryMockingContainerAbstractionsOnlyTestsFor<MoqMockFactory>
    { }

    [InheritsTests]
    public class DryFakeItEasyMockingContainerAbstractionsOnlyTests
        : DryMockingContainerAbstractionsOnlyTestsFor<FakeItEasyMockFactory>
    { }

    public abstract class DryMockingApplicationContainerAbstractionsOnlyTestsFor<T>
        where T : IMockFactory, new()
    {
        private MockFactoryRecorder _recorder;
        private DryContainer SUT;

        [Before(Test)]
        public void SetUp()
        {
            _recorder = new MockFactoryRecorder(new T());
            SUT = new DryContainer(new DryContainerFactory()
                .Create(_recorder.MockFactory, MockingPolicy.AbstractionsOnly));
        }

        [After(Test)]
        public void TearDown()
        {
            SUT.Dispose();
        }

        [Test]
        public void Get_from_each_test_container_should_return_a_different_mock()
        {
            var mocks = GetFromThreeTestContainers();

            mocks.Should().OnlyContain(mock => mock != null);
            mocks[1].Should().NotBeSameAs(mocks[0]);
            mocks[2].Should().NotBeSameAs(mocks[0]);
            mocks[2].Should().NotBeSameAs(mocks[1]);
        }

        [Test]
        public void Get_from_each_test_container_should_return_a_mock_the_factory_made()
        {
            var mocks = GetFromThreeTestContainers();

            var made = _recorder.MocksCreatedFor(typeof(IFoo));

            mocks.Should().OnlyContain(mock => mock != null);
            _recorder.MockFactory.Received(3).CreateMock(typeof(IFoo));
            mocks[0].Should().BeSameAs(made[0]);
            mocks[1].Should().BeSameAs(made[1]);
            mocks[2].Should().BeSameAs(made[2]);
        }

        // Right behaviour: each test container disposes only its own objects.
        [Test]
        public void Dispose_should_dispose_an_instance_another_test_container_registered_and_resolved()
        {
            var first = SUT.Get<IContainer>();
            var second = SUT.Get<IContainer>();
            var instance = new DisposableDependency();
            second.Set(instance);
            second.Get<DisposableDependency>().Should().BeSameAs(instance);
            instance.IsDisposed.Should().BeFalse();

            first.Dispose();

            instance.IsDisposed.Should().BeTrue();
        }

        // Right behaviour: each test container disposes only its own objects.
        [Test]
        public void Dispose_should_dispose_a_singleton_the_application_container_had_resolved()
        {
            SUT.Set<DisposableDependency>();
            var singleton = SUT.Get<DisposableDependency>();
            var testContainer = SUT.Get<IContainer>();
            singleton.IsDisposed.Should().BeFalse();

            testContainer.Dispose();

            singleton.IsDisposed.Should().BeTrue();
        }

        private IFoo[] GetFromThreeTestContainers()
        {
            var first = SUT.Get<IContainer>();
            var second = SUT.Get<IContainer>();
            var fromFirst = first.Get<IFoo>();
            var fromSecond = second.Get<IFoo>();
            var fromCreatedAfterwards = SUT.Get<IContainer>().Get<IFoo>();

            return new[] { fromFirst, fromSecond, fromCreatedAfterwards };
        }
    }

    [InheritsTests]
    public class DryNSubstituteMockingApplicationContainerAbstractionsOnlyTests
        : DryMockingApplicationContainerAbstractionsOnlyTestsFor<NSubstituteMockFactory>
    { }

    [InheritsTests]
    public class DryMoqMockingApplicationContainerAbstractionsOnlyTests
        : DryMockingApplicationContainerAbstractionsOnlyTestsFor<MoqMockFactory>
    { }

    [InheritsTests]
    public class DryFakeItEasyMockingApplicationContainerAbstractionsOnlyTests
        : DryMockingApplicationContainerAbstractionsOnlyTestsFor<FakeItEasyMockFactory>
    { }
}
