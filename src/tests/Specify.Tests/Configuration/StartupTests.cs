using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DryIoc;
using NUnit.Framework;
using Shouldly;
using Specify.Configuration;
using Specify.Exceptions;
using Specify.Tests.Logging;
using Specify.Tests.Stubs;

namespace Specify.Tests.Configuration
{
    [TestFixture]
    public class StartupTests
    {
        private const string AssemblyName = "Some.Test.Assembly";

        private BddfyConfigurationScope _bddfy;
        private ConfigurationRegistry _registry;

        [SetUp]
        public void SetUp()
        {
            _bddfy = new BddfyConfigurationScope();
            _registry = new ConfigurationRegistry();
            RecordingConfiguration.Reset();
        }

        [TearDown]
        public void TearDown()
        {
            _bddfy.Dispose();
        }

        [Test]
        public void the_one_configuration_class_is_used_and_its_Before_actions_run_once()
        {
            var sut = StartupFor(typeof(Dependency1), typeof(RecordingConfiguration));

            var first = sut.Runner;
            var second = sut.Runner;

            first.Configuration.ShouldBeOfType<RecordingConfiguration>();
            second.ShouldBeSameAs(first);
            RecordingConfiguration.BeforeActionsRun.ShouldBe(1);
            _registry.Single().ShouldBeSameAs(first.Configuration);
        }

        [Test]
        public void DefaultBootstrapper_is_used_when_there_is_no_configuration_class()
        {
            var sut = StartupFor(typeof(Dependency1));

            sut.Runner.Configuration.ShouldBeOfType<DefaultBootstrapper>();
        }

        [TestCase(typeof(IBootstrapSpecify))]
        [TestCase(typeof(BootstrapperBase))]
        [TestCase(typeof(ConfigurationWithoutAParameterlessConstructor))]
        public void a_type_that_cannot_be_constructed_is_not_a_configuration_class(Type type)
        {
            TestAssemblyStartup.FindConfigurationType(new[] { type })
                .ShouldBe(typeof(DefaultBootstrapper));
        }

        [Test]
        public void any_implementation_of_IBootstrapSpecify_is_a_configuration_class()
        {
            TestAssemblyStartup.FindConfigurationType(new[] { typeof(LoggingTestBootstrapper) })
                .ShouldBe(typeof(LoggingTestBootstrapper));
        }

        [Test]
        public void two_configuration_classes_are_an_error_naming_both()
        {
            var sut = StartupFor(typeof(RecordingConfiguration), typeof(LoggingTestBootstrapper));

            var exception = Should.Throw<SpecifyStartupException>(() => { var _ = sut.Runner; });

            exception.Message.ShouldContain(AssemblyName);
            exception.Message.ShouldContain("Only one configuration class is allowed");
            exception.Message.ShouldContain(typeof(RecordingConfiguration).FullName);
            exception.Message.ShouldContain(typeof(LoggingTestBootstrapper).FullName);
        }

        [TestCase(typeof(ThrowingConstructor))]
        [TestCase(typeof(ThrowingInitialisation))]
        [TestCase(typeof(ThrowingBeforeAction))]
        public void a_failure_carries_its_cause_and_start_up_is_not_retried(Type configurationType)
        {
            var sut = StartupFor(configurationType);

            var first = Should.Throw<SpecifyStartupException>(() => { var _ = sut.Runner; });
            var second = Should.Throw<SpecifyStartupException>(() => { var _ = sut.Runner; });

            first.Message.ShouldContain(AssemblyName);
            first.Message.ShouldContain(configurationType.FullName);
            first.Message.ShouldContain("InvalidOperationException");
            first.Message.ShouldContain("boom");
            first.InnerException.ShouldBeOfType<InvalidOperationException>();
            second.ShouldBeSameAs(first);
            RecordingConfiguration.Constructions.ShouldBe(1);
            _registry.All().ShouldBeEmpty();
        }

        [Test]
        public void a_configuration_instance_that_fails_to_initialise_is_reported_the_same_way()
        {
            var sut = new TestAssemblyStartup(AssemblyName, new ThrowingInitialisation(), _registry);

            var exception = Should.Throw<SpecifyStartupException>(() => { var _ = sut.Runner; });

            exception.Message.ShouldContain(typeof(ThrowingInitialisation).FullName);
            exception.InnerException.Message.ShouldBe("boom");
        }

        [Test]
        public void a_configuration_class_in_a_referenced_library_is_not_found()
        {
            // This assembly references Specify.Autofac, which holds a public configuration class, and declares none.
            var runner = Host.Start(GetType().Assembly);

            runner.Configuration.ShouldBeOfType<DefaultBootstrapper>();
        }

        [Test]
        public void tests_that_arrive_together_start_Specify_once()
        {
            var sut = StartupFor(typeof(RecordingConfiguration));
            using var allReady = new Barrier(20);

            var tasks = Enumerable.Range(0, 20)
                .Select(_ => Task.Factory.StartNew(() =>
                {
                    allReady.SignalAndWait();
                    return sut.Runner;
                }, TaskCreationOptions.LongRunning))
                .ToArray();
            Task.WaitAll(tasks);

            tasks.Select(x => x.Result).Distinct().Count().ShouldBe(1);
            RecordingConfiguration.Constructions.ShouldBe(1);
            RecordingConfiguration.BeforeActionsRun.ShouldBe(1);
        }

        [Test]
        public void tests_from_one_assembly_that_arrive_together_share_one_start_up()
        {
            var sut = new TestAssemblyStartups(_registry, _ => new[] { typeof(RecordingConfiguration) });
            using var allReady = new Barrier(20);

            var tasks = Enumerable.Range(0, 20)
                .Select(_ => Task.Factory.StartNew(() =>
                {
                    allReady.SignalAndWait();
                    return sut.For(GetType().Assembly).Runner;
                }, TaskCreationOptions.LongRunning))
                .ToArray();
            Task.WaitAll(tasks);

            tasks.Select(x => x.Result).Distinct().Count().ShouldBe(1);
            RecordingConfiguration.Constructions.ShouldBe(1);
            RecordingConfiguration.BeforeActionsRun.ShouldBe(1);
        }

        [Test]
        public void there_is_no_single_configuration_before_start_up()
        {
            Should.Throw<InvalidOperationException>(() => _registry.Single())
                .Message.ShouldContain("has not started");
        }

        [Test]
        public void there_is_no_single_configuration_when_two_assemblies_have_started()
        {
            _registry.Add(new DefaultBootstrapper());
            _registry.Add(new DefaultBootstrapper());

            Should.Throw<InvalidOperationException>(() => _registry.Single())
                .Message.ShouldContain("more than one test assembly");
        }

        [Test]
        public void the_After_actions_can_be_run_when_start_up_never_completed()
        {
            var runner = new ScenarioRunner(new DefaultBootstrapper(), new BddfyTestEngine());

            Should.NotThrow(() => runner.AfterAllScenarios());
        }

        [Test]
        public void a_test_can_be_torn_down_when_its_set_up_failed()
        {
            var test = new NeverSetUp();

            Should.NotThrow(() => test.BaseTearDown());
        }

        private TestAssemblyStartup StartupFor(params Type[] types)
        {
            return new TestAssemblyStartup(AssemblyName, () => types, _registry);
        }

        private class NeverSetUp : Specify.TestsFor<Dependency1>
        {
        }

        private static class CountingConstructions
        {
            private static int _total;

            public static int Total => _total;
            public static void Count() => Interlocked.Increment(ref _total);
            public static void Reset() => _total = 0;
        }

        private class RecordingConfiguration : DefaultBootstrapper
        {
            private static int _beforeActionsRun;

            public static int Constructions => CountingConstructions.Total;
            public static int BeforeActionsRun => _beforeActionsRun;

            public RecordingConfiguration()
            {
                CountingConstructions.Count();
            }

            public static void Reset()
            {
                CountingConstructions.Reset();
                _beforeActionsRun = 0;
            }

            public override void ConfigureContainer(Container container)
            {
                container.RegisterInstance<IPerApplicationAction>(
                    new DelegateAction(() => Interlocked.Increment(ref _beforeActionsRun)));
            }
        }

        private class ThrowingConstructor : DefaultBootstrapper
        {
            public ThrowingConstructor()
            {
                CountingConstructions.Count();
                throw new InvalidOperationException("boom");
            }
        }

        private class ThrowingInitialisation : DefaultBootstrapper
        {
            public ThrowingInitialisation()
            {
                CountingConstructions.Count();
            }

            public override void ConfigureContainer(Container container)
            {
                throw new InvalidOperationException("boom");
            }
        }

        private class ThrowingBeforeAction : DefaultBootstrapper
        {
            public ThrowingBeforeAction()
            {
                CountingConstructions.Count();
            }

            public override void ConfigureContainer(Container container)
            {
                container.RegisterInstance<IPerApplicationAction>(
                    new DelegateAction(() => throw new InvalidOperationException("boom")));
            }
        }

        private class ConfigurationWithoutAParameterlessConstructor : DefaultBootstrapper
        {
            public ConfigurationWithoutAParameterlessConstructor(int value)
            {
            }
        }

        private class DelegateAction : IPerApplicationAction
        {
            private readonly Action _before;

            public DelegateAction(Action before)
            {
                _before = before;
            }

            public void Before() => _before();

            public void After()
            {
            }

            public int Order { get; set; }
        }
    }
}
