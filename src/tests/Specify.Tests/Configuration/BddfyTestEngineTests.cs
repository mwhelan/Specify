using System;
using NSubstitute;
using AwesomeAssertions;
using Specify.Configuration;
using Specify.Tests.Logging;
using Specify.Tests.Stubs;
using TestStack.BDDfy;
using TestStack.BDDfy.Configuration;
using TestStack.BDDfy.Reporters;

namespace Specify.Tests.Configuration
{
    [NotInParallel]
    public class BddfyTestEngineTests
    {
        [Test]
        public void should_handle_specification_with_examples()
        {
            var spec = new StubUserStoryScenarioForWithExamples();
            var sut = new BddfyTestEngine();

            sut.Execute(spec);

            spec.ExamplesWasCalled.Should().Be(2);
        }

        [Test]
        public void should_handle_specification_without_examples()
        {
            using var bddfy = new BddfyConfigurationScope();
            Configurator.Scanners.StoryMetadataScanner = () => Substitute.For<IStoryMetadataScanner>();
            var spec = Substitute.For<IScenario>();
            var sut = new BddfyTestEngine();

            sut.Execute(spec);

            spec.Received().BDDfy();
        }
    }
}