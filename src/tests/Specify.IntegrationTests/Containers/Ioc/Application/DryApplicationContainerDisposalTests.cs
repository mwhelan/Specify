using AwesomeAssertions;
using Specify.Containers;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.Containers.Ioc.Application
{
    public class DryApplicationContainerDisposalTests
    {
        private DryContainer SUT;

        [Before(Test)]
        public void SetUp()
        {
            SUT = new DryContainer(new DryContainerFactory().Create(new NullMockFactory()));
        }

        [After(Test)]
        public void TearDown()
        {
            SUT.Dispose();
        }

        [Test]
        public void should_not_dispose_a_resolved_singleton_when_a_test_container_is_disposed()
        {
            SUT.Set<DisposableDependency>();
            var singleton = SUT.Get<DisposableDependency>();
            var testContainer = SUT.Get<IContainer>();

            testContainer.Dispose();

            singleton.IsDisposed.Should().BeFalse();
        }

        [Test]
        public void should_not_dispose_an_instance_set_on_a_test_container_when_a_sibling_is_disposed()
        {
            var first = SUT.Get<IContainer>();
            var second = SUT.Get<IContainer>();
            var instance = new DisposableDependency();
            second.Set(instance);
            second.Get<DisposableDependency>();

            first.Dispose();

            instance.IsDisposed.Should().BeFalse();
        }
    }
}
