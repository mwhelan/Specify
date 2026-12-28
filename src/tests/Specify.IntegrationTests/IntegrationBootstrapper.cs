using System;
using DryIoc;
using Specify.Configuration;
using Specify.Configuration.Scanners;
using Specify.Mocks;
using TestStack.BDDfy.Configuration;

namespace Specify.IntegrationTests
{
    public class IntegrationBootstrapper : DefaultBootstrapper
    {
        public IntegrationBootstrapper()
        {
            HtmlReport.ReportHeader = "API Template";
            HtmlReport.ReportDescription = "Unit Specs";
            HtmlReport.OutputFileName = "ApiTemplate-UnitSpecs.html";
            Configurator.BatchProcessors.HtmlReport.Disable();
        }

        public override void ConfigureContainer(Container container)
        {
        }
    }

    public class IntegrationConfigScanner : ConfigScanner
    {
        protected override Type DefaultBootstrapperType => typeof(IntegrationBootstrapper);

        public IntegrationConfigScanner(IFileSystem fileSystem)
            : base(fileSystem) { }

        public IntegrationConfigScanner()
            : this(new FileSystem()) { }
    }
}