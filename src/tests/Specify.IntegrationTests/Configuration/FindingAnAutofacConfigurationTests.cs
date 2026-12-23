using NUnit.Framework;
using Shouldly;
using Specify.Autofac;
using Specify.Configuration;

namespace Specify.IntegrationTests.Configuration
{
    [TestFixture]
    public class FindingAnAutofacConfigurationTests
    {
        [Test]
        public void a_class_deriving_from_DefaultAutofacBootstrapper_is_found()
        {
            TestAssemblyStartup.FindConfigurationType(new[] { typeof(DeclaredInTheTestAssembly) })
                .ShouldBe(typeof(DeclaredInTheTestAssembly));
        }

        [Test]
        public void without_one_the_Autofac_add_on_is_not_used()
        {
            TestAssemblyStartup.FindConfigurationType(new[] { typeof(FindingAnAutofacConfigurationTests) })
                .ShouldBe(typeof(DefaultBootstrapper));
        }

        private class DeclaredInTheTestAssembly : DefaultAutofacBootstrapper
        {
        }
    }
}
