using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Specify
{
    /// <summary>
    /// Extension methods for types.
    /// </summary>
    internal static class TypeExtensions
    {
        /// <summary>
        /// Creates the specified type.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="type">The type.</param>
        /// <returns>T.</returns>
        internal static T Create<T>(this Type type)
        {
            return (T)type.Create();
        }

        /// <summary>
        /// Creates the specified type.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>System.Object.</returns>
        internal static object Create(this Type type)
        {
            return Activator.CreateInstance(type);
        }

        /// <summary>
        /// Determines whether a type is the concrete type of the specified type.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="type">The type.</param>
        /// <returns><c>true</c> if type is the concrete type of the specified type; otherwise, <c>false</c>.</returns>
        internal static bool IsConcreteTypeOf<T>(this Type type)
        {
            if (type == null) return false;

            return type.IsConcrete() && type.CanBeCastTo<T>();
        }

        internal static bool IsConcreteTypeOf(this Type type, Type candidateType)
        {
            if (type == null) return false;

            return type.IsConcrete() && type.CanBeCastTo(candidateType);
        }

        /// <summary>
        /// Determines whether this instance [can be cast to] the specified type.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="type">The type.</param>
        /// <returns><c>true</c> if this instance [can be cast to] the specified type; otherwise, <c>false</c>.</returns>
        internal static bool CanBeCastTo<T>(this Type type)
        {
            if (type == null) return false;
            Type destinationType = typeof(T);

            return CanBeCastTo(type, destinationType);
        }

        /// <summary>
        /// Casts the target to the specified type.
        /// </summary>
        /// <typeparam name="T">The type to cast the target to.</typeparam>
        /// <param name="target">The target.</param>
        /// <returns>T.</returns>
        internal static T As<T>(this object target) where T : class
        {
            return target as T;
        }

        /// <summary>
        /// Determines whether the specified target is in the list.
        /// </summary>
        /// <typeparam name="T">The type of the item that might be in the list.</typeparam>
        /// <param name="target">The item that might be in the list.</param>
        /// <param name="list">The list of items to check.</param>
        /// <returns><c>true</c> if the specified item is in the list; otherwise, <c>false</c>.</returns>
        internal static bool IsIn<T>(this T target, IList<T> list)
        {
            return list.Contains(target);
        }

        /// <summary>
        /// Determines whether the specified type is simple.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns><c>true</c> if the specified type is simple; otherwise, <c>false</c>.</returns>
        internal static bool IsSimple(this Type type)
        {
            return type.IsPrimitive() || type == typeof(string) || type.IsEnum();
        }

        internal static readonly List<Type> EnumerableTypes = new List<Type>
        {
            typeof (IEnumerable<>),
            typeof (IList<>),
            typeof (List<>)
        };

        internal static bool CanBeResolvedUsingContainer(this Type type, Func<Type, bool> containerCanResolve, bool requiresRegistration = true)
        {
            if (type.IsClass())
            {
                var constructor = type.GreediestConstructor();

                if (constructor == null)
                {
                    return containerCanResolve(type);
                }

                foreach (var parameterInfo in constructor.GetParameters())
                {
                    if (!containerCanResolve(parameterInfo.ParameterType))
                    {
                        if (!parameterInfo.ParameterType.CanBeResolvedUsingContainer(containerCanResolve, requiresRegistration))
                        {
                            return false;
                        }
                    }
                }

                if (!requiresRegistration)
                {
                    return true;
                }
            }

            return containerCanResolve(type);
        }

        /// <summary>
        /// Determines whether this instance [can be cast to] the specified destination type.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <param name="destinationType">Type of the destination.</param>
        /// <returns><c>true</c> if this instance [can be cast to] the specified destination type; otherwise, <c>false</c>.</returns>
        internal static bool CanBeCastTo(this Type type, Type destinationType)
        {
            if (type == null) return false;
            if (type == destinationType) return true;

            return destinationType.GetTypeInfo().IsAssignableFrom(type);
        }

        /// <summary>
        /// Determines whether the specified type is enumerable.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns><c>true</c> if the specified type is enumerable; otherwise, <c>false</c>.</returns>
        internal static bool IsCollection(this Type type)
        {
             return type.IsArray || type.IsGenericEnumerable();
        }

        internal static bool IsGenericEnumerable(this Type type)
        {
            if (type == null) return false;

            var genericArgs = type.GetGenericArguments();
            return genericArgs.Length == 1 && typeof(IEnumerable<>).MakeGenericType(genericArgs).IsAssignableFrom(type);
        }


        internal static bool HasOneReferenceTypeGenericArg(this Type type)
        {
            if (!type.IsGenericType()) return false;

            var genericArgs = type.GetTypeInfo().GetGenericArguments();
            return genericArgs.Length == 1
                   && !genericArgs[0].IsSimple();
        }

        public static Type[] GetGenericTypeArguments(this Type type)
        {
            return type.GetTypeInfo().GenericTypeArguments;
        }

        internal static PropertyInfo GetPropertyInfo(this Type type, string propertyName, Type propertyType)
        {
            return type.GetTypeInfo().GetProperty(propertyName, propertyType);
        }

        internal static PropertyInfo GetPropertyInfo(this Type type, string propertyName)
        {
            return type.GetTypeInfo().GetProperty(propertyName);
        }

        /// <summary>
        /// Returns the constructor with the most parameters.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>ConstructorInfo.</returns>
        internal static ConstructorInfo GreediestConstructor(this Type type)
        {
            return type.GetTypeInfo().GetConstructors(BindingFlags.Public|BindingFlags.Instance)
                .OrderByDescending(x => x.GetParameters().Length)
                .FirstOrDefault();
        }

        internal static Type BaseType(this Type type)
        {
            return type.GetTypeInfo().BaseType;
        }

        internal static MethodInfo GetMethodInfo(this Type type, string name, Type[] types)
        {
            return type.GetTypeInfo().GetMethod(name, types);
        }

        internal static bool IsClass(this Type type)
        {
            return type.GetTypeInfo().IsClass;
        }

        /// <summary>
        /// Determines whether the type is a class that a container can construct.
        /// </summary>
        internal static bool IsBuildableClass(this Type type)
        {
            return type.IsClass()
                   && !type.IsTypeAbstract()
                   && !type.IsArray
                   && !type.ContainsGenericParameters
                   && type != typeof(string)
                   && !typeof(Delegate).IsAssignableFrom(type);
        }

        /// <summary>
        /// Determines whether the type is one that a mocking library stands in for: an interface or an abstract class.
        /// </summary>
        internal static bool IsMockable(this Type type)
        {
            return type.IsInterface()
                   || (type.IsClass()
                       && type.IsTypeAbstract()
                       && !type.IsSealed()
                       && !typeof(Delegate).IsAssignableFrom(type)
                       && type != typeof(Array));
        }

        /// <summary>
        /// Determines whether a mocking library can create a mock of the type. The mock is created with no
        /// constructor arguments, so an abstract class needs a parameterless constructor that a subclass can call.
        /// </summary>
        internal static bool CanBeMocked(this Type type)
        {
            if (!type.IsMockable())
            {
                return false;
            }

            return type.IsInterface()
                   || type.GetTypeInfo().DeclaredConstructors.Any(x =>
                       !x.IsStatic
                       && x.GetParameters().Length == 0
                       && (x.IsPublic || x.IsFamily || x.IsFamilyOrAssembly));
        }

        internal static bool IsSealed(this Type type)
        {
            return type.GetTypeInfo().IsSealed;
        }

        internal static bool IsConcrete(this Type type)
        {
            return !type.GetTypeInfo().IsAbstract && !type.GetTypeInfo().IsInterface;
        }

        internal static bool IsEnum(this Type type)
        {
            return type.GetTypeInfo().IsEnum;
        }

        internal static bool IsGenericType(this Type type)
        {
            return type.GetTypeInfo().IsGenericType;
        }

        internal static bool IsInterface(this Type type)
        {
            return type.GetTypeInfo().IsInterface;
        }

        internal static bool IsPrimitive(this Type type)
        {
            return type.GetTypeInfo().IsPrimitive;
        }

        internal static bool IsTypeAbstract(this Type type)
        {
            return type.GetTypeInfo().IsAbstract;
        }
    }
}