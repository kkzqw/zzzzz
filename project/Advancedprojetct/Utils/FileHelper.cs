using System;
using System.IO;

namespace AdvancedStealer.Utils
{
    public static class FileHelper
    {
        /// <summary>
        /// Cria uma cópia de um arquivo em uma pasta temporária para evitar erros de 'File in use'.
        /// </summary>
        public static string CopyToTemp(string sourcePath, string fileName)
        {
            try
            {
                if (!File.Exists(sourcePath)) return null;

                string tempDir = Path.GetTempPath();
                string destPath = Path.Combine(tempDir, fileName);
                
                File.Copy(sourcePath, destPath, true);
                return destPath;
            }
            catch
            {
                return null;
            }
        }

        public static void DeleteFile(string path)
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch { }
        }
    }
}
