using AwesomeAssertions;
using Specify.Tests.Stubs;

namespace Specify.Tests.Stories
{
    public class UserStoryTests
    {
        private WithdrawCashUserStory SUT;
        
        [Before(Test)]
        public void SetUp()
        {
            SUT = new WithdrawCashUserStory();
        }

        [Test]
        public void should_have_default_title_prefix_if_none_is_provided()
        {
            SUT.TitlePrefix.Should().Be("Story: ");
        }

        [Test]
        public void should_return_overridden_properties()
        {
            SUT.AsA.Should().Be("As an Account Holder");
        }

        [Test]
        public void should_provide_omitted_clause_prefixes()
        {
            SUT.IWant.Should().StartWithEquivalentOf("I want");
        }

        [Test]
        public void should_allow_omitting_clauses()
        {
            SUT.SoThat.Should().BeNull();
        }

        [Test]
        public void should_be_able_to_set_title_and_title_prefix()
        {
            var sut = new TicTacToeUserStory();
            sut.Title.Should().Be("Tic Tac Toe Story");
            sut.TitlePrefix.Should().Be("User Story 1:");
        }
    }
}
