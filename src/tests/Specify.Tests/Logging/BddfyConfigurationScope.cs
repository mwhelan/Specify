using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TestStack.BDDfy;
using TestStack.BDDfy.Configuration;

namespace Specify.Tests.Logging
{
    /// <summary>
    /// BDDfy keeps its configuration in static state, and initialising a bootstrapper adds processors,
    /// report writers and step scanners to it. BDDfy has no way to remove them, so this scope copies the
    /// lists when it starts and puts them back when it is disposed. Without it, every bootstrapper a test
    /// initialises would leave a scenario logging processor behind for the tests that follow.
    /// </summary>
    internal sealed class BddfyConfigurationScope : IDisposable
    {
        private readonly List<(IList List, object[] Items)> _savedLists = new List<(IList, object[])>();
        private readonly Func<IStoryMetadataScanner> _storyMetadataScanner;

        public BddfyConfigurationScope()
        {
            Save(Configurator.Processors, "_addedProcessors");
            Save(Configurator.BatchProcessors, "_addedProcessors");
            Save(Configurator.Scanners, "_addedStepScanners");
            _storyMetadataScanner = Configurator.Scanners.StoryMetadataScanner;
        }

        public void Dispose()
        {
            foreach (var (list, items) in _savedLists)
            {
                list.Clear();
                foreach (var item in items)
                {
                    list.Add(item);
                }
            }

            Configurator.Scanners.StoryMetadataScanner = _storyMetadataScanner;
        }

        private void Save(object owner, string fieldName)
        {
            var field = owner.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
                        ?? throw new InvalidOperationException(
                            $"BDDfy's {owner.GetType().Name} no longer has a field named {fieldName}.");
            var list = (IList)field.GetValue(owner);
            var items = new object[list.Count];
            list.CopyTo(items, 0);
            _savedLists.Add((list, items));
        }
    }
}
