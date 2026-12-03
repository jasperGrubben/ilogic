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
            host.Run(typeName, model);
            switch (typeName)
            {
                case "flezen":
                    FlenzenRegister(host);
                    break;
                case "blokje":
                    BlokRegister(host);
                    break;
            }                
        }

        // nieuwe features hier registreren
        //Intakes
        private static void FlenzenRegister(RuleHost host)
        {
            host.Register("Flenzen", FlensRunner.Handle);
        }
        private static void BlokRegister(RuleHost host)
        {
            host.Register("Blokje", BlokRunner.Handle);
        }
    }
}
