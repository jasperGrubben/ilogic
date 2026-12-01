using Inventor;

namespace MyInventorLogic
{
    // Entry point called from iLogic shims.
    // One public static method per rule, max 2 arguments.
    public static class RuleRunner
    {
        public static void Run(Document doc)
        {
            var part = (PartDocument)doc;
            var defs = part.ComponentDefinition.Parameters;

            // Internal units: cm and cm^2.
            double widthCm = Params.GetUser(defs, "Width");
            double depthCm = Params.GetUser(defs, "Depth");

            double areaCm2 = widthCm * depthCm;

            Params.SetUser(defs, "PlateArea", areaCm2);
        }
    }
}
