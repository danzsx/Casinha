using UnityEngine;
using Casinha.Core;

namespace Casinha.Catalog
{
    /// <summary>
    /// Definição orientada a dados de uma peça do catálogo (substitui índices mágicos de Oficina.items).
    /// Preparada para receber prefabs 3D estilizados na Fase 3.
    /// </summary>
    [CreateAssetMenu(menuName = "Casinha/Catálogo/Item", fileName = "CatalogItem")]
    public sealed class CatalogItemDefinition : ScriptableObject
    {
        public string StableId;
        public string LegacyName;
        public string DisplayName;
        public CatalogCategory Category;
        public MountType Mount = MountType.Floor;
        public bool IsBuildPiece;
        public bool IsSeat;
        public bool IsLight;
        public bool IsPlant;
        public bool IsInteractive;
        public bool CastsContactShadow = true;
        public Vector3 DefaultDimensions = new Vector3(1f, 1f, 1f);
        public string[] Tags;
        public GameObject Prefab;
    }
}
