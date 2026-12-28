using System;
using System.Threading.Tasks;
using NSubstitute;
using AwesomeAssertions;
using Specify.Tests.Stubs;

namespace Specify.Tests.SpecifyRootFolder
{
    public class CatchTests
    {
        [Test]
        public void Exception_should_return_the_same_exception_for_a_throwing_action()
        {
            Catch.Exception(() => throw new InvalidOperationException())
                .Should().BeOfType<InvalidOperationException>();
        }

        [Test]
        public void Exception_should_return_null_for_a_non_throwing_action()
        {
            Catch.Exception(() =>
            {
                var x = 1;
                x++;
            })
                .Should().BeNull();
        }

        [Test]
        public void Exception_should_fail_with_operation_and_return_the_same_exception_for_a_throwing_func()
        {
            var returnValue = 3;
            var behaviour = Substitute.For<IDependency1>();
            behaviour.Value.Returns(x => { throw new InvalidOperationException(); });

            var result = Catch.Exception<int>(() => returnValue = behaviour.Value);

            result.Should().BeOfType<InvalidOperationException>();
            returnValue.Should().Be(3);
        }

        [Test]
        public void Exception_should_succeed_with_operation_and_return_null_for_a_non_throwing_func()
        {
            var returnValue = 3;
            var behaviour = Substitute.For<IDependency1>();
            behaviour.Value.Returns(23);

            var result = Catch.Exception<int>(() => returnValue = behaviour.Value);

            result.Should().BeNull();
            returnValue.Should().Be(23);
        }

        [Test]
        public void Only_should_return_the_same_exception_for_a_matching_exception()
        {
            Catch.Only<InvalidOperationException>(() => { throw new InvalidOperationException(); })
                .Should().BeOfType<InvalidOperationException>();
        }

        [Test]
        public void Only_should_throw_a_non_matching_exception()
        {
            Action action = () => Catch.Only<InvalidOperationException>(() => { throw new ArgumentException(); });
            action.Should().Throw<ArgumentException>();
        }

        [Test]
        public void Only_should_return_null_for_a_non_throwing_action()
        {
            Catch.Only<InvalidOperationException>(() =>
            {
                var x = 1;
                x++;
            })
                .Should().BeNull();
        }

        [Test]
        public async Task ExceptionAsync_should_return_the_same_exception_for_a_throwing_action()
        {
            var exception = await Catch.ExceptionAsync(() => new AsyncStub().ThrowAsync());
            exception.Should().BeOfType<InvalidOperationException>();
        }

        [Test]
        public async Task ExceptionAsync_should_return_null_for_a_non_throwing_action()
        {
            var exception = await Catch.ExceptionAsync(() => new AsyncStub().NonThrowAsync());
            exception.Should().BeNull();
        }
    }
}
