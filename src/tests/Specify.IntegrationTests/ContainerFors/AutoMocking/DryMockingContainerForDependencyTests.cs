using System;
using System.Linq;
using DryIoc;
using NUnit.Framework;
using Shouldly;
using Specify.Containers;
using Specify.Exceptions;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    [TestFixture]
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

            ReferenceEquals(subject.Dependency, before).ShouldBe(true);
        }

        [Test]
        public void Get_after_the_subject_is_created_returns_the_object_the_subject_received()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var subject = sut.SystemUnderTest;
            var after = sut.Get<MockableDependency>();

            ReferenceEquals(subject.Dependency, after).ShouldBe(true);
        }

        [Test]
        public void Get_for_a_non_sealed_class_that_is_not_a_dependency_returns_a_real_instance()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var result = sut.Get<Foo>();

            result.GetType().ShouldBe(typeof(Foo));
        }

        [Test]
        public void Get_for_a_non_sealed_class_that_is_not_a_dependency_returns_the_same_instance_each_time()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var first = sut.Get<Foo>();
            var second = sut.Get<Foo>();

            ReferenceEquals(first, second).ShouldBe(true);
        }

        [Test]
        public void Get_by_type_for_a_non_sealed_class_returns_a_real_instance()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var result = sut.Get(typeof(Foo));

            result.GetType().ShouldBe(typeof(Foo));
            ReferenceEquals(result, sut.Get(typeof(Foo))).ShouldBe(true);
        }

        [Test]
        public void Get_for_a_sealed_class_dependency_is_still_a_real_instance()
        {
            var sut = CreateSut<SubjectWithSealedDependency>();

            var before = sut.Get<SealedMockableDependency>();
            var subject = sut.SystemUnderTest;

            before.GetType().ShouldBe(typeof(SealedMockableDependency));
            subject.Dependency.GetType().ShouldBe(typeof(SealedMockableDependency));
        }

        [Test]
        public void Get_returns_an_instance_registered_with_Set_as_is()
        {
            var sut = CreateSut<SubjectWithClassDependency>();
            var instance = new MockableDependency();

            sut.Set(instance);

            ReferenceEquals(sut.Get<MockableDependency>(), instance).ShouldBe(true);
            ReferenceEquals(sut.SystemUnderTest.Dependency, instance).ShouldBe(true);
        }

        [Test]
        public void Get_for_an_abstract_class_dependency_returns_a_mock()
        {
            var sut = CreateSut<SubjectWithAbstractDependency>();

            var before = sut.Get<AbstractMockableDependency>();
            var subject = sut.SystemUnderTest;

            before.ShouldNotBeNull();
            ReferenceEquals(subject.Dependency, before).ShouldBe(true);
        }

        [Test]
        public void The_subject_is_not_a_mock_when_read_before_dependencies_are_requested()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var subject = sut.SystemUnderTest;
            sut.Get<MockableDependency>();

            subject.GetType().ShouldBe(typeof(SubjectWithClassDependency));
        }

        [Test]
        public void The_subject_is_not_a_mock_when_read_after_dependencies_are_requested()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            sut.Get<MockableDependency>();
            var subject = sut.SystemUnderTest;

            subject.GetType().ShouldBe(typeof(SubjectWithClassDependency));
        }

        [Test]
        public void Get_for_the_subject_type_is_still_a_real_instance()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var result = sut.Get<SubjectWithClassDependency>();

            result.GetType().ShouldBe(typeof(SubjectWithClassDependency));
        }

        [Test]
        public void Get_for_a_closed_type_of_a_registered_open_generic_resolves_through_the_open_generic()
        {
            var container = CreateMockingContainer();
            container.Container.Register(typeof(IRepository<>), typeof(Repository<>));
            var sut = new ContainerFor<SubjectWithRepositoryDependency>(container);

            var result = sut.Get<IRepository<Order>>();

            result.GetType().ShouldBe(typeof(Repository<Order>));
        }

        [Test]
        public void A_constructor_dependency_that_is_a_closed_type_of_a_registered_open_generic_resolves_through_the_open_generic()
        {
            var container = CreateMockingContainer();
            container.Container.Register(typeof(IRepository<>), typeof(Repository<>));
            var sut = new ContainerFor<SubjectWithRepositoryDependency>(container);

            var subject = sut.SystemUnderTest;

            subject.Dependency.GetType().ShouldBe(typeof(Repository<Order>));
        }

        [Test]
        public void An_unkeyed_Get_for_a_type_with_only_a_keyed_registration_returns_a_mock_and_the_keyed_Get_returns_the_named_instance()
        {
            var sut = CreateSut<SubjectWithClassDependency>();
            var named = new NamedFoo();
            sut.Set<IFoo>(named, "named");

            var unkeyed = sut.Get<IFoo>();
            var keyed = sut.Get<IFoo>("named");

            ReferenceEquals(keyed, named).ShouldBe(true);
            ReferenceEquals(unkeyed, named).ShouldBe(false);
            unkeyed.GetType().ShouldNotBe(typeof(NamedFoo));
        }

        [Test]
        public void A_constructor_dependency_with_only_a_keyed_registration_is_given_a_mock()
        {
            var sut = CreateSut<SubjectWithInterfaceDependency>();
            var named = new NamedFoo();
            sut.Set<IFoo>(named, "named");

            var subject = sut.SystemUnderTest;

            subject.Dependency.ShouldNotBeNull();
            ReferenceEquals(subject.Dependency, named).ShouldBe(false);
            ReferenceEquals(sut.Get<IFoo>("named"), named).ShouldBe(true);
        }

        [Test]
        public void Get_for_a_Lazy_of_a_registered_instance_returns_that_instance()
        {
            var sut = CreateSut<SubjectWithClassDependency>();
            var instance = new Foo();
            sut.Set(instance);

            var lazy = sut.Get<Lazy<Foo>>();

            ReferenceEquals(lazy.Value, instance).ShouldBe(true);
        }

        [Test]
        public void A_Lazy_constructor_dependency_of_a_registered_instance_resolves_to_that_instance()
        {
            var sut = CreateSut<SubjectWithLazyDependency>();
            var instance = new MockableDependency();
            sut.Set(instance);

            var subject = sut.SystemUnderTest;

            ReferenceEquals(subject.Dependency.Value, instance).ShouldBe(true);
        }

        [Test]
        public void Get_for_a_DryIoc_container_interface_is_not_a_mock()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var result = sut.Get<IResolver>();

            result.GetType().Assembly.ShouldBe(typeof(DryIoc.Container).Assembly);
        }

        [Test]
        public void The_container_itself_does_not_mock_a_DryIoc_container_interface_or_a_wrapper()
        {
            var container = CreateMockingContainer();
            var instance = new Foo();
            container.Set(instance);

            var resolver = container.Get(typeof(IResolver));
            var lazy = (Lazy<Foo>)container.Get(typeof(Lazy<Foo>));

            resolver.GetType().Assembly.ShouldBe(typeof(DryIoc.Container).Assembly);
            ReferenceEquals(lazy.Value, instance).ShouldBe(true);
        }

        [Test]
        public void The_subject_holds_a_real_instance_of_a_non_sealed_class_dependency()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var subject = sut.SystemUnderTest;

            subject.Dependency.GetType().ShouldBe(typeof(MockableDependency));
        }

        [Test]
        public void A_substitute_set_before_the_subject_is_created_is_what_the_subject_holds()
        {
            var sut = CreateSut<SubjectWithClassDependency>();
            var substitute = (MockableDependency)typeof(TMockFactory).Create<IMockFactory>()
                .CreateMock(typeof(MockableDependency));

            sut.Set(substitute);

            ReferenceEquals(sut.SystemUnderTest.Dependency, substitute).ShouldBe(true);
        }

        [Test]
        public void A_subject_whose_dependency_needs_a_string_cannot_be_created_and_the_message_says_why()
        {
            var sut = CreateSut<SubjectWithUnbuildableDependency>();

            var exception = Should.Throw<InterfaceResolutionException>(() => { var _ = sut.SystemUnderTest; });

            exception.Message.ShouldContain(typeof(NeedsArgs).FullName);
            exception.Message.ShouldContain("constructor parameter 'required'");
            exception.Message.ShouldContain("Set an instance");
            exception.InnerException.ShouldNotBeNull();
        }

        [Test]
        public void Get_returns_an_object_set_by_the_user_without_examining_its_constructor()
        {
            var container = CreateMockingContainer();
            var sut = new ContainerFor<SubjectWithClassDependency>(container);
            var instance = new ClassWithGreedyConstructor();
            sut.Set(instance);

            ReferenceEquals(sut.Get<ClassWithGreedyConstructor>(), instance).ShouldBe(true);
            container.Container.IsRegistered<NeedsArgs>().ShouldBe(false);
        }

        [Test]
        public void A_class_with_a_constructor_that_cannot_be_supplied_is_built_with_one_that_can()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            sut.CanResolve<ClassWithGreedyConstructor>().ShouldBe(true);
            sut.Get<ClassWithGreedyConstructor>().ShouldNotBeNull();
        }

        [Test]
        public void A_concrete_dependency_of_a_concrete_dependency_is_real_and_its_interfaces_are_mocked()
        {
            var sut = CreateSut<SubjectWithNestedDependency>();

            var subject = sut.SystemUnderTest;

            subject.Dependency.GetType().ShouldBe(typeof(ConcreteWithInterfaceDependency));
            ReferenceEquals(subject.Dependency, sut.Get<ConcreteWithInterfaceDependency>()).ShouldBe(true);
            ReferenceEquals(subject.Dependency.Dependency, sut.Get<IFoo>()).ShouldBe(true);
        }

        [Test]
        public void The_container_itself_mocks_an_abstract_class()
        {
            var container = CreateMockingContainer();

            var result = container.Get<AbstractMockableDependency>();

            result.ShouldNotBeNull();
        }

        [Test]
        public void Each_test_gets_its_own_instance_even_if_the_application_container_already_built_one()
        {
            var applicationContainer = new DryContainerFactory()
                .Create(typeof(TMockFactory).Create<IMockFactory>());
            var fromApplication = applicationContainer.Resolve<MockableDependency>();

            var first = new ContainerFor<SubjectWithClassDependency>(applicationContainer.Resolve<IContainer>());
            var second = new ContainerFor<SubjectWithClassDependency>(applicationContainer.Resolve<IContainer>());

            ReferenceEquals(first.SystemUnderTest.Dependency, second.SystemUnderTest.Dependency).ShouldBe(false);
            ReferenceEquals(first.SystemUnderTest.Dependency, fromApplication).ShouldBe(false);
        }

        [Test]
        public void CanResolve_is_false_for_what_Get_cannot_supply()
        {
            var sut = CreateSut<SubjectWithUnbuildableDependency>();

            sut.CanResolve<NeedsArgs>().ShouldBe(false);
            sut.CanResolve<SubjectWithUnbuildableDependency>().ShouldBe(false);
            sut.CanResolve<string>().ShouldBe(false);
            sut.CanResolve(typeof(int)).ShouldBe(false);
        }

        [Test]
        public void CanResolve_is_true_for_what_Get_can_supply()
        {
            var sut = CreateSut<SubjectWithNestedDependency>();

            sut.CanResolve<IFoo>().ShouldBe(true);
            sut.CanResolve<AbstractMockableDependency>().ShouldBe(true);
            sut.CanResolve<MockableDependency>().ShouldBe(true);
            sut.CanResolve<SubjectWithNestedDependency>().ShouldBe(true);
        }

        [Test]
        public void A_class_registered_by_the_user_still_has_its_interface_dependencies_mocked()
        {
            var sut = CreateSut<SubjectWithClassDependency>();
            sut.Set<ConcreteWithInterfaceDependency>();

            var concrete = sut.Get<ConcreteWithInterfaceDependency>();

            concrete.Dependency.ShouldNotBeNull();
            ReferenceEquals(sut.Get<IFoo>(), concrete.Dependency).ShouldBe(true);
        }

        [Test]
        public void A_type_registered_by_the_user_after_being_built_automatically_is_built_with_its_dependencies_mocked()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var automatic = sut.Get<RealAfterMock>();
            automatic.GetType().ShouldBe(typeof(RealAfterMock));

            sut.Set<RealAfterMock>();
            var real = sut.Get<RealAfterMock>();

            real.GetType().ShouldBe(typeof(RealAfterMock));
            real.ShouldNotBeSameAs(automatic);
            real.Dependency.ShouldNotBeNull();
        }

        [Test]
        public void An_instance_set_by_the_user_after_an_automatic_one_replaces_it()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var automatic = sut.Get<RealAfterMock>();
            automatic.GetType().ShouldBe(typeof(RealAfterMock));

            var instance = new RealAfterMock();
            sut.Set(instance);

            ReferenceEquals(sut.Get<RealAfterMock>(), instance).ShouldBe(true);
        }

        [Test]
        public void Auto_mocked_dependency_appears_in_collection_for_interface_and_class_alike()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var foo = sut.Get<IFoo>();
            var dependency = sut.Get<MockableDependency>();

            var foos = sut.GetMultiple<IFoo>().ToList();
            var dependencies = sut.GetMultiple<MockableDependency>().ToList();

            foos.Count.ShouldBe(1);
            ReferenceEquals(foos[0], foo).ShouldBe(true);
            dependencies.Count.ShouldBe(1);
            ReferenceEquals(dependencies[0], dependency).ShouldBe(true);
        }
    }

    public class DryNSubstituteContainerForDependencyTests
        : DryMockingContainerForDependencyTests<NSubstituteMockFactory> { }

    public class DryMoqContainerForDependencyTests
        : DryMockingContainerForDependencyTests<MoqMockFactory> { }

    public class DryFakeItEasyContainerForDependencyTests
        : DryMockingContainerForDependencyTests<FakeItEasyMockFactory> { }
}
