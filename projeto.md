# Shortcut Desktop — documento do projeto

**Plataforma alvo fixa:** Arch Linux.

Este documento descreve o programa Shortcut Desktop de alto nível, sem entrar em
detalhes de linguagem de programação, bibliotecas, comandos de compilação ou
código-fonte. Serve de referência para quem for recriar o programa do zero em
outra linguagem ou plataforma, mantendo o mesmo comportamento e as mesmas
funcionalidades.

---

## 1. O que o programa faz e para que serve

O Shortcut Desktop é um widget de atalhos personalizável para a área de
trabalho. Ele permite ao usuário reunir, em janelas organizadas por abas,
atalhos para pastas, arquivos de texto, scripts e áudio, abrindo cada um com o
aplicativo mais adequado a seu tipo.

A ideia central é funcionar como um painel rápido de lançamento leve e
sempre disponível na área de trabalho, com aparência escura, janela sem
decoração do sistema operacional e opção de permanecer abaixo das outras
janelas, de modo a não atrapalhar o fluxo de trabalho principal.

O programa é voltado ao Arch Linux, e esse pressuposto deve nortear todas as
decisões de integração com o ambiente de trabalho (gerenciador de arquivos,
terminal, editor de texto, reprodutor de áudio, integração com o menu de
aplicativos e inicialização automática com o sistema).

---

## 2. Ideias centrais

- **Organização por abas:** cada aba é um grupo independente de atalhos. O
  usuário pode criar quantas abas quiser, renomeá-las, removê-las e
  reordená-las.
- **Abertura inteligente por tipo:** o programa não abre tudo da mesma forma.
  Pastas abrem no gerenciador de arquivos, áudio abre no reprodutor dedicado,
  arquivos de texto abrem no editor configurado, e scripts podem abrir em um
  terminal ou silenciosamente em segundo plano.
- **Widgets leves:** cada entrada é um pequeno item com ícone, nome e botões
  de ação, disposto em lista vertical dentro da aba.
- **Arrastar e soltar:** entradas podem ser reposicionadas dentro de uma aba e
  movidas de uma aba para outra; as próprias abas podem ser reordenadas.
- **Uma única instância:** o programa impede que mais de uma cópia esteja
  rodando ao mesmo tempo.
- **Configuração persistente:** abas, entradas, posição e tamanho da janela e
  preferências de comportamento são salvos para serem restaurados na próxima
  execução.
- **Aparência controlada:** tema escuro nativo, janela sempre opaca, sem
  controle de transparência e, por padrão, sem ícone na barra de tarefas nem
  no alternador de aplicativos (alt+tab).

---

## 3. Telas e janelas

### Janela principal

A janela principal é um painel sem barras de título ou bordas do sistema
operacional (frameless). Ela tem:

- Uma barra de título personalizada, na parte superior, usada também para
  arrastar a janela pela tela.
- Botões na barra de título para: nova aba, nova entrada, configurações,
  gerenciar processos, minimizar e fechar.
- Uma área central com as abas e, dentro da aba ativa, a lista de entradas.
- Um controle visual de redimensionamento no canto inferior direito, já que a
  janela não tem bordas do sistema para esse fim.

A janela pode ser mantida abaixo das demais janelas da área de trabalho, se o
usuário optar por isso nas configurações. Por padrão ela não aparece na barra
de tarefas, no dock nem no alt+tab, comportando-se como um utilitário de fundo
da área de trabalho.

### Abas

Cada aba funciona como um grupo independente de entradas. Ela tem um nome
próprio e contém uma lista vertical de entradas que o usuário pode adicionar,
editar, remover e ordenar livremente.

As abas ficam dispostas em uma barra superior na área central da janela
principal e podem ser:

- Adicionadas (nova aba).
- Renomeadas (também com duplo-clique rápido sobre a aba).
- Removidas (com confirmação; deve sempre permanecer pelo menos uma aba).
- Reordenadas com arrastar e soltar na barra de abas, para organizar sua
  ordem na tela conforme o usuário preferir.

A aba atualmente selecionada é lembrada entre execuções.

### Lista de entradas dentro de cada aba

Cada aba exibe suas entradas em uma lista vertical, onde cada entrada ocupa
uma linha com altura fixa. Cada item traz:

- O ícone do tipo de entrada (pasta, arquivo, script ou ícone do próprio
  arquivo no sistema).
- O nome da entrada, editável pelo usuário no momento da criação.
- À esquerda, uma alça de arrasto (ícone de mover) para clicar, segurar e
  reposicionar o item dentro da mesma aba.
- À direita, botões de editar e remover.

Ao clicar em uma entrada, ela é executada (aberta) de acordo com seu tipo.
Ao clicar em editar, abre-se o diálogo de edição da entrada. Ao clicar em
remover, pede-se confirmação antes de excluir.

**Ordenação por arrastar e soltar:** a alça à esquerda de cada entrada permite
clicar, segurar e arrastar o item para cima ou para baixo dentro da lista da
mesma aba, soltando-o na posição desejada. Dessa forma o usuário define a ordem
em que as entradas aparecem naquela aba. Essa ordem é lembrada pelo programa e
restaurada na próxima abertura.

### Diálogo Nova Entrada / Editar Entrada

É uma janela modal com dois abas internas:

**Aba de seleção (pasta ou arquivo):**
- Campo de caminho da pasta ou arquivo (somente leitura, preenchido por
  seleção).
- Botões para selecionar uma pasta ou selecionar um arquivo por meio do
  seletor de arquivos do sistema (este é o único ponto em que o programa usa a
  janela nativa do sistema em vez de sua própria barra de título customizada).
- Campo de nome da entrada, que aparece na lista da aba.

Quando o usuário seleciona um arquivo, o programa detecta automaticamente se
ele é um script (com base na extensão) para classificá-lo como tal; caso
contrário, trata como arquivo comum.

**Aba de script:**
- Campo para o nome do script.
- Área de texto para colar ou escrever o conteúdo do script (vem pré-preenchido
  com:
  ```
  #!/bin/zsh
  source ~/.zshrc
  ```
).
- Caixa de seleção "Executar em background", que determina se o script será
  aberto em um terminal ou rodará silenciosamente sem janela de terminal.

Scripts criados por esse diálogo são salvos como arquivos executáveis em uma
pasta de scripts própria do programa.

### Diálogo Configurações

A tela de configurações é onde ficam os comportamentos ajustáveis do programa.
Muitos comportamentos podem ser ligados ou desligados por ali, entre eles:

- **Iniciar com o PC:** faz o programa abrir automaticamente quando o sistema
  é ligado e o usuário entra na sessão (cria ou remove o atalho de autostart do
  ambiente de trabalho).
- **Aparecer na barra de tarefas:** controla se o ícone do programa aparece na
  barra de tarefas/dock. Por padrão está desligado, ou seja, o programa fica
  oculto da barra.

**Comportamento da janela:**
- Manter abaixo de outras janelas (liga/desliga).
- Matar processos ao finalizar: se marcado, ao fechar o programa também mata os
  scripts customizados pelo usuário (criados pela tela de Nova Entrada) que
  estiverem rodando em segundo plano. Se desmarcado, esses scripts continuam
  executando mesmo após o programa fechar.

**Lembrar posição e tamanho:** ao iniciar, o programa deve abrir na mesma
posição em que a janela foi fechada e com o mesmo tamanho que o usuário
redimensionou no momento do fechamento. A posição e o tamanho são guardados
quando a janela fecha e restaurados na próxima abertura, de modo que ela
reapareça exatamente no mesmo lugar e com o mesmo tamanho.

**Abas:**
- Lista das abas existentes.
- Botões para adicionar, renomear e remover abas.

### Outros diálogos e janelas de apoio

- **Mensagem:** exibe avisos ou informações com um botão OK, usando a mesma
  barra de título personalizada das demais janelas.
- **Confirmação:** exibe uma pergunta com botões Sim e Não, usada para remover
  entradas e abas.
- **Entrada de texto:** pede um nome curto (ex.: nome de uma nova aba).
- **Gerenciador de processos:** o programa mantém uma lista interna de todos
  os programas que ele mesmo iniciou (reproduções de áudio em andamento e
  scripts rodando em segundo plano), guardando tipo, identificador do
  processo, estado e comando de cada um. Por meio de uma janela dedicada, o
  usuário pode ver essa lista e encerrar um processo específico selecionado ou
  encerrar todos de uma vez.

### Menu de contexto

Ao clicar com o botão direito em uma área vazia da janela principal, aparece
um menu com: Nova Entrada, Nova Aba, Configurações e Sair.

### Atalhos de teclado

- Novo atalho/entrada.
- Nova aba.
- Abrir configurações.
- Fechar o programa.

---

## 4. Tipos de entrada e como cada um é aberto

O programa classifica cada entrada em um dos tipos abaixo e abre cada um de
forma adequada:

- **Pasta:** abre no gerenciador de arquivos padrão do sistema.
- **Arquivo de áudio:** abre com o reprodutor de áudio dedicado (formatos como
  mp3, flac, ogg, wav, m4a, aac, wma e opus). A reprodução é acompanhada pelo
  programa para que possa ser interrompida posteriormente.
- **Arquivo de texto:** abre no editor de texto do usuário, invocado através do
  shell de entrada (zsh). Isso inclui extensões comuns de código-fonte,
  configuração, documentos e scripts de texto.
- **Script salvo pelo programa:** scripts criados internamente são salvos como
  arquivos executáveis em uma pasta própria e podem ser abertos em um terminal
  (kitty) para acompanhar a saída, ou executados silenciosamente em segundo
  plano, sem janela de terminal, quando a opção estiver marcada. O programa
  identifica o interpretador do script (zsh, bash ou sh) a partir da primeira
  linha do conteúdo. Se um script criado pelo programa ainda não tiver um
  arquivo gravado quando for ativado, o programa grava o conteúdo
  automaticamente antes de abri-lo.
- **Script externo (não salvo pelo programa):** abre no editor de texto do
  usuário.
- **Outros arquivos:** abrem com o aplicativo padrão associado ao tipo de
  arquivo no sistema.

---

## 5. Arrastar e soltar

O arrastar e soltar é usado em três situações:

1. **Ordenar entradas dentro de uma aba:** o usuário clica e segura a alça de
   arrasto (à esquerda do ícone da entrada), move o item para cima ou para
   baixo na lista e solta. A entrada fica na nova posição, e essa ordem é
   lembrada pelo programa.
2. **Mover uma entrada de uma aba para outra:** o usuário arrasta a alça de uma
   entrada e solta sobre outra aba. A entrada deixa a aba de origem e passa a
   pertencer à aba de destino, mantendo todas as suas informações. Essa mudança
   de aba também é lembrada.
3. **Reordenar abas:** as abas podem ser arrastadas na barra de abas para
   mudar sua ordem na tela. Essa ordem também é lembrada.

Durante o arrasto de uma entrada sobre a barra de abas, o cursor não fica
bloqueado, indicando que soltar ali moverá a entrada para essa aba.

O programa guarda a ordem das entradas dentro de cada aba, a ordem das abas
na barra e a aba que estava selecionada, de modo que tudo reapareça exatamente
como o usuário deixou na execução anterior.

---

## 6. Como as informações são armazenadas

Toda a configuração do programa é guardada em um único arquivo de dados
estruturado (formato JSON), contendo:

- Posição e tamanho da janela.
- Preferências de comportamento (manter abaixo, iniciar com o sistema, matar
  processos ao finalizar, exibir na barra).
- Índice da aba atualmente selecionada.
- Lista de abas, cada uma com seu nome e suas entradas.
- Para cada entrada: nome, caminho, tipo (pasta, arquivo, script), conteúdo do
  script (quando aplicável) e se roda em segundo plano.

Quando o programa é executado pela primeira vez, não há arquivo de configuração,
então ele cria automaticamente uma configuração inicial com uma única aba
chamada "Geral" e salva o arquivo em `shortcutdesktop.json`.

O arquivo de configuração é gravado com cuidado para não corromper se o
programa for encerrado abruptamente: antes de gravar a nova versão, é feito um
cópia de segurança da versão anterior (arquivo com sugestão de extensão .bak),
e a gravação usa um método seguro que só confirma o arquivo após ser escrito
por completo.

Qualquer mudança feita na tela de configurações ou nas abas é salva
automaticamente, sem que o usuário precise acionar um botão de salvar.

### Scripts criados pelo programa

Scripts criados pelo usuário dentro do programa são salvos como arquivos em uma
pasta de scripts própria, dentro da mesma área de configuração. Eles são
marcados como executáveis para poderem ser rodados diretamente.

### Localização da configuração (preferência)

A preferência é que tudo seja salvo junto ao arquivo executável do programa:
tanto o arquivo de configuração quanto a pasta de scripts criada pelo usuário.
Não use a pasta padrão de configuração do sistema (.conf). Salvar tudo ao lado
do executável torna a instalação portátil: copiar a pasta do programa copia
também as configurações e os scripts do usuário, e fica claro para o usuário
onde estão seus dados.

---

## 7. Como o programa é carregado e inicializado

Ao iniciar, o programa:

1. Verifica se já há uma instância em execução. Se houver, a nova tentativa é
   encerrada imediatamente, garantindo que só uma cópia rode por vez.
2. Carrega o arquivo de configuração. Se ele não existir ou estiver corrompido,
   cria a configuração inicial padrão.
3. Reconstrói as abas e as entradas a partir dos dados salvos.
4. Restaura a posição e o tamanho da janela da execução anterior. Se a posição
   salva ficar fora da área visível da tela (por exemplo, após mudança de
   monitor ou resolução), a janela é reposicionada no centro da tela.
5. Remove automaticamente as entradas cujos arquivos ou pastas não existem
   mais no disco, para que a lista não fique com atalhos quebrados.
6. Exibe a janela, a menos que tenha sido solicitado o início oculto (útil para
   quando o programa é lançado automaticamente com o sistema).

Ao tentar abrir uma entrada cujo arquivo ou pasta não existe mais (por exemplo,
foi excluído ou movido), o programa remove essa entrada da lista automaticamente
e avisa o usuário, evitando que atalhos quebrados fiquem na tela.

O programa lida com sinais de encerramento do sistema de forma segura: quando
recebe um pedido para fechar, encerra os processos que ele mesmo iniciou (áudio
e scripts em segundo plano, se configurado para isso) e salva a configuração
antes de sair.

---

## 8. Processos iniciados pelo programa

O programa acompanha dois tipos de processo que ele mesmo inicia:

- **Reproduções de áudio:** cada arquivo de áudio aberto gera um processo do
  reprodutor, que é registrado para poder ser parado individualmente ou todos
  de uma vez.
- **Scripts em segundo plano:** scripts executados sem terminal ficam
  registrados enquanto estão rodando.

Existe uma janela de gerenciador de processos onde o usuário pode ver todos
esses processos, seus estados e encerrar um selecionado ou todos ao mesmo
tempo.

Quando o programa fecha, pode encerrar automaticamente esses processos, se a
opção "matar processos ao finalizar" estiver ativada. Caso contrário, os
processos são desvinculados e continuam rodando de forma independente.

---

## 9. Funcionalidades

Resumo das funcionalidades do programa:

- Criar, renomear, remover e reordenar abas.
- Adicionar entradas de pasta, arquivo de texto, áudio e script a cada aba.
- Abrir cada tipo de entrada com o aplicativo adequado.
- Executar scripts em terminal ou silenciosamente em segundo plano.
- Identificar automaticamente o interpretador do script (zsh, bash ou sh).
- Reordenar entradas dentro da aba por arrastar e soltar.
- Mover entradas entre abas por arrastar e soltar.
- Reordenar abas por arrastar e soltar.
- Editar entradas existentes.
- Remover entradas com confirmação.
- Validar a aba atual, removendo entradas cujos arquivos sumiram.
- Validação automática de entradas inválidas ao iniciar.
- Ajustar posição e tamanho da janela, lembrados entre execuções.
- Manter a janela abaixo das outras janelas.
- Iniciar automaticamente com o sistema.
- Mostrar ou ocultar o ícone na barra de tarefas/dock.
- Gerenciar processos de áudio e scripts em segundo plano.
- Aparência sempre opaca com tema escuro.
- Janela sem decoração do sistema, arrastável pela barra de título e
  redimensionável pelas bordas.
- Sem ícone na barra de tarefas nem no alt+tab por padrão.
- Atalhos de teclado para as ações mais comuns.
- Menu de acesso rápido com o botão direito do mouse.
- Início oculto para uso em inicialização automática.
- Instalação de atalho no menu de aplicativos do sistema.

---

## 10. Problemas encontrados e soluções adotadas

Durante o desenvolvimento, alguns problemas apareceram e foram resolvidos da
seguinte forma (descrição de alto nível, sem detalhes de implementação):

- **O programa fechava inesperadamente ao criar abas ou entradas:** a janela,
  por ser de um tipo especial que não aparece na barra de tarefas, desligava
  um comportamento padrão que encerra o programa quando a última janela fecha.
  A solução foi impedir que o fechamento de janelas secundárias encerre o
  programa inteiro, deixando o encerramento sob controle explícito da janela
  principal.
- **Itens da lista pareciam flutuar sobre fundo vazio:** ao usar fundo
  transparente, os itens de entrada perdiam a referência visual. A solução foi
  usar um fundo sólido e escuro tanto na janela quanto na lista de entradas.
- **Mais de uma instância aberta ao mesmo tempo:** o programa usa um mecanismo
  de instância única para recusar cópias duplicadas e limpar resquícios de
  execuções anteriores que encerraram abruptamente.
- **Janela abre fora da área visível da tela:** a posição salva é verificada ao
  iniciar; se não houver interseção com a tela atual, a janela é reposicionada
  no centro.
- **Entradas apontando para arquivos excluídos:** validação automática remove
  entradas inválidas ao iniciar, e existe validação manual por aba.
- **Processos órfãos ao fechar o programa:** áudio e scripts em segundo plano
  são rastreados e podem ser encerrados ao sair, ou deixados rodando, conforme
  preferência do usuário.
- **Ícone não aparecia ou não sumia da barra de tarefas conforme a
  configuração:** o programa alterna entre ser uma janela de ferramenta (sem
  ícone na barra) e uma janela normal, adaptando-se ao ambiente gráfico do
  Arch Linux (X11 ou Wayland).
- **Transparência da janela:** versões anteriores experimentaram controles de
  transparência e opacidade, incluindo efeito de ficar opaca ao passar o mouse.
  Isso foi descartado: a janela atual é sempre opaca, sem controle de
  transparência, o que se mostrou mais estável e simples.

---

## 11. Recursos visuais e de tema

O programa usa um tema escuro com uma paleta centralizada de cores, aplicada
de forma consistente em janelas, diálogos, botões, listas, menus e barras de
título. Todos os diálogos usam a mesma barra de título personalizada com botão
de fechar, permitindo arrastá-los pela tela sem depender das barras do sistema
operacional.

Os ícones usados (pasta, arquivo, script, adicionar, remover, editar, mover,
configurações) são recursos embutidos no programa, com fallback para ícones do
tema do sistema quando disponíveis.

A imagem principal do programa e um arquivo de atalho para o menu de
aplicativos acompanham os recursos do projeto.

---

## 12. Scripts que acompanham o programa

O projeto inclui scripts auxiliares para apoiar o uso no Arch Linux:

- **Script de build:** prepara e compila o programa, gerando o executável.
- **Script de início:** localiza e encerra uma instância anterior do programa
  (pedindo saída graciosa primeiro, forçando somente se necessário) e então
  inicia o programa. Pode iniciar oculto, útil para autostart.
- **Script de instalação de atalho:** copia o arquivo de atalho do programa
  para a pasta de aplicativos do usuário, ajustando o caminho do executável,
  para que o programa apareça no menu de aplicativos do ambiente de trabalho.

Esses scripts compartilham variáveis de configuração (local do projeto, pasta
de build, caminho do executável e arquivo de atalho).

---

## 13. Sugestão: configuração junto ao executável

Como melhoria de arquitetura, sugere-se que o programa tente manter seu arquivo
de configuração e sua pasta de scripts no mesmo diretório do arquivo executável,
quando houver permissão para gravar ali. Isso traz vantagens:

- Copiar a pasta do programa copia também as configurações e scripts do
  usuário, tornando a instalação portátil.
- Backup e migração ficam mais simples: basta copiar uma única pasta.
- Fica claro para o usuário onde estão seus dados.

Se não for possível gravar ao lado do executável (sem permissão, sistema de
arquivos somente leitura, etc.), o programa deve usar como alternativa a pasta
padrão de configuração do usuário no Arch Linux, com comportamento equivalente.

---

## 14. Fluxo típico de uso

1. O usuário inicia o programa. Ele aparece como um painel escuro, sem ícone na
   barra de tarefas, com uma aba chamada "Geral".
2. O usuário clica em "Nova Entrada", escolhe uma pasta, arquivo ou escreve um
   script, dá um nome e salva.
3. A entrada aparece na lista da aba. Clicar nela abre o destino no aplicativo
   adequado.
4. O usuário pode criar mais abas para separar contextos (ex.: "Trabalho",
   "Música", "Scripts") e mover entradas entre elas arrastando.
5. As posições são ajustadas, e a janela pode ser deixada abaixo das outras.
6. Ao fechar, a configuração é salva. Na próxima abertura, tudo volta como
   estava.

---

*Este documento é uma especificação de alto nível e independente de
linguagem de programação. Não contém código, comandos de compilação nem
referências a bibliotecas específicas.*