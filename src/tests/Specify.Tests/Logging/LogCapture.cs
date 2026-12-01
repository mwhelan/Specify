using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Serilog;
using Serilog.Extensions.Logging;
using Serilog.Sinks.InMemory;
using Specify.Configuration;

namespace Specify.Tests.Logging
{
    /// <summary>
    /// Captures what Specify logs during one test into that test's own in-memory sink.
    /// Disposing it puts Specify's logging gateway back to its default.
    /// </summary>
    internal sealed class LogCapture : IDisposable
    {
        private LogCapture()
        {
            var logger = new LoggerConfiguration()
                .MinimumLevel.Verbose()
                .WriteTo.Sink(Sink)
                .CreateLogger();
            LoggerFactory = new SerilogLoggerFactory(logger, dispose: true);
        }

        public InMemorySink Sink { get; } = new InMemorySink();

        /// <summary>
        /// A logger factory that writes to <see cref="Sink"/>.
        /// </summary>
        public ILoggerFactory LoggerFactory { get; }

        public static LogCapture Start() => new LogCapture();

        /// <summary>
        /// Connects the sink to what the bootstrapper logs once it initialises.
        /// </summary>
        public void ConnectTo(BootstrapperBase bootstrapper) => ConnectToGateway();

        /// <summary>
        /// Connects the sink to everything Specify logs, without a bootstrapper.
        /// LibLog writes to Serilog's global logger, which forwards to the connected sink.
        /// </summary>
        public void ConnectToGateway() => SerilogGlobalLogger.Target = Sink;

        public void Dispose()
        {
            if (SerilogGlobalLogger.Target == Sink)
            {
                SerilogGlobalLogger.Target = null;
            }

            LoggingGateway.LoggerFactory = NullLoggerFactory.Instance;
            LoggerFactory.Dispose();
        }
    }
}
