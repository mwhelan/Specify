using System;

namespace Specify.Tests.Stubs
{
    public abstract class ThrowsIfRealCodeRuns
    {
        public virtual int Run()
        {
            throw new InvalidOperationException("Real implementation ran");
        }
    }
}
