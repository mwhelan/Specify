using System;
using System.Reflection;

namespace Specify.Mocks
{
    /// <summary>
    /// Adapter for the NSubstitute mocking provider.
    /// </summary>
    public class NSubstituteMockFactory : MockFactoryBase
    {
        /// <inheritdoc />
        public NSubstituteMockFactory() 
            : base(new FileSystem()) { }

        /// <inheritdoc />
        public NSubstituteMockFactory(IFileSystem fileSystem) 
            : base(fileSystem) { }

        /// <inheritdoc />
        protected override string MockTypeName => "NSubstitute.Substitute";

        /// <inheritdoc />
        public override object CreateMock(Type type)
        {
            foreach (var method in MockOpenType.GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (IsGenericForMethod(method))
                {
                    var closedGenericForMethod = method.MakeGenericMethod(type);
                    return closedGenericForMethod.Invoke(null, new object[1] { null });
                }
            }
            throw new InvalidOperationException(
                "Could not find the generic Substitute.For<T>(params object[]) method on NSubstitute.Substitute.");
        }

        private static bool IsGenericForMethod(MethodInfo method)
        {
            if (method.Name != "For" || !method.IsGenericMethodDefinition || method.GetGenericArguments().Length != 1)
                return false;
            var parameters = method.GetParameters();
            return parameters.Length == 1 && parameters[0].ParameterType == typeof(object[]);
        }
    }
}
