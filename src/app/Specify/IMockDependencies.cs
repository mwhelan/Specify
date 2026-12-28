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
        /// a value type, or a type the container does not mock. It never mocks a sealed type, and under
        /// <see cref="Configuration.MockingPolicy.AbstractionsOnly"/> it mocks only interfaces and abstract classes.
        /// </summary>
        /// <param name="dependencyType">The type of the dependency.</param>
        void MockIfUnregistered(Type dependencyType);

        /// <summary>
        /// Names the type of a system under test, which the container then does not share between requests.
        /// Every type named stays excluded.
        /// </summary>
        /// <param name="subjectType">The type of the system under test.</param>
        void AddSubjectType(Type subjectType);
    }
}
