using System;
using System.Reflection;

namespace Specify.Mocks
{
    /// <summary>
    /// An auto mocking container with NSubstitute, Moq or FakeItEasy.
    /// </summary>
    /// <typeparam name="TSut">The type of the t sut.</typeparam>
    public class AutoMockerFor<TSut> : ContainerFor<TSut>
        where TSut : class
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutoMockerFor{TSut}"/> class.
        /// </summary>
        /// <param name="testAssembly">The assembly that contains the test, whose configuration is used.</param>
        public AutoMockerFor(Assembly testAssembly)
            : base(CreateContainer(testAssembly)) { }

        private static IContainer CreateContainer(Assembly testAssembly)
        {
            if (testAssembly == null)
            {
                throw new ArgumentNullException(nameof(testAssembly));
            }

            return Host.Start(testAssembly).Configuration.ApplicationContainer.Get<IContainer>();
        }
    }
}