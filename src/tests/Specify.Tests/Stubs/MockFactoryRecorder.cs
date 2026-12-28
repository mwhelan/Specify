using System;
using System.Collections.Generic;
using System.Linq;
using NSubstitute;
using Specify.Mocks;

namespace Specify.Tests.Stubs
{
    public class MockFactoryRecorder
    {
        private readonly List<(Type Type, object Mock)> _created = new List<(Type Type, object Mock)>();

        public MockFactoryRecorder(IMockFactory realFactory)
        {
            MockFactory = Substitute.For<IMockFactory>();
            MockFactory.MockProviderName.Returns(realFactory.MockProviderName);
            MockFactory.IsProviderAvailable.Returns(realFactory.IsProviderAvailable);
            MockFactory.CreateMock(Arg.Any<Type>()).Returns(call =>
            {
                var type = call.ArgAt<Type>(0);
                RequestedTypes.Add(type);
                var mock = realFactory.CreateMock(type);
                _created.Add((type, mock));
                return mock;
            });
        }

        public IMockFactory MockFactory { get; }

        public List<Type> RequestedTypes { get; } = new List<Type>();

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
