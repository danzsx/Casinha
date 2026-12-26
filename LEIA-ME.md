# Casinha · edição de desenvolvimento para Windows x64

Abra **Jogar/Casinha.exe**. Se recebeu o ZIP, extraia a pasta inteira antes de jogar. O executável depende dos arquivos e pastas ao lado dele.

Em **Nova casa**, escolha um dos três espaços. Para conhecer a casa da foto, use **Serra → Casa do Ipê**. A varanda, o telhado, a porta, as venezianas e o jardim são peças individuais. Rua traz um sobrado com escada e sacada. Litoral traz uma casa com varanda larga. Em qualquer paisagem, **Terreno vazio** começa do zero. A mesma vaga pode conter uma gravação manual e outra automática. Use um espaço vazio para preservar as duas versões anteriores.

## Escala e visita

**Rua** enquadra a fachada em perspectiva. **Planta** mostra o piso de cima, em projeção ortográfica. Clique novamente para retornar à perspectiva. **Entrar aqui** permite escolher um piso livre sob o cursor e iniciar uma visita naquele local. Use + para selecionar o andar superior antes de escolher o ponto. Se o painel de uma peça estiver aberto, feche-o com Esc para ver os botões de vista.

**Passear** começa em primeira pessoa. A câmera fica a 1,63 m do piso. Durante a visita, ajuste o campo de visão vertical com a roda, entre 50° e 78°. O valor inicial é 63°. **Opções → Controles, texto e volumes → Salvar e voltar** guarda o ajuste. Tab passa para terceira pessoa e depois volta à edição. Shift acelera a caminhada. Em Movimento suave, o balanço dos passos fica desativado.

As casas antigas conservam suas medidas e sua planta. Para ver os exemplos redesenhados, use Nova casa em outro espaço. Os móveis que receberam novos modelos também mudam de aparência nos arquivos antigos. Evite editar o novo salvamento na versão anterior.

## Da calçada à sala

1. Gire com o botão direito e aproxime com a roda. Use WASD ou o botão central para deslocar o ponto de vista.
2. Selecione o arco e mude a largura, a curvatura e a flecha, que é a altura da parte curva. Selecione a janela e role o painel até **Esquadria** para pintar as venezianas. Clique só no telhado menor e aumente **Fundo**.
3. Ative **Corte** para ver o interior. No catálogo, escolha uma xícara e aponte para o tampo de uma mesa. Ao mover a mesa, a xícara apoiada nela acompanha a prévia. Esc cancela a mudança. Use **Soltar vínculo** para separar uma peça.
4. Clique em **Passear** ou aperte Tab. Use WASD e o mouse, aproxime-se da porta, olhe na direção dela e aperte E. Entre para ver a sala. E também abre venezianas e portões, acende luminárias, permite sentar, levantar e interagir com o gato.
5. Aperte F para fotografar. Segure o botão direito para olhar, use WASD para voar, Q/E para descer ou subir, a roda para mudar o campo de visão e Espaço para gravar um PNG sem a interface. Esc retorna. As fotos ficam acessíveis em **Opções → Pasta de fotos**.

## Para construir do zero

- Em **Cômodo**, arraste uma diagonal. A prévia indica largura, profundidade e área bruta. Ao soltar, são criados um piso, uma parede com porta, outra com janela e duas paredes lisas. Cada trecho fica editável. O limite de 2,40 m por lado vale para esse atalho. Para despensas, corredores e plantas menores, desenhe os trechos livres.
- Em **Construir**, arraste para desenhar pisos, lajes, paredes, muros e gradis. Portas, janelas e arcos são trechos completos de parede. Selecione uma parede para trocar o tipo. Regule **Vão**, **Topo** e **Peitoril** em metros. Para editar cada arco de uma sequência de forma independente, use um trecho por arco.
- Use **Dividir** em um trecho reto, **Posição** para deslocar o vão e **Curvar com o mouse** para puxar o centro do trecho. Clique para confirmar a curva ou pressione Esc para cancelar. **Piso pelo contorno** cria uma laje com o traçado de um cômodo fechado, inclusive quando há curvas. Para fazer um pátio ou reservar um vão de escada, monte o piso em trechos.
- Ative **Grade** para encaixar a cada 50 cm. O botão com a medida alterna entre 50, 25 e 10 cm. As pontas das paredes se atraem quando próximas. Segure Shift para liberar o posicionamento. O ajuste de altura fica em **Elevação**.
- Em **Relevo**, escolha elevar, baixar ou nivelar e clique no solo. Cada clique sobe ou desce até 25 cm no centro do pincel. O raio varia entre 1 e 5 m. Nivelar aproxima o solo da cota original da construção. O terreno sob os pisos de térreo é regularizado. A ferramenta preserva os pisos existentes e a calçada. Use Ctrl+Z para desfazer e **Concluir** para sair.
- Use o botão + na miniatura de um objeto para adicioná-lo aos favoritos. Em **Opções → Controles, texto e volumes**, remapeie o movimento e as ações principais, aumente o texto ou escolha movimento suave.
- Clique para assentar os outros elementos. R gira 15°. Selecione uma peça para mover, duplicar, pintar ou excluir. Role o painel para chegar às cores e aos acabamentos. Delete remove a seleção.
- Em **Vincular outra peça**, selecione primeiro o elemento que comanda e depois o que acompanha. Experimente ligar uma sacada a um arco. O vínculo acompanha posição e rotação. Largura e curvatura também acompanham nas peças compatíveis.
- Os botões − e + no alto mudam de pavimento em intervalos de 3 m. Para uma escada, deixe um vão entre as lajes do andar superior. Ajuste a altura e a profundidade do telhado para variar a inclinação. Combine coberturas independentes.
- Ctrl+Z desfaz, Ctrl+Y refaz e Ctrl+S salva. Tab alterna entre edição, primeira pessoa e terceira pessoa. Esc cancela a ferramenta, fecha painéis ou abre a pausa. Em **Menu**, escolha aparência e opções. As seis **Encomendas** são opcionais.
- A gravação automática ocorre após uma pausa nas alterações. **Continuar** oferece a versão mais recente ou a manual. O jogo tenta ler as cópias de segurança se os arquivos principais estiverem inválidos. Os arquivos ficam em `%USERPROFILE%\AppData\LocalLow\Casinha\Casinha`. Guarde uma cópia antes de trocar de versão.

## Projeto editável

No Unity Hub, adicione **Casinha** (a pasta com Assets, Packages e ProjectSettings), com Unity 6000.7.1f1 e suporte de compilação para Windows. Abra **Assets/Scenes/Casinha.unity** e pressione Play. A cena começa vazia. O método StartGame em **Assets/Scripts/Jogo.cs** instancia o jogo em execução. O menu **Casinha → Gerar Windows** recria a versão em Jogar. A pasta do projeto e o kit de origem ficam fora do ZIP do jogador.

A geometria é gerada em **Forma**, **Arquitetura** e **Catalogo**. **Bairro** define os exemplos e cenários. **Interface** desenha os painéis. **Passeio** controla personagem, foto e som. **Verificacao** contém os ensaios do executável. Use `Jogar\Casinha.exe -verificar -logFile Verificacao\play.log` a partir da raiz em uma pasta de trabalho gravável para repetir os testes. Eles produzem arquivos próprios em Verificacao.

Esta é uma versão de desenvolvimento. Alguns objetos compartilham formas básicas, e o avatar e suas animações ainda são simplificados. É possível sobrepor peças e criar passagens estreitas ou inacessíveis. Confira o resultado no passeio antes de salvar.
