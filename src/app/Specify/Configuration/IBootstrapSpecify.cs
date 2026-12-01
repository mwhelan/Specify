using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Specify.Mocks;

namespace Specify.Configuration
{
    /// <summary>
    /// Interface IBootstrapSpecify
    /// </summary>
    public interface IBootstrapSpecify
    {
        /// <summary>
        /// Gets the container that will be used for the lifetime of the application.
        /// </summary>
        /// <value>The application container.</value>
        IContainer ApplicationContainer { get; }

        /// <summary>
        /// Gets the mock provider if one is referenced.
        /// </summary>
        /// <value>The mock factory.</value>
        IMockFactory MockFactory { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether logging is enabled.
        /// </summary>
        /// <value><c>true</c> if logging is enabled otherwise <c>false</c>.</value>
        bool LoggingEnabled { get; set; }

        /// <summary>
        /// Gets or sets the logger factory that Specify writes its log output to.
        /// Specify logs nothing until this is set. Setting it to <c>null</c> restores the default.
        /// </summary>
        /// <value>The logger factory. The default is <see cref="NullLoggerFactory.Instance"/>.</value>
        ILoggerFactory LoggerFactory { get; set; }

        /// <summary>
        /// The configuration values for the BDDfy HTML report.
        /// </summary>
        /// <value>The report header.</value>
        HtmlReportConfiguration HtmlReport { get; }

        /// <summary>
        /// Initializes Specify before any scenarios are run.
        /// </summary>
        void InitializeSpecify();
    }
}