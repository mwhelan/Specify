using System;
using DryIoc;
using NUnit.Framework;
using Shouldly;
using Specify.Containers;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.ContainerFors.AutoMocking
{
    [TestFixture]
    public abstract class DryMockingContainerForDependencyTests<TMockFactory>
        where TMockFactory : IMockFactory
    {
        private static ContainerFor<T> CreateSut<T>() where T : class
        {
            var mockFactoryInstance = typeof(TMockFactory).Create<IMockFactory>();
            var container = new DryContainerFactory().Create(mockFactoryInstance);
            var mockingContainer = container.Resolve<IContainer>() as DryMockingContainer;
            return new ContainerFor<T>(mockingContainer);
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

            var before = sut.Get<MockableDependency>();
            var subject = sut.SystemUnderTest;
            var after = sut.Get<MockableDependency>();

            ReferenceEquals(subject.Dependency, after).ShouldBe(true);
            ReferenceEquals(before, after).ShouldBe(true);
        }

        [Test]
        public void Get_for_a_non_sealed_class_that_is_not_a_dependency_returns_a_mock()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var result = sut.Get<Foo>();

            result.GetType().ShouldNotBe(typeof(Foo));
            typeof(Foo).IsAssignableFrom(result.GetType()).ShouldBe(true);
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
        public void Get_by_type_for_a_non_sealed_class_returns_a_mock()
        {
            var sut = CreateSut<SubjectWithClassDependency>();

            var result = sut.Get(typeof(Foo));

            result.GetType().ShouldNotBe(typeof(Foo));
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
    }

    public class DryNSubstituteContainerForDependencyTests
        : DryMockingContainerForDependencyTests<NSubstituteMockFactory> { }

    public class DryMoqContainerForDependencyTests
        : DryMockingContainerForDependencyTests<MoqMockFactory> { }

    public class DryFakeItEasyContainerForDependencyTests
        : DryMockingContainerForDependencyTests<FakeItEasyMockFactory> { }
}
