using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DryIoc;
using NUnit.Framework;
using Shouldly;
using Specify.Configuration;
using Specify.Containers;
using Specify.Exceptions;
using Specify.Mocks;
using Specify.Tests.Logging;
using Specify.Tests.Stubs;
using TestStack.BDDfy.Configuration;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    /// <summary>
    /// What a test's container does with a dependency nobody supplied, asked through <see cref="ContainerFor{TSut}"/>.
    /// </summary>
    [TestFixture]
    public abstract class DryMockingContainerForUnsuppliedDependencyTests<TMockFactory>
        where TMockFactory : IMockFactory
    {
        /// <summary>
        /// Whether the mocking library can make a fake of a class whose constructor needs arguments.
        /// </summary>
        protected abstract bool FakesClassesThatNeedConstructorArguments { get; }

        private static IMockFactory CreateMockFactory()
        {
            return typeof(TMockFactory).Create<IMockFactory>();
        }

        private static RecordingMockFactory CreateRecordingMockFactory()
        {
            return new RecordingMockFactory(CreateMockFactory());
        }

        private static DryContainer CreateApplicationContainer(IMockFactory mockFactory = null)
        {
            return new DryContainer(new DryContainerFactory().Create(mockFactory ?? CreateMockFactory()));
        }

        private static ContainerFor<T> CreateSut<T>(IMockFactory mockFactory = null) where T : class
        {
            var container = CreateApplicationContainer(mockFactory).Get<IContainer>();
            return new ContainerFor<T>(container);
        }

        private static ContainerFor<T> CreateSutFromConfiguredBootstrapper<T>() where T : class
        {
            var bootstrapper = new ConfiguredBootstrapper { MockFactory = CreateMockFactory() };
            InitializeLeavingGlobalStateAsItWas(bootstrapper);

            return new ContainerFor<T>(bootstrapper.ApplicationContainer.Get<IContainer>());
        }

        // BddfyConfigurationScope puts back BDDfy's lists and metadata scanner. Initialising also turns off two of
        // BDDfy's components and replaces Specify's logger factory, so those are put back here.
        private static void InitializeLeavingGlobalStateAsItWas(IBootstrapSpecify bootstrapper)
        {
            var htmlReport = Configurator.BatchProcessors.HtmlReport;
            var attributeScanner = Configurator.Scanners.ExecutableAttributeScanner;
            var htmlReportWasActive = IsActive(htmlReport);
            var attributeScannerWasActive = IsActive(attributeScanner);
            var loggerFactory = LoggingGateway.LoggerFactory;

            try
            {
                using (new BddfyConfigurationScope())
                {
                    bootstrapper.InitializeSpecify();
                }
            }
            finally
            {
                if (htmlReportWasActive) htmlReport.Enable(); else htmlReport.Disable();
                if (attributeScannerWasActive) attributeScanner.Enable(); else attributeScanner.Disable();
                LoggingGateway.LoggerFactory = loggerFactory;
            }
        }

        // BDDfy can turn a component on and off but has no public way to ask which it is.
        private static bool IsActive(object component)
        {
            var field = component.GetType().BaseType?.GetField("_active", BindingFlags.Instance | BindingFlags.NonPublic)
                        ?? throw new InvalidOperationException(
                            $"BDDfy's {component.GetType().Name} no longer has a field named _active.");
            return (bool)field.GetValue(component);
        }

        private static TException ShouldFailToResolve<TException>(Action resolve) where TException : Exception
        {
            var exception = Should.Throw<InterfaceResolutionException>(resolve);
            return exception.InnerException.ShouldBeOfType<TException>();
        }

        [Test]
        [Category("Guarantee")]
        public void An_interface_asked_for_before_the_subject_exists_is_the_object_the_subject_is_given()
        {
            var sut = CreateSut<SubjectWithInterfaceDependency>();

            var before = sut.Get<IFoo>();
            var subject = sut.SystemUnderTest;

            before.ShouldNotBeNull();
            subject.Dependency.ShouldBeSameAs(before);
        }

        [Test]
        [Category("Guarantee")]
        public void An_interface_asked_for_after_the_subject_exists_is_the_object_the_subject_was_given()
        {
            var sut = CreateSut<SubjectWithInterfaceDependency>();

            var subject = sut.SystemUnderTest;
            var after = sut.Get<IFoo>();

            after.ShouldNotBeNull();
            after.ShouldBeSameAs(subject.Dependency);
        }

        [Test]
        [Category("Guarantee")]
        public void An_abstract_class_asked_for_after_the_subject_exists_is_the_object_the_subject_was_given()
        {
            var sut = CreateSut<SubjectWithAbstractDependency>();

            var subject = sut.SystemUnderTest;
            var after = sut.Get<AbstractMockableDependency>();

            after.ShouldNotBeNull();
            after.ShouldBeSameAs(subject.Dependency);
        }

        [Test]
        [NonParallelizable]
        [Category("Guarantee")]
        public void A_registration_made_in_ConfigureContainer_wins_over_a_mock_for_a_type_asked_for_directly()
        {
            var sut = CreateSutFromConfiguredBootstrapper<SubjectWithInterfaceDependency>();

            sut.Get<IFoo>().ShouldBeOfType<ConfiguredFoo>();
            sut.Get<MockableDependency>().ShouldBeOfType<ConfiguredDependency>();
        }

        [Test]
        [NonParallelizable]
        [Category("Guarantee")]
        public void A_registration_made_in_ConfigureContainer_wins_over_a_mock_for_a_constructor_parameter()
        {
            var interfaceSut = CreateSutFromConfiguredBootstrapper<SubjectWithInterfaceDependency>();
            var classSut = CreateSutFromConfiguredBootstrapper<SubjectWithClassDependency>();

            interfaceSut.SystemUnderTest.Dependency.ShouldBeOfType<ConfiguredFoo>();
            classSut.SystemUnderTest.Dependency.ShouldBeOfType<ConfiguredDependency>();
        }

        [Test]
        [Category("Observed")]
        public void Get_for_a_sealed_class_returns_a_new_object_each_time_and_not_the_one_inside_the_subject()
        {
            var sut = CreateSut<SubjectWithSealedDependency>();

            var first = sut.Get<SealedMockableDependency>();
            var subject = sut.SystemUnderTest;
            var second = sut.Get<SealedMockableDependency>();

            first.ShouldNotBeNull();
            second.ShouldNotBeNull();
            subject.Dependency.ShouldNotBeNull();
            second.ShouldNotBeSameAs(first);
            subject.Dependency.ShouldNotBeSameAs(first);
            subject.Dependency.ShouldNotBeSameAs(second);
        }

        [Test]
        [Category("Observed")]
        public void Get_for_a_Lazy_of_an_interface_nobody_supplied_throws()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            ShouldFailToResolve<ContainerException>(() => sut.Get<Lazy<IFoo>>());
        }

        [Test]
        [Category("Observed")]
        public void Get_for_a_Func_of_an_interface_nobody_supplied_throws()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            ShouldFailToResolve<ContainerException>(() => sut.Get<Func<IFoo>>());
        }

        [Test]
        [Category("Observed")]
        public void Get_for_a_Lazy_of_an_interface_resolves_once_the_interface_has_been_asked_for_or_registered(
            [Values] bool registeredByTheTest)
        {
            var sut = CreateSut<SubjectWithClassDependency>();
            var foo = SupplyFoo(sut, registeredByTheTest);
            foo.ShouldNotBeNull();

            var lazy = sut.Get<Lazy<IFoo>>();

            lazy.Value.ShouldBeSameAs(foo);
        }

        [Test]
        [Category("Observed")]
        public void Get_for_a_Func_of_an_interface_resolves_once_the_interface_has_been_asked_for_or_registered(
            [Values] bool registeredByTheTest)
        {
            var sut = CreateSut<SubjectWithClassDependency>();
            var foo = SupplyFoo(sut, registeredByTheTest);
            foo.ShouldNotBeNull();

            var factory = sut.Get<Func<IFoo>>();

            factory().ShouldBeSameAs(foo);
        }

        [Test]
        [Category("Observed")]
        public void A_Lazy_constructor_parameter_of_an_interface_nobody_supplied_stops_the_subject_being_built()
        {
            var sut = CreateSut<SubjectWithLazyFoo>();

            ShouldFailToResolve<ContainerException>(() => _ = sut.SystemUnderTest);
        }

        [Test]
        [Category("Observed")]
        public void A_Func_constructor_parameter_of_an_interface_nobody_supplied_stops_the_subject_being_built()
        {
            var sut = CreateSut<SubjectWithFooFactory>();

            ShouldFailToResolve<ContainerException>(() => _ = sut.SystemUnderTest);
        }

        [Test]
        [Category("Observed")]
        public void A_Lazy_constructor_parameter_resolves_once_the_interface_has_been_asked_for_or_registered(
            [Values] bool registeredByTheTest)
        {
            var sut = CreateSut<SubjectWithLazyFoo>();
            var foo = SupplyFoo(sut, registeredByTheTest);
            foo.ShouldNotBeNull();

            var subject = sut.SystemUnderTest;

            subject.Foo.Value.ShouldBeSameAs(foo);
        }

        [Test]
        [Category("Observed")]
        public void A_Func_constructor_parameter_resolves_once_the_interface_has_been_asked_for_or_registered(
            [Values] bool registeredByTheTest)
        {
            var sut = CreateSut<SubjectWithFooFactory>();
            var foo = SupplyFoo(sut, registeredByTheTest);
            foo.ShouldNotBeNull();

            var subject = sut.SystemUnderTest;

            subject.FooFactory().ShouldBeSameAs(foo);
        }

        [Test]
        [Category("Observed")]
        public void Get_for_an_IEnumerable_by_type_argument_throws_an_invalid_cast()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            ShouldFailToResolve<InvalidCastException>(() => sut.Get<IEnumerable<IFoo>>());
        }

        [Test]
        [Category("Observed")]
        public void Get_by_type_for_an_IEnumerable_of_an_interface_nobody_supplied_returns_an_empty_sequence()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var result = sut.Get(typeof(IEnumerable<IFoo>));

            result.ShouldBeAssignableTo<IEnumerable<object>>().ShouldBeEmpty();
        }

        [Test]
        [Category("Observed")]
        public void Get_by_type_for_an_IEnumerable_returns_a_sequence_whose_single_element_is_an_array_of_the_mock()
        {
            var mockFactory = CreateRecordingMockFactory();
            var sut = CreateSut<SubjectWithClassDependency>(mockFactory);
            var foo = sut.Get<IFoo>();
            foo.ShouldNotBeNull();
            foo.ShouldBeSameAs(mockFactory.TheMockCreatedFor(typeof(IFoo)));

            var result = sut.Get(typeof(IEnumerable<IFoo>));

            var element = result.ShouldBeAssignableTo<IEnumerable<object>>().ShouldHaveSingleItem();
            element.ShouldBeOfType<IFoo[]>().ShouldHaveSingleItem().ShouldBeSameAs(foo);
        }

        [Test]
        [Category("Observed")]
        public void An_IEnumerable_constructor_parameter_with_nothing_registered_is_an_empty_sequence()
        {
            var sut = CreateSut<ConcreteObjectWithOneInterfaceCollectionConstructor>();

            var subject = sut.SystemUnderTest;

            subject.Collection.ShouldBeEmpty();
        }

        [Test]
        [Category("Observed")]
        public void A_class_whose_greediest_constructor_needs_an_int_is_built_with_its_parameterless_constructor()
        {
            var sut = CreateSut<ClassWithIntAndParameterlessConstructors>();

            var subject = sut.SystemUnderTest;

            subject.BuiltWithParameterlessConstructor.ShouldBeTrue();
        }

        [Test]
        [Category("Observed")]
        public void A_smaller_constructor_needing_an_interface_nobody_supplied_is_not_used_when_the_greediest_cannot_be_satisfied()
        {
            var sut = CreateSut<SubjectWithUnsatisfiableGreediestConstructor>();

            ShouldFailToResolve<ContainerException>(() => _ = sut.SystemUnderTest);
        }

        [Test]
        [Category("Observed")]
        public void Get_without_a_key_for_a_class_with_only_a_keyed_registration_returns_a_mock()
        {
            var mockFactory = CreateRecordingMockFactory();
            var sut = CreateSut<SubjectWithInterfaceDependency>(mockFactory);
            var keyed = new MockableDependency();
            sut.Set(keyed, "named");

            var unkeyed = sut.Get<MockableDependency>();

            unkeyed.ShouldNotBeNull();
            unkeyed.ShouldNotBeSameAs(keyed);
            unkeyed.ShouldBeSameAs(mockFactory.TheMockCreatedFor(typeof(MockableDependency)));
            sut.Get<MockableDependency>("named").ShouldBeSameAs(keyed);
        }

        [Test]
        [Category("Observed")]
        public void A_constructor_parameter_of_a_class_with_only_a_keyed_registration_is_given_a_mock()
        {
            var mockFactory = CreateRecordingMockFactory();
            var sut = CreateSut<SubjectWithClassDependency>(mockFactory);
            var keyed = new MockableDependency();
            sut.Set(keyed, "named");

            var subject = sut.SystemUnderTest;

            subject.Dependency.ShouldNotBeNull();
            subject.Dependency.ShouldNotBeSameAs(keyed);
            subject.Dependency.ShouldBeSameAs(mockFactory.TheMockCreatedFor(typeof(MockableDependency)));
        }

        [Test]
        [Category("Observed")]
        public void Get_without_a_key_for_a_sealed_class_with_only_a_keyed_registration_throws()
        {
            var sut = CreateSut<SubjectWithClassDependency>();
            sut.Set(new SealedMockableDependency(), "named");

            ShouldFailToResolve<ContainerException>(() => sut.Get<SealedMockableDependency>());
        }

        [Test]
        [Category("Observed")]
        public void A_keyed_Get_for_a_class_registers_unkeyed_mocks_for_its_interface_constructor_parameters()
        {
            var mockFactory = CreateRecordingMockFactory();
            var sut = CreateSut<SubjectWithClassDependency>(mockFactory);
            var keyed = new ConcreteWithInterfaceDependency(new NamedFoo());
            sut.Set(keyed, "named");
            sut.GetMultiple<IFoo>().ShouldBeEmpty();

            sut.Get<ConcreteWithInterfaceDependency>("named").ShouldBeSameAs(keyed);

            var registered = sut.GetMultiple<IFoo>().ShouldHaveSingleItem();
            registered.ShouldNotBeNull();
            registered.ShouldBeSameAs(mockFactory.TheMockCreatedFor(typeof(IFoo)));
            sut.Get<IFoo>().ShouldBeSameAs(registered);
        }

        [Test]
        [Category("Observed")]
        public void A_static_class_asked_for_by_type_is_not_handed_to_the_mocking_library()
        {
            var mockFactory = CreateRecordingMockFactory();
            var sut = CreateSut<SubjectWithClassDependency>(mockFactory);

            ShouldFailToResolve<ContainerException>(() => sut.Get(typeof(StaticUtility)));
            sut.Get<IFoo>();

            mockFactory.RequestedTypes.ShouldBe(new[] { typeof(IFoo) });
        }

        [Test]
        [Category("Observed")]
        public void An_abstract_class_whose_only_constructor_takes_an_argument_is_faked_only_by_some_mocking_libraries()
        {
            var mockFactory = CreateRecordingMockFactory();
            var sut = CreateSut<SubjectWithClassDependency>(mockFactory);

            if (FakesClassesThatNeedConstructorArguments)
            {
                var fake = sut.Get<AbstractDependencyWithConstructorArgument>();

                fake.ShouldNotBeNull();
                fake.ShouldBeSameAs(mockFactory.TheMockCreatedFor(typeof(AbstractDependencyWithConstructorArgument)));
            }
            else
            {
                ShouldFailToResolve<TargetInvocationException>(() => sut.Get<AbstractDependencyWithConstructorArgument>())
                    .InnerException.ShouldBeOfType<ArgumentException>();
            }
        }

        [Test]
        [Category("Observed")]
        public void A_custom_delegate_parameter_makes_the_container_mock_object_so_a_Func_of_object_can_be_built()
        {
            var mockFactory = CreateRecordingMockFactory();
            var sut = CreateSut<SubjectWithFactoryAndCallback>(mockFactory);

            var subject = sut.SystemUnderTest;

            var produced = subject.Factory();
            produced.ShouldNotBeNull();
            produced.GetType().ShouldNotBe(typeof(object));
            produced.ShouldBeSameAs(mockFactory.TheMockCreatedFor(typeof(object)));
            produced.ShouldBeSameAs(sut.Get<object>());
            subject.Callback.ShouldBeNull();
        }

        [Test]
        [Category("Observed")]
        public void An_IEnumerable_of_object_beside_a_custom_delegate_parameter_is_given_the_mocked_object()
        {
            var mockFactory = CreateRecordingMockFactory();
            var sut = CreateSut<SubjectWithFactoryItemsAndCallback>(mockFactory);

            var subject = sut.SystemUnderTest;

            var item = subject.Items.ShouldHaveSingleItem();
            item.ShouldNotBeNull();
            item.GetType().ShouldNotBe(typeof(object));
            item.ShouldBeSameAs(mockFactory.TheMockCreatedFor(typeof(object)));
            item.ShouldBeSameAs(subject.Factory());
        }

        // Right behaviour: each test container disposes only its own objects.
        [Test]
        [Category("KnownDefect")]
        public void Disposing_one_test_container_disposes_an_instance_another_test_container_registered_and_resolved()
        {
            var application = CreateApplicationContainer();
            var first = application.Get<IContainer>();
            var second = application.Get<IContainer>();
            var instance = new DisposableDependency();
            second.Set(instance);
            second.Get<DisposableDependency>().ShouldBeSameAs(instance);
            instance.IsDisposed.ShouldBeFalse();

            first.Dispose();

            instance.IsDisposed.ShouldBeTrue();
        }

        // Right behaviour: each test container disposes only its own objects.
        [Test]
        [Category("KnownDefect")]
        public void Disposing_a_test_container_disposes_a_singleton_the_application_container_had_resolved()
        {
            var application = CreateApplicationContainer();
            application.Set<DisposableDependency>();
            var singleton = application.Get<DisposableDependency>();
            var testContainer = application.Get<IContainer>();
            singleton.IsDisposed.ShouldBeFalse();

            testContainer.Dispose();

            singleton.IsDisposed.ShouldBeTrue();
        }

        // Right behaviour: a clear error naming the unsupplied string parameter.
        [Test]
        [Category("KnownDefect")]
        public void Get_for_a_class_needing_an_unsupplied_string_fails_in_the_mocking_library_or_returns_a_fake()
        {
            var mockFactory = CreateRecordingMockFactory();
            var sut = CreateSut<SubjectWithClassDependency>(mockFactory);

            if (FakesClassesThatNeedConstructorArguments)
            {
                var fake = sut.Get<NeedsArgs>();

                fake.ShouldNotBeNull();
                fake.ShouldBeSameAs(mockFactory.TheMockCreatedFor(typeof(NeedsArgs)));
            }
            else
            {
                ShouldFailToResolve<TargetInvocationException>(() => sut.Get<NeedsArgs>())
                    .InnerException.ShouldBeOfType<ArgumentException>();
            }
        }

        // Right behaviour: a clear error naming the unsupplied string parameter.
        [Test]
        [Category("KnownDefect")]
        public void A_subject_needing_an_unsupplied_string_fails_while_the_constructors_of_string_are_scanned()
        {
            var sut = CreateSut<NeedsArgs>();

            ShouldFailToResolve<ArgumentException>(() => _ = sut.SystemUnderTest)
                .Message.ShouldContain("System.SByte*");
        }

        // Right behaviour: a registered instance is returned without its constructor being examined.
        [Test]
        [Category("KnownDefect")]
        public void Get_for_a_registered_instance_of_a_class_with_a_string_parameter_still_scans_it_and_fails()
        {
            var sut = CreateSut<SubjectWithClassDependency>();
            sut.Set(new NeedsArgs("supplied"));

            ShouldFailToResolve<ArgumentException>(() => sut.Get<NeedsArgs>())
                .Message.ShouldContain("System.SByte*");
        }

        private static IFoo SupplyFoo<TSut>(ContainerFor<TSut> sut, bool registeredByTheTest) where TSut : class
        {
            return registeredByTheTest
                ? sut.Set<IFoo>(new NamedFoo())
                : sut.Get<IFoo>();
        }

        private static class StaticUtility
        {
        }

        private class NamedFoo : IFoo
        {
            public string Bar => "named";
        }

        private class ConfiguredFoo : IFoo
        {
            public string Bar => "configured";
        }

        private class ConfiguredDependency : MockableDependency
        {
        }

        // Private, so that the configuration scanners never pick it up.
        private class ConfiguredBootstrapper : DefaultBootstrapper
        {
            public override void ConfigureContainer(Container container)
            {
                container.Register<IFoo, ConfiguredFoo>();
                container.Register<MockableDependency, ConfiguredDependency>();
            }
        }

        private class SubjectWithLazyFoo
        {
            public Lazy<IFoo> Foo { get; }

            public SubjectWithLazyFoo(Lazy<IFoo> foo)
            {
                Foo = foo;
            }
        }

        private class SubjectWithFooFactory
        {
            public Func<IFoo> FooFactory { get; }

            public SubjectWithFooFactory(Func<IFoo> fooFactory)
            {
                FooFactory = fooFactory;
            }
        }

        private class SubjectWithUnsatisfiableGreediestConstructor
        {
            public SubjectWithUnsatisfiableGreediestConstructor(IFoo foo)
            {
            }

            public SubjectWithUnsatisfiableGreediestConstructor(int first, int second)
            {
            }
        }

        private delegate void Callback();

        private class SubjectWithFactoryAndCallback
        {
            public Func<object> Factory { get; }
            public Callback Callback { get; }

            public SubjectWithFactoryAndCallback(Func<object> factory, Callback callback = null)
            {
                Factory = factory;
                Callback = callback;
            }
        }

        private class SubjectWithFactoryItemsAndCallback
        {
            public Func<object> Factory { get; }
            public IEnumerable<object> Items { get; }

            public SubjectWithFactoryItemsAndCallback(Func<object> factory, IEnumerable<object> items, Callback callback = null)
            {
                Factory = factory;
                Items = items.ToList();
            }
        }

        private class DisposableDependency : IDisposable
        {
            public bool IsDisposed { get; private set; }

            public void Dispose()
            {
                IsDisposed = true;
            }
        }
    }

    public class DryNSubstituteContainerForUnsuppliedDependencyTests
        : DryMockingContainerForUnsuppliedDependencyTests<NSubstituteMockFactory>
    {
        protected override bool FakesClassesThatNeedConstructorArguments => false;
    }

    public class DryMoqContainerForUnsuppliedDependencyTests
        : DryMockingContainerForUnsuppliedDependencyTests<MoqMockFactory>
    {
        protected override bool FakesClassesThatNeedConstructorArguments => false;
    }

    public class DryFakeItEasyContainerForUnsuppliedDependencyTests
        : DryMockingContainerForUnsuppliedDependencyTests<FakeItEasyMockFactory>
    {
        protected override bool FakesClassesThatNeedConstructorArguments => true;
    }
}
