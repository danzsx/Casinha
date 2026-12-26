# Plano Diretor por Fases · Rumo ao Padrão Comercial Steam

> Roadmap estruturado em **7 fases (Fase 0 → Fase 6)** com benchmarks comerciais de referência, entregáveis claros por disciplina e critérios objetivos de qualidade (*Quality Gates / Definition of Done*).

---

## 1. Benchmarks Comerciais (Padrão de Excelência)

Usamos jogos comerciais aclamados como **régua de qualidade** — nunca para copiar sua estética, mas para elevar o nível de execução preservando 100% da identidade brasileira de *Casinha*.

| Referência Comercial | O que absorvemos como padrão | O que **NÃO** copiamos |
|---|---|---|
| **Tiny Glade** | Alegria tátil de construir, adaptação orgânica de arcos/muros/caminhos, folhagem pictórica, luz dourada quente e micro-vida no cenário | Ausência de interiores habitáveis e foco exclusivamente medieval europeu |
| **The Sims 4 / Paralives** | Grafo topológico de paredes, aberturas livres deslizáveis, corte direcional inteligente de paredes, gizmos diretos e níveis/plataformas | Gestão de necessidades punitivas, economia/grind ou visual realista/plastificado |
| **House Flipper 2** | Escala humana crível em primeira pessoa, riqueza tátil de materiais/acabamentos e satisfação tangível ao entregar encomendas | Loop focado em limpeza/demolição repetitiva em vez de arquitetura autoral |
| **Townscaper** | Fluidez instantânea, resposta imediata a cliques/arrastes e beleza espontânea nas curvas | Limitação a grade fechada sem decoração livre de interiores |
| **Animal Crossing: Happy Home Paradise & Unpacking** | Encomendas afetivas com histórias de moradores, objetos cotidianos que contam quem mora ali e zero punição | Bloqueio de ferramentas essenciais de construção ou tom infantilizado excessivo |
| **Firewatch & Eastshade** | Perspectiva atmosférica pictórica, gradação de cor autoral e janela emoldurando uma paisagem viva (Lina Bo Bardi) | Exploração narrativa linear de mundo aberto |
| **Summerhouse & Dorfromantik** | Polimento indie cozy na Steam, áudio relaxante sem fadiga auditiva e modo foto/cartão-postal compartilhável | Mecânicas puramente minimalistas sem navegação interna |

---

## 2. Estratégia do Marco Crítico: Vertical Slice da Casa do Ipê

Antes de escalar todos os **120+ itens do catálogo**, mais biomas ou integração Steamworks, as **Fases 0, 1, 2 e 3** convergem para um **Vertical Slice jogável e digno de trailer Steam** focado na **Casa do Ipê**:
- Construção fluida sobre grafo topológico real (paredes retas/curvas, múltiplas janelas/portas, cobogó, varanda elevada com 3 degraus e telhado com forro).
- Direção de arte 100% fiel ao `Casinha-Guia.pdf` (céu dourado Tarsila, `Veneziana #24806A`, terracota quente, **sombra das 4 pétalas do cobogó no piso**, paisagem entrando pela janela).
- Câmera natural, corte inteligente e visita em 1ª pessoa agradável com gato, café fumegando e joão-de-barro no quintal.
- Somente após aprovar este padrão visual/tátil escalamos o catálogo completo, UI final, áudio final e conteúdo das Fases 4–6.

---

## 3. Roadmap Detalhado (Fase 0 → Fase 6)

### Fase 0 — Fundação de Engenharia, Versionamento & Arquitetura Modular

**Objetivo**: Eliminar riscos operacionais graves, encerrar a God-Class `Jogo`, consertar os bugs P0 e criar uma base modular testável antes de construir novos recursos.

- **Engenharia & Infraestrutura**:
  - Inicializar repositório **Git + Git LFS** em diretório seguro (ou isolar `Library/`, `Temp/`, `Logs/`, `Builds/` e zips fora da sincronização ativa do OneDrive).
  - Avaliar e fixar versão alvo da Unity (manter `6000.7.1f1` vs. alinhar com Unity 6 LTS para estabilidade comercial de longo prazo).
  - Implantar a estrutura `Assets/_Project/` com Assembly Definitions (`.asmdef`) conforme `ARQUITETURA-ALVO.md`.
  - Decompor `partial class Jogo` nos domínios `Core`, `Architecture`, `Catalog`, `World`, `Interaction`, `UI`, `Audio`, `Progression`, `Persistence` e `Platform`.
  - Criar `CatalogItemDefinition` (`ScriptableObject`) com `string StableId` eliminando índices mágicos em `Oficina.items`.
  - Substituir snapshots JSON de Undo/Redo por **Command Pattern** (`IBuildCommand`, `CommandHistory`).
  - Definir **Save Schema v2** e implementar `SaveMigratorV1ToV2` preservando escrita atômica `.tmp` → validação → `.bak`.
  - Remover `Verificacao.cs` do build final e migrar ensaios para **Unity Test Framework** (`EditMode` / `PlayMode`) + script CLI de build e testes.
  - Consolidar fontes duplicadas (remover cópias redundantes entre `Assets/Fontes/` e `Assets/Resources/`).
- **Correções P0 imediatas**:
  - `BUG-01`: eliminar leitura de disco por frame em `Modal()`.
  - `BUG-02`: corrigir orientação/modelo provisório do `Pendente`.
  - `BUG-03`: eliminar gimbal lock no Modo Foto.
  - `BUG-04`: limpar `CopyPasteTestComponent2` de `DefaultVolumeProfile.asset`.
- **Quality Gates (DoD) — ✅ CONCLUÍDA**:
  - [x] Repositório Git + LFS funcionando com tag `v0.1.0-baseline` e build limpa reprodutível via CLI (`CASINHA BUILD OK • 116.592.780 bytes`).
  - [x] Zero referências à `partial class Jogo` monolítica e zero índices numéricos mágicos de itens no código de negócio (13 assemblies `.asmdef` + `CatalogIds`).
  - [x] 100% dos saves v1 existentes (`Antes/Reforma.json` 63 peças, `Reforma.json` 87 peças, `Lote.json` 5 peças) abrem sem perda via `SaveMigratorV1ToV2`.
  - [x] Suíte `EditMode` (9/9) + `PlayMode` (3/3) rodando verde via Unity Test Framework sem erros no console.
  - [x] Bugs P0 (`BUG-01` a `BUG-04`) encerrados e cobertos por testes de regressão automatizados.
- **Riscos e mitigação**: Quebra de compatibilidade de arquivos antigos → manter os JSONs de `Verificacao/` como fixture permanente de teste de migração.

---

### Fase 1 — Motor de Liberdade Arquitetônica *(O Grande Diferencial)*

**Objetivo**: Transformar construir em *Casinha* em uma experiência intuitiva, fluida, precisa e arquitetonicamente livre — o principal diferencial competitivo do jogo na Steam.

- **Arquitetura & Construção**:
  - Implementar **Grafo Topológico de Paredes** (`WallNode`, `WallSegment`) com nós compartilhados, suporte a trechos retos e curvos (`curveBulge`), mitras/junções automáticas (L, T, X) e acabamento/cor independente para **face interna e externa**.
  - Refatorar **Aberturas Livres** (`WallOpening`): múltiplas portas, janelas, arcos e painéis de cobogó deslizáveis sobre a mesma parede com recorte real de malha e colisão.
  - Implementar **Detecção Automática de Cômodos** (`RoomDetector`) para pisos e forros em polígonos arbitrários (incluindo curvas e pátios côncavos L/U).
  - **Telhados integrados multi-plano** (`RoofSolver`): beiral configurável, forro interno e madeiramento aparente, oitão real em 2 águas e recorte limpo nas interseções (eliminando invasão de beiral dentro da sala como em `Sala2.png`).
  - **Níveis flexíveis**: suporte a plataformas/varandas elevadas com degraus automáticos (`+0.18 m` a `+1.50 m`), pé-direito duplo e meio-nível.
  - **Recorte automático de laje para escadas** (eliminando montagem manual de 3 pisos ao redor do vão).
  - **Terreno contínuo**: migrar de 240 carimbos discretos para heightfield contínuo com pincel suave (elevar, baixar, nivelar, pintar solo/caminho) e regularização por distância assinada do polígono real da planta (`BUG-10`).
- **UX de Construção**:
  - **Colocação contínua**: manter a ferramenta ativa após clicar para colocar sequência de itens (sair apenas com `Esc`/botão direito).
  - **Fixação inteligente por superfície**: `Floor`, `Wall` (quadros, espelhos, prateleiras, arandelas, cortinas), `Ceiling` (pendentes, lustres), `Surface` (xícara em mesa) e `Terrain`.
  - **Gizmos 3D diretos na cena**: puxar altura, comprimento, arco/curvatura, largura de vão e elevação diretamente sobre o elemento, com guias magnéticas e snap configurável de distância/ângulo.
- **Quality Gates (DoD)**:
  - [ ] Parede curva com 2 janelas + 1 porta pode ser arrastada pelo nó mantendo conexão com vizinhas, aberturas íntegras e pintura distinta interior/exterior.
  - [ ] Mover uma parede em formato L/T recalcula mitras e piso do cômodo sem frestas visíveis (`0` buracos).
  - [ ] Quadros, arandelas e pendentes encaixam diretamente em paredes/tetos sem editar `Elevação` manualmente.
  - [ ] Escada inserida entre pavimentos abre o vão na laje automaticamente e permite subida contínua sem travar.
  - [ ] Arraste em tempo real mantém `≥ 60 FPS` sem reconstruir malhas desnecessárias nem causar picos de GC.
  - [ ] Todos os testes de Undo/Redo cobrem criação/exclusão/fusão de nós, aberturas, telhados e terreno.

---

### Fase 2 — Câmeras Naturais, Escala Habitável & Interiores Imersivos

**Objetivo**: Eliminar definitivamente a sensação de "maquete" e tornar explorar e habitar cada cômodo prazeroso e cinematográfico.

- **Sistemas de Câmera (Cinemachine `6.7.0`)**:
  - Câmera de edição com amortecimento/inércia, limite inteligente de colisão (não atravessa solo nem paredes) e **transições suaves** entre `Rua`, `Planta`, `Edição` e `Passear`.
  - **Corte direcional inteligente de paredes**: além de *Completo* e *Sem teto*, modo *Automático* que oculta/abaixa suavemente apenas as paredes frontais entre a câmera e o foco do cômodo.
  - **Primeira pessoa natural**: FOV vertical padrão reduzido para **`52°–56°`** (ajustável até `78°`), agachar/aproximar detalhes, passos sincronizados com ciclo de caminhada e `Movimento suave`.
  - **Terceira pessoa confortável**: braço adaptativo suave sem corte abrupto (`BUG-11`, substituindo `SetActive` por dither/fade gradual).
  - **Interação espacial correta** (`BUG-05`): raycast a partir do centro da câmera com verificação de oclusão por parede e destaque visual sutil no alvo.
  - **Modo Foto aprimorado**: movimento suave sem gimbal lock, foco/DOF, grade de terços, ajuste instantâneo de horário do sol e exportação em PNG com opção de moldura de cartão-postal.
- **Avatar & Casas-Vitrine**:
  - Substituir o morador de esferas/cilindros por **personagem estilizado brasileiro com rig humanoide** e animações básicas (repouso, caminhar, subir escada, sentar, abrir porta/veneziana, acariciar gato).
  - **Redesenhar as 3 casas-vitrine** (`Casa do Ipê`, `Sobrado da Rua`, `Casa da Restinga`) em plantas arquitetonicamente críveis — varanda elevada com 3 degraus, sala, cozinha, quarto, banheiro, circulação fluida e regra de composição do manual (objeto diário + planta + sinal de vida).
- **Quality Gates (DoD)**:
  - [ ] Teste interno confirma `0` ocorrências de interação através de paredes ou atrás do jogador (ex.: `Portão` não ativa olhando para a porta).
  - [ ] Em câmera de edição ao redor da casa, a parede frontal desce suavemente sem obstruir a decoração.
  - [ ] Em teste de caminhada nas 3 casas-vitrine (incluindo escada e banheiro/quarto), o jogador nunca trava, a câmera não atravessa malha e o FOV padrão não apresenta distorção de grande-angular nos cantos.
  - [ ] Modo Foto permite ângulos de `-85°` a `+85°` com DOF funcional.

---

### Fase 3 — Direção de Arte Brasileira, Pipeline Visual & Iluminação Comercial *(Fecha o Vertical Slice)*

**Objetivo**: Atingir paridade emocional e qualidade visual comercial com `Casinha-Guia.pdf` — cada captura de tela da `Casa do Ipê` pronta para a página da Steam.

- **Pipeline Híbrido de Arte**:
  - Combinar **assets 3D estilizados autorais** (móveis, esquadrias, folhagens, luminárias, props, vizinhos) com **tectônica paramétrica** (paredes curvas, pisos, lajes, telhados, cobogós).
  - Todas as malhas com UVs limpos, normais consistentes (smooth/bevel proposital), mapas albedo/normal/roughness/AO em estilo pictórico/guache suave (referência *Brasilidades — Carol Zuliani*).
  - Substituir os ~110 placeholders de `Catalogo.cs` — priorizando na primeira leva o kit completo da **Casa do Ipê** (Vertical Slice) e depois escalando para os demais grupos.
  - Substituir árvores-esfera, palmeiras triangulares e vizinhos-caixa por vegetação em camadas com vento (ipê florido, bananeira, costela-de-adão, primavera, coqueiro, helicônia) e bairro ao longe.
  - Ampliar horizonte para **150–400 m** em camadas onduladas (referência *A Lua — Tarsila do Amaral*) com vilarejo distante emoldurado pela janela (*Casa de Vidro — Lina Bo Bardi*).
- **Shaders & Iluminação URP Forward+**:
  - Nova suíte de shaders compatíveis com **SRP Batcher** (`CBUFFER_START(UnityPerMaterial)`) e GPU Instancing (detalhada em `ARQUITETURA-ALVO.md`): Alvenaria/Reboco, Madeira/Cerâmica/Ladrilho, Vidro/Reflexo, Folhagem com vento e translucidez, Água costeira animada, **Céu Tarsila** quente com disco solar.
  - Habilitar `renderPostProcessing = true` (`BUG-06`), criar Volume Profile calibrado à paleta (`Color Adjustments`, `Bloom` suave para luminárias/sol, `Vignette` sutil, `Tone Mapping` acolhedor).
  - Recalibrar sombras (`shadowBias`/`shadowNormalBias`, `BUG-07`), implementar **projeção luminosa nítida das 4 pétalas do cobogó no piso** (assinatura do manual!) e luz indireta quente em interiores (APV / iluminação hemisférica bounce eliminando tetos marrons).
  - Eliminar limite `_Lamps[8]` usando luzes adicionais nativas do **URP Forward+** com sombras seletivas.
  - Presets de atmosfera/clima: *Manhã*, *Tarde Dourada* (padrão), *Entardecer*, *Chuva na Telha* e *Noite Aconchegante*.
- **Micro-Vida**:
  - Fumaça suave subindo da xícara de café, partículas de poeira em feixes de sol, cortina e rede balançando com brisa, gato com animações de cochilo/espreguiçar/trocar de lugar ao sol, joão-de-barro voando e pousando no quintal.
- **Quality Gates (DoD — Aprovação do Vertical Slice)**:
  - [ ] Comparativo lado a lado `Casa do Ipê (jogo)` vs. `Casinha-Guia.pdf` aprovado para paleta (`Veneziana #24806A`, `Telha #C44929`, `Cal #FFF3D2`, `Ipê #FFB927`), céu quente, terracota e **4 pétalas do cobogó visíveis no chão**.
  - [ ] `0` tetos marrom-escuros sem luz rebatida; `0` *peter-panning* em móveis/portas; `0` placeholders visíveis na Casa do Ipê.
  - [ ] Orçamento geométrico respeitado: **redução drástica** vs. linha de base (300 peças ≤ `200k` triângulos visíveis; 1.000 peças ≤ `500k` triângulos; `≤ 150` draw calls).
  - [ ] Pelo menos 5 capturas em 1080p aprovadas como candidatas reais de trailer/loja Steam.
- **Riscos e mitigação**: Custo de modelagem 3D de 120+ itens → aprovar Vertical Slice da Casa do Ipê primeiro, padronizar trim sheets / atlas pictóricos e kits modulares antes de produzir em massa.

---

### Fase 4 — Interface Comercial (UI Toolkit), UX Sem Fricção & Localização

**Objetivo**: Atingir a limpeza, responsividade e charme editorial de `Casinha-Guia.pdf` p. 7–9 com suporte pleno a mouse/teclado e controle/Steam Deck.

- **Migração completa para UI Toolkit**:
  - Reescrever toda a UI usando `UIDocument`, UXML e USS com as variáveis exatas de `Paleta.json` (aproveitando diretamente o layout validado em `Telas.html`).
  - Carregar corretamente `Fraunces Bold`, **`DMSans_400Regular` e `DMSans_700Bold`** (`BUG-08`).
  - Adotar HUD enxuto em **3 zonas** (pílula da casa + *Salvo* no topo esquerdo; botões circulares *Desfazer / Foto / Ajustes* no topo direito; dock inferior limpo com submenus contextuais expansíveis).
  - Substituir renderização runtime `108×108` por **miniaturas pré-geradas em alta resolução (`256×256`, AA)** em pipeline de editor.
- **Ferramentas de Qualidade de Vida**:
  - Conta-gotas / copiar estilo (cor + acabamento), seleção múltipla e mover conjunto, pré-ajustes de cômodos/móveis salváveis, favoritos com busca instantânea e undo/redo visual com rótulo.
- **Entrada & Acessibilidade**:
  - Migrar para **Unity Input System** com perfis completos para Teclado/Mouse e **Gamepad / Steam Deck** (navegação de catálogo, foco visível em `Ipê` + flor do cobogó).
  - Onboarding leve guiado por João (*"Uma casa, ramo por ramo"*) em 3–5 passos puláveis.
  - Infraestrutura de localização (`Unity Localization`) com tabelas `PT-BR`, `EN` e `ES`.
- **Quality Gates (DoD)**:
  - [ ] `0` código `OnGUI()` em produção e `0 B/frame` de GC alocado pela UI em repouso.
  - [ ] Layout testado sem cortes ou sobreposição em `1280×720`, `1280×800` (Steam Deck), `1920×1080`, `2560×1080` (ultrawide) e `3840×2160` (4K).
  - [ ] Fluxo completo (abrir casa, construir cômodo, decorar, visitar, tirar foto, salvar) realizável **100% no controle/Steam Deck**.
  - [ ] Contraste verificado (`Folha/Cal ≥ 9,4:1`, `Folha/Ipê ≥ 6,0:1`) e tradução completa PT-BR/EN/ES sem overflow de texto.

---

### Fase 5 — Identidade Sonora Brasileira & Progressão ("Caderno de Encomendas")

**Objetivo**: Dar alma acústica brasileira sem fadiga em longas sessões e criar motivo encantador para voltar ao jogo todos os dias.

- **Áudio & Paisagem Sonora**:
  - **Substituir 100% dos áudios gerados por IA** por trilha autoral ou licenciada de música brasileira acústica suave (violão de nylon, flauta, cavaquinho, percussão delicada) com stems adaptativos por modo (*Menu / Obra / Passeio / Chuva / Noite*), transições em crossfade e pausas orgânicas para evitar fadiga auditiva.
  - Produzir biblioteca real de **foley tátil por material**: cliques/encaixes de madeira, reboco, cerâmica e tecido; passos distintos por piso (taco, terracota, grama, areia, pedra); ranger suave de porta/veneziana; borbulhar sutil do filtro; ronronar do gato; canto do joão-de-barro; chuva batendo na telha de barro.
  - Evoluir o abafamento acústico existente com `AudioLowPassFilter` e zonas de reverberação interno/externo + janelas abertas.
- **Progressão Afetiva (sem bloquear o Modo Livre)**:
  - Reformular as 6 encomendas no **Caderno de Encomendas** (10–15 pedidos com pequenos retratos/cartas de moradores brasileiros: ex. a avó que quer varanda para o café da manhã, o arquiteto que ama cobogó, a família do litoral).
  - Avaliador espacial real (verifica luz natural, circulação livre até a cama/mesa/fogão, presença de itens cotidianos, plantas e "sinal de vida").
  - Recompensas cosméticas/afetivas: selos no **Álbum de Cartões-Postais**, receitas de paletas/estampas brasileiras, peças artesanais extras e lotes especiais.
  - Projetos/slots ilimitados com nome personalizado e pasta organizada.
- **Quality Gates (DoD)**:
  - [ ] Zero dependência de áudios/loops de 24–55 s repetitivos; auditoria de sessão de 45 min sem fadiga sonora.
  - [ ] Pelo menos 5 superfícies com som de passo distinto e 100% das interações (gato, porta, veneziana, luz, construção, UI) com foley próprio.
  - [ ] Fluxo completo de 10+ encomendas validado por playtest externo com taxa de conclusão intuitiva `> 85%`.

---

### Fase 6 — Otimização, Estabilidade, Steam & Lançamento

**Objetivo**: Fechar qualidade técnica, conformidade legal, integração Steam e preparar o lançamento comercial.

- **Performance & Build**:
  - Profiling completo em GPU dedicada, GPU integrada e Steam Deck (LODs em todo o catálogo, Occlusion Culling dinâmico, atlas de texturas, streaming).
  - Migrar build de produção para **IL2CPP** (x64) com stripping gerenciado seguro e pipeline CI de build/smoke test.
- **Integração Steamworks**:
  - Steam Cloud (sincronizando `LotDocument` v2 + álbum de cartões-postais).
  - Conquistas Steam afetivas (primeira casa, primeira foto na janela, gato acariciado, etc.).
  - **Steam Workshop** para publicar e baixar plantas/casas criadas pela comunidade.
  - Rich Presence (*"Decorando Casa do Ipê"*, *"Passeando na varanda"*).
- **Auditoria Legal & Loja**:
  - Revisar `RECURSOS.md` garantindo licenças comerciais de **100%** dos assets (arte, modelos, fontes SIL OFL, áudio, plugins) e decidir/declarar com transparência qualquer eventual uso remanescente de IA conforme regras da Steam.
  - Preparar página Steam: trailer capturado no jogo, 8+ screenshots 1080p/4K, arte capsule baseada na marca oficial e **Demo para Steam Next Fest** (Casa do Ipê + terreno livre limitado) antes do lançamento Early Access ou 1.0.
- **Quality Gates (DoD — Liberação Comercial)**:
  - [ ] `≥ 60 FPS` (`p95 ≤ 16,6 ms`) em 1080p com 1.000 peças no hardware mínimo alvo e `≥ 40–60 FPS` no Steam Deck (`1280×800`).
  - [ ] Soak test de **4 horas** contínuas (alternando edição/passeio/foto/save/load) com `0` crashes, `0` exceções não tratadas e crescimento de memória `< 5%`.
  - [ ] Playtest fechado (≥ 15 jogadores) sem bloqueios críticos de UX e com avaliação positiva de imersão e liberdade arquitetônica.
  - [ ] Auditoria Steamworks + checklist de licenças 100% assinada.
