using System;
using System.IO;
using System.Linq;
using UnityEngine;
using Casinha.Core;

namespace Casinha.Persistence
{
    public sealed class SlotSummary
    {
        public int SlotIndex;
        public string DisplayTitle;
        public bool HasAnySave;
        public bool NeedsRecovery;
    }

    /// <summary>
    /// Repositório de salvamento com leitura transparente v1/v2, escrita atômica .tmp/.bak
    /// e cache de cabeçalhos de slot (corrige BUG-01: elimina leituras de disco em todo evento OnGUI).
    /// </summary>
    public sealed class SaveRepository
    {
        readonly string rootFolder;
        readonly SlotSummary[] cachedSlots;
        bool cacheValid;

        public string RootFolder => rootFolder;
        public int DiskReadsForSlotCache { get; private set; }

        public SaveRepository(string rootFolder, int slotCount = 3)
        {
            this.rootFolder = rootFolder;
            cachedSlots = new SlotSummary[Mathf.Max(1, slotCount)];
            for (int i = 0; i < cachedSlots.Length; i++)
                cachedSlots[i] = new SlotSummary { SlotIndex = i, DisplayTitle = "Vazio" };
        }

        public string GetSavePath(int slot, bool autosave = false) =>
            Path.Combine(rootFolder, "Casa" + slot + (autosave ? ".auto" : "") + ".json");

        public bool HasSaveForSlot(int slot) =>
            File.Exists(GetSavePath(slot, false)) || File.Exists(GetSavePath(slot, true));

        public void InvalidateSlotCache() => cacheValid = false;

        public SlotSummary[] GetCachedSlots()
        {
            if (!cacheValid)
                RefreshSlotCache();
            return cachedSlots;
        }

        public void RefreshSlotCache()
        {
            DiskReadsForSlotCache++;
            for (int i = 0; i < cachedSlots.Length; i++)
            {
                var summary = cachedSlots[i];
                summary.DisplayTitle = "Vazio";
                summary.HasAnySave = false;
                summary.NeedsRecovery = false;

                var paths = new[] { GetSavePath(i, false), GetSavePath(i, true) }
                    .Where(File.Exists)
                    .OrderByDescending(File.GetLastWriteTimeUtc);

                foreach (var path in paths)
                {
                    summary.HasAnySave = true;
                    try
                    {
                        var casa = LoadFile(path, out _);
                        summary.DisplayTitle = string.IsNullOrEmpty(casa.title) ? "Meu cantinho" : casa.title;
                    }
                    catch
                    {
                        summary.DisplayTitle = "Recuperar";
                        summary.NeedsRecovery = true;
                    }
                    break;
                }
            }

            cacheValid = true;
        }

        public void SaveSlot(int slot, Casa casa, bool autosave)
        {
            string path = GetSavePath(slot, autosave);
            PreserveV1BackupIfNeeded(path);

            var v2 = SaveMigratorV1ToV2.Migrate(casa);
            string json = JsonUtility.ToJson(v2);
            AtomicFileIO.WriteValidated(path, json, p => SaveMigratorV1ToV2.ReadV2Validated(p));
            InvalidateSlotCache();
        }

        static void PreserveV1BackupIfNeeded(string path)
        {
            if (!File.Exists(path))
                return;
            string v1Backup = path + ".v1.bak";
            if (File.Exists(v1Backup))
                return;
            try
            {
                string raw = File.ReadAllText(path);
                if (raw.Contains("\"version\":1"))
                    File.Copy(path, v1Backup, false);
            }
            catch
            {
                // Melhor esforço: não bloqueia salvamento
            }
        }

        public bool TryLoadSlot(int slot, bool manualOnly, out Casa casa, out bool recoveredFromBackup)
        {
            var primaryPaths = new[] { GetSavePath(slot, false), GetSavePath(slot, true) }
                .Where(p => !manualOnly || p == GetSavePath(slot, false))
                .OrderByDescending(File.GetLastWriteTimeUtc)
                .ToList();

            foreach (var candidate in primaryPaths.Concat(primaryPaths.Select(p => p + ".bak")))
            {
                if (!File.Exists(candidate))
                    continue;
                try
                {
                    casa = LoadFile(candidate, out _);
                    recoveredFromBackup = candidate.EndsWith(".bak", StringComparison.OrdinalIgnoreCase);
                    return true;
                }
                catch
                {
                    continue;
                }
            }

            casa = null;
            recoveredFromBackup = false;
            return false;
        }

        public static Casa LoadFile(string path, out int sourceSchemaVersion)
        {
            string json = File.ReadAllText(path);
            if (json.Contains("\"schemaVersion\":2"))
            {
                var doc = SaveMigratorV1ToV2.ParseV2Validated(json);
                sourceSchemaVersion = 2;
                return SaveMigratorV1ToV2.ToLegacyCasa(doc);
            }

            var v1 = SaveValidatorV1.ParseAndValidate(json);
            sourceSchemaVersion = 1;
            return v1;
        }
    }
}
