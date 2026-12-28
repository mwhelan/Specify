using AwesomeAssertions;
using Specify.Stories;
using Specify.Tests.Stubs;

namespace Specify.Tests.Stories
{
    public class ValueStoryTests
    {
        private ValueStory SUT;

        [Test]
        public void should_have_default_title_prefix_if_none_is_provided()
        {
            SUT = new WithdrawCashValueStory();
            SUT.TitlePrefix.Should().Be("Story: ");
        }

        [Test]
        public void should_return_overridden_properties()
        {
            SUT = new TicTacToeValueStory();
            SUT.AsA.Should().Be("As a player");
            SUT.IWant.Should().Be("I want to have a tic tac toe game");
        }

        [Test]
        public void should_provide_omitted_clause_prefixes()
        {
            SUT = new TicTacToeValueStory();
            SUT.InOrderTo.Should().Be("In order to waste some time!");
        }

        [Test]
        public void should_allow_omitting_clauses()
        {
            SUT = new WithdrawCashValueStory();
            SUT.InOrderTo.Should().BeNull();
        }

        [Test]
        public void should_be_able_to_set_title_and_title_prefix()
        {
            SUT = new TicTacToeValueStory();
            SUT.Title.Should().Be("Tic Tac Toe Story");
            SUT.TitlePrefix.Should().Be("User Story 1:");
        }
    }
}