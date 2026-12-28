using System;
using System.Linq;
using DryIoc;
using AwesomeAssertions;
using Specify.Containers;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    public abstract class DryMockingContainerForDependencyTestsFor<TMockFactory>
        where TMockFactory : IMockFactory
    {
        private DryMockingContainer _mockingContainer;
        private IContainer SUT;

        [Before(Test)]
        public void SetUp()
        {
            var mockFactoryInstance = typeof(TMockFactory).Create<IMockFactory>();
            var container = new DryContainerFactory().Create(mockFactoryInstance);
            _mockingContainer = container.Resolve<IContainer>() as DryMockingContainer;
        }

        [Test]
        public void Get_should_return_the_object_SystemUnderTest_is_later_given()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var before = SUT.Get<MockableDependency>();
            var dependency = SystemUnderTestOf<SubjectWithClassDependency>().Dependency;

            dependency.Should().BeSameAs(before);
        }

        [Test]
        public void Get_should_return_the_object_SystemUnderTest_was_given()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var dependency = SystemUnderTestOf<SubjectWithClassDependency>().Dependency;
            var after = SUT.Get<MockableDependency>();

            dependency.Should().BeSameAs(after);
        }

        [Test]
        public void Get_should_return_a_mock_for_a_non_sealed_class_that_is_not_a_dependency()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var result = SUT.Get<Foo>();

            result.GetType().Should().NotBe(typeof(Foo));
            typeof(Foo).IsAssignableFrom(result.GetType()).Should().BeTrue();
        }

        [Test]
        public void Get_should_return_the_same_instance_each_time_for_a_non_sealed_class_that_is_not_a_dependency()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var first = SUT.Get<Foo>();
            var second = SUT.Get<Foo>();

            first.Should().BeSameAs(second);
        }

        [Test]
        public void Get_by_type_should_return_a_mock_for_a_non_sealed_class()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var result = SUT.Get(typeof(Foo));

            result.GetType().Should().NotBe(typeof(Foo));
            result.Should().BeSameAs(SUT.Get(typeof(Foo)));
        }

        [Test]
        public void Get_should_return_a_real_instance_for_a_sealed_class_dependency()
        {
            SUT = new ContainerFor<SubjectWithSealedDependency>(_mockingContainer);

            var before = SUT.Get<SealedMockableDependency>();
            var dependency = SystemUnderTestOf<SubjectWithSealedDependency>().Dependency;

            before.GetType().Should().Be(typeof(SealedMockableDependency));
            dependency.GetType().Should().Be(typeof(SealedMockableDependency));
        }

        [Test]
        public void Get_should_return_an_instance_registered_with_Set_as_is()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            var instance = new MockableDependency();

            SUT.Set(instance);

            SUT.Get<MockableDependency>().Should().BeSameAs(instance);
            SystemUnderTestOf<SubjectWithClassDependency>().Dependency.Should().BeSameAs(instance);
        }

        [Test]
        public void Get_should_return_a_mock_for_an_abstract_class_dependency()
        {
            SUT = new ContainerFor<SubjectWithAbstractDependency>(_mockingContainer);

            var before = SUT.Get<AbstractMockableDependency>();
            var dependency = SystemUnderTestOf<SubjectWithAbstractDependency>().Dependency;

            before.Should().NotBeNull();
            dependency.Should().BeSameAs(before);
        }

        [Test]
        public void SystemUnderTest_should_not_be_a_mock_when_read_before_dependencies_are_requested()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var created = SystemUnderTestOf<SubjectWithClassDependency>();
            SUT.Get<MockableDependency>();

            created.GetType().Should().Be(typeof(SubjectWithClassDependency));
        }

        [Test]
        public void SystemUnderTest_should_not_be_a_mock_when_read_after_dependencies_are_requested()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            SUT.Get<MockableDependency>();
            var created = SystemUnderTestOf<SubjectWithClassDependency>();

            created.GetType().Should().Be(typeof(SubjectWithClassDependency));
        }

        [Test]
        public void Get_should_return_a_real_instance_for_the_SystemUnderTest_type()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var result = SUT.Get<SubjectWithClassDependency>();

            result.GetType().Should().Be(typeof(SubjectWithClassDependency));
        }

        [Test]
        public void Get_should_resolve_a_closed_type_of_a_registered_open_generic_through_the_open_generic()
        {
            SUT = new ContainerFor<SubjectWithRepositoryDependency>(_mockingContainer);
            _mockingContainer.Container.Register(typeof(IRepository<>), typeof(Repository<>));

            var result = SUT.Get<IRepository<Order>>();

            result.GetType().Should().Be(typeof(Repository<Order>));
        }

        [Test]
        public void SystemUnderTest_should_be_given_a_closed_type_of_a_registered_open_generic_through_the_open_generic()
        {
            SUT = new ContainerFor<SubjectWithRepositoryDependency>(_mockingContainer);
            _mockingContainer.Container.Register(typeof(IRepository<>), typeof(Repository<>));

            var dependency = SystemUnderTestOf<SubjectWithRepositoryDependency>().Dependency;

            dependency.GetType().Should().Be(typeof(Repository<Order>));
        }

        [Test]
        public void Get_without_a_key_should_return_a_mock_for_a_keyed_only_type_and_Get_with_the_key_the_named_instance()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            var named = new NamedFoo();
            SUT.Set<IFoo>(named, "named");

            var unkeyed = SUT.Get<IFoo>();
            var keyed = SUT.Get<IFoo>("named");

            keyed.Should().BeSameAs(named);
            unkeyed.Should().NotBeSameAs(named);
            unkeyed.GetType().Should().NotBe(typeof(NamedFoo));
        }

        [Test]
        public void SystemUnderTest_should_be_given_a_mock_for_a_dependency_with_only_a_keyed_registration()
        {
            SUT = new ContainerFor<SubjectWithInterfaceDependency>(_mockingContainer);
            var named = new NamedFoo();
            SUT.Set<IFoo>(named, "named");

            var dependency = SystemUnderTestOf<SubjectWithInterfaceDependency>().Dependency;

            dependency.Should().NotBeNull();
            dependency.Should().NotBeSameAs(named);
            SUT.Get<IFoo>("named").Should().BeSameAs(named);
        }

        [Test]
        public void Get_should_return_a_Lazy_of_a_registered_instance()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            var instance = new Foo();
            SUT.Set(instance);

            var lazy = SUT.Get<Lazy<Foo>>();

            lazy.Value.Should().BeSameAs(instance);
        }

        [Test]
        public void SystemUnderTest_should_be_given_a_Lazy_of_a_registered_instance()
        {
            SUT = new ContainerFor<SubjectWithLazyDependency>(_mockingContainer);
            var instance = new MockableDependency();
            SUT.Set(instance);

            var dependency = SystemUnderTestOf<SubjectWithLazyDependency>().Dependency;

            dependency.Value.Should().BeSameAs(instance);
        }

        [Test]
        public void Get_should_not_return_a_mock_for_a_DryIoc_container_interface()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var result = SUT.Get<IResolver>();

            result.GetType().Assembly.Should().BeSameAs(typeof(DryIoc.Container).Assembly);
        }

        [Test]
        public void Get_on_the_container_should_not_mock_a_DryIoc_container_interface_or_a_wrapper()
        {
            SUT = _mockingContainer;
            var instance = new Foo();
            SUT.Set(instance);

            var resolver = SUT.Get(typeof(IResolver));
            var lazy = (Lazy<Foo>)SUT.Get(typeof(Lazy<Foo>));

            resolver.GetType().Assembly.Should().BeSameAs(typeof(DryIoc.Container).Assembly);
            lazy.Value.Should().BeSameAs(instance);
        }

        [Test]
        public void Get_should_return_a_registered_mock_without_scanning_its_constructor_again()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var first = SUT.Get<ClassWithGreedyConstructor>();
            var second = SUT.Get<ClassWithGreedyConstructor>();

            first.Should().NotBeNull();
            first.Should().BeSameAs(second);
        }

        [Test]
        public void Get_should_mock_the_interface_dependencies_of_a_class_registered_by_the_user()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            SUT.Set<ConcreteWithInterfaceDependency>();

            var concrete = SUT.Get<ConcreteWithInterfaceDependency>();

            concrete.Dependency.Should().NotBeNull();
            SUT.Get<IFoo>().Should().BeSameAs(concrete.Dependency);
        }

        [Test]
        public void Get_should_build_a_type_registered_after_being_auto_mocked_for_real_with_its_dependencies_mocked()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var mock = SUT.Get<RealAfterMock>();
            mock.GetType().Should().NotBe(typeof(RealAfterMock));

            SUT.Set<RealAfterMock>();
            var real = SUT.Get<RealAfterMock>();

            real.GetType().Should().Be(typeof(RealAfterMock));
            real.Dependency.Should().NotBeNull();
        }

        [Test]
        public void Get_should_return_an_instance_set_by_the_user_after_an_auto_mock()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var mock = SUT.Get<RealAfterMock>();
            mock.GetType().Should().NotBe(typeof(RealAfterMock));

            var instance = new RealAfterMock();
            SUT.Set(instance);

            SUT.Get<RealAfterMock>().Should().BeSameAs(instance);
        }

        [Test]
        public void GetMultiple_should_include_an_auto_mocked_dependency_for_interface_and_class_alike()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var foo = SUT.Get<IFoo>();
            var dependency = SUT.Get<MockableDependency>();

            var foos = SUT.GetMultiple<IFoo>().ToList();
            var dependencies = SUT.GetMultiple<MockableDependency>().ToList();

            foos.Count.Should().Be(1);
            foos[0].Should().BeSameAs(foo);
            dependencies.Count.Should().Be(1);
            dependencies[0].Should().BeSameAs(dependency);
        }

        private TSubject SystemUnderTestOf<TSubject>() where TSubject : class
        {
            return ((ContainerFor<TSubject>)SUT).SystemUnderTest;
        }
    }

    [InheritsTests]
    public class DryNSubstituteContainerForDependencyTests
        : DryMockingContainerForDependencyTestsFor<NSubstituteMockFactory> { }

    [InheritsTests]
    public class DryMoqContainerForDependencyTests
        : DryMockingContainerForDependencyTestsFor<MoqMockFactory> { }

    [InheritsTests]
    public class DryFakeItEasyContainerForDependencyTests
        : DryMockingContainerForDependencyTestsFor<FakeItEasyMockFactory> { }
}
