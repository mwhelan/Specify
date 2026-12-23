using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace Specify.Configuration
{
    internal class ScenarioRunner
    {
        private readonly ITestEngine _testEngine;
        private IEnumerable<IPerApplicationAction> _actions;

        public ScenarioRunner(IBootstrapSpecify configuration, ITestEngine testEngine)
        {
            Configuration = configuration;
            _testEngine = testEngine;
        }

        public void Execute<TSut>(IScenario<TSut> testObject, string scenarioTitle = null) where TSut : class
        {
            testObject.SetContainer(Configuration.ApplicationContainer);
            _testEngine.Execute(testObject);
        }

        public void BeforeAllScenarios(Action initialised = null)
        {
            // Initialising gives Specify's logging gateway the bootstrapper's logger factory, so log after it.
            Configuration.InitializeSpecify();
            initialised?.Invoke();

            this.Log().LogDebug("BeforeAllScenarios");

            _actions = Configuration.ApplicationContainer.GetMultiple<IPerApplicationAction>();
            foreach (var action in _actions.OrderBy(x => x.Order))
            {
                this.Log().LogDebug("Executing {PerApplicationAction} PerApplication Before action", action.GetType().Name);
                action.Before();
            }
        }

        public void AfterAllScenarios()
        {
            this.Log().LogDebug("AfterAllScenarios");

            if (_actions == null)
            {
                return;
            }

            foreach (var action in _actions.OrderByDescending(x => x.Order))
            {
                this.Log().LogDebug("Executing {PerApplicationAction} PerApplication After action", action.GetType().Name);
                action.After();
            }

            Configuration.ApplicationContainer.Dispose();
        }

        internal IBootstrapSpecify Configuration { get; set; }
    }
}