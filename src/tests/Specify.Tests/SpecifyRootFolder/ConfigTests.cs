using AwesomeAssertions;

namespace Specify.Tests.SpecifyRootFolder
{
    public class ConfigTests
    {
        [Test]
        [Arguments(@"Scenario", @"Scenario")]
        [Arguments(@"Parent+Child+GrandChild", @"Parent|Child|GrandChild")]
        [Arguments(@"Odd\+Name+Child", @"Odd\+Name|Child")]
        [Arguments(@"Ends\\+Child", @"Ends\\|Child")]
        [Arguments(@"Odd\[Name+Child", @"Odd\[Name|Child")]
        [Arguments(@"Parent+Generic`1[[Outer+Arg, Asm, Version=1.0.0.0]]", @"Parent|Generic`1[[Outer+Arg, Asm, Version=1.0.0.0]]")]
        [Arguments(@"Trailing\", @"Trailing\")]
        public void SplitNestingLevels_should_split_only_on_unescaped_plus_before_generic_arguments(string input, string expected)
        {
            string.Join("|", Config.SplitNestingLevels(input)).Should().Be(expected);
        }
    }
}
