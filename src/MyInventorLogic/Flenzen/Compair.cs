using MyInventorLogic.Core;
using System;

namespace MyInventorLogic.Flenzen
{
    public static class Compair
    {
        // de functie die de uitwisseling doet
        public static bool ProcessTask(PartTask task)
        {
            BuildOutputPath(task);

            if (!FindOccurrence(task))
            {
                AppLog.Show("Occurrence not found: " + task.PartName);
                return false;
            }

            try
            {
                if (!PrepareFile(task)) return false;
                ConfigurePart(task);
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Error("Error for " + task.PartName + ": " + ex);
                AppLog.Show("Error for " + task.PartName + ":\r\n" + ex.Message);
                return false;
            }
        }

        private static void BuildOutputPath(PartTask task)
        {
            string fileName = NumberHelper.FileKey(task.Model) + ".ipt";
            task.OutputPath = System.IO.Path.Combine(task.OutputFolder, fileName);
        }

        private static bool FindOccurrence(PartTask task)
        {
            foreach (string candidate in Candidates(task.PartName))
            {
                foreach (Inventor.ComponentOccurrence occ in task.Asm.ComponentDefinition.Occurrences)
                {
                    if (NameMatches(occ.Name, candidate))
                    {
                        task.OccurrenceName = occ.Name;
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool NameMatches(string occName, string partName)
            => occName == partName || occName.StartsWith(partName + ":", StringComparison.Ordinal);

        // X en Y zijn uitwisselbaar: zoek ook de andere kant op
        internal static string[] Candidates(string partName)
        {
            if (partName.EndsWith("X", StringComparison.OrdinalIgnoreCase))
                return new[] { partName, partName.Substring(0, partName.Length - 1) + "Y" };
            if (partName.EndsWith("Y", StringComparison.OrdinalIgnoreCase))
                return new[] { partName, partName.Substring(0, partName.Length - 1) + "X" };
            return new[] { partName };
        }

        // kopieer template of check uit uit Vault
        private static bool PrepareFile(PartTask task)
        {
            if (!Files.Exists(task.OutputPath))
            {
                Files.CopyTemplate(task.TemplatePath, task.OutputPath);
                AppLog.Info("New IPT created: " + task.OutputPath);
                return true;
            }
            if (!Files.IsLocked(task.OutputPath)) return true;
            // Disabled 2/2 Vault.cs / Compair.cs
            //if (!Vault.CheckOutFile(task.OutputPath))
            //{
            //    AppLog.Show("Checkout failed: " + task.OutputPath);
            //    return false;
            //}
            return true;
        }

        private static void ConfigurePart(PartTask task)
        {
            Inventor.PartDocument partDoc = null;
            try
            {
                partDoc = (Inventor.PartDocument)AppLog.ThisApp.Documents.Open(task.OutputPath, false);
                ApplySettings(partDoc, task);
                Files.CheckWritable(task.OutputPath);
                partDoc.Update();
                partDoc.Save();
                AppLog.Info("Saved: " + task.OutputPath);
                partDoc.Close(true);
            }
            catch
            {
                if (partDoc != null)
                {
                    try { partDoc.Close(false); } catch { }
                }
                throw;
            }
        }

        private static void ApplySettings(Inventor.PartDocument partDoc, PartTask task)
        {
            Inventor.Parameters parameters = partDoc.ComponentDefinition.Parameters;
            foreach (ParameterValue setting in task.Settings)
                parameters[setting.Name].Expression = NumberHelper.MmText(setting.Value);
        }
    }
}
