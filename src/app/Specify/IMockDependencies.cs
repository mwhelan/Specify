using System;

namespace Specify
{
    /// <summary>
    /// Implemented by auto-mocking containers that can register a mock for a dependency
    /// before it is first requested, so that a direct request returns what the subject will be given.
    /// </summary>
    internal interface IMockDependencies
    {
        /// <summary>
        /// Registers a mock for the dependency type unless it is already registered, a collection,
        /// a sealed type or a value type.
        /// </summary>
        /// <param name="dependencyType">The type of the dependency.</param>
        void MockIfUnregistered(Type dependencyType);
    }
}
