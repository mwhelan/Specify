using System;
using System.Collections.Generic;
using System.Reflection;
using DryIoc;
using AwesomeAssertions;
using Specify.Containers;
using Specify.Exceptions;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    [NotInParallel]
    public abstract class DryMockingContainerForUnsuppliedDependencyTestsFor<T>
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
        public void SystemUnderTest_should_be_given_the_interface_already_asked_for()
        {
            SUT = new ContainerFor<SubjectWithInterfaceDependency>(_mockingContainer);
            var before = SUT.Get<IFoo>();

            var dependency = SystemUnderTestOf<SubjectWithInterfaceDependency>().Dependency;

            before.Should().NotBeNull();
            dependency.Should().BeSameAs(before);
        }

        [Test]
        public void Get_should_return_the_interface_SystemUnderTest_was_given()
        {
            SUT = new ContainerFor<SubjectWithInterfaceDependency>(_mockingContainer);
            var dependency = SystemUnderTestOf<SubjectWithInterfaceDependency>().Dependency;

            var after = SUT.Get<IFoo>();

            after.Should().NotBeNull();
            after.Should().BeSameAs(dependency);
        }

        [Test]
        public void Get_should_return_the_abstract_class_SystemUnderTest_was_given()
        {
            SUT = new ContainerFor<SubjectWithAbstractDependency>(_mockingContainer);
            var dependency = SystemUnderTestOf<SubjectWithAbstractDependency>().Dependency;

            var after = SUT.Get<AbstractMockableDependency>();

            after.Should().NotBeNull();
            after.Should().BeSameAs(dependency);
        }

        [Test]
        public void Get_should_return_a_new_sealed_class_object_each_time()
        {
            SUT = new ContainerFor<SubjectWithSealedDependency>(_mockingContainer);
            var first = SUT.Get<SealedMockableDependency>();
            _ = SystemUnderTestOf<SubjectWithSealedDependency>();

            var second = SUT.Get<SealedMockableDependency>();

            first.Should().NotBeNull();
            second.Should().NotBeNull();
            second.Should().NotBeSameAs(first);
        }

        [Test]
        public void Get_should_not_return_the_sealed_class_object_SystemUnderTest_is_later_given()
        {
            SUT = new ContainerFor<SubjectWithSealedDependency>(_mockingContainer);
            var before = SUT.Get<SealedMockableDependency>();

            var dependency = SystemUnderTestOf<SubjectWithSealedDependency>().Dependency;

            before.Should().NotBeNull();
            dependency.Should().NotBeNull();
            dependency.Should().NotBeSameAs(before);
        }

        [Test]
        public void Get_should_not_return_the_sealed_class_object_SystemUnderTest_was_given()
        {
            SUT = new ContainerFor<SubjectWithSealedDependency>(_mockingContainer);
            _ = SUT.Get<SealedMockableDependency>();
            var dependency = SystemUnderTestOf<SubjectWithSealedDependency>().Dependency;

            var after = SUT.Get<SealedMockableDependency>();

            after.Should().NotBeNull();
            dependency.Should().NotBeNull();
            dependency.Should().NotBeSameAs(after);
        }

        [Test]
        public void Get_should_throw_for_Lazy_of_an_unsupplied_interface()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => SUT.Get<Lazy<IFoo>>());
        }

        [Test]
        public void Get_should_throw_for_Func_of_an_unsupplied_interface()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => SUT.Get<Func<IFoo>>());
        }

        [Test]
        public void Get_should_resolve_Lazy_of_an_interface_already_asked_for()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            var foo = SUT.Get<IFoo>();

            var lazy = SUT.Get<Lazy<IFoo>>();

            foo.Should().NotBeNull();
            lazy.Value.Should().BeSameAs(foo);
        }

        [Test]
        public void Get_should_resolve_Lazy_of_a_registered_interface()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            var foo = new SuppliedFoo();
            var returned = SUT.Set<IFoo>(foo);

            var lazy = SUT.Get<Lazy<IFoo>>();

            returned.Should().BeSameAs(foo);
            lazy.Value.Should().BeSameAs(foo);
        }

        [Test]
        public void Get_should_resolve_Func_of_an_interface_already_asked_for()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            var foo = SUT.Get<IFoo>();

            var factory = SUT.Get<Func<IFoo>>();

            foo.Should().NotBeNull();
            factory().Should().BeSameAs(foo);
        }

        [Test]
        public void Get_should_resolve_Func_of_a_registered_interface()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            var foo = new SuppliedFoo();
            var returned = SUT.Set<IFoo>(foo);

            var factory = SUT.Get<Func<IFoo>>();

            returned.Should().BeSameAs(foo);
            factory().Should().BeSameAs(foo);
        }

        [Test]
        public void SystemUnderTest_should_throw_for_a_Lazy_parameter_of_an_unsupplied_interface()
        {
            SUT = new ContainerFor<SubjectWithLazyInterfaceDependency>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => _ = SystemUnderTestOf<SubjectWithLazyInterfaceDependency>());
        }

        [Test]
        public void SystemUnderTest_should_throw_for_a_Func_parameter_of_an_unsupplied_interface()
        {
            SUT = new ContainerFor<SubjectWithInterfaceFactoryDependency>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => _ = SystemUnderTestOf<SubjectWithInterfaceFactoryDependency>());
        }

        [Test]
        public void SystemUnderTest_should_resolve_a_Lazy_parameter_of_an_interface_already_asked_for()
        {
            SUT = new ContainerFor<SubjectWithLazyInterfaceDependency>(_mockingContainer);
            var foo = SUT.Get<IFoo>();

            var dependency = SystemUnderTestOf<SubjectWithLazyInterfaceDependency>().Dependency;

            foo.Should().NotBeNull();
            dependency.Value.Should().BeSameAs(foo);
        }

        [Test]
        public void SystemUnderTest_should_resolve_a_Lazy_parameter_of_a_registered_interface()
        {
            SUT = new ContainerFor<SubjectWithLazyInterfaceDependency>(_mockingContainer);
            var foo = new SuppliedFoo();
            var returned = SUT.Set<IFoo>(foo);

            var dependency = SystemUnderTestOf<SubjectWithLazyInterfaceDependency>().Dependency;

            returned.Should().BeSameAs(foo);
            dependency.Value.Should().BeSameAs(foo);
        }

        [Test]
        public void SystemUnderTest_should_resolve_a_Func_parameter_of_an_interface_already_asked_for()
        {
            SUT = new ContainerFor<SubjectWithInterfaceFactoryDependency>(_mockingContainer);
            var foo = SUT.Get<IFoo>();

            var dependency = SystemUnderTestOf<SubjectWithInterfaceFactoryDependency>().Dependency;

            foo.Should().NotBeNull();
            dependency().Should().BeSameAs(foo);
        }

        [Test]
        public void SystemUnderTest_should_resolve_a_Func_parameter_of_a_registered_interface()
        {
            SUT = new ContainerFor<SubjectWithInterfaceFactoryDependency>(_mockingContainer);
            var foo = new SuppliedFoo();
            var returned = SUT.Set<IFoo>(foo);

            var dependency = SystemUnderTestOf<SubjectWithInterfaceFactoryDependency>().Dependency;

            returned.Should().BeSameAs(foo);
            dependency().Should().BeSameAs(foo);
        }

        [Test]
        public void Get_should_throw_an_invalid_cast_for_IEnumerable_as_a_type_argument()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            ShouldFailToResolve<InvalidCastException>(() => SUT.Get<IEnumerable<IFoo>>());
        }

        [Test]
        public void Get_by_type_should_return_an_empty_IEnumerable_of_an_unsupplied_interface()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var result = SUT.Get(typeof(IEnumerable<IFoo>));

            result.Should().BeAssignableTo<IEnumerable<object>>().Which.Should().BeEmpty();
        }

        [Test]
        public void Get_by_type_should_return_an_IEnumerable_holding_one_array_of_the_mock()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            var foo = SUT.Get<IFoo>();

            var result = SUT.Get(typeof(IEnumerable<IFoo>));

            ShouldBeTheMockFor(foo, typeof(IFoo));
            var element = result.Should().BeAssignableTo<IEnumerable<object>>().Which.Should().ContainSingle().Which;
            element.Should().BeOfType<IFoo[]>().Which.Should().ContainSingle().Which.Should().BeSameAs(foo);
        }

        [Test]
        public void SystemUnderTest_should_be_given_an_empty_IEnumerable_when_nothing_is_registered()
        {
            SUT = new ContainerFor<ConcreteObjectWithOneInterfaceCollectionConstructor>(_mockingContainer);

            SystemUnderTestOf<ConcreteObjectWithOneInterfaceCollectionConstructor>().Collection.Should().BeEmpty();
        }

        [Test]
        public void SystemUnderTest_should_use_the_parameterless_constructor_when_the_greediest_needs_an_int()
        {
            SUT = new ContainerFor<ClassWithIntAndParameterlessConstructors>(_mockingContainer);

            SystemUnderTestOf<ClassWithIntAndParameterlessConstructors>().BuiltWithParameterlessConstructor.Should().BeTrue();
        }

        [Test]
        public void SystemUnderTest_should_not_use_a_smaller_constructor_needing_an_unsupplied_interface()
        {
            SUT = new ContainerFor<SubjectWithUnsatisfiableGreediestConstructor>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => _ = SystemUnderTestOf<SubjectWithUnsatisfiableGreediestConstructor>());
        }

        [Test]
        public void Get_without_a_key_should_return_a_mock_for_a_class_with_only_a_keyed_registration()
        {
            SUT = new ContainerFor<SubjectWithInterfaceDependency>(_mockingContainer);
            var keyed = new MockableDependency();
            SUT.Set(keyed, "named");

            var unkeyed = SUT.Get<MockableDependency>();

            unkeyed.Should().NotBeSameAs(keyed);
            ShouldBeTheMockFor(unkeyed, typeof(MockableDependency));
        }

        [Test]
        public void Get_with_a_key_should_return_the_registered_class_after_Get_without_a_key()
        {
            SUT = new ContainerFor<SubjectWithInterfaceDependency>(_mockingContainer);
            var keyed = new MockableDependency();
            SUT.Set(keyed, "named");

            _ = SUT.Get<MockableDependency>();

            SUT.Get<MockableDependency>("named").Should().BeSameAs(keyed);
        }

        [Test]
        public void SystemUnderTest_should_be_given_a_mock_for_a_class_with_only_a_keyed_registration()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            var keyed = new MockableDependency();
            SUT.Set(keyed, "named");

            var dependency = SystemUnderTestOf<SubjectWithClassDependency>().Dependency;

            dependency.Should().NotBeSameAs(keyed);
            ShouldBeTheMockFor(dependency, typeof(MockableDependency));
        }

        [Test]
        public void Get_without_a_key_should_throw_for_a_sealed_class_with_only_a_keyed_registration()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            SUT.Set(new SealedMockableDependency(), "named");

            ShouldFailToResolve<ContainerException>(() => SUT.Get<SealedMockableDependency>());
        }

        [Test]
        public void Get_with_a_key_should_return_the_registered_class_that_has_an_interface_parameter()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            var keyed = new ConcreteWithInterfaceDependency(new SuppliedFoo());
            SUT.Set(keyed, "named");
            SUT.GetMultiple<IFoo>().Should().BeEmpty();

            SUT.Get<ConcreteWithInterfaceDependency>("named").Should().BeSameAs(keyed);
        }

        [Test]
        public void Get_with_a_key_should_register_an_unkeyed_mock_for_an_interface_parameter()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            SUT.Set(new ConcreteWithInterfaceDependency(new SuppliedFoo()), "named");
            SUT.GetMultiple<IFoo>().Should().BeEmpty();

            _ = SUT.Get<ConcreteWithInterfaceDependency>("named");

            var registered = SUT.GetMultiple<IFoo>().Should().ContainSingle().Which;
            ShouldBeTheMockFor(registered, typeof(IFoo));
        }

        [Test]
        public void Get_should_return_the_mock_that_a_keyed_Get_registered()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            SUT.Set(new ConcreteWithInterfaceDependency(new SuppliedFoo()), "named");
            SUT.GetMultiple<IFoo>().Should().BeEmpty();
            _ = SUT.Get<ConcreteWithInterfaceDependency>("named");

            var registered = SUT.GetMultiple<IFoo>().Should().ContainSingle().Which;

            registered.Should().NotBeNull();
            SUT.Get<IFoo>().Should().BeSameAs(registered);
        }

        [Test]
        public void Get_by_type_should_not_hand_a_static_class_to_the_mocking_library()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => SUT.Get(typeof(StaticDependency)));
            SUT.Get<IFoo>();

            _recorder.RequestedTypes.Should().Equal(new[] { typeof(IFoo) });
        }

        [Test]
        public void SystemUnderTest_should_be_given_a_Func_of_a_mocked_object_beside_a_custom_delegate()
        {
            SUT = new ContainerFor<SubjectWithFactoryAndCallback>(_mockingContainer);

            var produced = SystemUnderTestOf<SubjectWithFactoryAndCallback>().Factory();

            ShouldBeTheMockFor(produced, typeof(object));
            produced.GetType().Should().NotBe(typeof(object));
        }

        [Test]
        public void Get_should_return_the_object_the_Func_in_SystemUnderTest_produces()
        {
            SUT = new ContainerFor<SubjectWithFactoryAndCallback>(_mockingContainer);
            var produced = SystemUnderTestOf<SubjectWithFactoryAndCallback>().Factory();

            var result = SUT.Get<object>();

            produced.Should().NotBeNull();
            result.Should().BeSameAs(produced);
        }

        [Test]
        public void SystemUnderTest_should_be_given_null_for_an_optional_custom_delegate()
        {
            SUT = new ContainerFor<SubjectWithFactoryAndCallback>(_mockingContainer);

            SystemUnderTestOf<SubjectWithFactoryAndCallback>().Callback.Should().BeNull();
        }

        [Test]
        public void SystemUnderTest_should_be_given_the_mocked_object_in_an_IEnumerable_beside_a_custom_delegate()
        {
            SUT = new ContainerFor<SubjectWithFactoryItemsAndCallback>(_mockingContainer);

            var item = SystemUnderTestOf<SubjectWithFactoryItemsAndCallback>().Items.Should().ContainSingle().Which;

            ShouldBeTheMockFor(item, typeof(object));
            item.GetType().Should().NotBe(typeof(object));
        }

        [Test]
        public void SystemUnderTest_should_be_given_one_object_by_both_its_IEnumerable_and_its_Func()
        {
            SUT = new ContainerFor<SubjectWithFactoryItemsAndCallback>(_mockingContainer);

            var item = SystemUnderTestOf<SubjectWithFactoryItemsAndCallback>().Items.Should().ContainSingle().Which;

            item.Should().NotBeNull();
            item.Should().BeSameAs(SystemUnderTestOf<SubjectWithFactoryItemsAndCallback>().Factory());
        }

        // Right behaviour: a clear error naming the unsupplied string parameter.
        [Test]
        public void SystemUnderTest_should_fail_while_the_constructors_of_string_are_scanned()
        {
            SUT = new ContainerFor<NeedsArgs>(_mockingContainer);

            ShouldFailToResolve<ArgumentException>(() => _ = SystemUnderTestOf<NeedsArgs>())
                .Message.Should().ContainEquivalentOf("System.SByte*");
        }

        // Right behaviour: a registered instance is returned without its constructor being examined.
        [Test]
        public void Get_should_still_scan_and_fail_for_a_registered_class_with_a_string_parameter()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            SUT.Set(new NeedsArgs("supplied"));

            ShouldFailToResolve<ArgumentException>(() => SUT.Get<NeedsArgs>())
                .Message.Should().ContainEquivalentOf("System.SByte*");
        }

        protected void AssignSUT<TSubject>() where TSubject : class
        {
            SUT = new ContainerFor<TSubject>(_mockingContainer);
        }

        protected TDependency GetFromSUT<TDependency>() where TDependency : class
        {
            return SUT.Get<TDependency>();
        }

        protected void ShouldBeTheMockFor(object actual, Type type)
        {
            actual.Should().NotBeNull();
            actual.Should().BeSameAs(_recorder.TheMockCreatedFor(type));
        }

        protected static TException ShouldFailToResolve<TException>(Action resolve) where TException : Exception
        {
            var exception = resolve.Should().Throw<InterfaceResolutionException>().Which;
            return exception.InnerException.Should().BeOfType<TException>().Which;
        }

        private TSubject SystemUnderTestOf<TSubject>() where TSubject : class
        {
            return ((ContainerFor<TSubject>)SUT).SystemUnderTest;
        }
    }

    [InheritsTests]
    public class DryNSubstituteContainerForUnsuppliedDependencyTests
        : DryMockingContainerForUnsuppliedDependencyTestsFor<NSubstituteMockFactory>
    {
        [Test]
        public void Get_should_fail_in_NSubstitute_for_an_abstract_class_needing_a_constructor_argument()
        {
            AssignSUT<SubjectWithClassDependency>();

            ShouldFailToResolve<TargetInvocationException>(() => GetFromSUT<AbstractDependencyWithConstructorArgument>())
                .InnerException.Should().BeOfType<ArgumentException>();
        }

        // Right behaviour: a clear error naming the unsupplied string parameter.
        [Test]
        public void Get_should_fail_in_NSubstitute_for_a_class_needing_an_unsupplied_string()
        {
            AssignSUT<SubjectWithClassDependency>();

            ShouldFailToResolve<TargetInvocationException>(() => GetFromSUT<NeedsArgs>())
                .InnerException.Should().BeOfType<ArgumentException>();
        }
    }

    [InheritsTests]
    public class DryMoqContainerForUnsuppliedDependencyTests
        : DryMockingContainerForUnsuppliedDependencyTestsFor<MoqMockFactory>
    {
        [Test]
        public void Get_should_fail_in_Moq_for_an_abstract_class_needing_a_constructor_argument()
        {
            AssignSUT<SubjectWithClassDependency>();

            ShouldFailToResolve<TargetInvocationException>(() => GetFromSUT<AbstractDependencyWithConstructorArgument>())
                .InnerException.Should().BeOfType<ArgumentException>();
        }

        // Right behaviour: a clear error naming the unsupplied string parameter.
        [Test]
        public void Get_should_fail_in_Moq_for_a_class_needing_an_unsupplied_string()
        {
            AssignSUT<SubjectWithClassDependency>();

            ShouldFailToResolve<TargetInvocationException>(() => GetFromSUT<NeedsArgs>())
                .InnerException.Should().BeOfType<ArgumentException>();
        }
    }

    [InheritsTests]
    public class DryFakeItEasyContainerForUnsuppliedDependencyTests
        : DryMockingContainerForUnsuppliedDependencyTestsFor<FakeItEasyMockFactory>
    {
        [Test]
        public void Get_should_return_a_FakeItEasy_fake_for_an_abstract_class_needing_a_constructor_argument()
        {
            AssignSUT<SubjectWithClassDependency>();

            var fake = GetFromSUT<AbstractDependencyWithConstructorArgument>();

            ShouldBeTheMockFor(fake, typeof(AbstractDependencyWithConstructorArgument));
        }

        // Right behaviour: a clear error naming the unsupplied string parameter.
        [Test]
        public void Get_should_return_a_FakeItEasy_fake_for_a_class_needing_an_unsupplied_string()
        {
            AssignSUT<SubjectWithClassDependency>();

            var fake = GetFromSUT<NeedsArgs>();

            ShouldBeTheMockFor(fake, typeof(NeedsArgs));
        }
    }

    public abstract class DryMockingContainerForConfiguredRegistrationTestsFor<T>
        where T : IMockFactory, new()
    {
        private IContainer _mockingContainer;
        private IContainer SUT;

        [Before(Test)]
        public void SetUp()
        {
            var bootstrapper = new ConfiguredContainerBootstrapper { MockFactory = new T() };
            _mockingContainer = bootstrapper.BuildContainer().Get<IContainer>();
        }

        [Test]
        public void Get_should_return_the_registered_implementation_of_an_interface_instead_of_a_mock()
        {
            SUT = new ContainerFor<SubjectWithInterfaceDependency>(_mockingContainer);

            SUT.Get<IFoo>().Should().BeOfType<ConfiguredFoo>();
        }

        [Test]
        public void Get_should_return_the_registered_implementation_of_a_class_instead_of_a_mock()
        {
            SUT = new ContainerFor<SubjectWithInterfaceDependency>(_mockingContainer);

            _ = SUT.Get<IFoo>();

            SUT.Get<MockableDependency>().Should().BeOfType<ConfiguredMockableDependency>();
        }

        [Test]
        public void SystemUnderTest_should_be_given_the_registered_implementation_of_an_interface()
        {
            SUT = new ContainerFor<SubjectWithInterfaceDependency>(_mockingContainer);

            SystemUnderTestOf<SubjectWithInterfaceDependency>().Dependency.Should().BeOfType<ConfiguredFoo>();
        }

        [Test]
        public void SystemUnderTest_should_be_given_the_registered_implementation_of_a_class()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            SystemUnderTestOf<SubjectWithClassDependency>().Dependency.Should().BeOfType<ConfiguredMockableDependency>();
        }

        private TSubject SystemUnderTestOf<TSubject>() where TSubject : class
        {
            return ((ContainerFor<TSubject>)SUT).SystemUnderTest;
        }
    }

    [InheritsTests]
    public class DryNSubstituteContainerForConfiguredRegistrationTests
        : DryMockingContainerForConfiguredRegistrationTestsFor<NSubstituteMockFactory>
    { }

    [InheritsTests]
    public class DryMoqContainerForConfiguredRegistrationTests
        : DryMockingContainerForConfiguredRegistrationTestsFor<MoqMockFactory>
    { }

    [InheritsTests]
    public class DryFakeItEasyContainerForConfiguredRegistrationTests
        : DryMockingContainerForConfiguredRegistrationTestsFor<FakeItEasyMockFactory>
    { }
}
