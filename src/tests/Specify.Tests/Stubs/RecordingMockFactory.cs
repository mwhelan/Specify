using System;
using System.Collections.Generic;
using System.Linq;
using Specify.Mocks;

namespace Specify.Tests.Stubs
{
    /// <summary>
    /// Passes every request to a real mock factory and remembers what it asked for and what came back,
    /// so that a test can show an object is a mock the factory made.
    /// </summary>
    public class RecordingMockFactory : IMockFactory
    {
        private readonly IMockFactory _inner;
        private readonly List<(Type Type, object Mock)> _created = new List<(Type Type, object Mock)>();

        public RecordingMockFactory(IMockFactory inner)
        {
            _inner = inner;
        }

        public List<Type> RequestedTypes { get; } = new List<Type>();

        public string MockProviderName => _inner.MockProviderName;

        public bool IsProviderAvailable => _inner.IsProviderAvailable;

        public object CreateMock(Type type)
        {
            RequestedTypes.Add(type);
            var mock = _inner.CreateMock(type);
            _created.Add((type, mock));
            return mock;
        }

        public IReadOnlyList<object> MocksCreatedFor(Type type)
        {
            return _created.Where(x => x.Type == type).Select(x => x.Mock).ToList();
        }

        public object TheMockCreatedFor(Type type)
        {
            return _created.Single(x => x.Type == type).Mock;
        }
    }
}
