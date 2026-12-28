using System;
using System.Collections.Concurrent;
using DryIoc;
using DryIoc.FastExpressionCompiler.LightExpression;

namespace Specify.Containers
{
    /// <summary>
    /// One object in the singleton scope of a test container, which reports the lifespan of a transient,
    /// so that what it can depend on, and what can depend on it, is the same as for a transient.
    /// </summary>
    internal sealed class OncePerTestContainerReuse : IReuse
    {
        private readonly ConcurrentDictionary<int, bool> _realClasses = new ConcurrentDictionary<int, bool>();

        /// <summary>
        /// Names a factory whose object, with any decorators that take its reuse, is kept.
        /// </summary>
        public void Keep(Factory factory)
        {
            _realClasses.TryAdd(factory.FactoryID, true);
        }

        public int Lifespan => Reuse.Transient.Lifespan;

        public object Name => null;

        public bool CanApply(Request request)
        {
            return Reuse.Singleton.CanApply(request);
        }

        public Expression Apply(Request request, Expression serviceFactoryExpr)
        {
            var factoryId = request.FactoryType == FactoryType.Decorator ? request.DecoratedFactoryID : request.FactoryID;
            var reuse = _realClasses.ContainsKey(factoryId) ? Reuse.Singleton : ReuseAboveRealClasses(request);
            return reuse == null ? serviceFactoryExpr : reuse.Apply(request, serviceFactoryExpr);
        }

        public Expression ToExpression<S>(S state, Func<S, object, Expression> fallbackConverter)
        {
            return Reuse.Singleton.ToExpression(state, fallbackConverter);
        }

        // Anything else here is a registration that asks for its parent's reuse. It gets what it got when the
        // real classes above it were transient: the reuse further up, if there is one.
        private static IReuse ReuseAboveRealClasses(Request request)
        {
            for (var parent = request.Parent; !parent.IsEmpty; parent = parent.Parent)
            {
                if (parent.Reuse != Reuse.Transient && !(parent.Reuse is OncePerTestContainerReuse))
                {
                    return parent.Reuse;
                }
            }

            return null;
        }
    }
}
