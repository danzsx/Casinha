using System.Collections.Generic;
using UnityEngine;

namespace Casinha.Catalog
{
    [CreateAssetMenu(menuName = "Casinha/Catálogo/Base de Dados", fileName = "CatalogDatabase")]
    public sealed class CatalogDatabase : ScriptableObject
    {
        public List<CatalogItemDefinition> Items = new List<CatalogItemDefinition>();

        Dictionary<string, CatalogItemDefinition> byStableId;
        Dictionary<string, CatalogItemDefinition> byLegacyName;

        void EnsureIndex()
        {
            if (byStableId != null)
                return;
            byStableId = new Dictionary<string, CatalogItemDefinition>();
            byLegacyName = new Dictionary<string, CatalogItemDefinition>();
            foreach (var item in Items)
            {
                if (!item || string.IsNullOrEmpty(item.StableId))
                    continue;
                byStableId[item.StableId] = item;
                if (!string.IsNullOrEmpty(item.LegacyName))
                    byLegacyName[item.LegacyName] = item;
            }
        }

        public bool TryGetById(string stableId, out CatalogItemDefinition def)
        {
            EnsureIndex();
            return byStableId.TryGetValue(stableId, out def);
        }

        public bool TryGetByLegacyName(string legacyName, out CatalogItemDefinition def)
        {
            EnsureIndex();
            return byLegacyName.TryGetValue(legacyName, out def);
        }
    }
}
