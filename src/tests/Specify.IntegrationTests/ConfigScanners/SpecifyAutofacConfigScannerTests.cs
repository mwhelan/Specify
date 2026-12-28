using System;
using NSubstitute;
using AwesomeAssertions;
using Specify.Autofac;
using Specify.Configuration;
using Specify.Configuration.Scanners;
using Specify.Mocks;
using Specify.Tests.Stubs;

namespace Specify.IntegrationTests.ConfigScanners
{
    public class SpecifyAutofacConfigScannerTests
    {
        private ConfigScanner SUT;

        [Test]
        public void should_return_SpecifyAutofacBootstrapper_if_no_implementations()
        {
            SUT = CreateSut(new Type[] { });
            var result = SUT.GetConfiguration();
            result.Should().BeOfType<DefaultAutofacBootstrapper>();
        }

        [Test]
        public void should_not_return_abstract_class()
        {
            SUT = CreateSut(new[] { typeof(BootstrapperBase) });
            var result = SUT.GetConfiguration();
            result.Should().BeOfType<DefaultAutofacBootstrapper>();
        }

        [Test]
        public void should_not_return_interface()
        {
            SUT = CreateSut(new[] { typeof(IBootstrapSpecify) });
            var result = SUT.GetConfiguration();
            result.Should().BeOfType<DefaultAutofacBootstrapper>();
        }

        [Test]
        public void should_return_implementation_if_there_is_one()
        {
            SUT = CreateSut(new[] { typeof(DefaultAutofacBootstrapper), typeof(StubAutofacBootstrapper) });
            var result = SUT.GetConfiguration();
            result.Should().BeOfType<StubAutofacBootstrapper>();
        }

        private static ConfigScanner CreateSut(Type[] types)
        {
            var fileSystem = Substitute.For<IFileSystem>();
            fileSystem.GetAllTypesFromAppDomain().Returns(types);
            return new SpecifyAutofacConfigScanner(fileSystem);
        }
    }
}