using System;
using System.IO;
using NSubstitute;
using AwesomeAssertions;
using Specify.Mocks;

namespace Specify.Tests.Mocks
{
    public abstract class MockFactoryTestsFor<T> where T : IMockFactory, new()
    {
        protected abstract string AssemblyName { get; }

        protected abstract IMockFactory CreateSut(IFileSystem fileSystem);

        private IMockFactory SUT;

        [Test]
        public void should_not_throw_FileNotFoundException_if_Mock_assembly_not_referenced()
        {
            var fileSystem = Substitute.For<IFileSystem>();
            fileSystem.Load(Arg.Any<string>()).Returns(x => { throw new FileNotFoundException(); });
            Action create = () => SUT = CreateSut(fileSystem);
            create.Should().NotThrow();
        }

        [Test]
        public void MockProviderName_should_return_name_of_mocking_framework()
        {
            SUT = CreateSut(Substitute.For<IFileSystem>());
            SUT.MockProviderName.Should().Be(AssemblyName);
        }
    }
}
