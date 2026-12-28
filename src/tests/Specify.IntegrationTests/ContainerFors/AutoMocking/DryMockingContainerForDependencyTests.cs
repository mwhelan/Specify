using System;
using System.Linq;
using DryIoc;
using AwesomeAssertions;
using Specify.Containers;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    public abstract class DryMockingContainerForDependencyTests<TMockFactory>
        where TMockFactory : IMockFactory
    {
        private static DryMockingContainer CreateMockingContainer()
        {
            var mockFactoryInstance = typeof(TMockFactory).Create<IMockFactory>();
            var container = new DryContainerFactory().Create(mockFactoryInstance);
            return container.Resolve<IContainer>() as DryMockingContainer;
        }

        private static ContainerFor<T> CreateSut<T>() where T : class
        {
            return new ContainerFor<T>(CreateMockingContainer());
        }

        private class NamedFoo : IFoo
        {
            public string Bar => "named";
        }

        [Test]
        public void Get_before_the_subject_is_created_returns_the_object_the_subject_receives()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var before = sut.Get<MockableDependency>();
            var subject = sut.SystemUnderTest;

            ReferenceEquals(subject.Dependency, before).Should().BeTrue();
        }

        [Test]
        public void Get_after_the_subject_is_created_returns_the_object_the_subject_received()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var subject = sut.SystemUnderTest;
            var after = sut.Get<MockableDependency>();

            ReferenceEquals(subject.Dependency, after).Should().BeTrue();
        }

        [Test]
        public void Get_for_a_non_sealed_class_that_is_not_a_dependency_returns_a_mock()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var result = sut.Get<Foo>();

            result.GetType().Should().NotBe(typeof(Foo));
            typeof(Foo).IsAssignableFrom(result.GetType()).Should().BeTrue();
        }

        [Test]
        public void Get_for_a_non_sealed_class_that_is_not_a_dependency_returns_the_same_instance_each_time()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var first = sut.Get<Foo>();
            var second = sut.Get<Foo>();

            ReferenceEquals(first, second).Should().BeTrue();
        }

        [Test]
        public void Get_by_type_for_a_non_sealed_class_returns_a_mock()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var result = sut.Get(typeof(Foo));

            result.GetType().Should().NotBe(typeof(Foo));
            ReferenceEquals(result, sut.Get(typeof(Foo))).Should().BeTrue();
        }

        [Test]
        public void Get_for_a_sealed_class_dependency_is_still_a_real_instance()
        {
            var sut = CreateSut<SubjectWithSealedDependency>();

            var before = sut.Get<SealedMockableDependency>();
            var subject = sut.SystemUnderTest;

            before.GetType().Should().Be(typeof(SealedMockableDependency));
            subject.Dependency.GetType().Should().Be(typeof(SealedMockableDependency));
        }

        [Test]
        public void Get_returns_an_instance_registered_with_Set_as_is()
        {
            var sut = CreateSut<SubjectWithClassDependency>();
            var instance = new MockableDependency();

            sut.Set(instance);

            ReferenceEquals(sut.Get<MockableDependency>(), instance).Should().BeTrue();
            ReferenceEquals(sut.SystemUnderTest.Dependency, instance).Should().BeTrue();
        }

        [Test]
        public void Get_for_an_abstract_class_dependency_returns_a_mock()
        {
            var sut = CreateSut<SubjectWithAbstractDependency>();

            var before = sut.Get<AbstractMockableDependency>();
            var subject = sut.SystemUnderTest;

            before.Should().NotBeNull();
            ReferenceEquals(subject.Dependency, before).Should().BeTrue();
        }

        [Test]
        public void The_subject_is_not_a_mock_when_read_before_dependencies_are_requested()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var subject = sut.SystemUnderTest;
            sut.Get<MockableDependency>();

            subject.GetType().Should().Be(typeof(SubjectWithClassDependency));
        }

        [Test]
        public void The_subject_is_not_a_mock_when_read_after_dependencies_are_requested()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            sut.Get<MockableDependency>();
            var subject = sut.SystemUnderTest;

            subject.GetType().Should().Be(typeof(SubjectWithClassDependency));
        }

        [Test]
        public void Get_for_the_subject_type_is_still_a_real_instance()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var result = sut.Get<SubjectWithClassDependency>();

            result.GetType().Should().Be(typeof(SubjectWithClassDependency));
        }

        [Test]
        public void Get_for_a_closed_type_of_a_registered_open_generic_resolves_through_the_open_generic()
        {
            var container = CreateMockingContainer();
            container.Container.Register(typeof(IRepository<>), typeof(Repository<>));
            var sut = new ContainerFor<SubjectWithRepositoryDependency>(container);

            var result = sut.Get<IRepository<Order>>();

            result.GetType().Should().Be(typeof(Repository<Order>));
        }

        [Test]
        public void A_constructor_dependency_that_is_a_closed_type_of_a_registered_open_generic_resolves_through_the_open_generic()
        {
            var container = CreateMockingContainer();
            container.Container.Register(typeof(IRepository<>), typeof(Repository<>));
            var sut = new ContainerFor<SubjectWithRepositoryDependency>(container);

            var subject = sut.SystemUnderTest;

            subject.Dependency.GetType().Should().Be(typeof(Repository<Order>));
        }

        [Test]
        public void An_unkeyed_Get_for_a_type_with_only_a_keyed_registration_returns_a_mock_and_the_keyed_Get_returns_the_named_instance()
        {
            var sut = CreateSut<SubjectWithClassDependency>();
            var named = new NamedFoo();
            sut.Set<IFoo>(named, "named");

            var unkeyed = sut.Get<IFoo>();
            var keyed = sut.Get<IFoo>("named");

            ReferenceEquals(keyed, named).Should().BeTrue();
            ReferenceEquals(unkeyed, named).Should().BeFalse();
            unkeyed.GetType().Should().NotBe(typeof(NamedFoo));
        }

        [Test]
        public void A_constructor_dependency_with_only_a_keyed_registration_is_given_a_mock()
        {
            var sut = CreateSut<SubjectWithInterfaceDependency>();
            var named = new NamedFoo();
            sut.Set<IFoo>(named, "named");

            var subject = sut.SystemUnderTest;

            subject.Dependency.Should().NotBeNull();
            ReferenceEquals(subject.Dependency, named).Should().BeFalse();
            ReferenceEquals(sut.Get<IFoo>("named"), named).Should().BeTrue();
        }

        [Test]
        public void Get_for_a_Lazy_of_a_registered_instance_returns_that_instance()
        {
            var sut = CreateSut<SubjectWithClassDependency>();
            var instance = new Foo();
            sut.Set(instance);

            var lazy = sut.Get<Lazy<Foo>>();

            ReferenceEquals(lazy.Value, instance).Should().BeTrue();
        }

        [Test]
        public void A_Lazy_constructor_dependency_of_a_registered_instance_resolves_to_that_instance()
        {
            var sut = CreateSut<SubjectWithLazyDependency>();
            var instance = new MockableDependency();
            sut.Set(instance);

            var subject = sut.SystemUnderTest;

            ReferenceEquals(subject.Dependency.Value, instance).Should().BeTrue();
        }

        [Test]
        public void Get_for_a_DryIoc_container_interface_is_not_a_mock()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var result = sut.Get<IResolver>();

            result.GetType().Assembly.Should().BeSameAs(typeof(DryIoc.Container).Assembly);
        }

        [Test]
        public void The_container_itself_does_not_mock_a_DryIoc_container_interface_or_a_wrapper()
        {
            var container = CreateMockingContainer();
            var instance = new Foo();
            container.Set(instance);

            var resolver = container.Get(typeof(IResolver));
            var lazy = (Lazy<Foo>)container.Get(typeof(Lazy<Foo>));

            resolver.GetType().Assembly.Should().BeSameAs(typeof(DryIoc.Container).Assembly);
            ReferenceEquals(lazy.Value, instance).Should().BeTrue();
        }

        [Test]
        public void Get_returns_a_registered_mock_without_scanning_its_constructor_again()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var first = sut.Get<ClassWithGreedyConstructor>();
            var second = sut.Get<ClassWithGreedyConstructor>();

            first.Should().NotBeNull();
            ReferenceEquals(first, second).Should().BeTrue();
        }

        [Test]
        public void A_class_registered_by_the_user_still_has_its_interface_dependencies_mocked()
        {
            var sut = CreateSut<SubjectWithClassDependency>();
            sut.Set<ConcreteWithInterfaceDependency>();

            var concrete = sut.Get<ConcreteWithInterfaceDependency>();

            concrete.Dependency.Should().NotBeNull();
            ReferenceEquals(sut.Get<IFoo>(), concrete.Dependency).Should().BeTrue();
        }

        [Test]
        public void A_type_registered_by_the_user_after_being_auto_mocked_is_built_for_real_with_its_dependencies_mocked()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var mock = sut.Get<RealAfterMock>();
            mock.GetType().Should().NotBe(typeof(RealAfterMock));

            sut.Set<RealAfterMock>();
            var real = sut.Get<RealAfterMock>();

            real.GetType().Should().Be(typeof(RealAfterMock));
            real.Dependency.Should().NotBeNull();
        }

        [Test]
        public void An_instance_set_by_the_user_after_an_auto_mock_replaces_it()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var mock = sut.Get<RealAfterMock>();
            mock.GetType().Should().NotBe(typeof(RealAfterMock));

            var instance = new RealAfterMock();
            sut.Set(instance);

            ReferenceEquals(sut.Get<RealAfterMock>(), instance).Should().BeTrue();
        }

        [Test]
        public void Auto_mocked_dependency_appears_in_collection_for_interface_and_class_alike()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var foo = sut.Get<IFoo>();
            var dependency = sut.Get<MockableDependency>();

            var foos = sut.GetMultiple<IFoo>().ToList();
            var dependencies = sut.GetMultiple<MockableDependency>().ToList();

            foos.Count.Should().Be(1);
            ReferenceEquals(foos[0], foo).Should().BeTrue();
            dependencies.Count.Should().Be(1);
            ReferenceEquals(dependencies[0], dependency).Should().BeTrue();
        }
    }

    [InheritsTests]
    public class DryNSubstituteContainerForDependencyTests
        : DryMockingContainerForDependencyTests<NSubstituteMockFactory> { }

    [InheritsTests]
    public class DryMoqContainerForDependencyTests
        : DryMockingContainerForDependencyTests<MoqMockFactory> { }

    [InheritsTests]
    public class DryFakeItEasyContainerForDependencyTests
        : DryMockingContainerForDependencyTests<FakeItEasyMockFactory> { }
}
