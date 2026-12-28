namespace Specify.Configuration
{
    /// <summary>
    /// What the default container mocks when the system under test needs a type that nobody registered.
    /// </summary>
    public enum MockingPolicy
    {
        /// <summary>
        /// Mock interfaces and abstract classes. Build every other class for real.
        /// </summary>
        AbstractionsOnly,

        /// <summary>
        /// Also mock any class that is not sealed. The behaviour since 2017.
        /// </summary>
        AbstractionsAndClasses
    }
}
