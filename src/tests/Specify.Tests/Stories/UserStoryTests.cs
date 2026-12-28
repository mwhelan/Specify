using AwesomeAssertions;
using Specify.Stories;
using Specify.Tests.Stubs;

namespace Specify.Tests.Stories
{
    public class UserStoryTests
    {
        private UserStory SUT;

        [Test]
        public void should_have_default_title_prefix_if_none_is_provided()
        {
            SUT = new WithdrawCashUserStory();
            SUT.TitlePrefix.Should().Be("Story: ");
        }

        [Test]
        public void should_return_overridden_properties()
        {
            SUT = new WithdrawCashUserStory();
            SUT.AsA.Should().Be("As an Account Holder");
        }

        [Test]
        public void should_provide_omitted_clause_prefixes()
        {
            SUT = new WithdrawCashUserStory();
            SUT.IWant.Should().StartWithEquivalentOf("I want");
        }

        [Test]
        public void should_allow_omitting_clauses()
        {
            SUT = new WithdrawCashUserStory();
            SUT.SoThat.Should().BeNull();
        }

        [Test]
        public void should_be_able_to_set_title_and_title_prefix()
        {
            SUT = new TicTacToeUserStory();
            SUT.Title.Should().Be("Tic Tac Toe Story");
            SUT.TitlePrefix.Should().Be("User Story 1:");
        }
    }
}
