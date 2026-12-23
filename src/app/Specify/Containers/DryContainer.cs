using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using DryIoc;

namespace Specify.Containers
{
    /// <summary>
    /// Adapter for the DryIoc container.
    /// </summary>
    public class DryContainer : IContainer, IExplainResolutionFailures
    {
        // What this container registered itself, with the constructor it chose for a concrete class.
        private readonly Dictionary<Type, ConstructorInfo> _registeredAutomatically =
            new Dictionary<Type, ConstructorInfo>();
        private readonly HashSet<Type> _instancesSetByUser = new HashSet<Type>();

        // What this container builds it disposes itself: a child's DryIoc singleton scope shares its list of
        // disposables with the other children of the same application container.
        private readonly Dictionary<Type, object> _built = new Dictionary<Type, object>();
        private readonly Stack<IDisposable> _owned = new Stack<IDisposable>();
        private Made _howToConstructRegisteredTypes;
        private readonly HashSet<Type> _openGenericsRegisteredByType = new HashSet<Type>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DryContainer"/> class.
        /// </summary>
        /// <param name="container">The container.</param>
        public DryContainer(DryIoc.IContainer container)
        {
            Container = container;
        }

        /// <summary>
        /// The DryIoc container.
        /// </summary>
        public DryIoc.IContainer Container { get; }

        /// <summary>
        /// True for the container of a single test, which builds concrete classes, owns them and keeps one instance of
        /// each. False for the application container, so that nothing is shared between tests by being asked for there.
        /// </summary>
        internal bool RegistersConcreteClasses { get; set; }

        /// <inheritdoc />
        public void Set<T>() where T : class
        {
            Container.Register<T>(Reuse.Singleton, made: HowToConstruct(), setup: HowToDispose(),
                ifAlreadyRegistered: IfAlreadyRegistered.Replace);
            OnRegisteredByUser(typeof(T));
        }

        /// <inheritdoc />
        public void Set<TService, TImplementation>()
            where TService : class
            where TImplementation : class, TService
        {
            Container.Register<TService, TImplementation>(Reuse.Singleton, made: HowToConstruct(), setup: HowToDispose(),
                ifAlreadyRegistered: IfAlreadyRegistered.Replace);
            OnRegisteredByUser(typeof(TService));
        }

        /// <inheritdoc />
        public T Set<T>(T valueToSet, string key = null) where T : class
        {
            Container.RegisterDelegate(_ => valueToSet, Reuse.Singleton, ifAlreadyRegistered: IfAlreadyRegistered.Replace,
                serviceKey:key);
            if (key == null)
            {
                OnRegisteredByUser(typeof(T));
                _instancesSetByUser.Add(typeof(T));
            }
            return valueToSet;
        }

        // In the container of a test, a type registered by type is built with the same constructor that Specify would
        // choose for it. The application container keeps DryIoc's own choice.
        private Made HowToConstruct()
        {
            if (!RegistersConcreteClasses)
            {
                return null;
            }

            if (_howToConstructRegisteredTypes == null)
            {
                _howToConstructRegisteredTypes = Made.Of((FactoryMethodSelector)SelectConstructor,
                    Parameters.Of.Details(DefaultForUnsuppliable));
                Container.RegisterInitializer<object>((instance, _) => Own(instance), IsRegisteredByTypeHere);
            }

            return _howToConstructRegisteredTypes;
        }

        // Whether what DryIoc is about to initialise is this container's own registration, and so its to dispose.
        // DryIoc copies the Made of an open generic registration for each closed type, so those are known by type.
        private bool IsRegisteredByTypeHere(Request request)
        {
            if (ReferenceEquals(request.Made, _howToConstructRegisteredTypes))
            {
                return true;
            }

            var implementationType = request.ImplementationType;
            return implementationType != null
                   && implementationType.IsConstructedGenericType
                   && _openGenericsRegisteredByType.Contains(implementationType.GetGenericTypeDefinition());
        }

        private FactoryMethod SelectConstructor(Request request)
        {
            // After finding no constructor, DryIoc can ask again about the initializer itself, with no implementation type.
            var implementationType = request.ImplementationType;
            if (implementationType != null && implementationType.IsGenericTypeDefinition)
            {
                // The rule needs the closed type. One that cannot be worked out here is left to DryIoc to close.
                var closed = Close(implementationType, request.ServiceType);
                if (closed == null)
                {
                    var greediest = implementationType.GreediestConstructor();
                    return greediest == null ? null : FactoryMethod.Of(greediest);
                }

                implementationType = closed;
            }

            var constructor = implementationType == null
                ? null
                : ChooseConstructor(implementationType, new HashSet<Type>(), FuncArgumentsOf(request));
            return constructor == null ? null : FactoryMethod.Of(constructor);
        }

        // Gives DryIoc the default of an optional parameter that cannot be supplied. Left to itself it would call the
        // delegate that throws for a class with no public constructor, or try to build a value type such as a Guid.
        private ServiceDetails DefaultForUnsuppliable(Request request, ParameterInfo parameter)
        {
            var useDefault = parameter.HasDefaultValue
                             && !CanSupply(parameter.ParameterType, new HashSet<Type>(), FuncArgumentsOf(request));
            return useDefault ? ServiceDetails.Of(parameter.DefaultValue) : null;
        }

        // In the container of a test, stops DryIoc from disposing a type registered by type: this container does it.
        private Setup HowToDispose()
        {
            return RegistersConcreteClasses ? Setup.With(preventDisposal: true) : null;
        }

        private void Own(object instance)
        {
            if (instance is IDisposable disposable)
            {
                lock (_built)
                {
                    _owned.Push(disposable);
                }
            }
        }

        /// <summary>
        /// Register multiple implementations of a type.
        /// </summary>
        /// <param name="serviceType">The type that each implementation implements.</param>
        /// <param name="implementationTypes">Types that implement T.</param>
        public void SetMultiple(Type serviceType, IEnumerable<Type> implementationTypes)
        {
            foreach (var implementationType in implementationTypes)
            {
                Container.Register(serviceType, implementationType, Reuse.Singleton, made: HowToConstruct(),
                    setup: HowToDispose());
                if (implementationType.IsGenericTypeDefinition)
                {
                    _openGenericsRegisteredByType.Add(implementationType);
                }

                OnRegisteredByUser(serviceType);
            }
        }

        /// <summary>
        /// Register multiple implementations of a type.
        /// </summary>
        /// <typeparam name="T">The type that each implementation implements.</typeparam>
        /// <param name="implementationTypes">Types that implement T.</param>
        public void SetMultiple<T>(IEnumerable<Type> implementationTypes)
        {
            SetMultiple(typeof(T), implementationTypes);
        }

        /// <summary>
        /// Gets all implementations of a type.
        /// </summary>
        /// <param name="serviceType">The type that each implementation implements.</param>
        /// <returns>IEnumerable&lt;TInterface&gt;.</returns>
        public virtual IEnumerable<object> GetMultiple(Type serviceType)
        {
            if (RegistersConcreteClasses)
            {
                if (IsCollectionOfServices(serviceType))
                {
                    Prepare(serviceType, new HashSet<Type>());
                }
                else
                {
                    PrepareElements(serviceType, new HashSet<Type>(), Type.EmptyTypes);
                }
            }

            return Container.ResolveMany(serviceType);
        }

        /// <summary>
        /// Gets all implementations of a type.
        /// </summary>
        /// <typeparam name="T">The type that each implementation implements.</typeparam>
        /// <returns>IEnumerable&lt;TInterface&gt;.</returns>
        public IEnumerable<T> GetMultiple<T>() where T : class
        {
            if (RegistersConcreteClasses)
            {
                PrepareElements(typeof(T), new HashSet<Type>(), Type.EmptyTypes);
            }

            return Container.ResolveMany<T>();
        }

        /// <inheritdoc />
        public T Get<T>(string key = null) where T : class
        {
            return (T)Get(typeof(T), key);
        }

        /// <inheritdoc />
        public virtual object Get(Type serviceType, string key = null)
        {
            if (RegistersConcreteClasses)
            {
                Prepare(serviceType, new HashSet<Type>());
            }

            if (key == null)
            {
                return Container.Resolve(serviceType);
            }
            else
            {
                return Container.Resolve(serviceType, key);
            }
        }

        /// <inheritdoc />
        public bool CanResolve<T>() where T : class
        {
            return CanResolve(typeof(T));
        }

        /// <inheritdoc />
        public virtual bool CanResolve(Type type)
        {
            if (RegistersConcreteClasses)
            {
                return CanSupply(type, new HashSet<Type>(), Type.EmptyTypes);
            }

            return ContainerCanResolve(type);
        }

        private bool ContainerCanResolve(Type type)
        {
            // This is the preferred approach as it doesn't actually resolve the item from the container
            return Container.Resolve<Func<object>>(requiredServiceType: type, ifUnresolved: IfUnresolved.ReturnDefault) != null;
        }

        // Answers what Get would do in the container of a test, without creating or registering anything.
        // The given types are those passed in as the arguments of a Func.
        private bool CanSupply(Type type, HashSet<Type> path, Type[] given)
        {
            if (given.Contains(type) || _instancesSetByUser.Contains(type))
            {
                return true;
            }

            // A collection is empty when there is nothing to put in it, but one registered type that cannot be built
            // stops the whole collection. DryIoc leaves a class out of the collection it takes itself.
            if (IsCollectionOfServices(type))
            {
                return ImplementationsRegisteredByTypeHere(WrappedType(type))
                    .Where(x => !path.Contains(x))
                    .All(x => CanBuild(x, path, given));
            }

            var wrapped = WrappedType(type);
            if (wrapped != null)
            {
                return CanSupply(wrapped, path, given.Concat(FuncArgumentsIn(type)).ToArray());
            }

            if (!_registeredAutomatically.ContainsKey(type) && HasRegistrationForUnkeyedRequest(type))
            {
                var implementation = RegisteredImplementationOf(type);
                if (implementation == null || implementation.GetConstructors().Length == 0)
                {
                    return ContainerCanResolve(type);
                }

                return CanBuild(implementation, path, given);
            }

            if (type.IsMockable())
            {
                return CanMock(type);
            }

            return type.IsBuildableClass()
                   && CanBuild(type, path, BuildsUnregisteredClassesFromArguments ? given : Type.EmptyTypes);
        }

        private bool CanBuild(Type implementationType, HashSet<Type> path, Type[] given)
        {
            return ChooseConstructor(implementationType, path, given) != null;
        }

        // The public constructor with the most parameters among those whose parameters can all be supplied. An optional
        // parameter can always be supplied, because it has its default value to fall back on.
        private ConstructorInfo ChooseConstructor(Type type, HashSet<Type> path, Type[] given)
        {
            if (!path.Add(type))
            {
                return null;
            }

            var chosen = type.GetConstructors()
                .OrderByDescending(x => x.GetParameters().Length)
                .FirstOrDefault(x => x.GetParameters()
                    .All(p => p.HasDefaultValue || CanSupply(p.ParameterType, path, given)));
            path.Remove(type);
            return chosen;
        }

        // Registers in this container everything needed to supply the type, so that each concrete class has one
        // registration, and one instance, however it is first reached.
        private void Prepare(Type type, HashSet<Type> visited, params Type[] given)
        {
            if (!visited.Add(type) || _instancesSetByUser.Contains(type))
            {
                return;
            }

            var wrapped = WrappedType(type);
            if (wrapped != null)
            {
                if (IsCollectionOfServices(type))
                {
                    PrepareElements(wrapped, visited, given);
                }
                else
                {
                    Prepare(wrapped, visited, given.Concat(FuncArgumentsIn(type)).ToArray());
                }

                return;
            }

            if (_registeredAutomatically.TryGetValue(type, out var registeredConstructor))
            {
                PrepareParameters(registeredConstructor, visited);
            }
            else if (HasRegistrationForUnkeyedRequest(type))
            {
                var implementation = RegisteredImplementationOf(type);
                if (implementation != null)
                {
                    PrepareParameters(ChooseConstructor(implementation, new HashSet<Type>(), given), visited);
                }
            }
            else if (type.IsMockable())
            {
                if (CanMock(type))
                {
                    SupplyMissingAbstraction(type);
                }
            }
            else if (type.IsBuildableClass())
            {
                RegisterConcreteClass(type, visited);
            }
        }

        // Prepares what goes into a collection of the element type.
        private void PrepareElements(Type elementType, HashSet<Type> visited, Type[] given)
        {
            foreach (var implementation in ImplementationsRegisteredByTypeHere(elementType))
            {
                PrepareParameters(ChooseConstructor(implementation, new HashSet<Type>(), given), visited);
            }

            // Only classes go into a collection by themselves: an interface nobody supplied leaves it empty.
            if (elementType.IsBuildableClass())
            {
                Prepare(elementType, visited, given);
            }
        }

        // The implementations that a test registered by type, which this container constructs.
        private IEnumerable<Type> ImplementationsRegisteredByTypeHere(Type serviceType)
        {
            var openServiceType = serviceType.IsConstructedGenericType ? serviceType.GetGenericTypeDefinition() : null;

            foreach (var registration in Container.GetServiceRegistrations())
            {
                if ((registration.ServiceType != serviceType && registration.ServiceType != openServiceType)
                    || !(registration.Factory is ReflectionFactory factory)
                    || _howToConstructRegisteredTypes == null
                    || !ReferenceEquals(factory.Made, _howToConstructRegisteredTypes))
                {
                    continue;
                }

                var implementation = factory.ImplementationType;
                if (implementation.IsGenericTypeDefinition)
                {
                    implementation = Close(implementation, serviceType);
                }

                if (implementation != null)
                {
                    yield return implementation;
                }
            }
        }

        // The open generic implementation closed with the type arguments of the service, when they match one to one.
        private static Type Close(Type openImplementation, Type serviceType)
        {
            var closed = CloseWithArgumentsOf(openImplementation, serviceType);
            return closed != null && serviceType.IsAssignableFrom(closed) ? closed : null;
        }

        // Null when the type arguments of the service cannot be given to the implementation, because there is a
        // different number of them or one breaks a constraint. DryIoc leaves such a registration out.
        private static Type CloseWithArgumentsOf(Type openImplementation, Type serviceType)
        {
            if (openImplementation.GetGenericArguments().Length != serviceType.GenericTypeArguments.Length)
            {
                return null;
            }

            try
            {
                return openImplementation.MakeGenericType(serviceType.GenericTypeArguments);
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        private void RegisterConcreteClass(Type type, HashSet<Type> visited)
        {
            var constructor = ChooseConstructor(type, new HashSet<Type>(), Type.EmptyTypes);
            if (constructor != null)
            {
                Container.RegisterDelegate(type, resolver => BuildOnce(type, constructor, resolver));
                _registeredAutomatically[type] = constructor;
                PrepareParameters(constructor, visited);
            }
            else if (type.GetConstructors().Length == 0)
            {
                // The mocking rules would otherwise let DryIoc build it with a constructor that is not public.
                Container.RegisterDelegate(type,
                    _ => throw new InvalidOperationException($"{type.FullName} has no public constructor."));
                _registeredAutomatically[type] = null;
            }
            else
            {
                // Left unregistered, so that it is looked at again if the test sets what is missing.
                PrepareParameters(type.GreediestConstructor(), visited);
            }
        }

        private object BuildOnce(Type type, ConstructorInfo constructor, IResolver resolver)
        {
            lock (_built)
            {
                if (_built.TryGetValue(type, out var existing))
                {
                    return existing;
                }

                var arguments = constructor.GetParameters().Select(x => ArgumentFor(x, resolver)).ToArray();
                var instance = Invoke(constructor, arguments);
                _built.Add(type, instance);
                Own(instance);

                return instance;
            }
        }

        private object ArgumentFor(ParameterInfo parameter, IResolver resolver)
        {
            var useDefault = parameter.HasDefaultValue
                             && !CanSupply(parameter.ParameterType, new HashSet<Type>(), Type.EmptyTypes);
            return useDefault ? parameter.DefaultValue : resolver.Resolve(parameter.ParameterType);
        }

        private static object Invoke(ConstructorInfo constructor, object[] arguments)
        {
            try
            {
                return constructor.Invoke(arguments);
            }
            catch (TargetInvocationException ex) when (ex.InnerException != null)
            {
                ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
                throw;
            }
        }

        private void PrepareParameters(ConstructorInfo constructor, HashSet<Type> visited)
        {
            if (constructor == null)
            {
                return;
            }

            foreach (var parameter in constructor.GetParameters())
            {
                Prepare(parameter.ParameterType, visited);
            }
        }

        // The type inside a wrapper such as Lazy<T> or Func<T>, or inside a collection.
        private Type WrappedType(Type type)
        {
            if (type.IsArray)
            {
                return type.GetElementType();
            }

            return IsGenericWrapper(type) ? type.GenericTypeArguments.Last() : null;
        }

        private bool IsGenericWrapper(Type type)
        {
            return type.IsConstructedGenericType
                   && Container.IsRegistered(type.GetGenericTypeDefinition(), factoryType: FactoryType.Wrapper);
        }

        // An array, or a collection interface such as IEnumerable<T> that DryIoc fills itself.
        private bool IsCollectionOfServices(Type type)
        {
            return type.IsArray || (type.IsCollection() && IsGenericWrapper(type));
        }

        // The arguments that a Func type passes to what it creates.
        private static IEnumerable<Type> FuncArgumentsIn(Type type)
        {
            return type.IsConstructedGenericType && type.Namespace == "System" && type.Name.StartsWith("Func`")
                ? type.GenericTypeArguments.Take(type.GenericTypeArguments.Length - 1)
                : Enumerable.Empty<Type>();
        }

        // The arguments of every Func through which DryIoc is making this request.
        private static Type[] FuncArgumentsOf(Request request)
        {
            var arguments = new List<Type>();
            for (var parent = request.DirectParent; !parent.IsEmpty; parent = parent.DirectParent)
            {
                arguments.AddRange(FuncArgumentsIn(parent.ServiceType));
            }

            return arguments.ToArray();
        }

        /// <summary>
        /// Whether the arguments of a Func can complete the constructor of a class that nobody registered.
        /// </summary>
        private protected virtual bool BuildsUnregisteredClassesFromArguments => false;

        /// <summary>
        /// Whether a stand-in can be supplied for an unregistered interface or abstract class.
        /// </summary>
        /// <param name="serviceType">The interface or abstract class.</param>
        private protected virtual bool CanMock(Type serviceType)
        {
            return false;
        }

        /// <summary>
        /// Called for an unregistered interface or abstract class that <see cref="CanMock"/> accepts.
        /// </summary>
        /// <param name="serviceType">The interface or abstract class.</param>
        private protected virtual void SupplyMissingAbstraction(Type serviceType)
        {
        }

        private protected void RegisterAutomatically(Type serviceType, object instance)
        {
            Container.RegisterDelegate(serviceType, _ => instance, ifAlreadyRegistered: IfAlreadyRegistered.Replace);
            _registeredAutomatically[serviceType] = null;
        }

        private protected bool HasRegistrationForUnkeyedRequest(Type type)
        {
            // Wrapper check also covers the wrapper's generic definition (Lazy<>, Func<>, IResolver and the other container interfaces).
            return Container.IsRegistered(type, factoryType: FactoryType.Wrapper)
                   || Container.IsRegistered(type, DefaultKey.Value)
                   || (type.IsConstructedGenericType
                       && Container.IsRegistered(type.GetGenericTypeDefinition(), DefaultKey.Value));
        }

        private void OnRegisteredByUser(Type serviceType)
        {
            _registeredAutomatically.Remove(serviceType);
            _instancesSetByUser.Remove(serviceType);
        }

        /// <inheritdoc />
        ResolutionGap IExplainResolutionFailures.FindGap(Type serviceType)
        {
            return FindGap(serviceType, null, null, new HashSet<Type>());
        }

        // Follows the constructor parameters that cannot be supplied down to the first type that is missing.
        private ResolutionGap FindGap(Type type, Type declaringClass, string parameterName, HashSet<Type> path)
        {
            var implementationType = RegisteredImplementationOf(type) ?? type;

            if (implementationType.IsBuildableClass() && path.Add(implementationType))
            {
                // A class with a constructor that can be supplied is not itself the gap.
                var constructor = CanBuild(implementationType, new HashSet<Type>(), Type.EmptyTypes)
                    ? null
                    : implementationType.GreediestConstructor();
                var parameter = constructor?.GetParameters()
                    .FirstOrDefault(x => !x.HasDefaultValue && !CanResolve(x.ParameterType));
                if (parameter != null)
                {
                    return FindGap(parameter.ParameterType, implementationType, parameter.Name, path);
                }
            }

            return new ResolutionGap(type, declaringClass, parameterName);
        }

        private Type RegisteredImplementationOf(Type serviceType)
        {
            return ImplementationsRegisteredFor(serviceType).FirstOrDefault()
                   ?? RegisteredOpenGenericImplementationOf(serviceType);
        }

        private IEnumerable<Type> ImplementationsRegisteredFor(Type serviceType)
        {
            return Container.GetServiceRegistrations()
                .Where(x => x.ServiceType == serviceType && !(x.OptionalServiceKey is string))
                .Select(x => x.Factory)
                .OfType<ReflectionFactory>()
                .Select(x => x.ImplementationType)
                .Where(x => x != null);
        }

        private Type RegisteredOpenGenericImplementationOf(Type serviceType)
        {
            if (!serviceType.IsConstructedGenericType)
            {
                return null;
            }

            return ImplementationsRegisteredFor(serviceType.GetGenericTypeDefinition())
                .Where(x => x.IsGenericTypeDefinition)
                .Select(x => CloseWithArgumentsOf(x, serviceType))
                .FirstOrDefault(x => x != null);
        }

        /// <inheritdoc />
        public void Dispose()
        {
            // Newest first, so that an object is disposed before the ones it depends on.
            while (_owned.Count > 0)
            {
                _owned.Pop().Dispose();
            }

            Container.Dispose();
        }
    }
}
