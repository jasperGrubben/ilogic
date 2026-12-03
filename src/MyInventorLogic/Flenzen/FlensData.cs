using MyInventorLogic.Core;

namespace MyInventorLogic.Flenzen
{
    // Flenzen feature: paths for the templates and output files.
    public class FlensData
    {
        // X/Y and output locations
        public readonly string TemplateX = @"C:\Vault workspace\Inventor\CONCEPT\Flenzen\4losse\Kant2.ipt";
        public readonly string TemplateY = @"C:\Vault workspace\Inventor\CONCEPT\Flenzen\4losse\Kant1.ipt";
        public readonly string OutputDir = @"C:\Vault Workspace\Inventor\CONCEPT\Flenzen\tests";

        // Validate the input and pass the templates through
        public bool Validate(Input model)
        {
            if (model.IsSquare)
            {
                if (!Files.Exists(TemplateX))
                {
                    AppLog.Show("X-template is missing: " + TemplateX);
                    return false;
                }
            }
            else if (!Files.Exists(TemplateX) || !Files.Exists(TemplateY))
            {
                AppLog.Show("One or both IPT template files are missing.");
                return false;
            }

            if (!System.IO.Directory.Exists(OutputDir))
            {
                AppLog.Show("Output folder does not exist: " + OutputDir);
                return false;
            }
            return true;
        }
    }
}
