namespace MyInventorLogic.Core
{
    // Framework file helpers: existence, Vault read-only handling, template copy.
    public static class Files
    {
        public static bool Exists(string filePath)
            => System.IO.File.Exists(filePath);

        // checked in by Vault = read-only on disk
        public static bool IsLocked(string filePath)
        {
            var attributes = System.IO.File.GetAttributes(filePath);
            return (attributes & System.IO.FileAttributes.ReadOnly) != 0;
        }

        public static void Unlock(string filePath)
        {
            if (!Exists(filePath)) return;
            var attributes = System.IO.File.GetAttributes(filePath);
            if ((attributes & System.IO.FileAttributes.ReadOnly) != 0)
                System.IO.File.SetAttributes(filePath, attributes & ~System.IO.FileAttributes.ReadOnly);
        }

        public static void CheckWritable(string filePath)
        {
            if (!Exists(filePath)) return;
            if (IsLocked(filePath))
                throw new System.IO.IOException("The IPT file is read-only: " + filePath);
        }

        public static void CopyTemplate(string template, string target)
        {
            System.IO.File.Copy(template, target, false);
            Unlock(target);
        }
    }
}
