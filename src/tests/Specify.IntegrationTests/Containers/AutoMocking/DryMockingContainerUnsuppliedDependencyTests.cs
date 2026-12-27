using System.Threading;
using DryIoc;
using NUnit.Framework;
using Shouldly;
using Specify.Containers;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Containers.AutoMocking
{
    /// <summary>
    /// What <see cref="DryMockingContainer"/> does with a dependency nobody supplied, when it is asked directly.
    /// </summary>
    [TestFixture]
    public abstract class DryMockingContainerUnsuppliedDependencyTests<TMockFactory>
        where TMockFactory : IMockFactory
    {
        private static IMockFactory CreateMockFactory()
        {
            return typeof(TMockFactory).Create<IMockFactory>();
        }

        private static DryContainer CreateApplicationContainer(IMockFactory mockFactory = null)
        {
            return new DryContainer(new DryContainerFactory().Create(mockFactory ?? CreateMockFactory()));
        }

        private static DryMockingContainer CreateSut(IMockFactory mockFactory = null)
        {
            return (DryMockingContainer)CreateApplicationContainer(mockFactory).Get<IContainer>();
        }

        [Test]
        [Category("Observed")]
        public void Get_for_an_unregistered_interface_returns_a_mock()
        {
            var mockFactory = new RecordingMockFactory(CreateMockFactory());
            var sut = CreateSut(mockFactory);

            var result = sut.Get<IFoo>();

            result.ShouldNotBeNull();
            result.ShouldBeSameAs(mockFactory.TheMockCreatedFor(typeof(IFoo)));
            sut.Get<IFoo>().ShouldBeSameAs(result);
        }

        [Test]
        [Category("Observed")]
        public void Get_for_an_unregistered_concrete_class_builds_the_real_class()
        {
            var sut = CreateSut();

            var result = sut.Get<MockableDependency>();

            result.GetType().ShouldBe(typeof(MockableDependency));
        }

        [Test]
        [Category("Observed")]
        public void Get_for_an_unregistered_abstract_class_throws()
        {
            var sut = CreateSut();

            Should.Throw<ContainerException>(() => sut.Get<AbstractMockableDependency>());
        }

        [Test]
        [Category("Observed")]
        public void Get_without_a_key_for_a_concrete_class_with_only_a_keyed_registration_throws()
        {
            var sut = CreateSut();
            sut.Set(new MockableDependency(), "named");

            Should.Throw<ContainerException>(() => sut.Get<MockableDependency>());
        }

        [Test]
        [Category("Observed")]
        public void CanResolve_creates_nothing()
        {
            var sut = CreateSut();
            var constructionsBefore = CountsConstructions.Constructions;

            sut.CanResolve<CountsConstructions>().ShouldBeTrue();
            sut.CanResolve<NeedsCountsConstructions>().ShouldBeTrue();
            sut.CanResolve<ConcreteWithInterfaceDependency>().ShouldBeTrue();

            CountsConstructions.Constructions.ShouldBe(constructionsBefore);
            sut.GetMultiple<IFoo>().ShouldBeEmpty();
        }

        [Test]
        [Category("Observed")]
        public void CanResolve_is_false_for_an_abstract_class_with_a_protected_constructor()
        {
            var sut = CreateSut();

            sut.CanResolve<AbstractMockableDependency>().ShouldBeFalse();
        }

        [Test]
        [Category("Observed")]
        public void CanResolve_is_true_for_a_class_with_a_private_parameterless_constructor_and_Get_builds_it()
        {
            var sut = CreateSut();

            sut.CanResolve<ConcreteObjectWithPrivateConstructor>().ShouldBeTrue();

            sut.Get<ConcreteObjectWithPrivateConstructor>().GetType().ShouldBe(typeof(ConcreteObjectWithPrivateConstructor));
        }

        [Test]
        [Category("Observed")]
        public void CanResolve_is_false_when_the_greediest_constructor_cannot_be_satisfied_although_Get_builds_the_class()
        {
            var sut = CreateSut();

            sut.CanResolve<ClassWithIntAndParameterlessConstructors>().ShouldBeFalse();

            sut.Get<ClassWithIntAndParameterlessConstructors>().BuiltWithParameterlessConstructor.ShouldBeTrue();
        }

        [Test]
        [Category("Observed")]
        public void Two_test_containers_from_one_application_container_do_not_see_each_others_mocks()
        {
            var mockFactory = new RecordingMockFactory(CreateMockFactory());
            var application = CreateApplicationContainer(mockFactory);
            var first = application.Get<IContainer>();
            var second = application.Get<IContainer>();

            var fromFirst = first.Get<IFoo>();
            var fromSecond = second.Get<IFoo>();
            var fromCreatedAfterwards = application.Get<IContainer>().Get<IFoo>();

            fromFirst.ShouldNotBeNull();
            fromSecond.ShouldNotBeNull();
            fromCreatedAfterwards.ShouldNotBeNull();
            fromSecond.ShouldNotBeSameAs(fromFirst);
            fromCreatedAfterwards.ShouldNotBeSameAs(fromFirst);
            fromCreatedAfterwards.ShouldNotBeSameAs(fromSecond);
            var mocks = mockFactory.MocksCreatedFor(typeof(IFoo));
            mocks.Count.ShouldBe(3);
            fromFirst.ShouldBeSameAs(mocks[0]);
            fromSecond.ShouldBeSameAs(mocks[1]);
            fromCreatedAfterwards.ShouldBeSameAs(mocks[2]);
        }

        private class CountsConstructions
        {
            private static int _constructions;

            public static int Constructions => _constructions;

            public CountsConstructions()
            {
                Interlocked.Increment(ref _constructions);
            }
        }

        private class NeedsCountsConstructions
        {
            public NeedsCountsConstructions(CountsConstructions dependency)
            {
            }
        }
    }

    public class DryNSubstituteMockingContainerUnsuppliedDependencyTests
        : DryMockingContainerUnsuppliedDependencyTests<NSubstituteMockFactory>
    { }

    public class DryMoqMockingContainerUnsuppliedDependencyTests
        : DryMockingContainerUnsuppliedDependencyTests<MoqMockFactory>
    { }

    public class DryFakeItEasyMockingContainerUnsuppliedDependencyTests
        : DryMockingContainerUnsuppliedDependencyTests<FakeItEasyMockFactory>
    { }
}
