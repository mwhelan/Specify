using System;
using DryIoc;
using AwesomeAssertions;
using Specify.Configuration;
using Specify.Containers;
using Specify.Exceptions;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    public class DryMockingContainerForRealDependencyTests
    {
        private DryContainer _applicationContainer;
        private IContainer SUT;

        [Before(Test)]
        public void SetUp()
        {
            _applicationContainer = new DryContainer(new DryContainerFactory()
                .Create(new NSubstituteMockFactory(), MockingPolicy.AbstractionsOnly));
        }

        [After(Test)]
        public void TearDown()
        {
            _applicationContainer.Dispose();
        }

        [Test]
        public void should_give_SystemUnderTest_the_same_real_object_behind_Lazy_and_Func()
        {
            SUT = new ContainerFor<SubjectWithLazyAndFactoryDependency>(NewTestContainer());

            var systemUnderTest = SystemUnderTestOf<SubjectWithLazyAndFactoryDependency>();

            systemUnderTest.LazyDependency.Value.Should().BeSameAs(SUT.Get<MockableDependency>());
            systemUnderTest.DependencyFactory().Should().BeSameAs(SUT.Get<MockableDependency>());
        }

        [Test]
        public void should_give_SystemUnderTest_the_same_object_of_a_class_built_with_a_smaller_constructor()
        {
            SUT = new ContainerFor<SubjectWithDependency<ClassWithIntAndParameterlessConstructors>>(NewTestContainer());

            var dependency = SystemUnderTestOf<SubjectWithDependency<ClassWithIntAndParameterlessConstructors>>().Dependency;

            dependency.Should().BeSameAs(SUT.Get<ClassWithIntAndParameterlessConstructors>());
        }

        [Test]
        public void should_give_SystemUnderTest_the_same_object_of_a_class_with_a_private_constructor()
        {
            SUT = new ContainerFor<SubjectWithDependency<ConcreteObjectWithPrivateConstructor>>(NewTestContainer());

            var dependency = SystemUnderTestOf<SubjectWithDependency<ConcreteObjectWithPrivateConstructor>>().Dependency;

            dependency.Should().BeSameAs(SUT.Get<ConcreteObjectWithPrivateConstructor>());
        }

        [Test]
        public void should_give_SystemUnderTest_the_same_object_of_a_generic_class()
        {
            SUT = new ContainerFor<SubjectWithDependency<Repository<Order>>>(NewTestContainer());

            var dependency = SystemUnderTestOf<SubjectWithDependency<Repository<Order>>>().Dependency;

            dependency.Should().BeSameAs(SUT.Get<Repository<Order>>());
        }

        [Test]
        public void should_give_a_registered_class_the_same_real_object_that_Get_returns()
        {
            SUT = ContainerForAfter<SubjectWithDependency<SubjectWithClassDependency>>(
                container => container.Register<SubjectWithClassDependency>());

            var registered = SystemUnderTestOf<SubjectWithDependency<SubjectWithClassDependency>>().Dependency;

            registered.Dependency.Should().BeSameAs(SUT.Get<MockableDependency>());
        }

        [Test]
        public void should_give_each_test_container_its_own_real_object()
        {
            SUT = NewTestContainer();
            var sibling = NewTestContainer();

            var first = SUT.Get<MockableDependency>();
            var second = sibling.Get<MockableDependency>();

            second.Should().NotBeSameAs(first);
            sibling.Get<MockableDependency>().Should().BeSameAs(second);
        }

        [Test]
        public void should_not_dispose_a_real_object_it_built()
        {
            SUT = NewTestContainer();
            var sibling = NewTestContainer();
            var own = SUT.Get<DisposableDependency>();
            var siblings = sibling.Get<DisposableDependency>();

            SUT.Dispose();
            sibling.Dispose();

            own.IsDisposed.Should().BeFalse();
            siblings.IsDisposed.Should().BeFalse();
        }

        [Test]
        public void should_dispose_a_real_object_once_when_it_is_then_Set()
        {
            SUT = new ContainerFor<SubjectWithDependency<DisposalCountingDependency>>(NewTestContainer());
            var dependency = SUT.Set(SUT.Get<DisposalCountingDependency>());
            _ = SystemUnderTestOf<SubjectWithDependency<DisposalCountingDependency>>();

            SUT.Dispose();

            dependency.Disposals.Should().Be(1);
        }

        [Test]
        public void should_dispose_a_real_object_Set_on_a_sibling_only_with_the_sibling()
        {
            SUT = NewTestContainer();
            var sibling = NewTestContainer();
            var dependency = sibling.Set(SUT.Get<DisposalCountingDependency>());
            sibling.Get<DisposalCountingDependency>();

            SUT.Dispose();
            var disposalsAfterTheFirst = dependency.Disposals;
            sibling.Dispose();

            disposalsAfterTheFirst.Should().Be(0);
            dependency.Disposals.Should().Be(1);
        }

        [Test]
        public void should_give_SystemUnderTest_an_instance_Set_after_a_real_object_was_asked_for()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(NewTestContainer());
            SUT.Get<MockableDependency>();
            var instance = SUT.Set(new MockableDependency());

            var dependency = SystemUnderTestOf<SubjectWithClassDependency>().Dependency;

            dependency.Should().BeSameAs(instance);
            SUT.Get<MockableDependency>().Should().BeSameAs(instance);
        }

        [Test]
        public void should_keep_a_transient_registration_a_new_object_on_each_request()
        {
            SUT = TestContainerAfter(container => container.Register<MockableDependency, ConfiguredMockableDependency>());

            var first = SUT.Get<MockableDependency>();
            var second = SUT.Get<MockableDependency>();

            first.Should().BeOfType<ConfiguredMockableDependency>();
            second.Should().NotBeSameAs(first);
        }

        [Test]
        public void should_leave_GetMultiple_empty_for_an_unregistered_class_it_has_built()
        {
            SUT = NewTestContainer();
            SUT.Get<MockableDependency>();

            var result = SUT.GetMultiple<MockableDependency>();

            result.Should().BeEmpty();
        }

        [Test]
        public void should_build_a_new_SystemUnderTest_on_each_request()
        {
            SUT = new ContainerFor<DisposableDependency>(NewTestContainer());
            var first = SUT.Get<DisposableDependency>();

            var second = SUT.Get<DisposableDependency>();

            second.Should().NotBeSameAs(first);
        }

        [Test]
        public void should_not_dispose_SystemUnderTest_with_its_test_container()
        {
            SUT = new ContainerFor<DisposableDependency>(NewTestContainer());
            var systemUnderTest = SystemUnderTestOf<DisposableDependency>();

            SUT.Dispose();

            systemUnderTest.IsDisposed.Should().BeFalse();
        }

        [Test]
        public void should_keep_the_first_SystemUnderTest_type_unshared_when_a_second_ContainerFor_names_another()
        {
            SUT = NewTestContainer();
            var firstContainerFor = new ContainerFor<DisposableDependency>(SUT);
            _ = new ContainerFor<SubjectWithClassDependency>(SUT);
            var first = firstContainerFor.Get<DisposableDependency>();
            var second = firstContainerFor.Get<DisposableDependency>();

            SUT.Dispose();

            second.Should().NotBeSameAs(first);
            first.IsDisposed.Should().BeFalse();
        }

        [Test]
        public void should_give_a_new_real_object_on_each_request_from_a_container_constructed_directly()
        {
            SUT = new DryMockingContainer(new NSubstituteMockFactory(), MockingPolicy.AbstractionsOnly,
                _applicationContainer.Container);
            var first = SUT.Get<MockableDependency>();

            var second = SUT.Get<MockableDependency>();

            second.Should().NotBeSameAs(first);
        }

        [Test]
        public void should_give_a_new_real_object_on_each_request_from_the_application_container()
        {
            SUT = _applicationContainer;
            var first = SUT.Get<MockableDependency>();

            var second = SUT.Get<MockableDependency>();

            second.Should().NotBeSameAs(first);
        }

        [Test]
        public void should_fail_for_a_class_behind_Lazy_or_Func_that_needs_an_unsupplied_interface()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(NewTestContainer());

            Action getLazy = () => SUT.Get<Lazy<ConcreteWithInterfaceDependency>>();
            Action getFunc = () => SUT.Get<Func<ConcreteWithInterfaceDependency>>();

            getLazy.Should().Throw<InterfaceResolutionException>().Which.InnerException.Should().BeOfType<ContainerException>();
            getFunc.Should().Throw<InterfaceResolutionException>().Which.InnerException.Should().BeOfType<ContainerException>();
        }

        [Test]
        public void should_keep_a_real_object_already_built_when_its_dependency_is_then_Set()
        {
            SUT = new ContainerFor<SubjectWithInterfaceDependency>(NewTestContainer());
            var earlier = SUT.Get<SubjectWithClassDependency>();
            var replacement = SUT.Set(new MockableDependency());

            var later = SUT.Get<SubjectWithClassDependency>();

            later.Should().BeSameAs(earlier);
            later.Dependency.Should().NotBeSameAs(replacement);
        }

        [Test]
        [NotInParallel]
        public void should_not_build_a_real_class_behind_Lazy_until_Value_is_read()
        {
            SUT = new ContainerFor<SubjectWithLazyConstructionCountingDependency>(NewTestContainer());
            var constructionsBefore = ConstructionCountingDependency.Constructions;

            var dependency = SystemUnderTestOf<SubjectWithLazyConstructionCountingDependency>().Dependency;

            ConstructionCountingDependency.Constructions.Should().Be(constructionsBefore);
            _ = dependency.Value;
            ConstructionCountingDependency.Constructions.Should().Be(constructionsBefore + 1);
        }

        [Test]
        public void should_build_a_real_class_that_needs_a_scoped_registration_as_CanResolve_says()
        {
            SUT = ContainerForAfter<SubjectWithClassDependency>(
                container => container.Register<IFoo, SuppliedFoo>(Reuse.Scoped));

            var canResolve = SUT.CanResolve<ConcreteWithInterfaceDependency>();
            var result = SUT.Get<ConcreteWithInterfaceDependency>();

            canResolve.Should().BeTrue();
            result.Dependency.Should().BeNull();
        }

        [Test]
        public void should_not_dispose_a_registration_that_takes_its_parent_reuse_under_a_real_class()
        {
            SUT = TestContainerAfter(
                container => container.Register<DisposableDependency>(setup: Setup.With(useParentReuse: true)));
            var dependency = SUT.Get<SubjectWithDependency<DisposableDependency>>().Dependency;

            SUT.Dispose();

            dependency.IsDisposed.Should().BeFalse();
        }

        [Test]
        public void should_give_a_registration_that_takes_its_parent_reuse_the_scope_above_a_real_class()
        {
            SUT = TestContainerAfter(container =>
            {
                container.Register<DisposableDependency>(setup: Setup.With(useParentReuse: true));
                container.Register<SubjectWithDependency<SubjectWithDependency<DisposableDependency>>>(Reuse.Scoped);
            });
            var scope = ((DryContainer)SUT).Container.OpenScope();
            var dependency = scope.Resolve<SubjectWithDependency<SubjectWithDependency<DisposableDependency>>>()
                .Dependency.Dependency;

            scope.Dispose();

            dependency.IsDisposed.Should().BeTrue();
        }

        private IContainer NewTestContainer()
        {
            return _applicationContainer.Get<IContainer>();
        }

        private IContainer TestContainerAfter(Action<DryIoc.IContainer> register)
        {
            register(_applicationContainer.Container);
            return NewTestContainer();
        }

        private ContainerFor<TSubject> ContainerForAfter<TSubject>(Action<DryIoc.IContainer> register)
            where TSubject : class
        {
            return new ContainerFor<TSubject>(TestContainerAfter(register));
        }

        private TSubject SystemUnderTestOf<TSubject>() where TSubject : class
        {
            return ((ContainerFor<TSubject>)SUT).SystemUnderTest;
        }
    }
}
