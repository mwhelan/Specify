using System;
using System.Threading.Tasks;
using NSubstitute;
using AwesomeAssertions;
using Specify.Tests.Stubs;

namespace Specify.Tests.Root
{
    public class CatchSpecs
    {
        public class when_calling_Catch_Exception_with_an_action
        {
            [Test]
            public void throwing_action_should_return_same_exception()
            {
                Catch.Exception(() => throw new InvalidOperationException())
                    .Should().BeOfType<InvalidOperationException>();
            }

            [Test]
            public void non_throwing_action_should_return_null()
            {
                Catch.Exception(() =>
                {
                    var x = 1;
                    x++;
                })
                    .Should().BeNull();
            }
        }

        public class when_calling_Catch_Exception_with_a_func
        {
            private int _returnValue;
            private IDependency1 _behaviour;

            [Before(Test)]
            public void SetUp()
            {
                _returnValue = 3;
                _behaviour = Substitute.For<IDependency1>();
            }

            [Test]
            public void throwing_func_should_fail_with_operation_and_return_same_exception()
            {
                _behaviour.Value.Returns(x => { throw new InvalidOperationException(); });

                var result = Catch.Exception<int>(() => _returnValue = _behaviour.Value);

                result.Should().BeOfType<InvalidOperationException>();
                _returnValue.Should().Be(3);
            }

            [Test]
            public void non_throwing_func_should_succeed_with_operation_and_return_null()
            {
                _behaviour.Value.Returns(23);

                var result = Catch.Exception<int>(() => _returnValue = _behaviour.Value);

                result.Should().BeNull();
                _returnValue.Should().Be(23);
            }
        }

        public class when_calling_Catch_Only_with_an_action
        {
            [Test]
            public void throwing_matching_exception_should_return_same_exception()
            {
                Catch.Only<InvalidOperationException>(() => { throw new InvalidOperationException(); })
                    .Should().BeOfType<InvalidOperationException>();
            }

            [Test]
            public void throwing_non_matching_exception_should_throw_non_matching_exception()
            {
                Action action = () => Catch.Only<InvalidOperationException>(() => { throw new ArgumentException(); });
                action.Should().Throw<ArgumentException>();
            }

            [Test]
            public void non_throwing_action_should_return_null()
            {
                Catch.Only<InvalidOperationException>(() =>
                {
                    var x = 1;
                    x++;
                })
                    .Should().BeNull();
            }
        }

        public class when_calling_Catch_ExceptionAsync_with_an_async_action
        {
            [Test]
            public async Task throwing_action_should_return_same_exception()
            {
                var exception = await Catch.ExceptionAsync(() => new AsyncStub().ThrowAsync() );
                exception.Should().BeOfType<InvalidOperationException>();
            }

            [Test]
            public async Task non_throwing_action_should_return_null()
            {
                var exception = await Catch.ExceptionAsync(() => new AsyncStub().NonThrowAsync() );
                exception.Should().BeNull();
            }
        }

        private class AsyncStub
        {
            public async Task<int> ThrowAsync()
            {
                var x = await Task.FromResult(0);
                if (x < 1)
                {
                    throw new InvalidOperationException();
                }
                return x;
            }
            public async Task<int> NonThrowAsync()
            {
                var x = await Task.FromResult(0);
                return x;
            }
        }
    }
}
