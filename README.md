<p align="center">
  <img src="Casinha-Kit/Casinha/Marca/Casinha.png" alt="Casinha" width="460" />
</p>

<h3 align="center">Um canto do seu jeito.</h3>

<p align="center">
  <strong>Cozy game brasileiro 3D de construção arquitetônica livre, decoração e exploração de interiores e quintais.</strong><br/>
  Construa uma casa, ramo por ramo — com paredes curvas, arcos, cobogós, varandas elevadas e o calor da arquitetura vernacular brasileira.
</p>

<p align="center">
  <img alt="Unity" src="https://img.shields.io/badge/Unity-6000.7.1f1-13483D?style=for-the-badge&logo=unity&logoColor=FFF3D2" />
  <img alt="URP" src="https://img.shields.io/badge/URP-17.7.0_Forward+-C44929?style=for-the-badge" />
  <img alt="Plataforma" src="https://img.shields.io/badge/Windows-x64-24806A?style=for-the-badge&logo=windows&logoColor=FFF3D2" />
  <img alt="Status" src="https://img.shields.io/badge/Fase_0-Concluída-FFB927?style=for-the-badge&labelColor=13483D" />
</p>

---

<p align="center">
  <img src="Casinha-Kit/Casinha/Arte/Varanda.png" alt="Conceito visual da varanda de Casinha" width="88%" />
</p>

## Sobre o Projeto

**Casinha** é um jogo aconchegante (*cozy game*) desenvolvido em **Unity** com foco em **liberdade arquitetônica intuitiva**, **escala habitável (`1 unidade = 1 metro`)** e **identidade cultural brasileira**.

Em vez de apenas posicionar blocos em uma grade rígida, o jogador pode moldar paredes curvas, combinar arcos, abrir vãos em múltiplas proporções, usar cobogós de quatro pétalas, vincular peças entre si e passear em primeira ou terceira pessoa pelos cômodos que criou — tudo guiado pela paleta e tipografia do manual oficial de identidade visual.

### Pilares do Jogo
- **Liberdade Arquitetônica sem Fricção** — construir formas orgânicas e precisas deve ser prazeroso como desenhar à mão livre.
- **Fidelidade à Direção Artística Brasileira** — inspirado no quintal brasileiro, no cobogó, na Casa de Vidro de Lina Bo Bardi e nas paisagens de Tarsila do Amaral.
- **Escala Habitável e Imersão** — cada casa deve convidar a entrar, abrir a veneziana, ver a luz desenhada no chão e sentir o espaço pelo corpo.
- **Aconchego Vivo** — Modo Livre 100% desbloqueado, *Caderno de Encomendas* opcional e pequenos sinais de vida cotidiana.

---

## Paleta Oficial — *As cores vêm do quintal*

| Cor | Hex | Uso |
|---|---|---|
| **Folha** | `#13483D` | Texto principal e ações primárias |
| **Telha** | `#C44929` | Letreiro, telhados, cerâmica e terracota |
| **Ipê** | `#FFB927` | Foco, seleção e destaques |
| **Cal** | `#FFF3D2` | Fundos claros de UI e paredes caiadas |
| **Veneziana** | `#24806A` | Esquadrias, venezianas e folhagem |
| **Morro** | `#9DBB87` | Planos distantes e colinas atmosféricas |
| **Barro** | `#702D20` | Sombra do título, terra e madeira escura |
| **Café** | `#38281F` | Detalhes escuros e acentos finos |

**Tipografia:** `Fraunces Bold` (títulos) e `DM Sans Regular / Bold` (interface e leitura), sob licença SIL Open Font License.

---

## Arquitetura Técnica (Pós-Fase 0)

O código em `Casinha/Assets/_Project/` está organizado em **13 assemblies modulares (`.asmdef`)**:

```text
Casinha/Assets/_Project/
├── Scripts/
│   ├── Core/          # Modelos, Escala (1u = 1m), Palette, Save Schema v2, CommandHistory
│   ├── Catalog/       # CatalogIds (137 StableIds), CatalogRegistry e ScriptableObjects
│   ├── Persistence/   # Escrita atômica (.tmp/.bak), validador v1, migrador v1 → v2 e cache
│   ├── Architecture/  # Builders procedurais de paredes, telhados, pisos, marcenaria e catálogo
│   ├── World/         # Terreno, horizonte, 3 casas-vitrine (Bairro) e sombras de contato
│   ├── Audio/         # Música, ambiência por lote e abafamento acústico interno
│   ├── Progression/   # Sistema de encomendas (6 pedidos opcionais)
│   ├── Platform/      # Preferências, remapeamento de teclas e acessibilidade
│   ├── Interaction/   # Editor, exploração (1ª/3ª pessoa), Modo Foto e miniaturas
│   ├── UI/            # Composition root (CasinhaApp) e HUD atual
│   └── Editor/        # Build CLI Windows x64 e sincronizador do CatalogDatabase
└── Tests/
    ├── EditMode/      # 9 testes unitários NUnit (isolados do build final)
    └── PlayMode/      # 3 testes de integração NUnit (isolados do build final)
```

---

## Roadmap até a Steam

| Fase | Foco | Status |
|---|---|---|
| **Fase 0** | Fundação de Engenharia, Git/LFS, `.asmdef`, Command Pattern, Save v2, Testes NUnit e Correções P0 | ✅ **Concluída** |
| **Fase 1** | Motor de Liberdade Arquitetônica (grafo topológico de paredes, aberturas livres, gizmos 3D, telhados e terreno contínuo) | 🔜 Próxima |
| **Fase 2** | Câmeras Naturais (Cinemachine), corte direcional inteligente, 1ª/3ª pessoa, avatar articulado e redesenho das 3 casas | ⏳ Planejada |
| **Fase 3** | Direção de Arte Brasileira, shaders URP Forward+, céu Tarsila, cobogó luminoso no piso e **Vertical Slice da Casa do Ipê** | ⏳ Planejada |
| **Fase 4** | Migração completa para **UI Toolkit**, Unity Input System + gamepad/Steam Deck, onboarding e localização (`PT-BR`/`EN`/`ES`) | ⏳ Planejada |
| **Fase 5** | Identidade Sonora Brasileira adaptativa, foley por material e *Caderno de Encomendas* com álbum de cartões-postais | ⏳ Planejada |
| **Fase 6** | Otimização (LODs, IL2CPP), Steamworks (Cloud, Conquistas, Workshop), auditoria legal e Demo Steam Next Fest | ⏳ Planejada |

---

## Como Executar e Validar

### Requisitos
- **Unity `6000.7.1f1`** (com suporte de compilação Windows x64)
- **Git LFS** (`git lfs pull` para baixar assets binários)

### Abrir no Editor
1. Clone o repositório e baixe os arquivos LFS:
   ```bash
   git clone https://github.com/danzsx/Casinha.git
   cd Casinha
   git lfs pull
   ```
2. No **Unity Hub**, adicione a pasta `Casinha/` (contendo `Assets`, `Packages` e `ProjectSettings`).
3. Abra `Assets/Scenes/Casinha.unity` e pressione **Play**.

### Build e Testes via CLI
```powershell
# Testes EditMode
Unity.exe -batchmode -nographics -projectPath Casinha -runTests -testPlatform EditMode -testResults Verificacao\editmode-results.xml -logFile Verificacao\editmode.log

# Testes PlayMode
Unity.exe -batchmode -projectPath Casinha -runTests -testPlatform PlayMode -testResults Verificacao\playmode-results.xml -logFile Verificacao\playmode.log

# Build Windows x64 (gera Jogar/Casinha.exe)
Unity.exe -batchmode -nographics -quit -projectPath Casinha -executeMethod Casinha.Editor.BuildPipelineCli.BuildWindows -logFile Verificacao\build.log
```

---

## Documentação

- [`docs/README.md`](docs/README.md) — Índice da documentação permanente e estado atual.
- [`docs/CONTEXTO-PROJETO.md`](docs/CONTEXTO-PROJETO.md) — Fonte única de verdade (visão, pilares, paleta e inventário técnico).
- [`docs/DIAGNOSTICO-ALFA.md`](docs/DIAGNOSTICO-ALFA.md) — Diagnóstico detalhado da alfa `v0.1.0`.
- [`docs/PLANO-DIRETOR-FASES.md`](docs/PLANO-DIRETOR-FASES.md) — Plano diretor completo (Fases 0–6) com critérios objetivos de qualidade.
- [`docs/ARQUITETURA-ALVO.md`](docs/ARQUITETURA-ALVO.md) — Especificação técnica de módulos, Save Schema v2, shaders e budgets.
- [`LEIA-ME.md`](LEIA-ME.md) — Guia de controles e uso para jogadores.
- [`RECURSOS.md`](RECURSOS.md) — Registro de origem, licenças e pendências de assets.

---

<p align="center">
  Feito com carinho para celebrar a arquitetura e o cotidiano brasileiro. 🐦
</p>
