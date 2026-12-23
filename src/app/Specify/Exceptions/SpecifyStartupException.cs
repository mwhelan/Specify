using System;

namespace Specify.Exceptions
{
    /// <summary>
    /// Specify could not start for a test assembly. Every test in that assembly fails with the same exception,
    /// and the inner exception is the cause.
    /// </summary>
    public class SpecifyStartupException : Exception
    {
        internal SpecifyStartupException(string testAssemblyName, Type configurationType, Exception cause)
            : base(CreateErrorMessage(testAssemblyName, configurationType, cause), cause)
        {
        }

        private static string CreateErrorMessage(string testAssemblyName, Type configurationType, Exception cause)
        {
            var configuration = configurationType == null
                ? string.Empty
                : $" The configuration class is {configurationType.FullName}.";

            return $"Specify could not start for the test assembly {testAssemblyName}.{configuration}{Environment.NewLine}" +
                   $"{cause.GetType().Name}: {cause.Message}";
        }
    }
}
