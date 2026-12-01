using System;
using Serilog.Sinks.InMemory;
using Specify.Configuration;

namespace Specify.Tests.Logging
{
    /// <summary>
    /// Captures what Specify logs during one test into that test's own in-memory sink.
    /// </summary>
    internal sealed class LogCapture : IDisposable
    {
        private LogCapture()
        {
        }

        public InMemorySink Sink { get; } = new InMemorySink();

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
        }
    }
}
