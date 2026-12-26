# Arquitetura-Alvo e Especificação Técnica · Casinha

> Especificação de engenharia de referência para guiar a refatoração modular, o novo motor de liberdade arquitetônica, o pipeline híbrido de arte/shaders URP Forward+, a persistência v2 e os orçamentos quantitativos de desempenho.

---

## 1. Estrutura de Pastas e Assembly Definitions (`.asmdef`)

A migração elimina a God-Class `partial class Jogo` e organiza o código em módulos com dependências unidirecionais claras (tempo de compilação rápido, testabilidade isolada e zero código de teste no build final).

```text
Casinha/Assets/_Project/
├── Scripts/
│   ├── Core/               (Casinha.Core.asmdef)         — Modelos, Escala, eventos, CommandHistory
│   ├── Architecture/       (Casinha.Architecture.asmdef) — WallGraph, RoomDetector, RoofSolver, Builders
│   ├── Catalog/            (Casinha.Catalog.asmdef)      — CatalogDatabase, CatalogItemDefinition (SO)
│   ├── World/              (Casinha.World.asmdef)        — Terreno heightfield, Biomes, Atmosphere, Micro-vida
│   ├── Interaction/        (Casinha.Interaction.asmdef)  — IBuildTool, Gizmos 3D, Snapping, Câmeras, Passeio, Foto
│   ├── UI/                 (Casinha.UI.asmdef)           — UI Toolkit (UXML/USS), ViewModels, Miniaturas
│   ├── Audio/              (Casinha.Audio.asmdef)        — SoundscapeDirector, stems, foley, reverb/LPF
│   ├── Progression/        (Casinha.Progression.asmdef)  — CommissionSystem, RoomEvaluator, PostcardAlbum
│   ├── Persistence/        (Casinha.Persistence.asmdef)  — AtomicFileIO, SaveSchemaV2, MigratorV1ToV2
│   └── Platform/           (Casinha.Platform.asmdef)     — InputSystem wrapper, Localization, Steamworks
├── Content/
│   ├── Catalog/            — ScriptableObjects + Prefabs com LODs + Trim Sheets / Atlas
│   ├── Materials/          — Shaders URP Forward+ e materiais compartilhados
│   ├── Biomes/             — BiomeProfile (Serra, Rua, Litoral, futuros)
│   ├── Audio/              — Stems Ogg/Vorbis + bibliotecas de foley
│   └── UI/                 — UXML, USS (tokens de Paleta.json), fontes OFL, ícones SVG/PNG
└── Tests/
    ├── EditMode/           — Testes unitários de grafo, triangulação, telhados, migração v1→v2
    └── PlayMode/           — Testes de câmera, colisão, circulação, UI, SOAK e captura visual
```

### Grafo de Dependências Permitido

- `Core` → *(nenhuma dependência interna)*
- `Catalog`, `Persistence` → `Core`
- `Architecture` → `Core`, `Catalog`
- `World` → `Core`, `Architecture`, `Catalog`
- `Audio`, `Progression`, `Platform` → `Core`, `Catalog`
- `Interaction` → `Core`, `Architecture`, `Catalog`, `World`, `Audio`, `Platform`
- `UI` → `Core`, `Catalog`, `Interaction`, `Progression`, `Platform`, `Persistence`
- `Editor/` → ferramentas de build CLI, gerador de miniaturas `256×256`, validadores de catálogo e budgets.
- `Tests/` → isolados em assemblies próprios (`UNITY_INCLUDE_TESTS`), nunca empacotados no executável comercial.

---

## 2. Grafo Arquitetônico Topológico e Save Schema v2

Substitui a lista plana `List<Peca>` (onde portas/janelas eram paredes inteiras sem nós compartilhados) por um modelo arquitetônico profissional e extensível.

### 2.1 Entidades Principais

```csharp
// Representação conceitual do Save Schema v2
public sealed class LotDocument
{
    public int SchemaVersion = 2;
    public string LotId;
    public string Title;
    public string BiomeId;                  // "serra", "rua", "litoral", ...
    public TerrainHeightGrid Terrain;       // heightfield contínuo + máscara de pintura (grama/terra/pedra)
    public List<LevelData> Levels;          // pavimentos + suporte a plataformaOffset (meio-nível / varanda)
    public List<RoofVolume> Roofs;          // coberturas integradas (1, 2, 4 águas, beiral, forro)
    public List<PlacedObject> Objects;      // móveis, props, plantas, luzes, detalhes
    public AvatarProfile Avatar;
    public ProgressionState Progression;
}

public sealed class LevelData
{
    public int LevelIndex;
    public float BaseElevation;             // ex.: 0.0, 0.54 (varanda elevada), 3.0, 6.0
    public float Height;                    // pé-direito livre (padrão 3.0 m)
    public List<WallNode> Nodes;            // vértices 2D compartilhados (X, Z)
    public List<WallSegment> Walls;         // liga NodeAId -> NodeBId
    public List<FloorOpening> StairCutouts; // recortes automáticos para escadas/átrios
    public List<RoomOverride> RoomOverrides;// piso/forro por cômodo detectado automaticamente
}

public sealed class WallSegment
{
    public string Id;
    public string NodeAId, NodeBId;
    public float Thickness;                 // padrão 0.18 m
    public float HeightOverride;            // 0 = usa altura do nível
    public float CurveBulge;                // 0 = reta; != 0 = arco suave em metros
    public SurfaceStyle InnerFinish;        // cor + acabamento interno independentes
    public SurfaceStyle OuterFinish;        // cor + acabamento externo independentes
    public List<WallOpening> Openings;      // múltiplas portas/janelas/arcos/cobogós livres
}

public sealed class WallOpening
{
    public string Id;
    public string AssetId;                  // StableId no CatalogDatabase (ex.: "win_veneziana_dupla")
    public float TPosition;                 // 0..1 ao longo do comprimento da parede (reta ou curva)
    public float Width;                     // metros
    public float SillHeight;                // metros (0 para portas e arcos)
    public float LintelHeight;              // metros
    public float ArchRise;                  // flecha do arco (0 = reto)
    public SurfaceStyle TrimStyle;          // cor/madeira da esquadria/veneziana
    public bool IsOpen;
}

public sealed class PlacedObject
{
    public string Id;
    public string StableAssetId;            // NUNCA índice numérico!
    public MountType Mount;                 // Floor | Wall | Ceiling | Surface | Terrain
    public string ParentId;                 // mesa, parede ou peça-mãe
    public Vector3 LocalPosition;
    public Quaternion LocalRotation;
    public float UniformScale;
    public SurfaceStyle PrimaryStyle;
    public SurfaceStyle SecondaryStyle;
    public bool StateFlag;                  // aceso/apagado, aberto/fechado
}
```

### 2.2 Regras Geométricas e de Edição
- **Mitras e cantos**: em cada `WallNode`, ordenar segmentos incidentes por ângulo e gerar junções chanfradas/mitras para L, T e X (incluindo paredes curvas).
- **Faces independentes**: `ProceduralWallMeshBuilder` gera submalhas/grupos distintos para face esquerda (`Inner`), face direita (`Outer`), topo/espessura e rodapé/cimalha — permitindo pintar a sala de *Cal* e a fachada de *Telha* ou *Ocre*.
- **Aberturas livres**: recortar a seção da parede em torno de todos os `WallOpening` ordenados por `TPosition`, gerando peitoril, verga curva, batente e colisão apenas nas áreas sólidas restantes.
- **Reconstrução incremental**: durante arraste de nó/parede, atualizar **apenas** o trecho e seus vizinhos imediatos (e `MeshCollider` somente no `OnCommit` ou em throttled batch), eliminando travamentos.
- **Detecção automática de cômodos**: usar ciclos mínimos planares no `WallGraph` (suportando subdivisão de trechos curvos) para gerar pisos/forros exatos e aplicar `Signed Distance` real na regularização do terreno (corrigindo `BUG-10`).

### 2.3 Undo/Redo via Command Pattern
- Cada operação implementa `IBuildCommand { Execute(); Undo(); Label; }`.
- Comandos compactos (ex.: `MoveWallNodeCommand`, `AddOpeningCommand`, `PaintSurfaceCommand`, `SculptTerrainStrokeCommand`) substituem os 64 snapshots JSON inteiros da casa, reduzindo uso de RAM e latência em casas grandes.

### 2.4 Estratégia de Migração `v1 → v2`
1. Ler e validar `Casa` v1 (mantendo `Write()`/`.tmp`/`.bak` intactos).
2. Agrupar pontas de peças `wall == true` com distância `< 0,07 m` em `WallNode` compartilhados.
3. Converter `Parede` em `WallSegment` simples; converter `Porta`, `Janela` e `Arco` em `WallSegment` contendo `WallOpening` equivalente (preservando `Vao`, `Peitoril`, `Topo`, `rise`, `offset`, `curve` e `trim`).
4. Mapear cada string de `Oficina.items` para seu `StableAssetId` via dicionário fixo versionado (`LegacyItemMap`).
5. Copiar `relevo` (carimbos v1) para `TerrainHeightGrid` avaliando `Paisagem.Altura()` uma única vez na conversão.
6. Salvar backup original `*.v1.bak` antes de gravar o primeiro arquivo `v2`.

---

## 3. Pipeline Híbrido de Arte, Rendering e Shaders (URP Forward+)

### 3.1 Estratégia Híbrida
- **Assets 3D autorais (GLB/FBX com LOD0/LOD1/LOD2)**: móveis, eletrodomésticos, objetos cotidianos, vegetação (ipê, bananeira, costela-de-adão, coqueiro, flores), luminárias, portas/janelas detalhadas, avatar humanoide, gato, joão-de-barro e casario vizinho.
- **Tectônica paramétrica (malha gerada no Unity)**: paredes retas/curvas, recortes de abertura, pisos/lajes/degraus, telhados multi-plano com beiral/forro e módulos de cobogó.
- **Requisito obrigatório de geometria**: UVs limpos (UV0 para albedo/normal/roughness em espaço métrico consistente), normais calibradas (bevel nas quinas em vez de flat-shading bruto) e mapas pictóricos sutis (estilo guache/pincelada controlada).

### 3.2 Configuração URP (`17.7.0`, Forward+)
- `PC_Renderer.asset`: manter **Forward+** (`m_RenderingMode: 2`) para suportar dezenas de luminárias internas sem limite artificial de 8 luzes (`_Lamps[8]`).
- `UniversalAdditionalCameraData`: `renderPostProcessing = true`, `antialiasing` configurável (MSAA 2x/4x ou SMAA/TAA).
- **Sombras**: `4096` (Qualidade Alta) / `2048` (Média), 4 cascatas calibradas (`ShadowDistance` ajustável `45–60 m`), `shadowBias` em torno de `0.02–0.05` e `shadowNormalBias` em `0.4–0.8` (eliminando *peter-panning* e recuperando sombras finas de venezianas e cobogós).
- **Iluminação indireta em interiores**: `Adaptive Probe Volumes` (APV) ou iluminação hemisférica/ambiente calibrada por zona interna/externa + reflexão de `ReflectionProbe` em vidros e cerâmicas, eliminando os tetos marrons.
- **Post-Processing Volume (calibrado à paleta oficial)**: `Color Adjustments` (temperatura quente controlada), `Bloom` sutil apenas em emissives/sol (threshold `≥ 1.0`), `Tonemapping` (Neutral/ACES afinado para não lavar `Cal` nem saturar `Telha`), `Vignette` quase imperceptível e `Depth of Field` exclusivo do Modo Foto.

### 3.3 Suíte de Shaders (Compatíveis com SRP Batcher & GPU Instancing)

> **Regra de engenharia**: Todo shader deve declarar `CBUFFER_START(UnityPerMaterial) ... CBUFFER_END` e `#pragma multi_compile_instancing`. **Proibido** usar `MaterialPropertyBlock` em objetos que dependem de SRP Batcher (usar pool de instâncias de material ou GPU Instancing puro para vegetação/props repetidos).

| Shader | Aplicação | Recursos-chave |
|---|---|---|
| `Casinha/Alvenaria` | Paredes, muros, pilares, cobogós | Triplanar métrico/UV, textura sutil de reboco/caiado, normal + roughness, variação de pátina perto do chão/beiral, suporte a cor interna/externa |
| `Casinha/SuperficiePBR` | Pisos, madeiras, terracota, ladrilho hidráulico, tecidos, móveis | Albedo + tint de paleta, normal, roughness/smoothness, AO, suporte a brilho cerâmico/esmalte sutil |
| `Casinha/Vidro` | Janelas, cristaleira, potes | Transparência suave, Fresnel de reflexão do entorno, tint quente discreto |
| `Casinha/Folhagem` | Árvores, palmeiras, bananeiras, flores, grama | Alpha-cutout/cards pictóricos, translucidez ao contraluz solar, animação de vento por vertex shader, GPU Instancing |
| `Casinha/Agua` | Litoral, fontes, espelhos d'água | Profundidade costeira, espuma animada suave, reflexo estilizado quente |
| `Casinha/CeuTarsila` | Skybox | Gradiente solar quente fiel ao manual, disco solar estilizado, nuvens pictóricas em camadas e presets dinâmicos (Manhã / Tarde Dourada / Entardecer / Chuva / Noite) |

**Assinatura de luz do cobogó (obrigatória)**: garantir projeção nítida das 4 pétalas no piso através de geometria limpa + sombra fina + opção de `Light Cookie`/decal projetivo solar suave quando a luz atravessar painéis de cobogó.

---

## 4. Orçamentos Quantitativos (Performance & Qualidade Steam)

| Métrica | Linha de Base (`v0.1.0`) | Meta Comercial Steam (1080p) | Meta Steam Deck (800p) |
|---|---|---|---|
| **FPS / Frametime** | 300 peças: med `16,67 ms`, p95 `16,72 ms` (cap 60 fps) | **1.000 peças**: `≥ 60 FPS` (`p95 ≤ 16,6 ms`) em GPU entrada (GTX 1060 / RX 580 / iGPU moderna) | `≥ 40–60 FPS` estáveis |
| **Triângulos visíveis (cena completa)** | `473.241` tris *(só 300 peças, sem cenário)* | `≤ 350.000 – 500.000` tris *(1.000 peças + cenário + LODs)* | `≤ 300.000` tris |
| **Draw calls / Batches** | Não medido (quebrado por `MaterialPropertyBlock`) | `≤ 150` batches (SRP Batcher + GPU Instancing) | `≤ 120` batches |
| **GC Alloc em gameplay estável** | Alto (IMGUI `new GUIStyle`, `JsonUtility` por sync) | **`< 1 KB/frame`** (`0 B` na UI em repouso) | `< 1 KB/frame` |
| **Carregamento de lote** | Não medido | **`< 1,5 s`** (SSD) | `< 2,5 s` |
| **Memória (VRAM / RAM)** | Não medido | VRAM `≤ 2 GB`, RAM `≤ 4 GB` | RAM total `≤ 4 GB` |
| **Estabilidade (Soak Test)** | Teste curto (~60 s) | `4 h` contínuas sem crash, vazamento `< 5%` | `2 h` contínuas estáveis |

### Principais Alavancas de Otimização de Geometria
- **Telhados**: trocar cilindros individuais por telha por plano inclinado + normal/height map de telha colonial + calhas/cumeeiras/beirais modelados apenas na silhueta (~**20× menos triângulos**).
- **Árvores (Ipê etc.)**: trocar `1.248` esferas por árvore por tronco modelado + cards/clusters pictóricos com GPU Instancing (~**15× menos triângulos** e silhueta infinitamente mais fiel ao manual).
- **Pisos e tapetes**: trocar caixas 3D por taco e `17.408` vértices do `Tapete` por plano único com UV + normal/roughness/alpha fringe (~**50× menos vértices**).
- **Terreno**: trocar `160×160` quads não-compartilhados (`102.400` vértices) por malha indexada em chunks com vértices compartilhados e LODs (~**4× menos vértices** e atualização localizada ao esculpir).
