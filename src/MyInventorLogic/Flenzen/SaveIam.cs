using MyInventorLogic.Core;
using System;
using System.Globalization;

namespace MyInventorLogic.Flenzen
{
    public static class SaveIam
    {
        // copieren en opnieuw opslaan
        public static void SaveCopy(Inventor.AssemblyDocument asm, PartTask task)
        {
            string outputFolder = task.OutputFolder;
            if (string.IsNullOrWhiteSpace(outputFolder))
                throw new ArgumentException("Output folder is required.");
            if (!System.IO.Directory.Exists(outputFolder))
                System.IO.Directory.CreateDirectory(outputFolder);

            string copyPath = TargetPath(task);

            if (System.IO.File.Exists(copyPath))
            {
                UpdateCopy(copyPath, task.Model);
                return;
            }

            asm.SaveAs(copyPath, false);
            UpdateCopy(copyPath, task.Model);

            // CheckInCopy(copyPath); // nog niet actief
        }

        // bestandsnaam van de assembly copie
        private static string TargetPath(PartTask task)
            => System.IO.Path.Combine(task.OutputFolder,
                "Samenstelling_" + NumberHelper.FileKey(task.Model) + ".iam");

        // de gecopieerde bijwerken
        private static void UpdateCopy(string copyTarget, Input model)
        {
            Inventor.AssemblyDocument copiedAsm = null;
            try
            {
                copiedAsm = (Inventor.AssemblyDocument)AppLog.ThisApp.Documents.Open(copyTarget, false);
                ApplyModel(copiedAsm, model);
                copiedAsm.Update();
                copiedAsm.Save();
                AppLog.Info("Saved assembly copy: " + copyTarget);
            }
            // mogelijk alleen geldig bij het bewerken in het nieuwe bestand. Oplossing is uitchecken.
            catch (Exception ex) when (ex.HResult == unchecked((int)0x80004005))
            {
                AppLog.Info("Inventor save failed with E_FAIL; skipping save to avoid corrupt state.");
            }
            finally
            {
                if (copiedAsm != null) copiedAsm.Close(true);
            }
        }

        // aanpassing in de file zelf
        private static void ApplyModel(Inventor.AssemblyDocument asmDoc, Input model)
        {
            foreach (ParameterValue setting in MapModel(model))
                SetParameter(asmDoc, setting);
        }

        // Oplossing van glitch kan een bestaande niet vinden
        private static void SetParameter(Inventor.AssemblyDocument asmDoc, ParameterValue setting)
        {
            try
            {
                asmDoc.ComponentDefinition.Parameters.Item(setting.Name).Expression =
                    setting.Value.ToString(CultureInfo.CurrentCulture) + " mm";
            }
            catch
            {
                // ignore if not found
            }
        }

        // functies van ingegeven naar model.
        private static ParameterValue[] MapModel(Input model)
        {
            return new[]
            {
                new ParameterValue("InputLengte", model.InputLength),
                new ParameterValue("InputBreedte", model.InputWidth),
                new ParameterValue("InputFlensHoogte", model.InputFlangeHeight),
                new ParameterValue("InputFlensBreedte", model.InputFlangeWidth),
                new ParameterValue("InputGatDia", model.InputHoleDiameter)
            };
        }
    }
}
