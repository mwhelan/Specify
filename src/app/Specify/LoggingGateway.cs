using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Specify
{
    /// <summary>
    /// Static gateway to the loggers Specify writes to.
    /// </summary>
    internal static class LoggingGateway
    {
        private static ILoggerFactory _loggerFactory = NullLoggerFactory.Instance;

        /// <summary>
        /// The logger factory that loggers are created from. The bootstrapper sets it when Specify initialises.
        /// Until then, and when it is set to null, it is <see cref="NullLoggerFactory.Instance"/> and nothing is logged.
        /// </summary>
        internal static ILoggerFactory LoggerFactory
        {
            get => _loggerFactory;
            set => _loggerFactory = value ?? NullLoggerFactory.Instance;
        }

        /// <summary>
        /// Gets the logger for "T{}"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="type">The type to get the logger for.</param>
        /// <returns>A logger whose category is the full name of <typeparamref name="T"/>.</returns>
        internal static ILogger Log<T>(this T type)
        {
            var objectName = typeof (T).FullName;
            return Log(objectName);
        }

        /// <summary>
        /// Gets the logger for the specified object name.
        /// </summary>
        /// <param name="objectName">Either use the fully qualified object name or the short. If used with Log&lt;T&gt;() you must use the fully qualified object name"/></param>
        /// <returns>A logger whose category is <paramref name="objectName"/>.</returns>
        internal static ILogger Log(this string objectName)
        {
            return LoggerFactory.CreateLogger(objectName);
        }
    }
}