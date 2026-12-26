# Diagnóstico Técnico, Artístico e de Experiência · Alfa `v0.1.0`

> Avaliação aprofundada da versão alfa atual de *Casinha* fundamentada em leitura integral dos scripts (`Casinha/Assets/Scripts/`), shaders (`Barro.shader`, `Ceu.shader`), configurações URP/ProjectSettings, logs (`Verificacao/play11.log`), capturas de tela (`Verificacao/*.png`) e confronto direto com o manual oficial (`Casinha-Kit/Casinha/Casinha-Guia.pdf`).

---

## Sumário Executivo

*Casinha* já possui uma **base conceitual rara e valiosa**: identidade visual autoral fortíssima no manual, escala métrica correta (`1u = 1m`), provas reais de construção curva com vínculos, persistência atômica confiável e cultura de verificação automatizada.

Contudo, entre o **manual de identidade (`Casinha-Guia.pdf`)** e o **jogo executável (`v0.1.0`)**, existe uma lacuna estrutural que impede o produto de parecer comercial. Os problemas **não são apenas cosméticos** — eles nascem de limitações arquitetônicas no modelo de dados de paredes, no pipeline procedural puro de geometria/shader único, no uso de IMGUI legado e na ausência de pipeline de arte/áudio para produção.

---

## 1. Proporções Arquitetônicas e Sensação de Maquete

Embora `Escala.cs` já defina medidas realistas (`Andar = 3m`, `Parede = 0.18m`, `Olhos = 1.63m`, `Porta = 1.10m`, `Janela = 1.80m`), o conjunto ainda transmite forte sensação de **maquete/casa de boneca** por cinco causas estruturais:

1. **Plantas superdimensionadas e vazias** (`Bairro.cs`, `Planta.png`, `Sala.png`, `Quarto.png`):
   - `Casa do Ipê` ocupa ~`99,8 m²` em um único retângulo dividido por **apenas 1 parede interna** — sem quartos, banheiro, hall ou circulação definida.
   - Sem zonas proporcionais, os móveis parecem miniaturas espalhadas sobre um tabuleiro amplo de madeira.
2. **Ausência de tectônica arquitetônica** (`Arquitetura.cs`):
   - Paredes não possuem junções de cantos/mitras — frestas visíveis em quinas (`Comodo.png`).
   - Frisos e rodapés são idênticos no lado interno e externo (`Arquitetura.cs:418-421`).
   - Janelas não possuem vidro nem caixilhos internos — são apenas vãos abertos (`Cozinha0.png`, `Sala.png`).
   - Maçanetas de porta são cubos de `8 cm` (`Arquitetura.cs:413`).
   - Telhados são desconectados das lajes e sem forro interno acabado — caibros atravessam a parede em `Rua.png` e o beiral invade visualmente o interior da sala em `Sala2.png`.
   - Falta embasamento/rodapé de fundação e os **3 degraus de terracota** que fazem a transição terreno → varanda no conceito `Varanda.png` do manual.
3. **Vegetação e vizinhança fora de escala** (`Paisagem.cs`, `Catalogo.cs`):
   - Árvores do entorno são formadas por grandes esferas facetadas (`Paisagem.cs:163`).
   - Palmeiras têm folhas triangulares pontiagudas com aparência rígida (`Casa2.png`).
   - Casas vizinhas na `Rua` são 5 caixas simples com retângulos planos no lugar de janelas (`Paisagem.cs:167-186`, `Casa1.png`).
   - Flores de jardim (`Bairro.cs:221-222`) têm pétalas esféricas grossas (~25 cm), quebrando a leitura de escala humana.
4. **Horizonte artificialmente próximo** (`Paisagem.cs:111-125`):
   - Os 3 anéis de morros são fitas verticais posicionadas a apenas **`35 m`, `43 m` e `51 m`** do centro do lote. A paralaxe ao caminhar ou girar a câmera entrega sensação de cenário recortado de papelão atrás do quintal.
5. **Enquadramento inicial de "mesa de maquete"** (`Jogo.cs:219-221`):
   - O terreno vazio abre em `pitch = 41°`, `dist = 18 m`, `FOV = 50°`, reforçando uma leitura aérea miniaturizada em vez de uma perspectiva acolhedora na altura do olhar.

---

## 2. Câmeras Pouco Naturais e Baixa Imersão nos Interiores

1. **Câmera de edição rígida e sem proteção** (`Jogo.cs:615-644`):
   - Zero amortecimento/inércia em órbita, zoom e pan.
   - Sem colisão — a câmera atravessa terreno, paredes e telhados.
   - `com.unity.cinemachine 6.7.0` já está instalado, mas **não é utilizado**.
   - Trocas entre `Rua`, `Planta`, `Edição` e `Passear` são cortes secos instantâneos.
2. **Corte de interiores binário** (`Jogo.cs:145`):
   - O botão `Corte` apenas oculta telhados e pavimentos superiores (`p.pos.y < Y + 2.9f && !p.roof`). Ele nunca abaixa paredes frontais entre a câmera e o interior, dificultando decorar ambientes em perspectiva 3D.
3. **Primeira pessoa distorcida e mecânica** (`Passeio.cs:271-353`):
   - FOV vertical inicial de `63°` (~`95°` horizontal em 16:9) gera distorção grande-angular nos cantos de salas pequenas (`Sala.png`, `Janela.png`), com sensação de foto imobiliária esticada.
   - Balanço de câmera senoidal simples dessincronizado do apoio dos pés; sem opção de agachar/inclinar para apreciar detalhes em bancadas e mesas.
4. **Terceira pessoa desconfortável em interiores** (`Passeio.cs:288-297`, `Pessoa0.png`):
   - Braço rígido de `2,68 m` encolhe contra paredes e **apaga abruptamente o personagem** abaixo de `1,24 m` (`body.SetActive(braco > 1.24f)`) em vez de usar transição suave/dither.
   - Avatar procedural feito de esferas e cilindros sem articulação de joelhos/cotovelos nem IK quebra a imersão dentro de uma casa decorada.
5. **Interação espacial inconsistente** (`Passeio.cs:366`, `Rua.png`):
   - O teste de direção usa o `heading` do corpo (e não o vetor frontal da câmera) com tolerância `dot > -0.15` (~`98,6°`), capturando objetos quase atrás do ombro — evidente em `Rua.png`, onde o prompt exibe **`E Fechar Portão`** enquanto o morador olha para a porta da casa.
   - Não há raycast de oclusão por paredes: é possível detectar interações através da alvenaria.
6. **Modo Foto com risco de gimbal lock e recursos limitados** (`Passeio.cs:409`):
   - Modifica `cam.transform.eulerAngles.x` diretamente sem clamp de pitch (`[-89°, 89°]`), permitindo inversão/travamento.
   - Não oferece profundidade de campo (DOF), grade de composição, ajuste rápido de horário ou moldura de cartão-postal.
7. **Interiores estáticos**:
   - Ausência de micro-vida essencial ao aconchego: partículas de poeira em feixes de sol, fumaça na xícara de café, movimento suave de cortinas/rede/folhagem, animação de respiração/cochilo do gato e pássaros no quintal.

---

## 3. Qualidade Gráfica e Inconsistência Entre Elementos

1. **Disparidade extrema dentro do catálogo de 120 itens**:
   - Apenas **~6 peças artesanais** em `Marcenaria.cs` (`Poltrona`, `Aparador`, `MesaPalha`, `Tapete`, `Gato`, `Petala`/cobogó) apresentam silhueta e cuidado compatíveis com a identidade visual.
   - Cerca de **~110 peças** em `Catalogo.cs` são placeholders geométricos:
     - `Pão`, `Melancia` e `Escultura` geram exatamente a **mesma esfera esticada** (`Catalogo.cs:562`).
     - Todas as **12 luminárias** (`Abajur` a `Globo`) usam o mesmo modelo de poste-com-esfera (`Catalogo.cs:620-642`) — deixando o `Pendente` **flutuando de cabeça para baixo** preso apenas ao teto em `Sala2.png` e `Pessoa0.png`.
     - `Armário`, `Cristaleira`, `Cômoda`, `Guarda-roupa`, `Estante`, `Rack` e `Baú` compartilham o mesmo bloco com faixas (`Catalogo.cs:450-470`).
2. **Shader único `Barro.shader` limita toda a cena a aspecto fosco/plástico**:
   - `Cull Off` em todos os objetos, apenas cor de vértice, **zero coordenadas UV** (`Forma.cs`), zero mapas de normal, roughness, metallic, emissive ou clearcoat.
   - Sem shader de vidro transparente, sem reflexão suave e sem água real (`Mar` em `Paisagem.cs:129` é uma caixa ciano com retângulos claros estáticos).
3. **Tetos escuros e amarronzados** (`Barro.shader:54`):
   - A luz hemisférica interpola para `float3(.46, .336, .245)` quando `n.y < 0`. Como não há luz rebatida (GI/APV), todo forro voltado para baixo fica artificialmente marrom (`Sala.png`, `Quarto.png`, `Andar.png`).
4. **Recursos modernos do URP instalados, mas desligados ou mal calibrados**:
   - `Jogo.cs:56` cria a câmera via código sem habilitar `UniversalAdditionalCameraData.renderPostProcessing`.
   - `DefaultVolumeProfile.asset` está com valores neutros e contém componente órfão de teste `CopyPasteTestComponent2` (linha 57).
   - `Barro.shader` limita luzes internas a um array manual `_Lamps[8]` **sem sombras e vazando através das paredes**, mesmo com **URP Forward+** já habilitado em `PC_Renderer.asset:56` (`m_RenderingMode: 2`).
   - `sol.shadowBias = 0.22f` e `sol.shadowNormalBias = 0.24f` (`Jogo.cs:69-70`) são excessivamente altos, gerando *peter-panning* (objetos/móveis parecendo flutuar) e apagando sombras finas de venezianas e cobogós.
   - Neblina linear inicia a `16 m` (`Jogo.cs:75`), lavando o contraste da própria casa na câmera de edição.
5. **Mistura inconsistente de flat e smooth shading** (`Forma.cs`):
   - `Q()` cria vértices duplicados por face (facetado), enquanto `Ball()` compartilha vértices (liso) — produzindo quinas facetadas ao lado de formas arredondadas dentro da mesma peça.

---

## 4. Mecânicas de Construção (Intuitividade, Precisão, Fluidez e Integração)

1. **Modelo invertido de aberturas** (`Arquitetura.cs:55`):
   - `Porta`, `Janela` e `Arco` são tratados como **trechos inteiros de parede** (`Peca.wall`). O jogador não consegue inserir múltiplas janelas ou portas na mesma parede sem cortá-la manualmente com `Dividir` (e `Dividir` falha em paredes curvas, `Contorno.cs:114`).
2. **Ausência de grafo topológico de paredes**:
   - A casa é uma `List<Peca>` plana sem nós compartilhados. Mover ou rotacionar uma parede desconecta suas vizinhas; não há junção/mitra automática em L, T ou X; não é possível aplicar acabamento/cor diferente na face interna vs. externa; e `BuildFloor` (`Contorno.cs:133`) quebra diante de ramificações.
3. **Quebra de fluxo na colocação** (`Jogo.cs:611`):
   - `Confirm()` executa `ResetTool()` imediatamente após posicionar qualquer item, obrigando a reabrir o catálogo e reselecionar a peça a cada parede, cadeira, vaso ou ladrilho colocado.
4. **Impossibilidade de fixação em paredes** (`Jogo.cs:704`):
   - `onSurface` exige `h.normal.y > 0.48f`. Quadros, espelhos, prateleiras, arandelas e cortinas não grudam em superfícies verticais — exigem ajuste manual de `Elevação` e posição.
5. **Excesso de ajustes numéricos sem manipulação direta**:
   - O inspetor exige rolar `1230 px` (`Interface.cs:664`) clicando em botões `−`/`+`, sem gizmos 3D para puxar altura, espessura, arco, vão ou rotação diretamente sobre a casa.
6. **Sistemas arquitetônicos desconectados**:
   - **Escadas x Lajes**: não há recorte automático de laje (`Bairro.cs:66-69` monta o piso do sobrado com 3 retângulos manuais ao redor da escada).
   - **Pavimentos rígidos**: travados em múltiplos de `3,00 m` — impossível criar varanda elevada com 3 degraus, meio-nível ou pé-direito duplo com fluidez.
   - **Telhados**: sobreposição bruta sem corte de interseções (`Sala2.png`) e sem forro/madeiramento integrado.
   - **Terreno**: edição por cliques discretos limitada a `240` carimbos circulares (`TerrenoEditor.cs:42`), sem pincel contínuo; a regularização sob pisos térreos usa OBB (`Paisagem.cs:73`), achatando pátios em plantas côncavas (em L ou U).

---

## 5. Fidelidade à Direção Artística Brasileira (`Casinha-Guia.pdf`)

### O que já está fiel
- Marca principal, ícone reduzido e mascote João importados do kit.
- Fontes `Fraunces` e `DM Sans` disponíveis sob SIL OFL.
- Ícones vetoriais em `Assets/Resources/UI*.png`.
- Repertório cultural brasileiro admirável nos nomes e itens (filtro de barro, cobogó, moringa, costela-de-adão, helicônia, primavera, ipê, rede, bandeirola, cadeira de varanda, mandacaru).
- As 6 peças hero de `Marcenaria.cs` traduzem bem o espírito de `Sala.png` do manual.

### Desvios críticos frente ao manual
| Elemento | Manual (`Casinha-Guia.pdf`) | Alfa Atual (`v0.1.0`) | Impacto |
|---|---|---|---|
| **Céu e atmosfera** | Amarelo-creme solar quente com sol em disco (Tarsila) | Ciano frio `float3(.16,.55,.82)` (`Ceu.shader:19`) | Perde o calor tropical imediato |
| **Esquadrias da Casa do Ipê** | `Veneziana #24806A` (verde-esmeralda quente) | Azul-cobalto `0x247da4` (`Bairro.cs:27`) | Quebra harmonia com a paleta oficial |
| **Piso da sala** | Terracota/caco quente contrastando com `Cal` | Madeira lavada (`Bairro.cs:54`) | Reduz riqueza cromática da sala |
| **Assinatura de luz do cobogó** | As **4 pétalas projetadas no piso** (p. 6 e p. 10) | **Inexistente** (bias alto + sem máscara/sombra fina) | Perde o ícone visual mais memorável do jogo |
| **Janela como quadro** | Paisagem entra pela janela (Lina Bo Bardi, p. 6) | Morros próximos, árvores-esfera e fundo pobre | Baixa recompensa visual ao olhar para fora |
| **Superfícies** | Pinceladas sutis / calor de guache (Carol Zuliani) | Ruído senoidal matemático em shader único | Aspecto sintético/repetitivo |
| **HUD** | 3 zonas limpas, respiro generoso (p. 9) | 4 barras simultâneas + dock de 8 botões (`Casa1.png`) | Poluição visual sobre a casa |

---

## 6. Interface (UI) e Experiência do Jogador (UX)

- **IMGUI legado (`OnGUI` em `Interface.cs`)**: gera alocações de memória/GC por frame (`new GUIStyle` na linha 115), não possui transições/animações nem tooltips, e usa *hit-testing* manual por retângulos fixos (`Over()`, linhas 61–65) frágil em ultrawide, 16:10, 4K e Steam Deck.
- **Gargalo severo de I/O em disco**: `Modal()` (`Interface.cs:257-285`) lê e desserializa arquivos JSON do disco em **todo evento `OnGUI`** (~120+ vezes/s) enquanto as telas *Continuar* ou *Nova casa* estão abertas.
- **Hierarquia tipográfica quebrada**: `InitUI()` carrega apenas `DMSans_700Bold` (`Interface.cs:69`), ignorando `DMSans_400Regular` (já presente em `Assets/Resources/`).
- **Controles nativos sem estilização**: campo `Buscar…` e barra de rolagem do catálogo exibem o visual cinza padrão do Unity IMGUI (`Moveis.png`).
- **Miniaturas de baixa qualidade**: `Miniaturas.cs` renderiza `108×108` sem anti-aliasing em runtime durante o scroll.
- **Sem suporte real a gamepad** (essencial para Steam Deck), **sem onboarding guiado** e **sem tabela de localização** (todas as strings PT-BR hardcoded).

---

## 7. Identidade Sonora

- **Faixas curtas e repetitivas**: músicas de `38 s` (*Menu*), `55 s` (*Obra*) e `49 s` (*Passeio*) e ambiências de `24 s` (*Serra/Rua/Mar*) ficam cansativas rapidamente em sessões de construção (`Preferencias.cs:122-131`).
- **Origem IA**: todas as faixas vieram de OpenAI Sound (`RECURSOS.md`), exigindo substituição autoral/licenciada ou declaração explícita na loja da Steam.
- **Foley muito pobre**: apenas **12 bipes sintetizados** (`Passeio.cs:36-56`) cobrem toda a experiência — acariciar o gato toca o mesmo bipe de salvar (`Sound(3)`), e os passos soam idênticos em madeira, cerâmica, grama ou areia.
- **Ativo positivo a preservar**: a lógica de abafamento acústico sob telhado/janela aberta (`Preferencias.cs:105-121`) é uma excelente base conceitual para evoluir com `AudioLowPassFilter` e zonas de reverberação.

---

## 8. Progressão, Propósito e Experiência do Jogador

- **Encomendas superficiais**: as 6 `Encomendas` atuais validam apenas presença de strings via LINQ (`Interface.cs:562-582`), sem checar qualidade espacial, iluminação, circulação ou narrativa dos moradores — e sem recompensa tangível.
- **Escopo de conteúdo limitado**: apenas 3 espaços fixos de salvamento, ausência de galeria/álbum interno de cartões-postais, sem ciclos climáticos/horários com preset rápido (Manhã, Tarde Dourada, Entardecer, Chuva, Noite) e sem compartilhamento de casas (Steam Workshop / código de planta).

---

## 9. Engenharia de Software, Desempenho e Estabilidade

- **God-Class**: `partial class Jogo` espalhada por **9 arquivos**, com estado global mutável compartilhado e baixo encapsulamento.
- **Acoplamento por índices mágicos**: referências numéricas diretas a `Oficina.items[index]` em `Bairro.cs`, `Contato.cs`, `Passeio.cs` e `Catalogo.cs` — reordenar ou inserir um único item quebra casas e lógicas existentes.
- **Custo geométrico desproporcional (`play11.log:190`)**: apenas **300 peças** geram **`722.583` vértices e `473.241` triângulos**:
  - Telhados geram cilindros individuais para cada telha (`Arquitetura.cs:442-453`).
  - Cada árvore Ipê gera `13 × 12 × 8 = 1.248` esferas (`Catalogo.cs:88-97`).
  - O `Tapete` gera `68 × 64 = 4.352` quads (`17.408` vértices em `Marcenaria.cs:95`).
  - Pisos geram caixas 3D individuais por taco/ladrilho (`Arquitetura.cs:196`).
  - Terreno cria `160 × 160` quads não-compartilhados (`102.400` vértices em `Paisagem.cs:51`).
- **Quebra de SRP Batcher e GC/CPU spikes**:
  - Uso de `MaterialPropertyBlock` em `Jogo.cs:117` + ausência de `CBUFFER_START(UnityPerMaterial)` em `Barro.shader` impede batching moderno.
  - Arrastar paredes/pisos destrói e recria `Mesh` + `MeshCollider` a cada frame (`Jogo.cs:771`).
  - `Contato.cs` recalcula pixels `512×512` em CPU a cada edição.
  - Undo/Redo guarda até 64 snapshots JSON inteiros da casa, e `Sync()` serializa **todas** as peças para JSON em toda atualização apenas para dirty-check (`Jogo.cs:134`).
- **Maturidade de produção**: sem Git/LFS (risco severo no OneDrive), build Mono (sem IL2CPP nem CI), `Verificacao.cs` compilado no executável final e fontes duplicadas em `Assets/Fontes/` e `Assets/Resources/`.

---

## 10. Catálogo de Bugs e Defeitos Confirmados

| ID | Sev. | Localização | Sintoma / Risco | Correção Alvo |
|---|---|---|---|---|
| **BUG-01** | **P0** | `Interface.cs:257-285` | Leitura e parsing de JSON do disco em todo evento `OnGUI` na tela *Continuar/Nova casa* | Cache assíncrono / leitura única ao abrir modal (Fase 0) |
| **BUG-02** | **P0** | `Catalogo.cs:620-642` | `Pendente` usa modelo de luminária de piso invertido flutuando no teto (`Sala2.png`, `Pessoa0.png`) | Modelo dedicado com fio/canopla de teto + `MountType.Ceiling` (Fase 0/1) |
| **BUG-03** | **P0** | `Passeio.cs:409` | Modo Foto manipula `eulerAngles.x` direto → gimbal lock/inversão vertical | Estado explícito `photoPitch` com clamp `[-85°, 85°]` (Fase 0/2) |
| **BUG-04** | **P0** | `DefaultVolumeProfile.asset:57` | Referência órfã `CopyPasteTestComponent2` de testes internos do URP | Limpar profile e criar Volume dedicado calibrado à paleta (Fase 0/3) |
| **BUG-05** | **P1** | `Passeio.cs:366` | Interação usa `heading` do corpo (`dot > -0.15`) sem raycast de oclusão (`Rua.png` mostra `Fechar Portão` olhando para a porta) | Raycast do centro da câmera com verificação de linha de visão (Fase 2) |
| **BUG-06** | **P1** | `Jogo.cs:56` | Câmera criada via script sem `renderPostProcessing = true` | Ativar `UniversalAdditionalCameraData` com pós-processamento e AA (Fase 3) |
| **BUG-07** | **P1** | `Jogo.cs:69-70` | `shadowBias = 0.22f` e `shadowNormalBias = 0.24f` causam *peter-panning* e apagam sombras de cobogó/venezianas | Recalibrar bias (`0.02–0.05`) + sombra `4096`/cookie de cobogó (Fase 3) |
| **BUG-08** | **P1** | `Interface.cs:69` | `DMSans_400Regular` nunca é carregada — UI perde contraste de peso tipográfico | Carregar Regular e Bold na UI Toolkit (Fase 4) |
| **BUG-09** | **P1** | `Bairro.cs:27` | Casa do Ipê usa esquadria azul `0x247da4` em vez de `Veneziana #24806A` | Alinhar paleta oficial nas 3 casas-vitrine (Fase 2/3) |
| **BUG-10** | **P1** | `Paisagem.cs:73` | Regularização OBB do terreno achata áreas de pátio em plantas côncavas (L/U) | Usar distância assinada do polígono real da planta (Fase 1) |
| **BUG-11** | **P1** | `Passeio.cs:295` | Avatar desaparece abruptamente (`braco > 1.24f`) em salas pequenas | Fade/dither suave + braço inteligente Cinemachine (Fase 2) |
| **BUG-12** | **P1** | `Interface.cs:115` | `new GUIStyle` alocado em cada chamada de `Txt()` dentro do `OnGUI` | Eliminar IMGUI migrando para UI Toolkit (Fase 4) |

---

## 11. Matriz de Decisão por Sistema

| Sistema / Ativo | Decisão | Justificativa |
|---|---|---|
| **Manual Visual (`Casinha-Guia.pdf` / `Paleta.json` / fontes OFL / ícones)** | **Preservar** | Identidade comercial excelente, rara e pronta para guiar o jogo inteiro. |
| **Escala métrica `1u = 1m` (`Escala.cs`)** | **Preservar** | Base correta; precisa de casas mais proporcionais e tectônica melhor, não de nova escala. |
| **Persistência atômica `.tmp`/`.bak` e validação (`Jogo.cs:294-335`)** | **Preservar** | Engenharia sólida; apenas evoluir o schema para `v2` com migração `v1 → v2`. |
| **Cultura de testes automatizados (`Verificacao.cs`)** | **Evoluir** | Migrar para `Unity Test Framework` + runner CLI de regressão visual fora do build final. |
| **Repertório cultural dos 120 itens** | **Preservar (conceito)** | Excelente curadoria brasileira; substituir malhas genéricas por assets estilizados consistentes. |
| **Conceito de vínculos e paredes curvas** | **Evoluir** | Ideia central genial; deve ser reimplementada sobre grafo topológico real. |
| **Abafamento acústico espacial (`Preferencias.cs`)** | **Evoluir** | Boa fundação; expandir com `AudioLowPassFilter`, reverb zones e foley por material. |
| **Acessibilidade (`Preferencias.cs`: movimento suave, escala texto, remapeamento)** | **Preservar e Evoluir** | Base forte para certificação Steam/Deck; portar para Unity Input System + UI Toolkit. |
| **6 peças hero de `Marcenaria.cs`** | **Evoluir / Referência** | Servem de gabarito visual para re-modelar o catálogo (com UVs, LODs e otimização de vértices). |
| **Modelo de paredes/aberturas (`Arquitetura.cs`, `Contorno.cs`)** | **Reformular profundamente** | Grafo topológico com nós compartilhados, mitras, aberturas livres e faces independentes. |
| **Câmeras e controle de visita (`Passeio.cs`, `Jogo.cs`)** | **Reformular profundamente** | Cinemachine, corte direcional de paredes, FOV natural, interação por raycast, avatar articulado. |
| **Pipeline gráfico (`Forma.cs`, `Barro.shader`, `Ceu.shader`, URP)** | **Reformular profundamente** | Pipeline híbrido (assets autorais + tectônica paramétrica), shaders URP Forward+, cobogó luminoso e APV/GI. |
| **Interface (`Interface.cs` IMGUI)** | **Substituir** | Migrar 100% para **UI Toolkit** seguindo `Telas.html` e `Casinha-Guia.pdf` p. 7–9. |
| **God-Class `Jogo` e índices mágicos** | **Reformular profundamente** | Decompor em assemblies `.asmdef`, Command Pattern e `StableId` em `ScriptableObject`. |
| **Trilha/ambiências IA e bipes sintetizados** | **Substituir** | Produção de trilha acústica brasileira sem fadiga e biblioteca de foley real por material. |
| **Encomendas atuais (checklist LINQ)** | **Reformular profundamente** | Transformar no *Caderno de Encomendas* com narrativa, avaliação espacial e recompensas afetivas. |
