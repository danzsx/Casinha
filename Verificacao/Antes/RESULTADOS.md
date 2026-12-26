# Casinha · ensaios da versão de desenvolvimento

A compilação Windows x64 foi gerada com Unity 6000.7.1f1 e URP. Ambos os arquivos ZIP passaram na leitura de integridade. O teste final executou a cópia do pacote de Windows extraída em um diretório temporário limpo. O log da partida está em [final.log](final.log) e o da compilação em [build6.log](build6.log). Os logs brutos destinam-se à equipe local e podem conter caminhos e dados do ambiente de desenvolvimento.

## Resultado observado

| Ensaio | Evidência |
|---|---|
| Compilação | Build concluída, sem erros de compilação. A Unity avisa que a API de configuração de ícones no script do editor está obsoleta. |
| Verificação estrutural do projeto | 144 arquivos verificados, zero erros e zero avisos no verificador estático. |
| Menu e editor | [Abertura](Inicio.png), [ferramentas](Editor.png) e [miniaturas do catálogo](Moveis.png) capturadas no executável. |
| Casas editáveis | [Casa do Ipê](Casa0.png) com 63 peças, [Sobrado da Rua](Casa1.png) com 72 e [Casa da Restinga](Casa2.png) com 62. |
| Percurso em escala natural | O controlador saiu da [calçada](Rua.png), passou pelo portão e pela porta aberta e chegou à [sala](Sala.png). Em ensaio separado, começou no pé da escada e chegou ao piso superior a 3,01 m de altura. |
| Geometria | Os 120 itens e 17 tipos de construção produziram malhas. Uma planta iniciada vazia com quatro trechos, um deles curvo, recebeu piso automático pelo contorno. |
| Vínculos | Movimento de mesa com xícara, cancelamento, confirmação e retorno no histórico. Prévia de curvatura, confirmação com sacada vinculada, desvinculação e segunda alteração independente. |
| Persistência | Leitura após escrita, comparação com a cópia anterior e rejeição de arquivo truncado nas três casas. Alterações no arco, na pintura da esquadria e na profundidade do telhado menor sobreviveram à reabertura do [arquivo de reforma](Reforma.json). A cobertura principal preservou a profundidade. |
| Repetição | 20 ciclos de mover, confirmar, desfazer e refazer, com comparação do estado serializado e da quantidade de objetos. |
| Captura sem a interface | [Fachada da Casa do Ipê](Fachada.png). As capturas usam o jogo em execução com janela ativa. Ensaios ocultos anteriores produziram imagens pretas e foram descartados como evidência visual. |

## Desempenho observado

Windows, Direct3D 11, AMD Radeon(TM) Graphics, driver 31.0.21923.11000, resolução 1920 × 1080. Limite de 60 quadros por segundo. Com 300 elementos na casa e a câmera girando por 180 quadros, a mediana ficou em 16,67 ms e o percentil 95 em 16,75 ms. A medição usa o tempo entre quadros no jogo. É uma amostra curta e não representa o desempenho mínimo em outros computadores.

## O que continua em aberto

- A verificação automatizada chama os métodos do jogo. Ainda faltam sessões de usabilidade com jogadores, uma hora contínua de estabilidade e uma matriz completa de resoluções, proporções de tela e equipamentos. A fachada de referência foi reformada no exemplo. A montagem manual integral em lote vazio ainda precisa ser acompanhada.
- O editor oferece trechos, curva de um ponto de controle e pisos por contorno simples. Vãos independentes exigem trechos separados. Escadas e pátios usam recortes compostos por lajes. Ainda faltam a união automática de coberturas, acabamentos independentes por face e tratamento abrangente de interseções, apoios e contornos com furos.
- As 120 entradas usam famílias de modelos procedurais com formas compartilhadas. É preciso diferenciar melhor alguns itens, aprofundar as paisagens e refinar personagem, animações, materiais, iluminação e colisões. Os desafios verificam condições básicas. O catálogo é definido em C# e a interface usa IMGUI.
- O som utiliza AudioSources, com três instrumentais, três ambientes e doze efeitos sintetizados. Faltam mixagem final, maior variação por material, espacialização das ações e testes prolongados de escuta. A medição das faixas isoladas não garante o pico da mixagem ao vivo.
- Não houve publicação ou submissão à Steam. A versão é adequada para avaliação interna. A preparação comercial requer revisão de direitos e das declarações sobre uso de IA, otimização e os testes acima.

## Identificação dos pacotes

| Pacote | SHA-256 |
|---|---|
| Casinha-Windows.zip | `65B8EFCCB3E6BC6CBD37B397B0ED7DA82E6B9255C40CE933F9A6222F5B8E8F4E` |
| Casinha-Unity.zip | `2D3BE4F84BD7A086734576CC4BCB5E173710FEABC47036A1A96C0F5AAB7EA069` |
