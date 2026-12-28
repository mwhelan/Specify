using DryIoc;
using NUnit.Framework;
using Shouldly;
using Specify.Containers;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Containers.AutoMocking
{
    [TestFixture]
    public abstract class DryMockingContainerUnsuppliedDependencyTestsFor<T>
        where T : IMockFactory, new()
    {
        private MockFactoryRecorder _recorder;
        private DryMockingContainer SUT;

        [SetUp]
        public void SetUp()
        {
            _recorder = new MockFactoryRecorder(new T());
            SUT = (DryMockingContainer)new DryContainerFactory().Create(_recorder.MockFactory).Resolve<IContainer>();
        }

        [Test]
        public void Get_should_return_the_same_mock_each_time_for_an_unregistered_interface()
        {
            var result = SUT.Get<IFoo>();

            result.ShouldNotBeNull();
            result.ShouldBeSameAs(_recorder.TheMockCreatedFor(typeof(IFoo)));
            SUT.Get<IFoo>().ShouldBeSameAs(result);
        }

        [Test]
        public void Get_should_build_the_real_class_for_an_unregistered_concrete_class()
        {
            var result = SUT.Get<MockableDependency>();

            result.GetType().ShouldBe(typeof(MockableDependency));
        }

        [Test]
        public void Get_should_throw_for_an_unregistered_abstract_class()
        {
            Should.Throw<ContainerException>(() => SUT.Get<AbstractMockableDependency>());
        }

        [Test]
        public void Get_without_a_key_should_throw_for_a_concrete_class_with_only_a_keyed_registration()
        {
            SUT.Set(new MockableDependency(), "named");

            Should.Throw<ContainerException>(() => SUT.Get<MockableDependency>());
        }

        [Test]
        public void CanResolve_should_return_true_for_unregistered_classes_it_can_build()
        {
            SUT.CanResolve<ConstructionCountingDependency>().ShouldBeTrue();
            SUT.CanResolve<SubjectWithConstructionCountingDependency>().ShouldBeTrue();
            SUT.CanResolve<ConcreteWithInterfaceDependency>().ShouldBeTrue();
        }

        [Test]
        public void CanResolve_should_create_nothing()
        {
            var constructionsBefore = ConstructionCountingDependency.Constructions;

            SUT.CanResolve<ConstructionCountingDependency>();
            SUT.CanResolve<SubjectWithConstructionCountingDependency>();
            SUT.CanResolve<ConcreteWithInterfaceDependency>();

            ConstructionCountingDependency.Constructions.ShouldBe(constructionsBefore);
            SUT.GetMultiple<IFoo>().ShouldBeEmpty();
        }

        [Test]
        public void CanResolve_should_return_false_for_an_abstract_class_with_a_protected_constructor()
        {
            SUT.CanResolve<AbstractMockableDependency>().ShouldBeFalse();
        }

        [Test]
        public void CanResolve_should_return_true_for_a_private_parameterless_constructor_that_Get_uses()
        {
            SUT.CanResolve<ConcreteObjectWithPrivateConstructor>().ShouldBeTrue();

            SUT.Get<ConcreteObjectWithPrivateConstructor>().GetType().ShouldBe(typeof(ConcreteObjectWithPrivateConstructor));
        }

        [Test]
        public void CanResolve_should_return_false_for_a_class_that_Get_builds_with_a_smaller_constructor()
        {
            SUT.CanResolve<ClassWithIntAndParameterlessConstructors>().ShouldBeFalse();

            SUT.Get<ClassWithIntAndParameterlessConstructors>().BuiltWithParameterlessConstructor.ShouldBeTrue();
        }
    }

    [TestFixture]
    public class DryNSubstituteMockingContainerUnsuppliedDependencyTests
        : DryMockingContainerUnsuppliedDependencyTestsFor<NSubstituteMockFactory>
    { }

    [TestFixture]
    public class DryMoqMockingContainerUnsuppliedDependencyTests
        : DryMockingContainerUnsuppliedDependencyTestsFor<MoqMockFactory>
    { }

    [TestFixture]
    public class DryFakeItEasyMockingContainerUnsuppliedDependencyTests
        : DryMockingContainerUnsuppliedDependencyTestsFor<FakeItEasyMockFactory>
    { }

    [TestFixture]
    public abstract class DryMockingApplicationContainerTestsFor<T>
        where T : IMockFactory, new()
    {
        private MockFactoryRecorder _recorder;
        private DryContainer SUT;

        [SetUp]
        public void SetUp()
        {
            _recorder = new MockFactoryRecorder(new T());
            SUT = new DryContainer(new DryContainerFactory().Create(_recorder.MockFactory));
        }

        [Test]
        public void Get_from_each_test_container_should_return_a_different_mock()
        {
            var mocks = GetFromThreeTestContainers();

            mocks.ShouldAllBe(mock => mock != null);
            mocks[1].ShouldNotBeSameAs(mocks[0]);
            mocks[2].ShouldNotBeSameAs(mocks[0]);
            mocks[2].ShouldNotBeSameAs(mocks[1]);
        }

        [Test]
        public void Get_from_each_test_container_should_return_a_mock_the_factory_made()
        {
            var mocks = GetFromThreeTestContainers();

            var made = _recorder.MocksCreatedFor(typeof(IFoo));

            mocks.ShouldAllBe(mock => mock != null);
            made.Count.ShouldBe(3);
            mocks[0].ShouldBeSameAs(made[0]);
            mocks[1].ShouldBeSameAs(made[1]);
            mocks[2].ShouldBeSameAs(made[2]);
        }

        // Right behaviour: each test container disposes only its own objects.
        [Test]
        public void Dispose_should_dispose_an_instance_another_test_container_registered_and_resolved()
        {
            var first = SUT.Get<IContainer>();
            var second = SUT.Get<IContainer>();
            var instance = new DisposableDependency();
            second.Set(instance);
            second.Get<DisposableDependency>().ShouldBeSameAs(instance);
            instance.IsDisposed.ShouldBeFalse();

            first.Dispose();

            instance.IsDisposed.ShouldBeTrue();
        }

        // Right behaviour: each test container disposes only its own objects.
        [Test]
        public void Dispose_should_dispose_a_singleton_the_application_container_had_resolved()
        {
            SUT.Set<DisposableDependency>();
            var singleton = SUT.Get<DisposableDependency>();
            var testContainer = SUT.Get<IContainer>();
            singleton.IsDisposed.ShouldBeFalse();

            testContainer.Dispose();

            singleton.IsDisposed.ShouldBeTrue();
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

    [TestFixture]
    public class DryNSubstituteMockingApplicationContainerTests
        : DryMockingApplicationContainerTestsFor<NSubstituteMockFactory>
    { }

    [TestFixture]
    public class DryMoqMockingApplicationContainerTests
        : DryMockingApplicationContainerTestsFor<MoqMockFactory>
    { }

    [TestFixture]
    public class DryFakeItEasyMockingApplicationContainerTests
        : DryMockingApplicationContainerTestsFor<FakeItEasyMockFactory>
    { }
}
