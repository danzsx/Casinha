using System;
using System.IO;

namespace Casinha.Persistence
{
    /// <summary>
    /// Escrita atômica preservada da alfa: grava .tmp, valida relendo o arquivo e substitui com backup .bak.
    /// </summary>
    public static class AtomicFileIO
    {
        public static void WriteValidated(string path, string content, Action<string> validateFile)
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            string tmp = path + ".tmp";
            File.WriteAllText(tmp, content);
            try
            {
                validateFile?.Invoke(tmp);
            }
            catch
            {
                try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
                throw;
            }

            if (File.Exists(path))
                File.Replace(tmp, path, path + ".bak");
            else
                File.Move(tmp, path);
        }
    }
}
