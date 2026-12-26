using System;
using System.Collections.Generic;
using System.Linq;
using Casinha.Core;

namespace Casinha.Catalog
{
    public sealed class CatalogEntry
    {
        public string StableId { get; }
        public string LegacyName { get; }
        public CatalogCategory Category { get; }
        public MountType Mount { get; }
        public bool IsBuildPiece { get; }
        public bool IsSeat { get; }
        public bool IsLight { get; }
        public bool IsPlant { get; }
        public bool CastsContactShadow { get; }

        public CatalogEntry(
            string stableId,
            string legacyName,
            CatalogCategory category,
            MountType mount = MountType.Floor,
            bool isBuildPiece = false,
            bool isSeat = false,
            bool isLight = false,
            bool isPlant = false,
            bool castsContactShadow = true)
        {
            StableId = stableId;
            LegacyName = legacyName;
            Category = category;
            Mount = mount;
            IsBuildPiece = isBuildPiece;
            IsSeat = isSeat;
            IsLight = isLight;
            IsPlant = isPlant;
            CastsContactShadow = castsContactShadow;
        }
    }

    /// <summary>
    /// Registro canônico do catálogo (17 peças de construção + 120 itens decorativos),
    /// indexado por StableId e com mapeamento bidirecional para nomes v1 legados.
    /// </summary>
    public static class CatalogRegistry
    {
        static readonly List<CatalogEntry> allEntries = new List<CatalogEntry>();
        static readonly Dictionary<string, CatalogEntry> byId = new Dictionary<string, CatalogEntry>(StringComparer.Ordinal);
        static readonly Dictionary<string, CatalogEntry> byLegacyName = new Dictionary<string, CatalogEntry>(StringComparer.Ordinal);

        public static IReadOnlyList<CatalogEntry> All => allEntries;

        static CatalogRegistry()
        {
            RegisterBuild();
            RegisterFurniture();
            RegisterObjects();
            RegisterGarden();
            RegisterLights();
            RegisterTextiles();
            RegisterDetails();
        }

        static void Add(string id, string legacyName, CatalogCategory cat, MountType mount = MountType.Floor,
            bool isBuild = false, bool isSeat = false, bool isLight = false, bool isPlant = false, bool contactShadow = true)
        {
            var e = new CatalogEntry(id, legacyName, cat, mount, isBuild, isSeat, isLight, isPlant, contactShadow);
            allEntries.Add(e);
            byId[id] = e;
            byLegacyName[legacyName] = e;
        }

        static void RegisterBuild()
        {
            Add(CatalogIds.Wall, "Parede", CatalogCategory.Build, MountType.Floor, isBuild: true);
            Add(CatalogIds.Floor, "Piso", CatalogCategory.Build, MountType.Floor, isBuild: true, contactShadow: false);
            Add(CatalogIds.Arch, "Arco", CatalogCategory.Build, MountType.Floor, isBuild: true, contactShadow: false);
            Add(CatalogIds.Door, "Porta", CatalogCategory.Build, MountType.Floor, isBuild: true, contactShadow: false);
            Add(CatalogIds.Window, "Janela", CatalogCategory.Build, MountType.Floor, isBuild: true);
            Add(CatalogIds.Vault, "Abóbada", CatalogCategory.Build, MountType.Ceiling, isBuild: true, contactShadow: false);
            Add(CatalogIds.RoofHip, "Telha • 4 águas", CatalogCategory.Build, MountType.Ceiling, isBuild: true, contactShadow: false);
            Add(CatalogIds.RoofGable, "Telha • 2 águas", CatalogCategory.Build, MountType.Ceiling, isBuild: true, contactShadow: false);
            Add(CatalogIds.RoofShed, "Telha • 1 água", CatalogCategory.Build, MountType.Ceiling, isBuild: true, contactShadow: false);
            Add(CatalogIds.Stairs, "Escada", CatalogCategory.Build, MountType.Floor, isBuild: true);
            Add(CatalogIds.Balcony, "Sacada", CatalogCategory.Build, MountType.Floor, isBuild: true, contactShadow: false);
            Add(CatalogIds.Cobogo, "Cobogó", CatalogCategory.Build, MountType.Floor, isBuild: true);
            Add(CatalogIds.Railing, "Gradil", CatalogCategory.Build, MountType.Floor, isBuild: true, contactShadow: false);
            Add(CatalogIds.Gate, "Portão", CatalogCategory.Build, MountType.Floor, isBuild: true, contactShadow: false);
            Add(CatalogIds.Pillar, "Pilar", CatalogCategory.Build, MountType.Floor, isBuild: true);
            Add(CatalogIds.Slab, "Laje", CatalogCategory.Build, MountType.Floor, isBuild: true, contactShadow: false);
            Add(CatalogIds.FenceWall, "Muro", CatalogCategory.Build, MountType.Floor, isBuild: true);
        }

        static void RegisterFurniture()
        {
            Add(CatalogIds.Chair, "Cadeira", CatalogCategory.Furniture, isSeat: true);
            Add(CatalogIds.Armchair, "Poltrona", CatalogCategory.Furniture, isSeat: true);
            Add(CatalogIds.Sofa, "Sofá", CatalogCategory.Furniture, isSeat: true);
            Add(CatalogIds.Stool, "Banqueta", CatalogCategory.Furniture, isSeat: true);
            Add(CatalogIds.ParkBench, "Banco de praça", CatalogCategory.Furniture, isSeat: true);
            Add(CatalogIds.Loveseat, "Namoradeira", CatalogCategory.Furniture, isSeat: true);
            Add(CatalogIds.Pouf, "Pufe", CatalogCategory.Furniture, isSeat: true);
            Add(CatalogIds.PorchChair, "Cadeira de varanda", CatalogCategory.Furniture, isSeat: true);
            Add(CatalogIds.DiningTable, "Mesa de jantar", CatalogCategory.Furniture);
            Add(CatalogIds.SideTable, "Mesa lateral", CatalogCategory.Furniture);
            Add(CatalogIds.CoffeeTable, "Mesa de centro", CatalogCategory.Furniture);
            Add(CatalogIds.Desk, "Escrivaninha", CatalogCategory.Furniture);
            Add(CatalogIds.Sideboard, "Aparador", CatalogCategory.Furniture);
            Add(CatalogIds.Counter, "Bancada", CatalogCategory.Furniture);
            Add(CatalogIds.RoundTable, "Mesa redonda", CatalogCategory.Furniture);
            Add(CatalogIds.Footstool, "Banquinho", CatalogCategory.Furniture);
            Add(CatalogIds.Cabinet, "Armário", CatalogCategory.Furniture);
            Add(CatalogIds.ChinaCabinet, "Cristaleira", CatalogCategory.Furniture);
            Add(CatalogIds.Dresser, "Cômoda", CatalogCategory.Furniture);
            Add(CatalogIds.Wardrobe, "Guarda-roupa", CatalogCategory.Furniture);
            Add(CatalogIds.Bookshelf, "Estante", CatalogCategory.Furniture);
            Add(CatalogIds.WallShelf, "Prateleira", CatalogCategory.Furniture, MountType.Wall);
            Add(CatalogIds.Nightstand, "Criado-mudo", CatalogCategory.Furniture);
            Add(CatalogIds.MediaRack, "Rack", CatalogCategory.Furniture);
            Add(CatalogIds.DoubleBed, "Cama de casal", CatalogCategory.Furniture);
            Add(CatalogIds.SingleBed, "Cama de solteiro", CatalogCategory.Furniture);
            Add(CatalogIds.BunkBed, "Beliche", CatalogCategory.Furniture);
            Add(CatalogIds.Daybed, "Divã", CatalogCategory.Furniture);
            Add(CatalogIds.KitchenSink, "Pia", CatalogCategory.Furniture);
            Add(CatalogIds.LaundrySink, "Tanque", CatalogCategory.Furniture);
            Add(CatalogIds.Stove, "Fogão", CatalogCategory.Furniture);
            Add(CatalogIds.Fridge, "Geladeira", CatalogCategory.Furniture);
            Add(CatalogIds.Toilet, "Vaso sanitário", CatalogCategory.Furniture);
            Add(CatalogIds.Bathtub, "Banheira", CatalogCategory.Furniture);
            Add(CatalogIds.Crib, "Berço", CatalogCategory.Furniture);
            Add(CatalogIds.Chest, "Baú", CatalogCategory.Furniture);
        }

        static void RegisterObjects()
        {
            Add(CatalogIds.Cup, "Xícara", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.ClayFilter, "Filtro de barro", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.CoffeeMaker, "Cafeteira", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.Bottle, "Garrafa", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.Plate, "Prato", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.Bowl, "Tigela", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.Pot, "Panela", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.Kettle, "Chaleira", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.ClayVase, "Vaso de barro", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.Pitcher, "Jarra", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.Moringa, "Moringa", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.FruitBowl, "Fruteira", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.Books, "Livros", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.Crate, "Caixote", CatalogCategory.Objects);
            Add(CatalogIds.Tray, "Bandeja", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.Radio, "Rádio", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.Clock, "Relógio", CatalogCategory.Objects, MountType.Wall);
            Add(CatalogIds.Mirror, "Espelho", CatalogCategory.Objects, MountType.Wall);
            Add(CatalogIds.Basket, "Cesta", CatalogCategory.Objects);
            Add(CatalogIds.Bread, "Pão", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.Watermelon, "Melancia", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.Sculpture, "Escultura", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.Cat, "Gato", CatalogCategory.Objects, MountType.Surface);
            Add(CatalogIds.GlassJar, "Pote de vidro", CatalogCategory.Objects, MountType.Surface);
        }

        static void RegisterGarden()
        {
            Add(CatalogIds.IpeTree, "Ipê", CatalogCategory.Garden, MountType.Terrain, isPlant: true);
            Add(CatalogIds.PalmTree, "Palmeira", CatalogCategory.Garden, MountType.Terrain, isPlant: true);
            Add(CatalogIds.BananaPlant, "Bananeira", CatalogCategory.Garden, MountType.Terrain, isPlant: true);
            Add(CatalogIds.Monstera, "Costela-de-adão", CatalogCategory.Garden, MountType.Floor, isPlant: true);
            Add(CatalogIds.Heliconia, "Helicônia", CatalogCategory.Garden, MountType.Floor, isPlant: true);
            Add(CatalogIds.Bougainvillea, "Primavera", CatalogCategory.Garden, MountType.Wall, isPlant: true);
            Add(CatalogIds.Fern, "Samambaia", CatalogCategory.Garden, MountType.Floor, isPlant: true);
            Add(CatalogIds.Cactus, "Cacto", CatalogCategory.Garden, MountType.Terrain, isPlant: true);
            Add(CatalogIds.PlanterBox, "Jardineira", CatalogCategory.Garden, MountType.Floor, isPlant: true);
            Add(CatalogIds.Boxwood, "Buxinho", CatalogCategory.Garden, MountType.Terrain, isPlant: true);
            Add(CatalogIds.PitangaTree, "Pitangueira", CatalogCategory.Garden, MountType.Terrain, isPlant: true);
            Add(CatalogIds.FlowerPot, "Vaso de flores", CatalogCategory.Garden, MountType.Surface, isPlant: true);
            Add(CatalogIds.GrassTuft, "Capim", CatalogCategory.Garden, MountType.Terrain, isPlant: true);
            Add(CatalogIds.Hydrangea, "Hortênsia", CatalogCategory.Garden, MountType.Terrain, isPlant: true);
            Add(CatalogIds.Mandacaru, "Mandacaru", CatalogCategory.Garden, MountType.Terrain, isPlant: true);
            Add(CatalogIds.ManacaTree, "Manacá", CatalogCategory.Garden, MountType.Terrain, isPlant: true);
        }

        static void RegisterLights()
        {
            Add(CatalogIds.TableLamp, "Abajur", CatalogCategory.Lights, MountType.Surface, isLight: true);
            Add(CatalogIds.PendantLamp, "Pendente", CatalogCategory.Lights, MountType.Ceiling, isLight: true, contactShadow: false);
            Add(CatalogIds.WallSconce, "Arandela", CatalogCategory.Lights, MountType.Wall, isLight: true, contactShadow: false);
            Add(CatalogIds.LampPost, "Poste", CatalogCategory.Lights, MountType.Terrain, isLight: true);
            Add(CatalogIds.Lantern, "Lanterna", CatalogCategory.Lights, MountType.Surface, isLight: true);
            Add(CatalogIds.FloorLamp, "Luminária de chão", CatalogCategory.Lights, MountType.Floor, isLight: true);
            Add(CatalogIds.BollardLight, "Balizador", CatalogCategory.Lights, MountType.Terrain, isLight: true);
            Add(CatalogIds.Chandelier, "Lustre", CatalogCategory.Lights, MountType.Ceiling, isLight: true, contactShadow: false);
            Add(CatalogIds.OilLamp, "Lampião", CatalogCategory.Lights, MountType.Surface, isLight: true);
            Add(CatalogIds.Candle, "Vela", CatalogCategory.Lights, MountType.Surface, isLight: true);
            Add(CatalogIds.StrawShadeLamp, "Cúpula de palha", CatalogCategory.Lights, MountType.Ceiling, isLight: true, contactShadow: false);
            Add(CatalogIds.GlobeLamp, "Globo", CatalogCategory.Lights, MountType.Surface, isLight: true);
        }

        static void RegisterTextiles()
        {
            Add(CatalogIds.Rug, "Tapete", CatalogCategory.Textiles, MountType.Floor, contactShadow: false);
            Add(CatalogIds.RunnerRug, "Passadeira", CatalogCategory.Textiles, MountType.Floor, contactShadow: false);
            Add(CatalogIds.Cushion, "Almofada", CatalogCategory.Textiles, MountType.Surface, contactShadow: false);
            Add(CatalogIds.Hammock, "Rede", CatalogCategory.Textiles, MountType.Floor, contactShadow: false);
            Add(CatalogIds.Curtain, "Cortina", CatalogCategory.Textiles, MountType.Wall, contactShadow: false);
            Add(CatalogIds.BotanicalFrame, "Quadro botânico", CatalogCategory.Textiles, MountType.Wall, contactShadow: false);
            Add(CatalogIds.PrintFrame, "Gravura", CatalogCategory.Textiles, MountType.Wall, contactShadow: false);
            Add(CatalogIds.SunCanvas, "Tela do sol", CatalogCategory.Textiles, MountType.Wall, contactShadow: false);
            Add(CatalogIds.ThrowBlanket, "Manta", CatalogCategory.Textiles, MountType.Surface, contactShadow: false);
            Add(CatalogIds.Tablecloth, "Toalha", CatalogCategory.Textiles, MountType.Surface, contactShadow: false);
            Add(CatalogIds.BuntingFlags, "Bandeirola", CatalogCategory.Textiles, MountType.Ceiling, contactShadow: false);
            Add(CatalogIds.FabricPanel, "Painel tecido", CatalogCategory.Textiles, MountType.Wall, contactShadow: false);
        }

        static void RegisterDetails()
        {
            Add(CatalogIds.Shutter, "Veneziana", CatalogCategory.Details, MountType.Wall, contactShadow: true);
            Add(CatalogIds.Frieze, "Friso", CatalogCategory.Details, MountType.Wall, contactShadow: false);
            Add(CatalogIds.Sill, "Peitoril", CatalogCategory.Details, MountType.Wall, contactShadow: false);
            Add(CatalogIds.BriseSoleil, "Brise", CatalogCategory.Details, MountType.Wall, contactShadow: false);
            Add(CatalogIds.Guardrail, "Guarda-corpo", CatalogCategory.Details, MountType.Floor, contactShadow: false);
            Add(CatalogIds.Portal, "Portal", CatalogCategory.Details, MountType.Floor, contactShadow: false);
            Add(CatalogIds.Trellis, "Treliça", CatalogCategory.Details, MountType.Wall, contactShadow: false);
            Add(CatalogIds.TurnedColumn, "Coluna torneada", CatalogCategory.Details, MountType.Floor, contactShadow: false);
            Add(CatalogIds.Corbel, "Mão francesa", CatalogCategory.Details, MountType.Wall, contactShadow: false);
            Add(CatalogIds.Molding, "Moldura", CatalogCategory.Details, MountType.Wall, contactShadow: false);
            Add(CatalogIds.WindowBox, "Floreira de janela", CatalogCategory.Details, MountType.Wall, contactShadow: false);
            Add(CatalogIds.Pergola, "Pérgola", CatalogCategory.Details, MountType.Floor, contactShadow: false);
            Add(CatalogIds.Baluster, "Balaústre", CatalogCategory.Details, MountType.Floor, contactShadow: false);
            Add(CatalogIds.Blind, "Persiana", CatalogCategory.Details, MountType.Wall, contactShadow: false);
            Add(CatalogIds.DoublePillar, "Pilar duplo", CatalogCategory.Details, MountType.Floor, contactShadow: false);
            Add(CatalogIds.WindowBench, "Banco de janela", CatalogCategory.Details, MountType.Floor, contactShadow: false);
            Add(CatalogIds.Canopy, "Marquise", CatalogCategory.Details, MountType.Wall, contactShadow: false);
            Add(CatalogIds.SlattedWood, "Ripado", CatalogCategory.Details, MountType.Wall, contactShadow: false);
            Add(CatalogIds.Rosette, "Rosácea", CatalogCategory.Details, MountType.Wall, contactShadow: false);
            Add(CatalogIds.WicketShutter, "Postigo", CatalogCategory.Details, MountType.Wall, contactShadow: false);
        }

        public static bool TryGetById(string stableId, out CatalogEntry entry)
        {
            if (string.IsNullOrEmpty(stableId))
            {
                entry = null;
                return false;
            }
            return byId.TryGetValue(stableId, out entry);
        }

        public static bool TryGetByLegacyName(string legacyName, out CatalogEntry entry)
        {
            if (string.IsNullOrEmpty(legacyName))
            {
                entry = null;
                return false;
            }
            return byLegacyName.TryGetValue(legacyName, out entry);
        }

        public static bool TryResolve(Peca piece, out CatalogEntry entry)
        {
            if (piece == null)
            {
                entry = null;
                return false;
            }
            if (!string.IsNullOrEmpty(piece.assetId) && byId.TryGetValue(piece.assetId, out entry))
                return true;
            if (!string.IsNullOrEmpty(piece.k) && byLegacyName.TryGetValue(piece.k, out entry))
                return true;
            entry = null;
            return false;
        }

        public static bool TryResolve(string idOrLegacyName, out CatalogEntry entry)
        {
            if (string.IsNullOrEmpty(idOrLegacyName))
            {
                entry = null;
                return false;
            }
            return byId.TryGetValue(idOrLegacyName, out entry) || byLegacyName.TryGetValue(idOrLegacyName, out entry);
        }

        public static string ResolveStableId(Peca piece) => TryResolve(piece, out var e) ? e.StableId : "";
        public static string ResolveLegacyName(string idOrLegacyName) => TryResolve(idOrLegacyName, out var e) ? e.LegacyName : idOrLegacyName;

        public static bool IsKnown(string idOrLegacyName) => TryResolve(idOrLegacyName, out _);
        public static bool IsBuildPiece(Peca p) => TryResolve(p, out var e) && e.IsBuildPiece;
        public static bool IsCatalogProp(Peca p) => TryResolve(p, out var e) && !e.IsBuildPiece;
        public static bool IsSeat(Peca p) => TryResolve(p, out var e) && e.IsSeat;
        public static bool IsLight(Peca p) => TryResolve(p, out var e) && e.IsLight;
        public static bool IsPlant(Peca p) => TryResolve(p, out var e) && e.IsPlant;
        public static bool CastsContactShadow(Peca p) => TryResolve(p, out var e) && e.CastsContactShadow;

        public static IEnumerable<CatalogEntry> ByCategory(CatalogCategory category) =>
            allEntries.Where(e => e.Category == category);

        public static Peca CreateDefaultPiece(string idOrLegacyName)
        {
            TryResolve(idOrLegacyName, out var entry);
            string legacyName = entry != null ? entry.LegacyName : idOrLegacyName;
            string stableId = entry != null ? entry.StableId : "";

            var p = new Peca
            {
                k = legacyName,
                assetId = stableId
            };

            if (p.roof)
            {
                p.w = 6f;
                p.d = 5f;
                p.h = 1.35f;
            }
            else if (stableId == CatalogIds.Floor || stableId == CatalogIds.Slab || stableId == CatalogIds.Balcony)
            {
                p.d = 3f;
                p.h = Escala.Laje;
                p.w = 4f;
            }
            else if (stableId == CatalogIds.Stairs)
            {
                p.d = Escala.Escada;
                p.w = 1.25f;
            }
            else if (stableId == CatalogIds.Vault)
            {
                p.d = 3f;
                p.h = 1.1f;
            }
            else if (stableId == CatalogIds.FenceWall || stableId == CatalogIds.Railing || stableId == CatalogIds.Gate)
            {
                p.h = 1f;
                p.d = 0.13f;
                if (stableId == CatalogIds.Gate)
                    p.w = 1.35f;
            }
            else if (stableId == CatalogIds.Pillar)
            {
                p.w = p.d = 0.28f;
            }
            else if (p.wall)
            {
                p.h = Escala.Andar;
                p.d = Escala.Parede;
                Escala.Abertura(p);
            }

            return p;
        }
    }
}
