using System;
using System.Collections.Generic;
using System.Reflection;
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
    public abstract class DryMockingContainerForUnsuppliedDependencyTestsFor<T>
        where T : IMockFactory, new()
    {
        private RecordingMockFactory _mockFactory;
        private DryMockingContainer SUT;

        [SetUp]
        public void SetUp()
        {
            _mockFactory = new RecordingMockFactory(new T());
            SUT = (DryMockingContainer)new DryContainerFactory().Create(_mockFactory).Resolve<IContainer>();
        }

        [Test]
        public void SystemUnderTest_should_be_given_the_interface_already_asked_for()
        {
            var containerFor = WrapSUT<SubjectWithInterfaceDependency>();
            var before = containerFor.Get<IFoo>();

            var dependency = containerFor.SystemUnderTest.Dependency;

            before.ShouldNotBeNull();
            dependency.ShouldBeSameAs(before);
        }

        [Test]
        public void Get_should_return_the_interface_SystemUnderTest_was_given()
        {
            var containerFor = WrapSUT<SubjectWithInterfaceDependency>();
            var dependency = containerFor.SystemUnderTest.Dependency;

            var after = containerFor.Get<IFoo>();

            after.ShouldNotBeNull();
            after.ShouldBeSameAs(dependency);
        }

        [Test]
        public void Get_should_return_the_abstract_class_SystemUnderTest_was_given()
        {
            var containerFor = WrapSUT<SubjectWithAbstractDependency>();
            var dependency = containerFor.SystemUnderTest.Dependency;

            var after = containerFor.Get<AbstractMockableDependency>();

            after.ShouldNotBeNull();
            after.ShouldBeSameAs(dependency);
        }

        [Test]
        public void Get_should_return_a_new_sealed_class_object_each_time()
        {
            var containerFor = WrapSUT<SubjectWithSealedDependency>();
            var first = containerFor.Get<SealedMockableDependency>();
            _ = containerFor.SystemUnderTest;

            var second = containerFor.Get<SealedMockableDependency>();

            first.ShouldNotBeNull();
            second.ShouldNotBeNull();
            second.ShouldNotBeSameAs(first);
        }

        [Test]
        public void Get_should_not_return_the_sealed_class_object_SystemUnderTest_is_later_given()
        {
            var containerFor = WrapSUT<SubjectWithSealedDependency>();
            var before = containerFor.Get<SealedMockableDependency>();

            var dependency = containerFor.SystemUnderTest.Dependency;

            before.ShouldNotBeNull();
            dependency.ShouldNotBeNull();
            dependency.ShouldNotBeSameAs(before);
        }

        [Test]
        public void Get_should_not_return_the_sealed_class_object_SystemUnderTest_was_given()
        {
            var containerFor = WrapSUT<SubjectWithSealedDependency>();
            var dependency = containerFor.SystemUnderTest.Dependency;

            var after = containerFor.Get<SealedMockableDependency>();

            after.ShouldNotBeNull();
            dependency.ShouldNotBeNull();
            dependency.ShouldNotBeSameAs(after);
        }

        [Test]
        public void Get_should_throw_for_Lazy_of_an_unsupplied_interface()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();

            ShouldFailToResolve<ContainerException>(() => containerFor.Get<Lazy<IFoo>>());
        }

        [Test]
        public void Get_should_throw_for_Func_of_an_unsupplied_interface()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();

            ShouldFailToResolve<ContainerException>(() => containerFor.Get<Func<IFoo>>());
        }

        [Test]
        public void Get_should_resolve_Lazy_of_an_interface_already_asked_for()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();
            var foo = containerFor.Get<IFoo>();

            var lazy = containerFor.Get<Lazy<IFoo>>();

            foo.ShouldNotBeNull();
            lazy.Value.ShouldBeSameAs(foo);
        }

        [Test]
        public void Get_should_resolve_Lazy_of_a_registered_interface()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();
            var foo = containerFor.Set<IFoo>(new SuppliedFoo());

            var lazy = containerFor.Get<Lazy<IFoo>>();

            foo.ShouldNotBeNull();
            lazy.Value.ShouldBeSameAs(foo);
        }

        [Test]
        public void Get_should_resolve_Func_of_an_interface_already_asked_for()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();
            var foo = containerFor.Get<IFoo>();

            var factory = containerFor.Get<Func<IFoo>>();

            foo.ShouldNotBeNull();
            factory().ShouldBeSameAs(foo);
        }

        [Test]
        public void Get_should_resolve_Func_of_a_registered_interface()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();
            var foo = containerFor.Set<IFoo>(new SuppliedFoo());

            var factory = containerFor.Get<Func<IFoo>>();

            foo.ShouldNotBeNull();
            factory().ShouldBeSameAs(foo);
        }

        [Test]
        public void SystemUnderTest_should_throw_for_a_Lazy_parameter_of_an_unsupplied_interface()
        {
            var containerFor = WrapSUT<SubjectWithLazyInterfaceDependency>();

            ShouldFailToResolve<ContainerException>(() => _ = containerFor.SystemUnderTest);
        }

        [Test]
        public void SystemUnderTest_should_throw_for_a_Func_parameter_of_an_unsupplied_interface()
        {
            var containerFor = WrapSUT<SubjectWithInterfaceFactoryDependency>();

            ShouldFailToResolve<ContainerException>(() => _ = containerFor.SystemUnderTest);
        }

        [Test]
        public void SystemUnderTest_should_resolve_a_Lazy_parameter_of_an_interface_already_asked_for()
        {
            var containerFor = WrapSUT<SubjectWithLazyInterfaceDependency>();
            var foo = containerFor.Get<IFoo>();

            var dependency = containerFor.SystemUnderTest.Dependency;

            foo.ShouldNotBeNull();
            dependency.Value.ShouldBeSameAs(foo);
        }

        [Test]
        public void SystemUnderTest_should_resolve_a_Lazy_parameter_of_a_registered_interface()
        {
            var containerFor = WrapSUT<SubjectWithLazyInterfaceDependency>();
            var foo = containerFor.Set<IFoo>(new SuppliedFoo());

            var dependency = containerFor.SystemUnderTest.Dependency;

            foo.ShouldNotBeNull();
            dependency.Value.ShouldBeSameAs(foo);
        }

        [Test]
        public void SystemUnderTest_should_resolve_a_Func_parameter_of_an_interface_already_asked_for()
        {
            var containerFor = WrapSUT<SubjectWithInterfaceFactoryDependency>();
            var foo = containerFor.Get<IFoo>();

            var dependency = containerFor.SystemUnderTest.Dependency;

            foo.ShouldNotBeNull();
            dependency().ShouldBeSameAs(foo);
        }

        [Test]
        public void SystemUnderTest_should_resolve_a_Func_parameter_of_a_registered_interface()
        {
            var containerFor = WrapSUT<SubjectWithInterfaceFactoryDependency>();
            var foo = containerFor.Set<IFoo>(new SuppliedFoo());

            var dependency = containerFor.SystemUnderTest.Dependency;

            foo.ShouldNotBeNull();
            dependency().ShouldBeSameAs(foo);
        }

        [Test]
        public void Get_should_throw_an_invalid_cast_for_IEnumerable_as_a_type_argument()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();

            ShouldFailToResolve<InvalidCastException>(() => containerFor.Get<IEnumerable<IFoo>>());
        }

        [Test]
        public void Get_by_type_should_return_an_empty_IEnumerable_of_an_unsupplied_interface()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();

            var result = containerFor.Get(typeof(IEnumerable<IFoo>));

            result.ShouldBeAssignableTo<IEnumerable<object>>().ShouldBeEmpty();
        }

        [Test]
        public void Get_by_type_should_return_an_IEnumerable_holding_one_array_of_the_mock()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();
            var foo = containerFor.Get<IFoo>();

            var result = containerFor.Get(typeof(IEnumerable<IFoo>));

            ShouldBeTheMockFor(foo, typeof(IFoo));
            var element = result.ShouldBeAssignableTo<IEnumerable<object>>().ShouldHaveSingleItem();
            element.ShouldBeOfType<IFoo[]>().ShouldHaveSingleItem().ShouldBeSameAs(foo);
        }

        [Test]
        public void SystemUnderTest_should_be_given_an_empty_IEnumerable_when_nothing_is_registered()
        {
            var containerFor = WrapSUT<ConcreteObjectWithOneInterfaceCollectionConstructor>();

            containerFor.SystemUnderTest.Collection.ShouldBeEmpty();
        }

        [Test]
        public void SystemUnderTest_should_use_the_parameterless_constructor_when_the_greediest_needs_an_int()
        {
            var containerFor = WrapSUT<ClassWithIntAndParameterlessConstructors>();

            containerFor.SystemUnderTest.BuiltWithParameterlessConstructor.ShouldBeTrue();
        }

        [Test]
        public void SystemUnderTest_should_not_use_a_smaller_constructor_needing_an_unsupplied_interface()
        {
            var containerFor = WrapSUT<SubjectWithUnsatisfiableGreediestConstructor>();

            ShouldFailToResolve<ContainerException>(() => _ = containerFor.SystemUnderTest);
        }

        [Test]
        public void Get_without_a_key_should_return_a_mock_for_a_class_with_only_a_keyed_registration()
        {
            var containerFor = WrapSUT<SubjectWithInterfaceDependency>();
            var keyed = containerFor.Set(new MockableDependency(), "named");

            var unkeyed = containerFor.Get<MockableDependency>();

            unkeyed.ShouldNotBeSameAs(keyed);
            ShouldBeTheMockFor(unkeyed, typeof(MockableDependency));
        }

        [Test]
        public void Get_with_a_key_should_return_the_registered_class_after_Get_without_a_key()
        {
            var containerFor = WrapSUT<SubjectWithInterfaceDependency>();
            var keyed = containerFor.Set(new MockableDependency(), "named");

            _ = containerFor.Get<MockableDependency>();

            containerFor.Get<MockableDependency>("named").ShouldBeSameAs(keyed);
        }

        [Test]
        public void SystemUnderTest_should_be_given_a_mock_for_a_class_with_only_a_keyed_registration()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();
            var keyed = containerFor.Set(new MockableDependency(), "named");

            var dependency = containerFor.SystemUnderTest.Dependency;

            dependency.ShouldNotBeSameAs(keyed);
            ShouldBeTheMockFor(dependency, typeof(MockableDependency));
        }

        [Test]
        public void Get_without_a_key_should_throw_for_a_sealed_class_with_only_a_keyed_registration()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();
            containerFor.Set(new SealedMockableDependency(), "named");

            ShouldFailToResolve<ContainerException>(() => containerFor.Get<SealedMockableDependency>());
        }

        [Test]
        public void Get_with_a_key_should_return_the_registered_class_that_has_an_interface_parameter()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();
            var keyed = containerFor.Set(new ConcreteWithInterfaceDependency(new SuppliedFoo()), "named");

            containerFor.Get<ConcreteWithInterfaceDependency>("named").ShouldBeSameAs(keyed);
        }

        [Test]
        public void Get_with_a_key_should_register_an_unkeyed_mock_for_an_interface_parameter()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();
            containerFor.Set(new ConcreteWithInterfaceDependency(new SuppliedFoo()), "named");
            containerFor.GetMultiple<IFoo>().ShouldBeEmpty();

            _ = containerFor.Get<ConcreteWithInterfaceDependency>("named");

            var registered = containerFor.GetMultiple<IFoo>().ShouldHaveSingleItem();
            ShouldBeTheMockFor(registered, typeof(IFoo));
        }

        [Test]
        public void Get_should_return_the_mock_that_a_keyed_Get_registered()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();
            containerFor.Set(new ConcreteWithInterfaceDependency(new SuppliedFoo()), "named");
            _ = containerFor.Get<ConcreteWithInterfaceDependency>("named");

            var registered = containerFor.GetMultiple<IFoo>().ShouldHaveSingleItem();

            registered.ShouldNotBeNull();
            containerFor.Get<IFoo>().ShouldBeSameAs(registered);
        }

        [Test]
        public void Get_by_type_should_not_hand_a_static_class_to_the_mocking_library()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();

            ShouldFailToResolve<ContainerException>(() => containerFor.Get(typeof(StaticDependency)));
            containerFor.Get<IFoo>();

            _mockFactory.RequestedTypes.ShouldBe(new[] { typeof(IFoo) });
        }

        [Test]
        public void SystemUnderTest_should_be_given_a_Func_of_a_mocked_object_beside_a_custom_delegate()
        {
            var containerFor = WrapSUT<SubjectWithFactoryAndCallback>();

            var produced = containerFor.SystemUnderTest.Factory();

            ShouldBeTheMockFor(produced, typeof(object));
            produced.GetType().ShouldNotBe(typeof(object));
        }

        [Test]
        public void Get_should_return_the_object_the_Func_in_SystemUnderTest_produces()
        {
            var containerFor = WrapSUT<SubjectWithFactoryAndCallback>();
            var produced = containerFor.SystemUnderTest.Factory();

            var result = containerFor.Get<object>();

            produced.ShouldNotBeNull();
            result.ShouldBeSameAs(produced);
        }

        [Test]
        public void SystemUnderTest_should_be_given_null_for_an_optional_custom_delegate()
        {
            var containerFor = WrapSUT<SubjectWithFactoryAndCallback>();

            containerFor.SystemUnderTest.Callback.ShouldBeNull();
        }

        [Test]
        public void SystemUnderTest_should_be_given_the_mocked_object_in_an_IEnumerable_beside_a_custom_delegate()
        {
            var containerFor = WrapSUT<SubjectWithFactoryItemsAndCallback>();

            var item = containerFor.SystemUnderTest.Items.ShouldHaveSingleItem();

            ShouldBeTheMockFor(item, typeof(object));
            item.GetType().ShouldNotBe(typeof(object));
        }

        [Test]
        public void SystemUnderTest_should_be_given_one_object_by_both_its_IEnumerable_and_its_Func()
        {
            var containerFor = WrapSUT<SubjectWithFactoryItemsAndCallback>();

            var item = containerFor.SystemUnderTest.Items.ShouldHaveSingleItem();

            item.ShouldNotBeNull();
            item.ShouldBeSameAs(containerFor.SystemUnderTest.Factory());
        }

        // Right behaviour: a clear error naming the unsupplied string parameter.
        [Test]
        public void SystemUnderTest_should_fail_while_the_constructors_of_string_are_scanned()
        {
            var containerFor = WrapSUT<NeedsArgs>();

            ShouldFailToResolve<ArgumentException>(() => _ = containerFor.SystemUnderTest)
                .Message.ShouldContain("System.SByte*");
        }

        // Right behaviour: a registered instance is returned without its constructor being examined.
        [Test]
        public void Get_should_still_scan_and_fail_for_a_registered_class_with_a_string_parameter()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();
            containerFor.Set(new NeedsArgs("supplied"));

            ShouldFailToResolve<ArgumentException>(() => containerFor.Get<NeedsArgs>())
                .Message.ShouldContain("System.SByte*");
        }

        protected ContainerFor<TSubject> WrapSUT<TSubject>() where TSubject : class
        {
            return new ContainerFor<TSubject>(SUT);
        }

        protected void ShouldBeTheMockFor(object actual, Type type)
        {
            actual.ShouldNotBeNull();
            actual.ShouldBeSameAs(_mockFactory.TheMockCreatedFor(type));
        }

        protected static TException ShouldFailToResolve<TException>(Action resolve) where TException : Exception
        {
            var exception = Should.Throw<InterfaceResolutionException>(resolve);
            return exception.InnerException.ShouldBeOfType<TException>();
        }
    }

    [TestFixture]
    public class DryNSubstituteContainerForUnsuppliedDependencyTests
        : DryMockingContainerForUnsuppliedDependencyTestsFor<NSubstituteMockFactory>
    {
        [Test]
        public void Get_should_fail_in_NSubstitute_for_an_abstract_class_needing_a_constructor_argument()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();

            ShouldFailToResolve<TargetInvocationException>(() => containerFor.Get<AbstractDependencyWithConstructorArgument>())
                .InnerException.ShouldBeOfType<ArgumentException>();
        }

        // Right behaviour: a clear error naming the unsupplied string parameter.
        [Test]
        public void Get_should_fail_in_NSubstitute_for_a_class_needing_an_unsupplied_string()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();

            ShouldFailToResolve<TargetInvocationException>(() => containerFor.Get<NeedsArgs>())
                .InnerException.ShouldBeOfType<ArgumentException>();
        }
    }

    [TestFixture]
    public class DryMoqContainerForUnsuppliedDependencyTests
        : DryMockingContainerForUnsuppliedDependencyTestsFor<MoqMockFactory>
    {
        [Test]
        public void Get_should_fail_in_Moq_for_an_abstract_class_needing_a_constructor_argument()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();

            ShouldFailToResolve<TargetInvocationException>(() => containerFor.Get<AbstractDependencyWithConstructorArgument>())
                .InnerException.ShouldBeOfType<ArgumentException>();
        }

        // Right behaviour: a clear error naming the unsupplied string parameter.
        [Test]
        public void Get_should_fail_in_Moq_for_a_class_needing_an_unsupplied_string()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();

            ShouldFailToResolve<TargetInvocationException>(() => containerFor.Get<NeedsArgs>())
                .InnerException.ShouldBeOfType<ArgumentException>();
        }
    }

    [TestFixture]
    public class DryFakeItEasyContainerForUnsuppliedDependencyTests
        : DryMockingContainerForUnsuppliedDependencyTestsFor<FakeItEasyMockFactory>
    {
        [Test]
        public void Get_should_return_a_FakeItEasy_fake_for_an_abstract_class_needing_a_constructor_argument()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();

            var fake = containerFor.Get<AbstractDependencyWithConstructorArgument>();

            ShouldBeTheMockFor(fake, typeof(AbstractDependencyWithConstructorArgument));
        }

        // Right behaviour: a clear error naming the unsupplied string parameter.
        [Test]
        public void Get_should_return_a_FakeItEasy_fake_for_a_class_needing_an_unsupplied_string()
        {
            var containerFor = WrapSUT<SubjectWithClassDependency>();

            var fake = containerFor.Get<NeedsArgs>();

            ShouldBeTheMockFor(fake, typeof(NeedsArgs));
        }
    }

    [TestFixture]
    public abstract class DryMockingContainerForConfiguredRegistrationTestsFor<T>
        where T : IMockFactory, new()
    {
        private DryMockingContainer SUT;

        [SetUp]
        public void SetUp()
        {
            var bootstrapper = new ConfiguredContainerBootstrapper { MockFactory = new T() };
            SUT = (DryMockingContainer)bootstrapper.BuildContainer().Get<IContainer>();
        }

        [Test]
        public void Get_should_return_the_registered_implementation_of_an_interface_instead_of_a_mock()
        {
            var containerFor = new ContainerFor<SubjectWithInterfaceDependency>(SUT);

            containerFor.Get<IFoo>().ShouldBeOfType<ConfiguredFoo>();
        }

        [Test]
        public void Get_should_return_the_registered_implementation_of_a_class_instead_of_a_mock()
        {
            var containerFor = new ContainerFor<SubjectWithInterfaceDependency>(SUT);

            containerFor.Get<MockableDependency>().ShouldBeOfType<ConfiguredMockableDependency>();
        }

        [Test]
        public void SystemUnderTest_should_be_given_the_registered_implementation_of_an_interface()
        {
            var containerFor = new ContainerFor<SubjectWithInterfaceDependency>(SUT);

            containerFor.SystemUnderTest.Dependency.ShouldBeOfType<ConfiguredFoo>();
        }

        [Test]
        public void SystemUnderTest_should_be_given_the_registered_implementation_of_a_class()
        {
            var containerFor = new ContainerFor<SubjectWithClassDependency>(SUT);

            containerFor.SystemUnderTest.Dependency.ShouldBeOfType<ConfiguredMockableDependency>();
        }
    }

    [TestFixture]
    public class DryNSubstituteContainerForConfiguredRegistrationTests
        : DryMockingContainerForConfiguredRegistrationTestsFor<NSubstituteMockFactory>
    { }

    [TestFixture]
    public class DryMoqContainerForConfiguredRegistrationTests
        : DryMockingContainerForConfiguredRegistrationTestsFor<MoqMockFactory>
    { }

    [TestFixture]
    public class DryFakeItEasyContainerForConfiguredRegistrationTests
        : DryMockingContainerForConfiguredRegistrationTestsFor<FakeItEasyMockFactory>
    { }
}
