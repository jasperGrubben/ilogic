using System.Collections.Generic;
using System;

namespace MyInventorLogic.Core
{
    // Framework: type dispatch. Features register a runner per type name.
    public delegate void TypeRunner(Input model);

    public class RuleHost
    {
        private readonly Dictionary<string, TypeRunner> _runners =
            new Dictionary<string, TypeRunner>(StringComparer.OrdinalIgnoreCase);

        public void Register(string typeName, TypeRunner runner)
            => _runners[typeName] = runner;

        public void Run(string typeName, Input model)
        {
            if (!_runners.TryGetValue(typeName, out TypeRunner runner))
            {
                AppLog.Show("Onbekend type: " + typeName);
                return;
            }
            runner(model);
        }
    }
}
