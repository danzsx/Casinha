# Contexto Consolidado do Projeto · Casinha

> **Fonte única de verdade (Single Source of Truth)** para orientar todas as sessões futuras de direção criativa, game design, direção de arte, UX, áudio e engenharia de *Casinha*.

---

## 1. Identidade e Visão de Produto

| Atributo | Definição |
|---|---|
| **Título** | *Casinha* |
| **Tagline** | *"Um canto do seu jeito."* · Conceito de marca: *"Uma casa, ramo por ramo."* |
| **Gênero** | Cozy game brasileiro 3D de construção arquitetônica livre, decoração e exploração de interiores e quintais |
| **Diferencial central** | **Liberdade arquitetônica intuitiva e orgânica** — curvas, arcos, cobogós, níveis, varandas, telhados compostos e acabamentos vernaculares — combinada a uma **identidade visual e cultural brasileira calorosa, tátil e habitável** |
| **Plataforma alvo** | **Steam** (Windows x64 primário; meta *Steam Deck Playable/Verified*) |
| **Localização inicial** | Português Brasileiro (`PT-BR`), Inglês (`EN`) e Espanhol (`ES`) |
| **Público-alvo** | Fãs de cozy builders e design de interiores (*Tiny Glade*, *The Sims*, *House Flipper 2*, *Unpacking*, *Summerhouse*) que buscam expressão criativa sem punição e estética calorosa diferenciada |

---

## 2. Os 4 Pilares Inegociáveis

1. **Liberdade Arquitetônica sem Fricção**  
   Construir formas ricas — paredes curvas, arcos, cobogós, varandas elevadas, telhados compostos, recortes de escada — deve ser tão fluido quanto desenhar à mão livre, com precisão métrica opcional (snap/grade/gizmos).
2. **Fidelidade Absoluta à Direção Artística Brasileira**  
   O manual `Casinha-Kit/Casinha/Casinha-Guia.pdf` é a estrela-guia inegociável de cor, luz, forma, UI e referências culturais. Nada deve regredir para aparência de plástico genérico ou low-poly facetado inconsistente.
3. **Escala Habitável e Imersão nos Interiores**  
   *Casinha* nunca deve parecer uma maquete ou tabuleiro. Em escala `1 unidade Unity = 1 metro`, o jogador precisa sentir o espaço pelo corpo, abrir a veneziana, ver a luz das quatro pétalas do cobogó desenhada no chão e a paisagem entrar pela janela.
4. **Aconchego Vivo e Criativamente Recompensador**  
   O **Modo Livre (Sandbox)** permanece 100% desbloqueado desde o primeiro minuto. O **Caderno de Encomendas** é opcional, guiado por histórias afetivas de moradores e sinais de vida cotidiana (café fumegando, gato mudando de poltrona, joão-de-barro no quintal).

---

## 3. Guarda-Corpos do Manual de Identidade Visual

Referência: `Casinha-Kit/Casinha/Casinha-Guia.pdf` (10 páginas) e `Casinha-Kit/Casinha/Paleta.json`.

### 3.1 Paleta Oficial — "As cores vêm do quintal"

| Nome | Hex | Uso principal no manual | Contraste / Regra |
|---|---|---|---|
| **Folha** | `#13483D` | Texto principal e ações primárias | **9,40:1** sobre Cal (dupla base de leitura em menus e mensagens) |
| **Telha** | `#C44929` | Letreiro, telhados, cerâmica e terracota | Reservado a títulos grandes, marca e objetos/materiais de barro |
| **Ipê** | `#FFB927` | Foco e seleção | **6,04:1** com Folha; sempre combinado à flor do cobogó, borda ou mudança de forma (acessibilidade) |
| **Cal** | `#FFF3D2` | Fundos claros de UI e paredes caiadas | Superfície quente de leitura (nunca branco puro `#FFFFFF`) |
| **Veneziana** | `#24806A` | Esquadrias, venezianas e folhagem | Tom característico das janelas brasileiras (evitar azul-cobalto frio na Casa do Ipê) |
| **Morro** | `#9DBB87` | Planos distantes e colinas atmosféricas | Perspectiva aérea quente/esverdeada |
| **Barro** | `#702D20` | Sombra do título, terra e madeira escura | Sombra quente para UI e elementos estruturais |
| **Café** | `#38281F` | Detalhes escuros e acentos finos | Nunca preto absoluto puro |

### 3.2 Tipografia (SIL Open Font License)

- **Fraunces Bold** (`36–56 px`): serifas arredondadas que acompanham o volume do letreiro; uso em títulos curtos, nomes de casas e mensagens de boas-vindas.
- **DM Sans Regular** (`18–24 px`): orientações, textos corridos e descrições.
- **DM Sans Bold** (`18–24 px`): comandos diretos, rótulos de ação e destaques.
- Ambas as famílias acompanham licenças `OFL.txt` em `Casinha-Kit/Casinha/Fontes/` (devem ser preservadas na redistribuição).

### 3.3 Mascote — João (joão-de-barro)

- Escolhido porque os joões-de-barro constroem o ninho em dupla.
- Acompanha quem constrói: **título principal** (pousado no "i"), **ícone do jogo** (sem o ramo e com olho ampliado até `48 px`) e **aviso "Casa salva!"**.
- Evolução esperada: ganhar presença delicada no mundo 3D (pousando no beiral, muro ou árvore do quintal).

### 3.4 Motivos, Referências Culturais e Regras de Cena (p. 6, 7 e 10)

- **Flor do cobogó (4 pétalas)**: recorta paredes, **projeta luz padronizada no piso** e atua como marcador único de foco em amarelo (`Ipê`) na interface.
- **Casa de Vidro (Lina Bo Bardi)**: a janela enquadra os mesmos morros da varanda — a paisagem entra na sala e continua a cena da fachada.
- **A Lua (Tarsila do Amaral, 1928)**: planos ondulados separam colinas e céu; o sol aparece como disco de cor quente.
- **Brasilidades (Carol Zuliani)**: formas orgânicas e pequenas marcas de pincel dão textura pictórica à vegetação.
- **Frankie Magazine (Rick Hyde)**: formas limpas, calor retrô e o gato ocupando a melhor poltrona.
- **Maite Identity (Guilherme Sperb) & Odara**: repertório gráfico popular e ritmo orgânico do letreiro.
- **Cozy Games Cafe (Citra Gunasiwi)**: ligação visual entre ferramentas de interface e objetos da cena.
- **Regra obrigatória de composição (p. 6)**: *"Ao criar outra casa, escolha um objeto de uso diário, uma planta e um sinal de que alguém passou por ali."*
- **Linguagem de UI de referência (p. 7–9)**:
  - Ícones em grade `32 px`, traço `2,5 px`, pontas redondas; porta e janela repetem o arco da varanda; nomes sempre visíveis abaixo das ferramentas.
  - HUD minimalista em **3 zonas**: pílula da casa + status *Salvo* (topo esquerdo), 3 botões circulares *Desfazer / Foto / Ajustes* (topo direito) e dock inferior centralizado (*Paredes, Portas, Janelas, Móveis, Jardim, Pintura* — ou categorias equivalentes enxutas).

---

## 4. Inventário Técnico Atual (Linha de Base `v0.1.0`)

### 4.1 Motor, Pipeline e Pacotes

- **Unity**: `6000.7.1f1 (d6f3d73be958)` instalado em `C:\Program Files\Unity\Hub\Editor\6000.7.1f1`.
- **Pipeline gráfico**: URP `17.7.0` (`PC_RPAsset.asset`, `PC_Renderer.asset` com Forward+ `m_RenderingMode: 2`, Color Space Linear `m_ActiveColorSpace: 1`, HDR ativo, MSAA 2x, SSAO ativo).
- **Entrada ativa**: `activeInputHandler: 2` (Both — legado `UnityEngine.Input` usado nos scripts; `com.unity.inputsystem` `6.7.0` instalado e ocioso).
- **Pacotes já instalados e subutilizados**: `com.unity.cinemachine` (`6.7.0`), `com.unity.inputsystem` (`6.7.0`), `com.unity.ugui` (`2.7.0`), `com.unity.test-framework` (`1.9.0`), `com.unity.timeline` (`6.7.0`), `com.unity.ai.navigation` (`2.0.17`), `com.unity.modules.localizationruntime`.
- **Cena inicial**: `Casinha/Assets/Scenes/Casinha.unity` vazia; `StartGame()` em `Jogo.cs` (`[RuntimeInitializeOnLoadMethod]`) instancia toda a aplicação em runtime.
- **Compilação atual**: `Casinha/Assets/Editor/Entrega.cs` gera `../Jogar/Casinha.exe` (Windows x64, Mono, janela `1366×768` redimensionável).

### 4.2 Código Existente (`Casinha/Assets/Scripts/` — 16 arquivos, ~5.000 linhas)

| Arquivo | Linhas | Responsabilidade atual |
|---|---|---|
| `Jogo.cs` | 716 | Bootstrap, loop de edição, câmera orbital, undo/redo, persistência `.tmp`/`.bak`, preview/vínculos |
| `Interface.cs` | 764 | Toda a UI em IMGUI legado (`OnGUI`), catálogo, inspetor, modais, encomendas |
| `Catalogo.cs` | 751 | Lista plana `Oficina.items` (120 itens) e geração procedural genérica |
| `Passeio.cs` | 450 | Primeira/terceira pessoa, interação, avatar procedural, modo foto, áudio/síntese |
| `Arquitetura.cs` | 441 | Modelos `Casa`/`Peca`, paleta 24 cores, geração procedural de paredes, pisos, arcos, telhados |
| `Verificacao.cs` | 365 | Ensaio automatizado in-build (`-verificar`), capturas PNG e benchmark 300 peças |
| `TerrenoEditor.cs` | 251 | Pincel de relevo (240 carimbos), `VistaRua`, `Planta`, `GerarComodo`, `Entrar`, grade |
| `Bairro.cs` | 212 | Geração procedural das 3 casas-vitrine (`Casa do Ipê`, `Sobrado da Rua`, `Casa da Restinga`) |
| `Contorno.cs` | 187 | Triangulação ear-clipping (`Slab`), `Split`, `BuildFloor` por contorno |
| `Paisagem.cs` | 187 | Heightmap `160×160` com regularização sob pisos térreos, morros, mar, árvores e grama |
| `Marcenaria.cs` | 180 | 6 peças hero artesanais (`Poltrona`, `MesaPalha`, `Tapete`, `Aparador`, `Gato`, `Petala`/cobogó) |
| `Preferencias.cs` | 127 | Remapeamento de teclas, acessibilidade (`Movimento suave`, tamanho de texto), abafamento sonoro |
| `Miniaturas.cs` | 71 | Renderização runtime `108×108` de ícones do catálogo em `RenderTexture` |
| `Contato.cs` | 65 | Mapa RGBA `512×512` em CPU para oclusão de contato de até 4 pavimentos |
| `Escala.cs` | 57 | Constantes métricas (`1u = 1m`: andar `3m`, parede `0.18m`, olhos `1.63m`, porta `1.10m`, janela `1.80m`) |
| `Forma.cs` | 136 | Construtor de malhas procedurais (`Q`, `Box`, `Bar`, `Rod`, `Ball`) — apenas posição e cor de vértice |

**Shaders atuais (`Casinha/Assets/Resources/`)**: `Barro.shader` (70 linhas, shader único para tudo) e `Ceu.shader` (28 linhas).

### 4.3 Métricas de Linha de Base (`Verificacao/play11.log` — 1080p, AMD Radeon Graphics, D3D11)

- **Geometria (300 peças)**: `722.583` vértices e `473.241` triângulos (excluindo terreno, cenário e UI).
- **Frametime (180 frames, limite 60 fps)**: mediana `16,67 ms`, percentil 95 `16,72 ms`.
- **Testes automatizados existentes**: legado (63 peças), catálogo (120 itens + 17 tipos de construção), circulação nos 3 terrenos, escada (`3,01 m`), câmera em primeira/terceira pessoa, relevo, cômodo, contorno curvo, vínculos, persistência `.tmp`/`.bak` e 20 ciclos de reforma.
- **Pacotes arquivados**: `Casinha-Windows.zip`, `Casinha-Unity.zip`, `Casinha-Kit.zip` e histórico anterior em `Verificacao/Antes/`.

### 4.4 Ambiente Local e Pendências Críticas

- **Sem Git / LFS**: o workspace está dentro de `OneDrive\Documentos\Casinha - cozy game` e nem `git` nem `blender` estão instalados no `PATH` atual.
- **Pendência legal / Steam (`RECURSOS.md`)**:
  - 6 faixas Ogg (`Menu`, `Obra`, `Passeio`, `Serra`, `Rua`, `Mar`) e WAVs em `AudioFonte/` foram gerados com **OpenAI Sound**.
  - Ilustrações `Varanda.png` e `Sala.png` (em `Casinha-Kit/Casinha/Arte/` e `Assets/Resources/`) foram geradas com **IA**.
  - **Diretriz**: planejar substituição por trilha/arte autorais ou licenciadas antes da publicação comercial (ou, se qualquer asset gerado por IA permanecer, realizar a declaração obrigatória na Steam).
- **Cópia de segurança**: fontes estão duplicadas em `Assets/Fontes/` e `Assets/Resources/`.

---

## 5. Regras de Continuidade para Próximas Sessões

### Checklist de Início de Sessão
1. Ler `docs/README.md` (estado atual e fase ativa).
2. Consultar este arquivo (`CONTEXTO-PROJETO.md`) para não violar pilares nem o manual visual.
3. Ler a fase ativa em `docs/PLANO-DIRETOR-FASES.md` e os contratos técnicos em `docs/ARQUITETURA-ALVO.md`.

### Invariantes de Preservação
- **Escala física**: manter sempre `1 unidade Unity = 1 metro` (`Escala.cs` como referência).
- **Compatibilidade de saves**: nunca quebrar a leitura de arquivos `Casa*.json` v1; evoluir via migrador `v1 → v2`.
- **Segurança de dados**: preservar gravação atômica (`.tmp` → validação → `File.Replace` com `.bak`).
- **Qualidade verificável**: toda entrega estrutural deve atualizar/expandir os testes automatizados e registrar novas métricas de desempenho comparáveis à linha de base.
- **Acessibilidade**: preservar `Movimento suave`, escala de texto, remapeamento de teclas e indicação não-exclusiva por cor (`Ipê` + forma/flor do cobogó).

### Protocolo de Atualização
Ao encerrar qualquer marco ou fase:
1. Atualizar o quadro **Estado Atual do Projeto** em `docs/README.md`.
2. Atualizar métricas/inventário em `CONTEXTO-PROJETO.md` se a estrutura ou versão mudar.
3. Marcar o status dos *Quality Gates* em `docs/PLANO-DIRETOR-FASES.md` com evidências (logs, screenshots, métricas de profiler).
