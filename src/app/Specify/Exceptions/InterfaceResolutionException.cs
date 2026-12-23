using System;
using System.Linq;
using System.Text;
using Microsoft.Extensions.Logging;
using Specify.Configuration;
using Specify.Containers;
using Specify.Mocks;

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
            : base(CreateErrorMessage(interfaceThatCouldNotBeResolvedForSomeReason, null, null), innerException)
        {
            this.Log().LogError(LogMessageTemplate, interfaceThatCouldNotBeResolvedForSomeReason.FullName);
        }

        internal InterfaceResolutionException(Exception innerException, Type requestedType, Type subjectType,
            ResolutionGap gap)
            : base(CreateErrorMessage(requestedType, subjectType, gap), innerException)
        {
            this.Log().LogError(LogMessageTemplate, requestedType.FullName);
        }

        private static string CreateErrorMessage(Type requestedType, Type subjectType, ResolutionGap gap)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Format(ExceptionMessageFormat, requestedType.FullName));
            if (subjectType != null)
            {
                sb.AppendLine($"The subject under test is {subjectType.FullName}.");
            }

            var missing = gap?.MissingType ?? requestedType;
            if (IsUnsuppliableParameter(gap))
            {
                sb.AppendLine(
                    $"Specify cannot build {gap.DeclaringClass.FullName}: it cannot supply the constructor parameter '{gap.ParameterName}' of type {missing.FullName}.");
                sb.AppendLine(
                    $"Set an instance of {gap.DeclaringClass.FullName} in the test before the subject is first used, or register one in the project's configuration class.");
            }
            else
            {
                var neededBy = gap?.DeclaringClass == null
                    ? string.Empty
                    : $", needed by the parameter '{gap.ParameterName}' of {gap.DeclaringClass.FullName}";
                sb.AppendLine($"Specify could not supply the {KindOf(missing)} {missing.FullName}{neededBy}.");
                AppendWaysOut(sb, missing);
            }

            AppendSettings(sb);
            return sb.ToString();
        }

        private static void AppendWaysOut(StringBuilder sb, Type missing)
        {
            sb.AppendLine("Ways to resolve this exception:");
            sb.AppendLine($"1. Set an instance of {missing.FullName} in the test before the subject is first used.");
            sb.AppendLine("2. Register an implementation of it in the project's configuration class.");
            if (missing.CanBeMocked() && !IsMockingLibraryInUse())
            {
                sb.AppendLine("3. Install a mocking library (NSubstitute, Moq or FakeItEasy) so Specify can supply a mock.");
            }
        }

        private static string KindOf(Type type)
        {
            return type.IsInterface() ? "interface" : "type";
        }

        // A value type or string has no mock and cannot be built, so only the class that needs it can be set.
        private static bool IsUnsuppliableParameter(ResolutionGap gap)
        {
            return gap?.DeclaringClass != null
                   && (gap.MissingType.IsValueType || gap.MissingType == typeof(string));
        }

        private static bool IsMockingLibraryInUse()
        {
            try
            {
                var configurations = ConfigurationRegistry.Shared.All();
                return configurations.Any() && configurations.All(x => !(x.MockFactory is NullMockFactory));
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Reads only what has already started. Building a message must never start Specify, and must never throw.
        private static void AppendSettings(StringBuilder sb)
        {
            sb.AppendLine("Specify is currently configured with these settings:");
            try
            {
                var configurations = ConfigurationRegistry.Shared.All();
                if (!configurations.Any())
                {
                    sb.AppendLine("- not started");
                }

                foreach (var configuration in configurations)
                {
                    sb.AppendLine($"- Bootstrapper: {configuration.GetType().Name}");
                    sb.AppendLine($"- Application Container: {configuration.ApplicationContainer.GetType().Name}");
                    sb.AppendLine($"- Mock Provider: {configuration.MockFactory.MockProviderName}");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"- could not be read: {ex.GetType().Name}");
            }
        }
    }
}
