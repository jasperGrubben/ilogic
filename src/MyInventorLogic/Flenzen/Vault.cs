using MyInventorLogic.Core;

namespace MyInventorLogic.Flenzen
{
    public static class Vault
    {
        // vault item handling
        // DISABLE 1/2 Vault.cs / Compair.cs
        public static bool CheckOutFile(string filePath)
            => Execute(filePath, "VaultCheckoutTop");

        // public static bool CheckInFile(string filePath)
        //     => Execute(filePath, "VaultCheckinTop");

        // execute the Vault command
        private static bool Execute(string filePath, string commandId)
        {
            try
            {
                Inventor.Document document = AppLog.ThisApp.Documents.Open(filePath, true);
                document.Activate();
                Inventor.ControlDefinition definition =
                    AppLog.ThisApp.CommandManager.ControlDefinitions.Item(commandId);
                if (!definition.Enabled)
                {
                    AppLog.Error(commandId + " is not enabled for: " + filePath);
                    return false;
                }
                definition.Execute2(true);
                return true;
            }
            catch (System.Exception ex)
            {
                AppLog.Error(commandId + " failed: " + filePath + " - " + ex.Message);
                return false;
            }
        }
    }
}
