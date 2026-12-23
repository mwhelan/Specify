using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Shouldly;
using TestStack.BDDfy;

namespace Specify.IntegrationTests.Scenarios
{
    public class ScenarioWithExamplesRunThroughSpecify
    {
        [Test]
        public void each_example_runs_on_the_same_scenario_with_its_own_subject_and_container()
        {
            ExampleResource.Events.Clear();
            ScenarioWithExamples.TimesConstructed = 0;
            var scenario = new ScenarioWithExamples();

            scenario.Specify();

            var rows = scenario.Rows;
            rows.ShouldSatisfyAllConditions(
                () => scenario.Steps.ShouldBe(new[]
                {
                    "Given first 1", "When first 1", "Then first 1",
                    "Given second 2", "When second 2", "Then second 2",
                    "Given third 3", "When third 3", "Then third 3"
                }),
                () => ScenarioWithExamples.TimesConstructed.ShouldBe(1),
                () => rows.Select(x => x.Scenario).ShouldAllBe(x => ReferenceEquals(x, scenario)),
                () => rows.Select(x => x.Subject).Distinct().Count().ShouldBe(3),
                () => rows.Select(x => x.Dependency).Distinct().Count().ShouldBe(3),
                () => rows.Select(x => x.Resource).Distinct().Count().ShouldBe(3),
                () => rows.ShouldAllBe(x => ReferenceEquals(x.Subject.Dependency, x.Dependency)),
                () => rows.ShouldAllBe(x => ReferenceEquals(x.Subject.Resource, x.Resource)),
                () => rows.Select(x => x.Resource.TimesDisposed).ShouldBe(new[] { 1, 1, 1 }),
                () => ExampleResource.Events.ShouldBe(new[]
                {
                    "subject created", "resource disposed",
                    "subject created", "resource disposed",
                    "subject created", "resource disposed"
                }),
                () => rows.Select(x => x.TestCaseNumber).ShouldBe(new[] { 1, 2, 3 }));
        }

        public interface IExampleDependency
        {
        }

        public class ExampleResource : IDisposable
        {
            public static readonly List<string> Events = new List<string>();

            public int TimesDisposed { get; private set; }

            public void Dispose()
            {
                TimesDisposed++;
                Events.Add("resource disposed");
            }
        }

        public class ExampleSubject
        {
            public ExampleSubject(IExampleDependency dependency, ExampleResource resource)
            {
                Dependency = dependency;
                Resource = resource;
                ExampleResource.Events.Add("subject created");
            }

            public IExampleDependency Dependency { get; }
            public ExampleResource Resource { get; }
        }

        public class Row
        {
            public ScenarioWithExamples Scenario { get; set; }
            public ExampleSubject Subject { get; set; }
            public IExampleDependency Dependency { get; set; }
            public ExampleResource Resource { get; set; }
            public int TestCaseNumber { get; set; }
        }

        public class ScenarioWithExamples : ScenarioFor<ExampleSubject>
        {
            public static int TimesConstructed;

            public ScenarioWithExamples()
            {
                TimesConstructed++;
                Examples = new ExampleTable("Name", "Count")
                {
                    { "first", 1 },
                    { "second", 2 },
                    { "third", 3 }
                };
            }

            public List<string> Steps { get; } = new List<string>();
            public List<Row> Rows { get; } = new List<Row>();

            public void GivenTheRow(string name, int count)
            {
                Steps.Add($"Given {name} {count}");
            }

            public void WhenTheSubjectIsUsed(string name, int count)
            {
                Steps.Add($"When {name} {count}");
                Rows.Add(new Row
                {
                    Scenario = this,
                    Subject = SUT,
                    Dependency = The<IExampleDependency>(),
                    Resource = The<ExampleResource>(),
                    TestCaseNumber = TestCaseNumber
                });
            }

            public void ThenItHasTheRow(string name, int count)
            {
                Steps.Add($"Then {name} {count}");
            }
        }
    }
}
