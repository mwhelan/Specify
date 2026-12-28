using System;
using System.Threading.Tasks;

namespace Specify.Tests.Stubs
{
    internal class AsyncStub
    {
        public async Task<int> ThrowAsync()
        {
            var x = await Task.FromResult(0);
            if (x < 1)
            {
                throw new InvalidOperationException();
            }
            return x;
        }

        public async Task<int> NonThrowAsync()
        {
            var x = await Task.FromResult(0);
            return x;
        }
    }
}
