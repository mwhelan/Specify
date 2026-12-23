using System;

namespace Specify.Containers
{
    /// <summary>
    /// Implemented by containers that can say which type is missing when a request fails.
    /// </summary>
    internal interface IExplainResolutionFailures
    {
        ResolutionGap FindGap(Type serviceType);
    }

    /// <summary>
    /// The type that could not be supplied and, when it is a constructor parameter, where it was needed.
    /// </summary>
    internal class ResolutionGap
    {
        public ResolutionGap(Type missingType, Type declaringClass, string parameterName)
        {
            MissingType = missingType;
            DeclaringClass = declaringClass;
            ParameterName = parameterName;
        }

        public Type MissingType { get; }
        public Type DeclaringClass { get; }
        public string ParameterName { get; }
    }
}
