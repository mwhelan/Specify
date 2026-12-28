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
        public void child_should_resolve_same_instance_as_parent()
        {
            SUT.Set<IDependency1>(new Dependency1());
            var childContainer = SUT.Get<IContainer>();
            SUT.Get<IDependency1>()
                .Should().BeSameAs(childContainer.Get<IDependency1>());
        }

        [Test]
        public void child_should_be_able_to_change_service_implementation_from_parent()
        {
            SUT.Set<IDependency1>(new Dependency1());
            var childContainer = SUT.Get<IContainer>();

            childContainer.Set<IDependency1>(new Dependency1());

            SUT.Get<IDependency1>()
                .Should().NotBeSameAs(childContainer.Get<IDependency1>());
        }

        [Test]
        public void changing_implementation_of_parent_singleton_in_child_should_not_change_parent_implementation()
        {
            var instance = new Dependency1();
            SUT.Set<IDependency1>(instance);
            var childContainer = SUT.Get<IContainer>();

            childContainer.Set<IDependency1>(new Dependency1());

            SUT.Get<IDependency1>().Should().BeSameAs(instance);
        }
    }
}
