using AwesomeAssertions;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Containers.Ioc.Application
{
    public abstract class ApplicationContainerTestsFor<T> where T : IContainer
    {
        private T SUT;

        protected abstract T CreateSut();

        [Before(Test)]
        public void SetUp()
        {
            SUT = CreateSut();
        }

        [Test]
        public void should_resolve_the_same_instance_in_child_as_in_parent()
        {
            SUT.Set<IDependency1>(new Dependency1());
            var childContainer = SUT.Get<IContainer>();
            SUT.Get<IDependency1>()
                .Should().BeSameAs(childContainer.Get<IDependency1>());
        }

        [Test]
        public void should_allow_child_to_change_service_implementation_from_parent()
        {
            SUT.Set<IDependency1>(new Dependency1());
            var childContainer = SUT.Get<IContainer>();

            childContainer.Set<IDependency1>(new Dependency1());

            SUT.Get<IDependency1>()
                .Should().NotBeSameAs(childContainer.Get<IDependency1>());
        }

        [Test]
        public void should_not_change_parent_implementation_when_child_changes_parent_singleton()
        {
            var instance = new Dependency1();
            SUT.Set<IDependency1>(instance);
            var childContainer = SUT.Get<IContainer>();

            childContainer.Set<IDependency1>(new Dependency1());

            SUT.Get<IDependency1>().Should().BeSameAs(instance);
        }
    }
}
