using System.Collections.Generic;
using System.Linq;
using AwesomeAssertions;
using Specify.Configuration.Scanners;
using Specify.Tests.Stubs;

namespace Specify.Tests.SpecifyRootFolder
{
    public class TypeExtensionsTests
    {
        [Test]
        public void Create_generic_should_create_instance_of_type()
        {
            typeof(Dependency1).Create<IDependency1>()
                .Should().BeOfType<Dependency1>();
        }

        [Test]
        public void Create_should_create_instance_of_type()
        {
            typeof(Dependency1).Create()
                .Should().BeOfType<Dependency1>();
        }

        [Test]
        public void IsConcreteTypeOf_should_return_true_for_class()
        {
            typeof(Dependency1)
                .IsConcreteTypeOf<IDependency1>()
                .Should().BeTrue();
            typeof(Dependency1)
                .IsConcreteTypeOf(typeof(IDependency1))
                .Should().BeTrue();
        }

        [Test]
        public void IsConcreteTypeOf_should_return_false_for_abstract()
        {
            typeof(IDependency1)
                .IsConcreteTypeOf<IDependency1>()
                .Should().BeFalse();
            typeof(ConfigScanner)
                .IsConcreteTypeOf<ConfigScanner>()
                .Should().BeFalse();
            typeof(IDependency1)
                .IsConcreteTypeOf(typeof(IDependency1))
                .Should().BeFalse();
            typeof(ConfigScanner)
                .IsConcreteTypeOf(typeof(ConfigScanner))
                .Should().BeFalse();
        }

        [Test]
        public void CanBeCastTo_should_return_true_for_child_classes()
        {
            typeof(Dependency1)
                .CanBeCastTo<IDependency1>()
                .Should().BeTrue();
            typeof(Dependency1)
                .CanBeCastTo(typeof(IDependency1))
                .Should().BeTrue();
        }

        [Test]
        public void CanBeCastTo_should_return_false_for_nonchild_classes()
        {
            typeof(Dependency1)
                .CanBeCastTo<IDependency2>()
                .Should().BeFalse();
            typeof(Dependency1)
                .CanBeCastTo(typeof(IDependency2))
                .Should().BeFalse();
        }


        [Test]
        public void IsCollection_should_return_true_if_type_is_enumerable()
        {
            var array = new[] { "apples", "oranges", "pears" };
            var list = new List<int> { 1, 2, 3 };
            IList<string> ilist = new List<string> { "apples", "oranges", "pears" };
            IEnumerable<string> enumerable = Enumerable.Empty<string>();

            array.GetType().IsCollection().Should().BeTrue();
            list.GetType().IsCollection().Should().BeTrue();
            ilist.GetType().IsCollection().Should().BeTrue();
            enumerable.GetType().IsCollection().Should().BeTrue();
        }

        //[Test]
        //public void GetTypeFromEnumerable_should_return_inner_type()
        //{
        //    var array = new[] { "apples", "oranges", "pears" };
        //    var list = new List<int> { 1, 2, 3 };
        //    IList<string> ilist = new List<string> { "apples", "oranges", "pears" };
        //    IEnumerable<string> enumerable = Enumerable.Empty<string>();

        //   // array.GetType().GetTypeFromEnumerable().Should().Be(typeof(string));
        //    list.GetType().GetTypeFromEnumerable().Should().Be(typeof(int));
        //    //ilist.GetType().GetTypeFromEnumerable().Should().Be(typeof(string));
        //    //enumerable.GetType().GetTypeFromEnumerable().Should().Be(typeof(string));
        //}

    }
}
