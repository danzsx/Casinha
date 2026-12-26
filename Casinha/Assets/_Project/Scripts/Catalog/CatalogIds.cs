namespace Casinha.Catalog
{
    /// <summary>
    /// Identificadores permanentes (StableId) para todas as peças estruturais e itens do catálogo.
    /// Nenhum código de negócio deve depender de índices numéricos de array.
    /// </summary>
    public static class CatalogIds
    {
        // Construção (17)
        public const string Wall = "build_wall";
        public const string Floor = "build_floor";
        public const string Arch = "build_arch";
        public const string Door = "build_door";
        public const string Window = "build_window";
        public const string Vault = "build_vault";
        public const string RoofHip = "build_roof_hip";
        public const string RoofGable = "build_roof_gable";
        public const string RoofShed = "build_roof_shed";
        public const string Stairs = "build_stairs";
        public const string Balcony = "build_balcony";
        public const string Cobogo = "build_cobogo";
        public const string Railing = "build_railing";
        public const string Gate = "build_gate";
        public const string Pillar = "build_pillar";
        public const string Slab = "build_slab";
        public const string FenceWall = "build_fence_wall";

        // Móveis (36)
        public const string Chair = "furn_chair";
        public const string Armchair = "furn_armchair";
        public const string Sofa = "furn_sofa";
        public const string Stool = "furn_stool";
        public const string ParkBench = "furn_park_bench";
        public const string Loveseat = "furn_loveseat";
        public const string Pouf = "furn_pouf";
        public const string PorchChair = "furn_porch_chair";
        public const string DiningTable = "furn_dining_table";
        public const string SideTable = "furn_side_table";
        public const string CoffeeTable = "furn_coffee_table";
        public const string Desk = "furn_desk";
        public const string Sideboard = "furn_sideboard";
        public const string Counter = "furn_counter";
        public const string RoundTable = "furn_round_table";
        public const string Footstool = "furn_footstool";
        public const string Cabinet = "furn_cabinet";
        public const string ChinaCabinet = "furn_china_cabinet";
        public const string Dresser = "furn_dresser";
        public const string Wardrobe = "furn_wardrobe";
        public const string Bookshelf = "furn_bookshelf";
        public const string WallShelf = "furn_wall_shelf";
        public const string Nightstand = "furn_nightstand";
        public const string MediaRack = "furn_media_rack";
        public const string DoubleBed = "furn_double_bed";
        public const string SingleBed = "furn_single_bed";
        public const string BunkBed = "furn_bunk_bed";
        public const string Daybed = "furn_daybed";
        public const string KitchenSink = "furn_kitchen_sink";
        public const string LaundrySink = "furn_laundry_sink";
        public const string Stove = "furn_stove";
        public const string Fridge = "furn_fridge";
        public const string Toilet = "furn_toilet";
        public const string Bathtub = "furn_bathtub";
        public const string Crib = "furn_crib";
        public const string Chest = "furn_chest";

        // Objetos (24)
        public const string Cup = "obj_cup";
        public const string ClayFilter = "obj_clay_filter";
        public const string CoffeeMaker = "obj_coffee_maker";
        public const string Bottle = "obj_bottle";
        public const string Plate = "obj_plate";
        public const string Bowl = "obj_bowl";
        public const string Pot = "obj_pot";
        public const string Kettle = "obj_kettle";
        public const string ClayVase = "obj_clay_vase";
        public const string Pitcher = "obj_pitcher";
        public const string Moringa = "obj_moringa";
        public const string FruitBowl = "obj_fruit_bowl";
        public const string Books = "obj_books";
        public const string Crate = "obj_crate";
        public const string Tray = "obj_tray";
        public const string Radio = "obj_radio";
        public const string Clock = "obj_clock";
        public const string Mirror = "obj_mirror";
        public const string Basket = "obj_basket";
        public const string Bread = "obj_bread";
        public const string Watermelon = "obj_watermelon";
        public const string Sculpture = "obj_sculpture";
        public const string Cat = "obj_cat";
        public const string GlassJar = "obj_glass_jar";

        // Jardim (16)
        public const string IpeTree = "garden_ipe_tree";
        public const string PalmTree = "garden_palm_tree";
        public const string BananaPlant = "garden_banana_plant";
        public const string Monstera = "garden_monstera";
        public const string Heliconia = "garden_heliconia";
        public const string Bougainvillea = "garden_bougainvillea";
        public const string Fern = "garden_fern";
        public const string Cactus = "garden_cactus";
        public const string PlanterBox = "garden_planter_box";
        public const string Boxwood = "garden_boxwood";
        public const string PitangaTree = "garden_pitanga_tree";
        public const string FlowerPot = "garden_flower_pot";
        public const string GrassTuft = "garden_grass_tuft";
        public const string Hydrangea = "garden_hydrangea";
        public const string Mandacaru = "garden_mandacaru";
        public const string ManacaTree = "garden_manaca_tree";

        // Luzes (12)
        public const string TableLamp = "light_table_lamp";
        public const string PendantLamp = "light_pendant";
        public const string WallSconce = "light_wall_sconce";
        public const string LampPost = "light_post";
        public const string Lantern = "light_lantern";
        public const string FloorLamp = "light_floor_lamp";
        public const string BollardLight = "light_bollard";
        public const string Chandelier = "light_chandelier";
        public const string OilLamp = "light_oil_lamp";
        public const string Candle = "light_candle";
        public const string StrawShadeLamp = "light_straw_shade";
        public const string GlobeLamp = "light_globe";

        // Tecidos & Arte de Parede (12)
        public const string Rug = "tex_rug";
        public const string RunnerRug = "tex_runner_rug";
        public const string Cushion = "tex_cushion";
        public const string Hammock = "tex_hammock";
        public const string Curtain = "tex_curtain";
        public const string BotanicalFrame = "tex_botanical_frame";
        public const string PrintFrame = "tex_print_frame";
        public const string SunCanvas = "tex_sun_canvas";
        public const string ThrowBlanket = "tex_throw_blanket";
        public const string Tablecloth = "tex_tablecloth";
        public const string BuntingFlags = "tex_bunting_flags";
        public const string FabricPanel = "tex_fabric_panel";

        // Detalhes Arquitetônicos (20)
        public const string Shutter = "det_shutter";
        public const string Frieze = "det_frieze";
        public const string Sill = "det_sill";
        public const string BriseSoleil = "det_brise";
        public const string Guardrail = "det_guardrail";
        public const string Portal = "det_portal";
        public const string Trellis = "det_trellis";
        public const string TurnedColumn = "det_turned_column";
        public const string Corbel = "det_corbel";
        public const string Molding = "det_molding";
        public const string WindowBox = "det_window_box";
        public const string Pergola = "det_pergola";
        public const string Baluster = "det_baluster";
        public const string Blind = "det_blind";
        public const string DoublePillar = "det_double_pillar";
        public const string WindowBench = "det_window_bench";
        public const string Canopy = "det_canopy";
        public const string SlattedWood = "det_slatted_wood";
        public const string Rosette = "det_rosette";
        public const string WicketShutter = "det_wicket_shutter";
    }
}
