using MyInventorLogic.Core;
using MyInventorLogic.Flenzen;

namespace MyInventorLogic
{
    // Entry point for the iLogic shims. The shim reads parameters and calls Run.
    public static class Bootstrap
    {
        public static void Run(string typeName, Input model)
        {
            var host = new RuleHost();
            RegisterFeatures(host);
            host.Run(typeName, model);
        }

        // nieuwe features hier registreren
        private static void RegisterFeatures(RuleHost host)
        {
            host.Register("Flenzen", FlensRunner.Handle);
        }
    }
}
