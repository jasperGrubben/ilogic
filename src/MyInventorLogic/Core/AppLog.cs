using System.Windows.Forms;
// w3schools + stack overflow
namespace MyInventorLogic.Core
{
    // App state en logging. Geen iLogic Logger: DLL context, dus eigen logfuncties.
    public static class AppLog
    {
        public static Inventor.Application ThisApp;

        public static void Info(string message)
            => System.Diagnostics.Debug.WriteLine("[INFO] " + message);

        public static void Error(string message)
            => System.Diagnostics.Debug.WriteLine("[ERROR] " + message);

        public static void Show(string message)
            => MessageBox.Show(message);
    }
}
