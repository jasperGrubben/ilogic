using MyInventorLogic.Core;
using System.IO;

namespace MyInventorLogic.Blokje
{
    public class BlokData
    {
        public readonly string TemplatePath =
            @"L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\blokje.ipt";
        public readonly string OutputDir =
            @"L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\blokje";

        public bool Validate()
        {
            if (!Files.Exists(TemplatePath))
            {
                AppLog.Show("Block template is missing: " + TemplatePath);
                return false;
            }
            return true;
        }
    }

    public static class SaveIpt
    {
        public static void SaveCopy(Input model, BlokData data)
        {
            Directory.CreateDirectory(data.OutputDir);
            string outputPath = Path.Combine(data.OutputDir, NumberHelper.BlockFileKey(model) + ".ipt");

            if (!Files.Exists(outputPath))
                Files.CopyTemplate(data.TemplatePath, outputPath);
            else
                Files.Unlock(outputPath);

            Inventor.PartDocument partDoc =
                (Inventor.PartDocument)AppLog.ThisApp.Documents.Open(outputPath, false);
            try
            {
                Inventor.Parameters parameters = partDoc.ComponentDefinition.Parameters;
                parameters["Lengte"].Expression = NumberHelper.MmText(model.InputLength);
                parameters["Breedte"].Expression = NumberHelper.MmText(model.InputWidth);
                parameters["Hoogte"].Expression = NumberHelper.MmText(model.InputHeight);

                Files.CheckWritable(outputPath);
                partDoc.Update();
                partDoc.Save();
                AppLog.Info("Saved block: " + outputPath);
            }
            finally
            {
                partDoc.Close(true);
            }
        }
    }
}