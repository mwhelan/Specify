using System;
using NSubstitute;
using AwesomeAssertions;
using Specify.Configuration;
using Specify.Tests.Stubs;
using TestStack.BDDfy;
using TestStack.BDDfy.Configuration;
using TestStack.BDDfy.Reporters;

namespace Specify.Tests.Configuration
{
    [NotInParallel]
    public class BddfyTestEngineTests
    {
        private Func<IStoryMetadataScanner> _storyMetadataScanner;
        private BddfyTestEngine SUT;

        [Before(Test)]
        public void SetUp()
        {
            SUT = new BddfyTestEngine();
            _storyMetadataScanner = Configurator.Scanners.StoryMetadataScanner;
        }

        [After(Test)]
        public void RestoreTheStoryMetadataScanner()
        {
            Configurator.Scanners.StoryMetadataScanner = _storyMetadataScanner;
        }

        [Test]
        public void should_handle_specification_with_examples()
        {
            var spec = new StubUserStoryScenarioForWithExamples();

            SUT.Execute(spec);

            spec.ExamplesWasCalled.Should().Be(2);
        }

        [Test]
        public void should_handle_specification_without_examples()
        {
            Configurator.Scanners.StoryMetadataScanner = () => Substitute.For<IStoryMetadataScanner>();
            var spec = Substitute.For<IScenario>();

            SUT.Execute(spec);

            spec.Received().BDDfy();
        }
    }
}