using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Serilog;
using Serilog.Extensions.Logging;
using Serilog.Sinks.InMemory;
using Specify.Configuration;

namespace Specify.Tests.Logging
{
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

        public ILoggerFactory LoggerFactory { get; }

        public static LogCapture Start() => new LogCapture();

        public void ConnectTo(BootstrapperBase bootstrapper) => bootstrapper.LoggerFactory = LoggerFactory;

        public void ConnectToGateway() => LoggingGateway.LoggerFactory = LoggerFactory;

        public void Dispose()
        {
            LoggingGateway.LoggerFactory = NullLoggerFactory.Instance;
            LoggerFactory.Dispose();
        }
    }
}
