using System.Linq;
using Casinha.Core;
using Casinha.Catalog;

namespace Casinha.Progression
{
    public sealed class CommissionDefinition
    {
        public string Title { get; }
        public string RequirementSummary { get; }

        public CommissionDefinition(string title, string requirementSummary)
        {
            Title = title;
            RequirementSummary = requirementSummary;
        }
    }

    public static class CommissionSystem
    {
        public static readonly CommissionDefinition[] All =
        {
            new CommissionDefinition("Varanda para o café", "Arco, assento e xícara sobre mesa"),
            new CommissionDefinition("Sala de leitura", "Poltrona, livros e luminária"),
            new CommissionDefinition("Cozinha com quintal", "Pia, fogão e planta"),
            new CommissionDefinition("Jardim na entrada", "Portão e três plantas"),
            new CommissionDefinition("Sobrado com sacada", "Escada, andar superior e sacada"),
            new CommissionDefinition("Casa que filtra a luz", "Janela, cobogó e luz")
        };

        public static bool IsSatisfied(Casa casa, int index)
        {
            if (casa == null || casa.pieces == null)
                return false;

            var ps = casa.pieces;
            bool HasId(string stableId) => ps.Any(p => CatalogRegistry.ResolveStableId(p) == stableId);

            switch (index)
            {
                case 0:
                    return HasId(CatalogIds.Arch)
                        && ps.Any(CatalogRegistry.IsSeat)
                        && ps.Any(p => CatalogRegistry.ResolveStableId(p) == CatalogIds.Cup
                                    && ps.Any(t => t.id == p.parent && t.k.Contains("Mesa")));
                case 1:
                    return HasId(CatalogIds.Armchair) && HasId(CatalogIds.Books) && ps.Any(CatalogRegistry.IsLight);
                case 2:
                    return HasId(CatalogIds.KitchenSink) && HasId(CatalogIds.Stove) && ps.Any(CatalogRegistry.IsPlant);
                case 3:
                    return HasId(CatalogIds.Gate) && ps.Count(CatalogRegistry.IsPlant) >= 3;
                case 4:
                    return HasId(CatalogIds.Stairs) && ps.Any(p => CatalogRegistry.ResolveStableId(p) == CatalogIds.Balcony && p.pos.y >= 3f);
                case 5:
                    return HasId(CatalogIds.Cobogo) && HasId(CatalogIds.Window) && ps.Any(CatalogRegistry.IsLight);
                default:
                    return false;
            }
        }
    }
}
