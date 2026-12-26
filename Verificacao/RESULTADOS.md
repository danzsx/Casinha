# Casinha · revisão de escala e perspectiva

## Comparação com a versão anterior

| Espaço | Antes | Revisão |
| --- | --- | --- |
| Casa do Ipê | [Fachada](Antes/Fachada.png) | [Fachada](Fachada.png) · [Sala](Sala.png) · [Perto da janela](Janela.png) |
| Visita | [Sala e cozinha](Antes/Sala.png) | [Cozinha](Cozinha0.png) · [Terceira pessoa](Pessoa0.png) |
| Sobrado da Rua | [Vista externa](Antes/Casa1.png) | [Vista externa](Casa1.png) · [Patamar](Andar.png) · [Quarto](Quarto.png) |
| Casa da Restinga | [Vista externa](Antes/Casa2.png) | [Vista externa](Casa2.png) · [Sala integrada](Sala2.png) · [Mar](Mar.png) |
| Construção | [Editor](Antes/Editor.png) | [Planta](Planta.png) · [Catálogo](Moveis.png) · [Cômodo em lote vazio](Comodo.png) |

As imagens vieram do executável. As vistas internas ilustram o percurso em cada planta. A mudança de posição, lente e mobiliário faz parte da revisão, então não são comparações de uma única variável.

## Diagnóstico e critérios de projeto

As três casas da versão anterior ocupavam o mesmo retângulo de 8 × 6 m no térreo. Variavam a fachada e o pavimento superior. A concentração de assentos, mesas e equipamentos junto ao percurso de entrada reduzia a circulação. A visão elevada do editor destacava o telhado e a superfície plana do lote.

A revisão mantém a escala de **1 unidade da Unity por metro**. Muda a distância entre os elementos, o desenho dos espaços, a posição do observador e o tratamento do terreno. O objetivo é perceber o tamanho da casa pela relação com passos, portas, móveis, janelas e jardim. Estes valores são parâmetros de jogo.

| Referência | Medida da revisão |
| --- | --- |
| Altura de colisão do morador | 1,76 m |
| Altura dos olhos em pé / sentado | 1,63 m / 1,16 m |
| Velocidade normal / suave / acelerada | 1,62 / 1,16 / 2,85 m/s |
| Câmera em primeira pessoa | 63° verticais inicialmente, ajuste entre 50° e 78° |
| Câmera de acompanhamento | 57° verticais, braço de até 2,68 m com detecção de obstáculos |
| Piso a piso / espessura de laje padrão | 3,00 m / 0,15 m |
| Parede padrão | 0,18 m de espessura |
| Vão da porta padrão / topo | 1,10 m / 2,26 m |
| Vão da janela padrão / peitoril | 1,80 m / 0,90 m |
| Escada de 3 m | 17 espelhos de cerca de 17,6 cm, piso de 27 cm e desenvolvimento de 4,59 m |
| Encaixes da grade | 0,50 / 0,25 / 0,10 m ou posição livre |

As dimensões dos vãos são nominais, antes da espessura dos batentes. A largura fica constante ao alongar a parede. Ao encurtar um trecho, o vão se ajusta ao espaço disponível. O editor indica aberturas baixas ou estreitas. O traçado livre continua disponível.

## Plantas redesenhadas

| Casa | Contorno principal | Área nominal por pavimento | Organização |
| --- | --- | --- | --- |
| Casa do Ipê | 10,40 × 9,60 m | 99,84 m² | Varanda recuada, sala, passagem em arco e cozinha atrás do cobogó |
| Sobrado da Rua | 11,00 × 10,40 m | 114,40 m² | Escada lateral, patamar, estar de leitura, dormitório e sacada |
| Casa da Restinga | 12,40 × 8,50 m | 105,40 m² | Cozinha e sala integradas, varanda com quatro arcos |

Área calculada entre eixos das paredes externas. Não inclui varanda nem sacada. Paredes e vazio de escada não foram descontados. A área útil é menor. Os modelos usam portas de entrada duplas de 1,44 m e janelas frontais de 1,98 m. A geração de casas futuras segue as referências do editor, com dimensões personalizáveis.

## Continuidade do projeto

Os arquivos em **Antes** preservam a compilação, o projeto e as capturas anteriores. Em **Assets/Scripts**, Escala concentra as medidas, Bairro compõe as casas, Paisagem e TerrenoEditor cuidam do lote, Passeio controla a visita, Contato dá profundidade ao encontro dos móveis com o piso e Marcenaria gera elementos inspirados na sala do guia. Os efeitos de proximidade são aproximados e ficam nos quatro primeiros pavimentos. O histórico e o salvamento registram a geometria e a modelagem do terreno.

## Verificação no Windows

Os arquivos de origem ficam no projeto Unity 6000.7.1f1 com URP. Os dois ZIPs foram lidos integralmente para validar a integridade. O teste automatizado foi executado com uma janela ativa após extrair o pacote do Windows em uma pasta limpa, sem o editor. O log de execução está em [play11.log](play11.log) e o registro de compilação em [build11.log](build11.log). Os logs são locais e podem conter caminhos do computador.

| Ensaio | Resultado |
| --- | --- |
| Compatibilidade | A revisão abriu o [exemplo salvo com 63 peças](Antes/Reforma.json). A geometria original foi mantida nos dados da casa. A arte das peças é carregada da versão atual. |
| Catálogo | Geração de malhas dos 120 itens e 17 tipos de construção. O ensaio detecta malhas vazias, sem atestar individualmente a qualidade de cada peça. |
| Circulação | A porta foi aberta pelo ensaio. O controlador físico cruzou portão, varanda e sala e chegou à cozinha nos três terrenos. |
| Sobrado | Subida pela escada com chegada a 3,01 m. Entrada direta no pavimento superior, registro do patamar e do quarto. |
| Câmeras | Entrada em ponto livre, conferência dos olhos a 1,63 m e teste da câmera de acompanhamento contra uma parede. |
| Relevo | Elevação do solo, desfazer, refazer e colisão com os pés do personagem a 0,20 m. Salvamento do perfil do terreno junto com o [cômodo](Lote.json). |
| Construção | Criação de um cômodo com cinco peças em uma ação, manutenção da largura da porta ao alongar a parede e desfazer o conjunto. Piso por contorno incluindo curva. |
| Vínculos | Prévia, cancelamento e confirmação de mesa com xícara. Alteração de arco com e sem sacada vinculada. |
| Persistência | Escrita e leitura do estado principal e da cópia anterior, rejeição de arquivo truncado, 20 ciclos de reforma e reabertura das mudanças em [arco, telhado e veneziana](Reforma.json). |

### Alcance dos resultados

Os testes chamam métodos do jogo e o controlador de colisão. A visita automatizada não substitui a avaliação de conforto por pessoas jogando. As proporções e o ângulo de visão ficam expostos para novas iterações. As referências externas orientaram a liberdade de construção e a percepção espacial. Os modelos, os ambientes e as rotinas são próprios de Casinha.

A construção continua permitindo sobreposições criativas e ambientes de circulação ruim. A regularização de terreno usa o retângulo envolvente orientado do piso, o que pode nivelar partes de um pátio em uma planta côncava. Trechos com arcos independentes e recortes para escadas continuam sendo montados por partes. As paredes usam um vão ou uma sequência de arcos por trecho. Ainda faltam modelagem de interiores mais variada, melhor animação do personagem, refinamento da vegetação distante e validação prolongada em outros equipamentos, formatos de tela e arquivos de jogadores. A versão permanece em avaliação interna.

### Desempenho

Windows x64, AMD Radeon(TM) Graphics, Direct3D 11, 1920 × 1080. O jogo limita a execução a 60 fps. Na versão entregue, a rotação de câmera com 300 objetos durante 180 quadros apresentou **mediana de 16,67 ms e percentil 95 de 16,72 ms**, próximo de 60 fps. As peças totalizaram 722.583 vértices e 473.241 triângulos, excluindo cenário e interface.

Na medição anterior em Full HD, a mediana foi de 19,22 ms e o percentil 95 de 22,74 ms. Entre as medições, reduziu-se a duplicação de vértices nas peças e a resolução de cálculo da oclusão de ambiente. Também havia uma verificação de arquivos em paralelo no primeiro teste. A diferença não pode ser atribuída a uma única causa. O ensaio é curto e não qualifica outros computadores para a Steam.

### Pacotes verificados

- Casinha-Windows.zip, 205 arquivos, SHA-256 `BB27506C1F2B83E04F57EF7B703A60969A7C04FE0DBD564ED7581E07F9F5E54A`
- Casinha-Unity.zip, 189 arquivos, SHA-256 `98318403D7793DECB8D9CA531985C936C47135C5086AEA1D275851C506F4092C`
