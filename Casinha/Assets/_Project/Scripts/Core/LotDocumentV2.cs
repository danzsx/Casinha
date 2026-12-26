using System;
using System.Collections.Generic;
using UnityEngine;

namespace Casinha.Core
{
    public enum MountType
    {
        Floor = 0,
        Wall = 1,
        Ceiling = 2,
        Surface = 3,
        Terrain = 4
    }

    public enum CatalogCategory
    {
        Build = 0,
        Furniture = 1,
        Objects = 2,
        Garden = 3,
        Lights = 4,
        Textiles = 5,
        Details = 6
    }

    [Serializable]
    public struct SurfaceStyle
    {
        public int colorHex;
        public int finishId;
    }

    /// <summary>
    /// Save Schema v2 orientado a grafo topológico (ARQUITETURA-ALVO.md).
    /// </summary>
    [Serializable]
    public sealed class LotDocument
    {
        public int schemaVersion = 2;
        public string lotId = Guid.NewGuid().ToString("N");
        public string title = "Meu cantinho";
        public string biomeId = "serra";
        public bool naturalTerrain = true;
        public TerrainHeightGrid terrain = new TerrainHeightGrid();
        public List<LevelData> levels = new List<LevelData>();
        public List<RoofVolume> roofs = new List<RoofVolume>();
        public List<PlacedObject> objects = new List<PlacedObject>();
        public AvatarProfile avatar = new AvatarProfile();
        public ProgressionState progression = new ProgressionState();
    }

    [Serializable]
    public sealed class TerrainHeightGrid
    {
        public int resolution = 0;
        public float worldSize = 80f;
        public float[] heights = Array.Empty<float>();
        public List<TerrainStampV2> legacyStamps = new List<TerrainStampV2>();
    }

    [Serializable]
    public sealed class TerrainStampV2
    {
        public float x, z, radius, delta;
    }

    [Serializable]
    public sealed class LevelData
    {
        public int levelIndex;
        public float baseElevation;
        public float height = Escala.Andar;
        public List<WallNode> nodes = new List<WallNode>();
        public List<WallSegment> walls = new List<WallSegment>();
        public List<FloorSlabData> slabs = new List<FloorSlabData>();
        public List<FloorOpening> stairCutouts = new List<FloorOpening>();
        public List<RoomOverride> roomOverrides = new List<RoomOverride>();
    }

    [Serializable]
    public sealed class WallNode
    {
        public string id = Guid.NewGuid().ToString("N");
        public float x;
        public float z;
    }

    [Serializable]
    public sealed class WallSegment
    {
        public string id = Guid.NewGuid().ToString("N");
        public string parentId = "";
        public string nodeAId;
        public string nodeBId;
        public float thickness = Escala.Parede;
        public float heightOverride;
        public float elevationOffset;
        public float curveBulge;
        public SurfaceStyle innerFinish;
        public SurfaceStyle outerFinish;
        public List<WallOpening> openings = new List<WallOpening>();
    }

    [Serializable]
    public sealed class WallOpening
    {
        public string id = Guid.NewGuid().ToString("N");
        public string assetId = "";
        public float tPosition = 0.5f;
        public float width = 1.1f;
        public float sillHeight;
        public float lintelHeight = 2.26f;
        public float archRise = 0.065f;
        public int moduleCount = 1;
        public SurfaceStyle trimStyle;
        public bool isOpen;
    }

    [Serializable]
    public sealed class FloorSlabData
    {
        public string id = Guid.NewGuid().ToString("N");
        public string assetId = "";
        public string parentId = "";
        public Vector3 position;
        public float yaw;
        public float width;
        public float depth;
        public float thickness = Escala.Laje;
        public float curveBulge;
        public SurfaceStyle topStyle;
        public SurfaceStyle trimStyle;
        public List<Vector2> customPolygon = new List<Vector2>();
    }

    [Serializable]
    public sealed class FloorOpening
    {
        public string id = Guid.NewGuid().ToString("N");
        public Vector2 center;
        public Vector2 size;
        public float yaw;
    }

    [Serializable]
    public sealed class RoomOverride
    {
        public string roomId = "";
        public SurfaceStyle floorStyle;
        public SurfaceStyle ceilingStyle;
    }

    [Serializable]
    public sealed class RoofVolume
    {
        public string id = Guid.NewGuid().ToString("N");
        public string assetId = "";
        public string parentId = "";
        public Vector3 position;
        public float yaw;
        public float width;
        public float depth;
        public float height;
        public SurfaceStyle style;
    }

    [Serializable]
    public sealed class PlacedObject
    {
        public string id = Guid.NewGuid().ToString("N");
        public string stableAssetId = "";
        public MountType mount = MountType.Floor;
        public string parentId = "";
        public Vector3 position;
        public float yaw;
        public Vector3 dimensions = new Vector3(3f, 3f, 0.2f);
        public float curveBulge;
        public float uniformScale = 1f;
        public SurfaceStyle primaryStyle;
        public SurfaceStyle secondaryStyle;
        public bool stateFlag;
    }

    [Serializable]
    public sealed class AvatarProfile
    {
        public int skinIndex;
        public int hairIndex;
        public int shirtPaletteIndex;
    }

    [Serializable]
    public sealed class ProgressionState
    {
        public int activeCommissionIndex = -1;
        public int completedBitmask;
    }
}
