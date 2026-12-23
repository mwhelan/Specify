using System.Collections.Generic;
using System.Linq;

namespace Specify.Configuration
{
    /// <summary>
    /// The configurations Specify has started with. Reading it never starts Specify.
    /// </summary>
    internal static class StartedConfigurations
    {
        private static readonly List<IBootstrapSpecify> Configurations = new List<IBootstrapSpecify>();

        public static void Add(IBootstrapSpecify configuration)
        {
            lock (Configurations)
            {
                Configurations.Add(configuration);
            }
        }

        public static IList<IBootstrapSpecify> All()
        {
            lock (Configurations)
            {
                return Configurations.ToList();
            }
        }
    }
}
