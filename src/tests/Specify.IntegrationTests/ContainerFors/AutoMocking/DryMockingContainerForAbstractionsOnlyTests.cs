using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using DryIoc;
using AwesomeAssertions;
using NSubstitute;
using Specify.Configuration;
using Specify.Containers;
using Specify.Exceptions;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    [NotInParallel]
    public abstract class DryMockingContainerForAbstractionsOnlyTestsFor<T>
        where T : IMockFactory, new()
    {
        private MockFactoryRecorder _recorder;
        private IContainer _mockingContainer;
        private IContainer SUT;

        [Before(Test)]
        public void SetUp()
        {
            _recorder = new MockFactoryRecorder(new T());
            _mockingContainer = new DryContainerFactory()
                .Create(_recorder.MockFactory, MockingPolicy.AbstractionsOnly)
                .Resolve<IContainer>();
        }

        [Test]
        public void SystemUnderTest_should_be_given_a_real_object_for_a_concrete_class_dependency()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var dependency = SystemUnderTestOf<SubjectWithClassDependency>().Dependency;

            dependency.GetType().Should().Be(typeof(MockableDependency));
            _recorder.MockFactory.DidNotReceive().CreateMock(NSubstitute.Arg.Any<Type>());
        }

        [Test]
        public void Get_should_return_a_real_object_for_a_concrete_class_dependency()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var result = SUT.Get<MockableDependency>();

            result.GetType().Should().Be(typeof(MockableDependency));
            _recorder.MockFactory.DidNotReceive().CreateMock(NSubstitute.Arg.Any<Type>());
        }

        [Test]
        public void Get_should_not_return_the_concrete_class_object_SystemUnderTest_is_later_given()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            var before = SUT.Get<MockableDependency>();

            var dependency = SystemUnderTestOf<SubjectWithClassDependency>().Dependency;

            dependency.Should().NotBeSameAs(before);
        }

        [Test]
        public void Get_should_not_return_the_concrete_class_object_SystemUnderTest_was_given()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            var dependency = SystemUnderTestOf<SubjectWithClassDependency>().Dependency;

            var after = SUT.Get<MockableDependency>();

            after.Should().NotBeSameAs(dependency);
        }

        [Test]
        public void SystemUnderTest_should_be_given_the_concrete_class_object_registered_with_Set()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            var instance = new MockableDependency();
            SUT.Set(instance);

            var dependency = SystemUnderTestOf<SubjectWithClassDependency>().Dependency;

            dependency.Should().BeSameAs(instance);
            SUT.Get<MockableDependency>().Should().BeSameAs(instance);
        }

        [Test]
        public void Get_should_give_a_real_class_the_mock_of_its_interface_dependency()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            var result = SUT.Get<ConcreteWithInterfaceDependency>();

            result.GetType().Should().Be(typeof(ConcreteWithInterfaceDependency));
            ShouldBeTheMockFor(result.Dependency, typeof(IFoo));
        }

        [Test]
        public void SystemUnderTest_should_be_given_a_real_object_that_has_a_mock_of_its_interface_dependency()
        {
            SUT = new ContainerFor<SubjectWithNestedInterfaceDependency>(_mockingContainer);

            var dependency = SystemUnderTestOf<SubjectWithNestedInterfaceDependency>().Dependency;

            dependency.GetType().Should().Be(typeof(ConcreteWithInterfaceDependency));
            ShouldBeTheMockFor(dependency.Dependency, typeof(IFoo));
        }

        [Test]
        public void SystemUnderTest_should_be_given_a_real_sealed_object_that_has_a_mock_of_its_interface_dependency()
        {
            SUT = new ContainerFor<SubjectWithNestedSealedInterfaceDependency>(_mockingContainer);

            var dependency = SystemUnderTestOf<SubjectWithNestedSealedInterfaceDependency>().Dependency;

            dependency.GetType().Should().Be(typeof(SealedWithInterfaceDependency));
            ShouldBeTheMockFor(dependency.Dependency, typeof(IFoo));
        }

        [Test]
        public void SystemUnderTest_should_be_given_the_interface_already_asked_for()
        {
            SUT = new ContainerFor<SubjectWithInterfaceDependency>(_mockingContainer);
            var before = SUT.Get<IFoo>();

            var dependency = SystemUnderTestOf<SubjectWithInterfaceDependency>().Dependency;

            ShouldBeTheMockFor(before, typeof(IFoo));
            dependency.Should().BeSameAs(before);
        }

        [Test]
        public void Get_should_return_the_interface_SystemUnderTest_was_given()
        {
            SUT = new ContainerFor<SubjectWithInterfaceDependency>(_mockingContainer);
            var dependency = SystemUnderTestOf<SubjectWithInterfaceDependency>().Dependency;

            var after = SUT.Get<IFoo>();

            ShouldBeTheMockFor(after, typeof(IFoo));
            after.Should().BeSameAs(dependency);
        }

        [Test]
        public void Get_should_return_the_abstract_class_SystemUnderTest_was_given()
        {
            SUT = new ContainerFor<SubjectWithAbstractDependency>(_mockingContainer);
            var dependency = SystemUnderTestOf<SubjectWithAbstractDependency>().Dependency;

            var after = SUT.Get<AbstractMockableDependency>();

            ShouldBeTheMockFor(after, typeof(AbstractMockableDependency));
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
        public void Get_without_a_key_should_throw_for_a_class_with_only_a_keyed_registration()
        {
            SUT = new ContainerFor<SubjectWithInterfaceDependency>(_mockingContainer);
            SUT.Set(new MockableDependency(), "named");

            ShouldFailToResolve<ContainerException>(() => SUT.Get<MockableDependency>());
        }

        [Test]
        public void Get_with_a_key_should_return_the_registered_class()
        {
            SUT = new ContainerFor<SubjectWithInterfaceDependency>(_mockingContainer);
            var keyed = new MockableDependency();
            SUT.Set(keyed, "named");

            SUT.Get<MockableDependency>("named").Should().BeSameAs(keyed);
        }

        [Test]
        public void SystemUnderTest_should_throw_for_a_class_dependency_with_only_a_keyed_registration()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            SUT.Set(new MockableDependency(), "named");

            ShouldFailToResolve<ContainerException>(() => _ = SystemUnderTestOf<SubjectWithClassDependency>());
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

            _recorder.MockFactory.Received(1).CreateMock(NSubstitute.Arg.Any<Type>());
            _recorder.MockFactory.Received(1).CreateMock(typeof(IFoo));
        }

        [Test]
        public void SystemUnderTest_should_fail_for_a_Func_of_object_beside_a_custom_delegate()
        {
            SUT = new ContainerFor<SubjectWithFactoryAndCallback>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => _ = SystemUnderTestOf<SubjectWithFactoryAndCallback>());

            _recorder.MockFactory.DidNotReceive().CreateMock(NSubstitute.Arg.Any<Type>());
        }

        [Test]
        public void SystemUnderTest_should_fail_for_a_Func_and_an_IEnumerable_of_object_beside_a_custom_delegate()
        {
            SUT = new ContainerFor<SubjectWithFactoryItemsAndCallback>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => _ = SystemUnderTestOf<SubjectWithFactoryItemsAndCallback>());

            _recorder.MockFactory.DidNotReceive().CreateMock(NSubstitute.Arg.Any<Type>());
        }

        [Test]
        public void Get_should_throw_for_an_unsupplied_object()
        {
            SUT = new ContainerFor<SubjectWithFactoryAndCallback>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => SUT.Get<object>());
        }

        [Test]
        public void Get_should_return_the_object_the_Func_in_SystemUnderTest_produces_once_it_is_set()
        {
            SUT = new ContainerFor<SubjectWithFactoryAndCallback>(_mockingContainer);
            var supplied = SUT.Set(new object());

            var produced = SystemUnderTestOf<SubjectWithFactoryAndCallback>().Factory();

            produced.Should().BeSameAs(supplied);
            SUT.Get<object>().Should().BeSameAs(supplied);
        }

        [Test]
        public void SystemUnderTest_should_be_given_null_for_an_optional_custom_delegate()
        {
            SUT = new ContainerFor<SubjectWithFactoryAndCallback>(_mockingContainer);
            SUT.Set(new object());

            SystemUnderTestOf<SubjectWithFactoryAndCallback>().Callback.Should().BeNull();
        }

        [Test]
        public void SystemUnderTest_should_be_given_one_set_object_by_both_its_IEnumerable_and_its_Func()
        {
            SUT = new ContainerFor<SubjectWithFactoryItemsAndCallback>(_mockingContainer);
            var supplied = SUT.Set(new object());

            var item = SystemUnderTestOf<SubjectWithFactoryItemsAndCallback>().Items.Should().ContainSingle().Which;

            item.Should().BeSameAs(supplied);
            SystemUnderTestOf<SubjectWithFactoryItemsAndCallback>().Factory().Should().BeSameAs(supplied);
        }

        // Right behaviour: a clear error naming the unsupplied string parameter.
        [Test]
        public void SystemUnderTest_should_fail_for_an_unsupplied_string_parameter_without_mocking_an_Encoding()
        {
            SUT = new ContainerFor<NeedsArgs>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => _ = SystemUnderTestOf<NeedsArgs>())
                .Message.Should().Contain("Unable to resolve resolution root Specify.Tests.Stubs.NeedsArgs");
            SUT.GetMultiple<Encoding>().Should().BeEmpty();
            _recorder.MockFactory.DidNotReceive().CreateMock(NSubstitute.Arg.Any<Type>());
        }

        // Right behaviour: a clear error naming the unsupplied string parameter.
        [Test]
        public void Get_should_fail_in_DryIoc_for_a_class_needing_an_unsupplied_string()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => SUT.Get<NeedsArgs>());

            _recorder.MockFactory.DidNotReceive().CreateMock(NSubstitute.Arg.Any<Type>());
        }

        [Test]
        public void Get_should_return_a_registered_class_with_a_string_parameter()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);
            var instance = new NeedsArgs("supplied");
            SUT.Set(instance);

            SUT.Get<NeedsArgs>().Should().BeSameAs(instance);
        }

        [Test]
        public void SystemUnderTest_should_be_given_the_default_of_an_optional_string_parameter()
        {
            SUT = new ContainerFor<SubjectWithOptionalStringDependency>(_mockingContainer);

            var dependency = SystemUnderTestOf<SubjectWithOptionalStringDependency>().Dependency;

            dependency.Should().Be("the default");
            _recorder.MockFactory.DidNotReceive().CreateMock(NSubstitute.Arg.Any<Type>());
        }

        // Right behaviour: asking for a string registers no mock of Encoding.
        [Test]
        public void Get_by_type_should_mock_an_Encoding_when_a_string_itself_is_asked_for()
        {
            SUT = new ContainerFor<SubjectWithClassDependency>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => SUT.Get(typeof(string)));

            _recorder.MockFactory.Received(1).CreateMock(NSubstitute.Arg.Any<Type>());
            _recorder.MockFactory.Received(1).CreateMock(typeof(Encoding));
        }

        [Test]
        public void SystemUnderTest_should_fail_for_two_classes_that_need_each_other()
        {
            SUT = new ContainerFor<FirstOfCircularPair>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => _ = SystemUnderTestOf<FirstOfCircularPair>());

            _recorder.MockFactory.DidNotReceive().CreateMock(NSubstitute.Arg.Any<Type>());
        }

        [Test]
        public void SystemUnderTest_should_fail_for_a_class_that_takes_itself()
        {
            SUT = new ContainerFor<SelfDependentClass>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => _ = SystemUnderTestOf<SelfDependentClass>());

            _recorder.MockFactory.DidNotReceive().CreateMock(NSubstitute.Arg.Any<Type>());
        }

        [Test]
        public void SystemUnderTest_should_not_have_the_interface_a_struct_parameter_needs_mocked()
        {
            SUT = new ContainerFor<SubjectWithStructDependency>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => _ = SystemUnderTestOf<SubjectWithStructDependency>());

            _recorder.MockFactory.DidNotReceive().CreateMock(NSubstitute.Arg.Any<Type>());
        }

        [Test]
        public void SystemUnderTest_should_not_have_a_by_ref_parameter_mocked()
        {
            SUT = new ContainerFor<SubjectWithByRefDependency>(_mockingContainer);

            ShouldFailToResolve<ContainerException>(() => _ = SystemUnderTestOf<SubjectWithByRefDependency>());

            _recorder.MockFactory.DidNotReceive().CreateMock(NSubstitute.Arg.Any<Type>());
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
    public class DryNSubstituteContainerForAbstractionsOnlyTests
        : DryMockingContainerForAbstractionsOnlyTestsFor<NSubstituteMockFactory>
    {
        [Test]
        public void Get_should_fail_in_NSubstitute_for_an_abstract_class_needing_a_constructor_argument()
        {
            AssignSUT<SubjectWithClassDependency>();

            ShouldFailToResolve<TargetInvocationException>(() => GetFromSUT<AbstractDependencyWithConstructorArgument>())
                .InnerException.Should().BeOfType<ArgumentException>();
        }
    }

    [InheritsTests]
    public class DryMoqContainerForAbstractionsOnlyTests
        : DryMockingContainerForAbstractionsOnlyTestsFor<MoqMockFactory>
    {
        [Test]
        public void Get_should_fail_in_Moq_for_an_abstract_class_needing_a_constructor_argument()
        {
            AssignSUT<SubjectWithClassDependency>();

            ShouldFailToResolve<TargetInvocationException>(() => GetFromSUT<AbstractDependencyWithConstructorArgument>())
                .InnerException.Should().BeOfType<ArgumentException>();
        }
    }

    [InheritsTests]
    public class DryFakeItEasyContainerForAbstractionsOnlyTests
        : DryMockingContainerForAbstractionsOnlyTestsFor<FakeItEasyMockFactory>
    {
        [Test]
        public void Get_should_return_a_FakeItEasy_fake_for_an_abstract_class_needing_a_constructor_argument()
        {
            AssignSUT<SubjectWithClassDependency>();

            var fake = GetFromSUT<AbstractDependencyWithConstructorArgument>();

            ShouldBeTheMockFor(fake, typeof(AbstractDependencyWithConstructorArgument));
        }
    }
}
