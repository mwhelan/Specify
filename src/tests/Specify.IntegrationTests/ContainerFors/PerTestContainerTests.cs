using System;
using System.Collections.Generic;
using System.Linq;
using DryIoc;
using NUnit.Framework;
using Shouldly;
using Specify.Containers;
using Specify.Exceptions;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.ContainerFors
{
    [TestFixture(typeof(NullMockFactory))]
    [TestFixture(typeof(NSubstituteMockFactory))]
    [TestFixture(typeof(MoqMockFactory))]
    [TestFixture(typeof(FakeItEasyMockFactory))]
    public class PerTestContainerTests<TMockFactory>
        where TMockFactory : IMockFactory
    {
        private static bool Mocking => typeof(TMockFactory) != typeof(NullMockFactory);

        private static Container CreateApplicationContainer()
        {
            return new DryContainerFactory().Create(typeof(TMockFactory).Create<IMockFactory>());
        }

        private static ContainerFor<T> CreateSut<T>(Container application = null) where T : class
        {
            return new ContainerFor<T>((application ?? CreateApplicationContainer()).Resolve<IContainer>());
        }

        [Test]
        public void Disposing_a_test_container_leaves_what_the_application_container_built_alone()
        {
            var application = CreateApplicationContainer();
            // Without a mocking library the application container cannot build an unregistered class at all.
            var fromApplication = application.Resolve<DisposableDependency>(IfUnresolved.ReturnDefault);
            var first = CreateSut<SubjectWithDisposable>(application);
            var second = CreateSut<SubjectWithDisposable>(application);
            first.Set<IDisposableUser, DisposableUser>();
            second.Set<IDisposableUser, DisposableUser>();

            var firstObject = first.Get<IDisposableUser>().Dependency;
            var secondObject = second.Get<IDisposableUser>().Dependency;
            first.Dispose();
            second.Dispose();

            firstObject.ShouldNotBeSameAs(secondObject);
            firstObject.TimesDisposed.ShouldBe(1);
            secondObject.TimesDisposed.ShouldBe(1);
            if (fromApplication != null)
            {
                firstObject.ShouldNotBeSameAs(fromApplication);
                fromApplication.TimesDisposed.ShouldBe(0);
            }
        }

        [Test]
        public void Disposing_a_test_container_that_never_asked_for_a_class_does_not_dispose_the_application_object()
        {
            var application = CreateApplicationContainer();
            var fromApplication = application.Resolve<DisposableDependency>(IfUnresolved.ReturnDefault);

            CreateSut<SubjectWithDisposable>(application).Dispose();
            CreateSut<SubjectWithDisposable>(application).Dispose();

            (fromApplication?.TimesDisposed ?? 0).ShouldBe(0);
        }

        [Test]
        public void The_subject_and_Get_share_one_object_in_either_order()
        {
            var before = CreateSut<SubjectWithDisposable>();
            var direct = before.Get<DisposableDependency>();
            before.SystemUnderTest.Dependency.ShouldBeSameAs(direct);

            var after = CreateSut<SubjectWithDisposable>();
            var subject = after.SystemUnderTest;
            after.Get<DisposableDependency>().ShouldBeSameAs(subject.Dependency);
        }

        [Test]
        public void A_type_registered_for_an_interface_and_Get_share_one_object_in_either_order()
        {
            var before = CreateSut<SubjectWithDisposable>();
            before.Set<IDisposableUser, DisposableUser>();
            var direct = before.Get<DisposableDependency>();
            before.Get<IDisposableUser>().Dependency.ShouldBeSameAs(direct);

            var after = CreateSut<SubjectWithDisposable>();
            after.Set<IDisposableUser, DisposableUser>();
            var throughInterface = after.Get<IDisposableUser>().Dependency;
            after.Get<DisposableDependency>().ShouldBeSameAs(throughInterface);
        }

        [Test]
        public void A_Lazy_dependency_of_the_subject_and_Get_share_one_object_in_either_order()
        {
            var before = CreateSut<SubjectWithLazyDisposable>();
            var direct = before.Get<DisposableDependency>();
            before.SystemUnderTest.Dependency.Value.ShouldBeSameAs(direct);

            var after = CreateSut<SubjectWithLazyDisposable>();
            var throughLazy = after.SystemUnderTest.Dependency.Value;
            after.Get<DisposableDependency>().ShouldBeSameAs(throughLazy);
        }

        [Test]
        public void A_Func_dependency_of_the_subject_and_Get_share_one_object_in_either_order()
        {
            var before = CreateSut<SubjectWithFuncDisposable>();
            var direct = before.Get<DisposableDependency>();
            before.SystemUnderTest.Dependency().ShouldBeSameAs(direct);

            var after = CreateSut<SubjectWithFuncDisposable>();
            var throughFunc = after.SystemUnderTest.Dependency();
            after.Get<DisposableDependency>().ShouldBeSameAs(throughFunc);
        }

        [Test]
        public void A_requested_wrapper_and_Get_share_one_object_in_either_order()
        {
            var before = CreateSut<SubjectWithDisposable>();
            var direct = before.Get<DisposableDependency>();
            before.Get<Lazy<DisposableDependency>>().Value.ShouldBeSameAs(direct);
            before.Get<Func<DisposableDependency>>()().ShouldBeSameAs(direct);

            var lazyFirst = CreateSut<SubjectWithDisposable>();
            var throughLazy = lazyFirst.Get<Lazy<DisposableDependency>>().Value;
            lazyFirst.Get<DisposableDependency>().ShouldBeSameAs(throughLazy);

            var funcFirst = CreateSut<SubjectWithDisposable>();
            var throughFunc = funcFirst.Get<Func<DisposableDependency>>()();
            funcFirst.Get<DisposableDependency>().ShouldBeSameAs(throughFunc);
        }

        [Test]
        public void A_collection_of_interfaces_nobody_supplied_stays_empty()
        {
            var sut = CreateSut<SubjectWithCollections>();

            sut.CanResolve<SubjectWithCollections>().ShouldBeTrue();

            sut.SystemUnderTest.Foos.ShouldBeEmpty();
            sut.SystemUnderTest.MoreFoos.ShouldBeEmpty();
        }

        [Test]
        public void A_collection_dependency_holds_the_object_Get_returns()
        {
            var sut = CreateSut<SubjectWithCollections>();

            var subject = sut.SystemUnderTest;

            subject.Disposables.ShouldHaveSingleItem().ShouldBeSameAs(sut.Get<DisposableDependency>());
        }

        [Test]
        public void A_registered_class_with_a_longer_constructor_that_cannot_be_supplied_uses_one_that_can()
        {
            var sut = CreateSut<SubjectWithDisposable>();
            sut.Set<ClassWithGreedyConstructor>();

            sut.CanResolve<ClassWithGreedyConstructor>().ShouldBeTrue();
            sut.Get<ClassWithGreedyConstructor>().ShouldNotBeNull();
        }

        [Test]
        public void A_longer_constructor_that_cannot_be_supplied_gives_way_to_a_shorter_one_that_can()
        {
            var sut = CreateSut<SubjectWithPrimitivesOrInterface>();
            if (!Mocking)
            {
                sut.CanResolve<PrimitivesOrInterface>().ShouldBeFalse();
                sut.Set<IFoo>(new Foo1());
            }

            sut.CanResolve<PrimitivesOrInterface>().ShouldBeTrue();
            sut.CanResolve<SubjectWithPrimitivesOrInterface>().ShouldBeTrue();
            var subject = sut.SystemUnderTest;

            subject.Dependency.Foo.ShouldNotBeNull();
            subject.Dependency.Foo.ShouldBeSameAs(sut.Get<IFoo>());
        }

        [Test]
        public void A_registered_class_has_the_dependencies_of_the_constructor_that_can_be_supplied()
        {
            var sut = CreateSut<SubjectWithDisposable>();
            if (!Mocking)
            {
                sut.Set<IFoo>(new Foo1());
            }

            sut.Set<IPrimitivesOrInterface, PrimitivesOrInterface>();

            sut.CanResolve<IPrimitivesOrInterface>().ShouldBeTrue();
            sut.Get<IPrimitivesOrInterface>().Foo.ShouldBeSameAs(sut.Get<IFoo>());
        }

        [Test]
        public void The_constructor_with_the_most_parameters_that_can_be_supplied_is_used()
        {
            var sut = CreateSut<SubjectWithDisposable>();

            sut.CanResolve<InterfaceOrNothing>().ShouldBeTrue();
            var result = sut.Get<InterfaceOrNothing>();

            (result.Foo != null).ShouldBe(Mocking);
        }

        [Test]
        public void An_abstract_class_with_no_parameterless_constructor_cannot_be_supplied()
        {
            var sut = CreateSut<SubjectWithUnmockableDependency>();

            sut.CanResolve<NeedsAnArgumentToMock>().ShouldBeFalse();
            sut.CanResolve<SubjectWithUnmockableDependency>().ShouldBeFalse();

            Should.Throw<InterfaceResolutionException>(() => sut.Get<NeedsAnArgumentToMock>())
                .Message.ShouldContain(typeof(NeedsAnArgumentToMock).FullName);
            Should.Throw<InterfaceResolutionException>(() => { var _ = sut.SystemUnderTest; })
                .Message.ShouldContain(typeof(NeedsAnArgumentToMock).FullName);
        }

        [Test]
        public void A_class_that_could_use_an_unsuppliable_abstract_class_falls_back_to_another_constructor()
        {
            var sut = CreateSut<SubjectWithFallbackFromUnmockable>();

            sut.CanResolve<FallbackFromUnmockable>().ShouldBeTrue();

            sut.SystemUnderTest.Dependency.Value.ShouldBeNull();
            sut.Get<FallbackFromUnmockable>().ShouldBeSameAs(sut.SystemUnderTest.Dependency);
        }

        [Test]
        public void A_registered_type_runs_the_constructor_that_can_be_supplied_not_a_longer_one()
        {
            var sut = CreateSut<SubjectWithDisposable>();
            sut.Set<IConstructed, EmptyOrUnsuppliable>();

            sut.CanResolve<IConstructed>().ShouldBeTrue();

            sut.Get<IConstructed>().ConstructorRun.ShouldBe("()");
        }

        [Test]
        public void A_registered_type_reached_through_its_interface_and_Get_share_one_object_in_either_order()
        {
            var before = CreateSut<SubjectWithDisposable>();
            before.Set<IConstructed, ThreeConstructors>();
            var direct = before.Get<DisposableDependency>();
            var built = before.Get<IConstructed>();
            built.ConstructorRun.ShouldBe("(dependency)");
            built.Dependency.ShouldBeSameAs(direct);

            var after = CreateSut<SubjectWithDisposable>();
            after.Set<IConstructed, ThreeConstructors>();
            var throughInterface = after.Get<IConstructed>();
            throughInterface.ConstructorRun.ShouldBe("(dependency)");
            after.Get<DisposableDependency>().ShouldBeSameAs(throughInterface.Dependency);

            before.Dispose();
            after.Dispose();
            direct.TimesDisposed.ShouldBe(1);
            throughInterface.Dependency.TimesDisposed.ShouldBe(1);
        }

        [Test]
        public void A_type_registered_as_itself_runs_the_constructor_that_can_be_supplied()
        {
            var sut = CreateSut<SubjectWithDisposable>();
            sut.Set<ThreeConstructors>();

            var built = sut.Get<ThreeConstructors>();

            built.ConstructorRun.ShouldBe("(dependency)");
            built.Dependency.ShouldBeSameAs(sut.Get<DisposableDependency>());
        }

        [Test]
        public void Types_registered_together_each_run_the_constructor_that_can_be_supplied()
        {
            var sut = CreateSut<SubjectWithDisposable>();
            sut.SetMultiple<IConstructed>(new[] { typeof(ThreeConstructors), typeof(EmptyOrUnsuppliable) });
            var dependency = sut.Get<DisposableDependency>();

            var built = sut.GetMultiple<IConstructed>().ToList();

            built.Select(x => x.ConstructorRun).ShouldBe(new[] { "(dependency)", "()" });
            built[0].Dependency.ShouldBeSameAs(dependency);
        }

        [Test]
        public void A_registered_type_does_not_have_a_class_with_no_public_constructor_built_for_it()
        {
            var sut = CreateSut<SubjectWithDisposable>();
            sut.Set<IConstructed, OnlyUnsuppliable>();

            sut.CanResolve<IConstructed>().ShouldBeFalse();

            Should.Throw<InterfaceResolutionException>(() => sut.Get<IConstructed>())
                .Message.ShouldContain(typeof(NoPublicConstructor).FullName);
        }

        [Test]
        public void A_registered_type_with_no_public_constructor_is_not_built()
        {
            var sut = CreateSut<SubjectWithDisposable>();
            sut.Set<IConstructed, NoPublicConstructorImplementation>();

            sut.CanResolve<IConstructed>().ShouldBeFalse();

            Should.Throw<InterfaceResolutionException>(() => sut.Get<IConstructed>());
        }

        [Test]
        public void A_registered_type_is_given_the_default_of_an_optional_parameter_that_cannot_be_supplied()
        {
            var sut = CreateSut<SubjectWithDisposable>();
            sut.Set<IConstructed, OptionalName>();

            sut.CanResolve<IConstructed>().ShouldBeTrue();
            var built = sut.Get<IConstructed>();

            built.ConstructorRun.ShouldBe("(dependency, name = unnamed)");
            built.Dependency.ShouldBeSameAs(sut.Get<DisposableDependency>());
        }

        [Test]
        public void A_class_with_an_optional_parameter_that_cannot_be_supplied_is_built_once_with_its_default()
        {
            var sut = CreateSut<SubjectWithDisposable>();

            sut.CanResolve<OptionalName>().ShouldBeTrue();
            var built = sut.Get<OptionalName>();

            built.ConstructorRun.ShouldBe("(dependency, name = unnamed)");
            sut.Get<OptionalName>().ShouldBeSameAs(built);
            built.Dependency.ShouldBeSameAs(sut.Get<DisposableDependency>());
        }

        [Test]
        public void A_registered_type_is_given_null_for_an_optional_class_with_no_public_constructor()
        {
            var sut = CreateSut<SubjectWithDisposable>();
            sut.Set<INamed, OptionalUnsuppliableName>();

            sut.CanResolve<INamed>().ShouldBeTrue();

            sut.Get<INamed>().ShouldBeOfType<OptionalUnsuppliableName>().Value.ShouldBeNull();
        }

        [Test]
        public void A_class_is_given_null_for_an_optional_class_with_no_public_constructor()
        {
            var sut = CreateSut<SubjectWithDisposable>();

            sut.CanResolve<OptionalUnsuppliableName>().ShouldBeTrue();

            sut.Get<OptionalUnsuppliableName>().Value.ShouldBeNull();
        }

        [Test]
        public void A_registered_type_is_given_the_defaults_of_optional_value_types()
        {
            var sut = CreateSut<SubjectWithDisposable>();
            sut.Set<INamed, OptionalValuesName>();

            sut.CanResolve<INamed>().ShouldBeTrue();

            var built = sut.Get<INamed>().ShouldBeOfType<OptionalValuesName>();
            built.Amount.ShouldBe(1.5m);
            built.Id.ShouldBe(Guid.Empty);
        }

        [Test]
        public void A_registered_type_can_take_a_Func_that_has_arguments()
        {
            var sut = CreateSut<SubjectWithDisposable>();
            sut.Set<IConstructed, TakesAFactory>();
            if (!Mocking)
            {
                // With no mocking library a class nobody registered cannot be built from the arguments of a Func.
                sut.CanResolve<IConstructed>().ShouldBeFalse();
                sut.Set<Named>();
            }

            sut.CanResolve<IConstructed>().ShouldBeTrue();

            sut.Get<IConstructed>().ConstructorRun.ShouldBe("(factory: made by hand)");
        }

        [Test]
        public void A_registered_type_that_needs_the_arguments_of_a_Func_can_be_reached_through_one()
        {
            var sut = CreateSut<SubjectWithDisposable>();
            sut.Set<INamed, Named>();

            sut.CanResolve<Func<string, INamed>>().ShouldBeTrue();

            sut.Get<Func<string, INamed>>()("given").Name.ShouldBe("given");
        }

        [Test]
        public void A_disposable_registered_type_is_disposed_once_by_its_own_test_container()
        {
            var application = CreateApplicationContainer();
            var first = CreateSut<SubjectWithDisposable>(application);
            var second = CreateSut<SubjectWithDisposable>(application);

            var built = new List<DisposableRecord>();
            foreach (var sut in new[] { first, second })
            {
                sut.Set<DisposableRecord>();
                sut.Set<IDisposableUser, DisposableRegisteredUser>();
                sut.SetMultiple<IElement>(new[] { typeof(DisposableElement) });
            }

            var firstUser = (DisposableRegisteredUser)first.Get<IDisposableUser>();
            var firstElement = (DisposableElement)first.GetMultiple<IElement>().Single();
            var firstRecord = first.Get<DisposableRecord>();
            var secondUser = (DisposableRegisteredUser)second.Get<IDisposableUser>();
            var secondElement = (DisposableElement)second.GetMultiple<IElement>().Single();
            var secondRecord = second.Get<DisposableRecord>();

            second.Dispose();

            new[] { firstUser.TimesDisposed, firstElement.TimesDisposed, firstRecord.TimesDisposed }
                .ShouldBe(new[] { 0, 0, 0 });
            new[] { secondUser.TimesDisposed, secondElement.TimesDisposed, secondRecord.TimesDisposed }
                .ShouldBe(new[] { 1, 1, 1 });

            first.Dispose();

            new[] { firstUser.TimesDisposed, firstElement.TimesDisposed, firstRecord.TimesDisposed }
                .ShouldBe(new[] { 1, 1, 1 });
            new[] { secondUser.TimesDisposed, secondElement.TimesDisposed, secondRecord.TimesDisposed }
                .ShouldBe(new[] { 1, 1, 1 });
            firstUser.Dependency.TimesDisposed.ShouldBe(1);
            secondUser.Dependency.TimesDisposed.ShouldBe(1);
        }

        [Test]
        public void A_collection_of_registered_types_and_Get_share_one_object_in_either_order()
        {
            var before = CreateSut<SubjectWithElements>();
            before.Set<IElement, DisposableElement>();
            var direct = before.Get<DisposableDependency>();
            var element = (DisposableElement)before.SystemUnderTest.Elements.ShouldHaveSingleItem();
            element.Dependency.ShouldBeSameAs(direct);

            var after = CreateSut<SubjectWithElements>();
            after.Set<IElement, DisposableElement>();
            var throughCollection = after.SystemUnderTest.Elements.ShouldHaveSingleItem().Dependency;
            after.Get<DisposableDependency>().ShouldBeSameAs(throughCollection);

            before.Dispose();
            after.Dispose();
            element.TimesDisposed.ShouldBe(1);
            direct.TimesDisposed.ShouldBe(1);
            throughCollection.TimesDisposed.ShouldBe(1);
        }

        [Test]
        public void GetMultiple_of_registered_types_and_Get_share_one_object_in_either_order()
        {
            var before = CreateSut<SubjectWithDisposable>();
            before.SetMultiple<IElement>(new[] { typeof(DisposableElement), typeof(SecondElement) });
            var direct = before.Get<DisposableDependency>();
            before.GetMultiple<IElement>().Select(x => x.Dependency).ShouldBe(new[] { direct, direct });

            var after = CreateSut<SubjectWithDisposable>();
            after.SetMultiple<IElement>(new[] { typeof(DisposableElement), typeof(SecondElement) });
            var built = after.GetMultiple<IElement>().ToList();
            var dependency = after.Get<DisposableDependency>();
            built.Select(x => x.Dependency).ShouldBe(new[] { dependency, dependency });

            after.Dispose();
            dependency.TimesDisposed.ShouldBe(1);
            ((DisposableElement)built[0]).TimesDisposed.ShouldBe(1);
        }

        [Test]
        public void An_array_of_registered_types_holds_the_object_Get_returns()
        {
            var sut = CreateSut<SubjectWithElementArray>();
            sut.Set<IElement, DisposableElement>();

            var dependency = sut.SystemUnderTest.Elements.ShouldHaveSingleItem().Dependency;

            sut.Get<DisposableDependency>().ShouldBeSameAs(dependency);
        }

        [Test]
        public void A_collection_with_a_registered_type_that_cannot_be_built_cannot_be_supplied()
        {
            var sut = CreateSut<SubjectWithElements>();
            sut.Set<IElement, UnbuildableElement>();

            sut.CanResolve<SubjectWithElements>().ShouldBeFalse();

            Should.Throw<InterfaceResolutionException>(() => { var _ = sut.SystemUnderTest; });
        }

        [Test]
        public void A_registered_type_can_take_the_collection_it_belongs_to()
        {
            var sut = CreateSut<SubjectWithDisposable>();
            sut.SetMultiple<IElement>(new[] { typeof(DisposableElement), typeof(CompositeElement) });

            sut.CanResolve<CompositeElement>().ShouldBeTrue();
            var composite = sut.GetMultiple<IElement>().OfType<CompositeElement>().Single();

            composite.Others.ShouldHaveSingleItem().Dependency.ShouldBeSameAs(sut.Get<DisposableDependency>());
        }

        [Test]
        public void An_open_generic_type_is_built_by_the_same_rule_and_disposed_once()
        {
            var application = CreateApplicationContainer();
            var sut = CreateSut<SubjectWithDisposable>(application);
            var other = CreateSut<SubjectWithDisposable>(application);
            sut.SetMultiple(typeof(IGeneric<>), new[] { typeof(Generic<>) });

            sut.CanResolve<IGeneric<IFoo>>().ShouldBeTrue();
            var built = (Generic<IFoo>)sut.Get<IGeneric<IFoo>>();

            built.ConstructorRun.ShouldBe("(dependency)");
            built.Dependency.ShouldBeSameAs(sut.Get<DisposableDependency>());
            other.Dispose();
            built.TimesDisposed.ShouldBe(0);
            sut.Dispose();
            built.TimesDisposed.ShouldBe(1);
            built.Dependency.TimesDisposed.ShouldBe(1);
        }

        private static ContainerFor<T> CreateSutWithConstrainedGeneric<T>() where T : class
        {
            var sut = CreateSut<T>();
            sut.SetMultiple(typeof(IGeneric<>), new[] { typeof(ReferenceOnlyGeneric<>) });
            return sut;
        }

        [Test]
        public void GetMultiple_skips_an_open_generic_type_that_cannot_be_closed_over_the_type_argument()
        {
            var sut = CreateSutWithConstrainedGeneric<SubjectWithDisposable>();

            sut.GetMultiple<IGeneric<int>>().ShouldBeEmpty();
        }

        [Test]
        public void A_collection_dependency_skips_an_open_generic_type_that_cannot_be_closed()
        {
            var sut = CreateSutWithConstrainedGeneric<SubjectWithValueTypeGenerics>();

            sut.CanResolve<SubjectWithValueTypeGenerics>().ShouldBeTrue();

            sut.SystemUnderTest.Items.ShouldBeEmpty();
            sut.SystemUnderTest.MoreItems.ShouldBeEmpty();
        }

        [Test]
        public void An_open_generic_type_that_cannot_be_closed_does_not_make_CanResolve_throw()
        {
            var sut = CreateSutWithConstrainedGeneric<SubjectWithDisposable>();

            Should.NotThrow(() => sut.CanResolve<IGeneric<int>>());
            sut.CanResolve<IEnumerable<IGeneric<int>>>().ShouldBeTrue();
            sut.CanResolve<IGeneric<int>[]>().ShouldBeTrue();
            Should.Throw<InterfaceResolutionException>(() => sut.Get<IGeneric<int>>());
        }

        [Test]
        public void An_open_generic_type_that_can_be_closed_is_used_when_another_cannot()
        {
            var sut = CreateSut<SubjectWithDisposable>();
            sut.SetMultiple(typeof(IGeneric<>), new[] { typeof(ReferenceOnlyGeneric<>), typeof(Generic<>) });

            sut.GetMultiple<IGeneric<int>>().ShouldHaveSingleItem().ShouldBeOfType<Generic<int>>();
        }

        [Test]
        public void A_constrained_open_generic_type_is_built_by_the_same_rule_and_disposed_once()
        {
            var sut = CreateSutWithConstrainedGeneric<SubjectWithDisposable>();

            sut.CanResolve<IGeneric<string>>().ShouldBeTrue();
            var built = sut.Get<IGeneric<string>>().ShouldBeOfType<ReferenceOnlyGeneric<string>>();

            built.ConstructorRun.ShouldBe("(dependency)");
            built.Dependency.ShouldBeSameAs(sut.Get<DisposableDependency>());
            sut.GetMultiple<IGeneric<string>>().ShouldHaveSingleItem().ShouldBeSameAs(built);
            sut.Dispose();
            built.TimesDisposed.ShouldBe(1);
            built.Dependency.TimesDisposed.ShouldBe(1);
        }
    }

    public class DisposableDependency : IDisposable
    {
        public int TimesDisposed { get; private set; }

        public void Dispose() => TimesDisposed++;
    }

    public interface IDisposableUser
    {
        DisposableDependency Dependency { get; }
    }

    public class DisposableUser : IDisposableUser
    {
        public DisposableUser(DisposableDependency dependency) => Dependency = dependency;

        public DisposableDependency Dependency { get; }
    }

    public class SubjectWithDisposable
    {
        public SubjectWithDisposable(DisposableDependency dependency) => Dependency = dependency;

        public DisposableDependency Dependency { get; }
    }

    public class SubjectWithLazyDisposable
    {
        public SubjectWithLazyDisposable(Lazy<DisposableDependency> dependency) => Dependency = dependency;

        public Lazy<DisposableDependency> Dependency { get; }
    }

    public class SubjectWithFuncDisposable
    {
        public SubjectWithFuncDisposable(Func<DisposableDependency> dependency) => Dependency = dependency;

        public Func<DisposableDependency> Dependency { get; }
    }

    public class SubjectWithCollections
    {
        public SubjectWithCollections(IEnumerable<IFoo> foos, IFoo[] moreFoos,
            IEnumerable<DisposableDependency> disposables)
        {
            Foos = foos;
            MoreFoos = moreFoos;
            Disposables = disposables;
        }

        public IEnumerable<IFoo> Foos { get; }
        public IFoo[] MoreFoos { get; }
        public IEnumerable<DisposableDependency> Disposables { get; }
    }

    public class Foo1 : IFoo
    {
        public string Bar => "one";
    }

    public interface IPrimitivesOrInterface
    {
        IFoo Foo { get; }
    }

    public class PrimitivesOrInterface : IPrimitivesOrInterface
    {
        public PrimitivesOrInterface(string name, int count)
        {
        }

        public PrimitivesOrInterface(IFoo foo) => Foo = foo;

        public IFoo Foo { get; }
    }

    public class SubjectWithPrimitivesOrInterface
    {
        public SubjectWithPrimitivesOrInterface(PrimitivesOrInterface dependency) => Dependency = dependency;

        public PrimitivesOrInterface Dependency { get; }
    }

    public class InterfaceOrNothing
    {
        public InterfaceOrNothing()
        {
        }

        public InterfaceOrNothing(IFoo foo) => Foo = foo;

        public IFoo Foo { get; }
    }

    public abstract class NeedsAnArgumentToMock
    {
        protected NeedsAnArgumentToMock(int value)
        {
        }
    }

    public class SubjectWithUnmockableDependency
    {
        public SubjectWithUnmockableDependency(NeedsAnArgumentToMock dependency)
        {
        }
    }

    public class FallbackFromUnmockable
    {
        public FallbackFromUnmockable()
        {
        }

        public FallbackFromUnmockable(NeedsAnArgumentToMock value) => Value = value;

        public NeedsAnArgumentToMock Value { get; }
    }

    public class SubjectWithFallbackFromUnmockable
    {
        public SubjectWithFallbackFromUnmockable(FallbackFromUnmockable dependency) => Dependency = dependency;

        public FallbackFromUnmockable Dependency { get; }
    }

    public interface IConstructed
    {
        string ConstructorRun { get; }
        DisposableDependency Dependency { get; }
    }

    public class NoPublicConstructor
    {
        private NoPublicConstructor()
        {
        }
    }

    public class EmptyOrUnsuppliable : IConstructed
    {
        public EmptyOrUnsuppliable() => ConstructorRun = "()";

        public EmptyOrUnsuppliable(NoPublicConstructor unsuppliable, DisposableDependency dependency)
        {
            ConstructorRun = "(unsuppliable, dependency)";
            Dependency = dependency;
        }

        public string ConstructorRun { get; }
        public DisposableDependency Dependency { get; }
    }

    public class ThreeConstructors : IConstructed
    {
        public ThreeConstructors() => ConstructorRun = "()";

        public ThreeConstructors(DisposableDependency dependency)
        {
            ConstructorRun = "(dependency)";
            Dependency = dependency;
        }

        public ThreeConstructors(NoPublicConstructor unsuppliable, DisposableDependency dependency)
        {
            ConstructorRun = "(unsuppliable, dependency)";
            Dependency = dependency;
        }

        public string ConstructorRun { get; }
        public DisposableDependency Dependency { get; }
    }

    public class OnlyUnsuppliable : IConstructed
    {
        public OnlyUnsuppliable(NoPublicConstructor unsuppliable)
        {
        }

        public string ConstructorRun => "(unsuppliable)";
        public DisposableDependency Dependency => null;
    }

    public class NoPublicConstructorImplementation : IConstructed
    {
        private NoPublicConstructorImplementation()
        {
        }

        public string ConstructorRun => "private";
        public DisposableDependency Dependency => null;
    }

    public class OptionalName : IConstructed
    {
        public OptionalName(DisposableDependency dependency, string name = "unnamed")
        {
            ConstructorRun = $"(dependency, name = {name})";
            Dependency = dependency;
        }

        public string ConstructorRun { get; }
        public DisposableDependency Dependency { get; }
    }

    public interface INamed
    {
        string Name { get; }
    }

    public class Named : INamed
    {
        public Named(string name) => Name = name;

        public string Name { get; }
    }

    public class OptionalUnsuppliableName : INamed
    {
        public OptionalUnsuppliableName(NoPublicConstructor value = null) => Value = value;

        public NoPublicConstructor Value { get; }

        public string Name => "optional";
    }

    public class OptionalValuesName : INamed
    {
        public OptionalValuesName(decimal amount = 1.5m, Guid id = default)
        {
            Amount = amount;
            Id = id;
        }

        public decimal Amount { get; }

        public Guid Id { get; }

        public string Name => "optional";
    }

    public class TakesAFactory : IConstructed
    {
        public TakesAFactory(Func<string, Named> factory) =>
            ConstructorRun = $"(factory: {factory("made by hand").Name})";

        public string ConstructorRun { get; }
        public DisposableDependency Dependency => null;
    }

    public class DisposableRecord : IDisposable
    {
        public int TimesDisposed { get; private set; }

        public void Dispose() => TimesDisposed++;
    }

    public class DisposableRegisteredUser : DisposableRecord, IDisposableUser
    {
        public DisposableRegisteredUser(DisposableDependency dependency) => Dependency = dependency;

        public DisposableDependency Dependency { get; }
    }

    public interface IElement
    {
        DisposableDependency Dependency { get; }
    }

    public class DisposableElement : DisposableRecord, IElement
    {
        public DisposableElement(DisposableDependency dependency) => Dependency = dependency;

        public DisposableDependency Dependency { get; }
    }

    public class SecondElement : IElement
    {
        public SecondElement(DisposableDependency dependency) => Dependency = dependency;

        public DisposableDependency Dependency { get; }
    }

    public class UnbuildableElement : IElement
    {
        public UnbuildableElement(NoPublicConstructor unsuppliable)
        {
        }

        public DisposableDependency Dependency => null;
    }

    public class CompositeElement : IElement
    {
        public CompositeElement(IEnumerable<IElement> others) => Others = others.ToList();

        public IReadOnlyList<IElement> Others { get; }

        public DisposableDependency Dependency => null;
    }

    public class SubjectWithElements
    {
        public SubjectWithElements(IEnumerable<IElement> elements) => Elements = elements.ToList();

        public IReadOnlyList<IElement> Elements { get; }
    }

    public class SubjectWithElementArray
    {
        public SubjectWithElementArray(IElement[] elements) => Elements = elements;

        public IElement[] Elements { get; }
    }

    public interface IGeneric<T>
    {
    }

    public class Generic<T> : DisposableRecord, IGeneric<T>
    {
        public Generic() => ConstructorRun = "()";

        public Generic(DisposableDependency dependency)
        {
            ConstructorRun = "(dependency)";
            Dependency = dependency;
        }

        public Generic(NoPublicConstructor unsuppliable, DisposableDependency dependency)
        {
            ConstructorRun = "(unsuppliable, dependency)";
            Dependency = dependency;
        }

        public string ConstructorRun { get; }
        public DisposableDependency Dependency { get; }
    }

    public class ReferenceOnlyGeneric<T> : Generic<T> where T : class
    {
        public ReferenceOnlyGeneric()
        {
        }

        public ReferenceOnlyGeneric(DisposableDependency dependency) : base(dependency)
        {
        }

        public ReferenceOnlyGeneric(NoPublicConstructor unsuppliable, DisposableDependency dependency)
            : base(unsuppliable, dependency)
        {
        }
    }

    public class SubjectWithValueTypeGenerics
    {
        public SubjectWithValueTypeGenerics(IEnumerable<IGeneric<int>> items, IGeneric<int>[] moreItems)
        {
            Items = items;
            MoreItems = moreItems;
        }

        public IEnumerable<IGeneric<int>> Items { get; }
        public IGeneric<int>[] MoreItems { get; }
    }
}
