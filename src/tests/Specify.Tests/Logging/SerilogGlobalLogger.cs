using NUnit.Framework;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Specify.Tests.Logging;

/// <summary>
/// Gives Serilog's global logger to the whole test assembly before any test runs.
/// LibLog finds Serilog by itself and binds each logger to the global logger the first time it is
/// asked for, so the global logger has to be in place before Specify logs anything.
/// </summary>
[SetUpFixture]
public class SerilogGlobalLoggerSetUp
{
    [OneTimeSetUp]
    public void InstallGlobalLogger()
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .WriteTo.Sink(new SerilogGlobalLogger())
            .CreateLogger();
    }

    [OneTimeTearDown]
    public void RemoveGlobalLogger()
    {
        Log.CloseAndFlush();
    }
}

namespace Specify.Tests.Logging
{
    /// <summary>
    /// The sink behind Serilog's global logger. It forwards each event to the sink of the test that is
    /// capturing, and drops it when no test is.
    /// </summary>
    internal sealed class SerilogGlobalLogger : ILogEventSink
    {
        public static ILogEventSink Target { get; set; }

        public void Emit(LogEvent logEvent) => Target?.Emit(logEvent);
    }
}
