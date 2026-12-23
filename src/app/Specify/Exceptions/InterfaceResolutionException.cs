using System;
using System.Text;
using Microsoft.Extensions.Logging;
using Specify.Containers;

namespace Specify.Exceptions
{
    /// <summary>
    /// The exception for errors when resolving objects from the scenario container.
    /// </summary>
    public class InterfaceResolutionException : Exception
    {
        /// <summary>
        /// The formatted exception message.
        /// </summary>
        public const string ExceptionMessageFormat = "Failed to resolve an implementation of {0}.";

        private const string LogMessageTemplate = "Failed to resolve an implementation of {InterfaceName}.";

        /// <summary>
        /// Initializes a new instance of the <see cref="InterfaceResolutionException"/> class.
        /// </summary>
        /// <param name="innerException">The inner exception.</param>
        /// <param name="interfaceThatCouldNotBeResolvedForSomeReason">The interface that could not be resolved for some reason.</param>
        public InterfaceResolutionException(Exception innerException, Type interfaceThatCouldNotBeResolvedForSomeReason)
            : base(CreateErrorMessage(interfaceThatCouldNotBeResolvedForSomeReason.FullName), innerException)
        {
            this.Log().LogError(LogMessageTemplate, interfaceThatCouldNotBeResolvedForSomeReason.FullName);
        }

        internal InterfaceResolutionException(Exception innerException, Type requestedType, ResolutionGap gap)
            : base(CreateErrorMessage(requestedType.FullName, gap), innerException)
        {
            this.Log().LogError(LogMessageTemplate, requestedType.FullName);
        }

        private static string CreateErrorMessage(string interfaceName, ResolutionGap gap = null)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Format(ExceptionMessageFormat, interfaceName));
            if (IsUnsuppliableParameter(gap))
            {
                sb.AppendLine(
                    $"Specify cannot build {gap.DeclaringClass.FullName}: it cannot supply the constructor parameter '{gap.ParameterName}' of type {gap.MissingType.FullName}.");
                sb.AppendLine(
                    $"Set an instance of {gap.DeclaringClass.FullName} in the test before the subject is first used, or register one in the project's configuration class.");
            }
            else
            {
                sb.AppendLine("There are 3 ways to resolve this exception:");
                sb.AppendLine(
                    "1. In the Scenario class, set an implementation of the interface before the SUT property is called the first time.");
                sb.AppendLine(
                    "2. If the Container is an IoC container, then register an implementation for this interface in the container");
                sb.AppendLine("3. If you want to use automocking, then register a mocking framework in the test project.");
            }
            sb.AppendLine("Specify is currently configured with these settings:");
            sb.AppendLine($"- Bootstrapper: {Host.Configuration.GetType().Name}");
            sb.AppendLine($"- Application Container: {Host.Configuration.ApplicationContainer.GetType().Name}");
            sb.AppendLine($"- Mock Provider: {Host.Configuration.MockFactory.MockProviderName}");

            return sb.ToString();
        }

        // A value type or string has no mock and cannot be built, so only the class that needs it can be set.
        private static bool IsUnsuppliableParameter(ResolutionGap gap)
        {
            return gap?.DeclaringClass != null
                   && (gap.MissingType.IsValueType || gap.MissingType == typeof(string));
        }
    }
}