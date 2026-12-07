using MyInventorLogic.Core;
using MyInventorLogic.Flenzen;
using MyInventorLogic.Blokje;

namespace MyInventorLogic
{
    // Entry point for the iLogic shims. The shim reads parameters and calls Run.
    public static class Bootstrap
    {
        //voorbeeld 2
        public static void Run(string typeName, Input model)
        {
            var host = new RuleHost();
            host.Register("Flenzen", FlensRunner.Handle);
            host.Register("Blokje", BlokRunner.Handle);
            host.Run(typeName, model);
        }
    }
}
