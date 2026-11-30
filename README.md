# Shortcut Desktop

Painel de atalhos personalizável para a área de trabalho do Arch Linux, com tema escuro, janela sem decoração do sistema e organização por abas.

![Shortcut Desktop](Assets/shortcutdesktop.png)

## O que é

O Shortcut Desktop é um widget leve de lançamento rápido que reúne, em janelas organizadas por abas, atalhos para pastas, arquivos de texto, áudio e scripts. Cada tipo de entrada é aberto com o aplicativo mais adequado: pastas no gerenciador de arquivos, áudio no reprodutor dedicado, texto no editor do usuário e scripts em terminal ou silenciosamente em segundo plano.

A janela pode ficar abaixo das outras janelas, não aparece na barra de tarefas nem no alt+tab por padrão, e comporta-se como um utilitário de fundo sempre disponível na área de trabalho.

## Funcionalidades

- Criar, renomear, remover e reordenar abas
- Adicionar entradas de pasta, arquivo de texto, áudio e script a cada aba
- Abrir cada tipo de entrada com o aplicativo adequado
- Executar scripts em terminal (kitty) ou silenciosamente em segundo plano
- Identificar automaticamente o interpretador do script (zsh, bash ou sh)
- Reordenar entradas dentro da aba por arrastar e soltar
- Mover entradas entre abas por arrastar e soltar
- Reordenar abas por arrastar e soltar
- Editar entradas existentes
- Remover entradas com confirmação
- Validação automática de entradas inválidas ao iniciar
- Lembrar posição e tamanho da janela entre execuções
- Manter a janela abaixo das outras janelas
- Iniciar automaticamente com o sistema
- Mostrar ou ocultar o ícone na barra de tarefas/dock
- Gerenciar processos de áudio e scripts em segundo plano (janela dedicada)
- Aparência sempre opaca com tema escuro
- Janela sem decoração do sistema, arrastável pela barra de título e redimensionável pelas bordas
- Sem ícone na barra de tarefas nem no alt+tab por padrão
- Atalhos de teclado para as ações mais comuns
- Menu de acesso rápido com o botão direito do mouse
- Início oculto (`--hidden`) para uso em inicialização automática
- Instalação de atalho no menu de aplicativos do sistema
- Exportar e importar configuração em JSON

## Tipos de entrada

Cada tipo de entrada define como é aberto e qual ícone é exibido. Os ícones são do tema
[YAMIS – Yet-Another-Monochrome-Icon-Theme](https://github.com/googIyEYES/YAMIS), incluído
em `Assets/YAMIS/`.

| Tipo | Ícone | Como é aberto |
|------|-------|---------------|
| Pasta | <img src="Assets/YAMIS/places/scalable/folder.svg" alt="Pasta" width="16" height="16"> | No gerenciador de arquivos padrão (`xdg-open`) |
| Arquivo de áudio | <img src="Assets/YAMIS/mimetypes/scalable/audio-x-generic.svg" alt="Áudio" width="16" height="16"> | No reprodutor de áudio do sistema |
| Arquivo de texto | <img src="Assets/YAMIS/mimetypes/scalable/text-x-plain.svg" alt="Texto" width="16" height="16"> | No editor de texto do usuário via shell |
| Script | <img src="Assets/YAMIS/mimetypes/scalable/text-x-script.svg" alt="Script" width="16" height="16"> | Em terminal (kitty) ou em segundo plano |
| Script externo | <img src="Assets/YAMIS/mimetypes/scalable/application-x-executable-script.svg" alt="Script externo" width="16" height="16"> | No editor de texto do usuário |
| Outros arquivos | <img src="Assets/YAMIS/mimetypes/scalable/unknown.svg" alt="Outros arquivos" width="16" height="16"> | Com o aplicativo padrão associado ao tipo |

Arquivo do ícone YAMIS usado por tipo:

- Pasta — `places/scalable/folder.svg`
- Arquivo de áudio — `mimetypes/scalable/audio-x-generic.svg`
- Arquivo de texto — `mimetypes/scalable/text-x-plain.svg`
- Script — `mimetypes/scalable/text-x-script.svg`
- Script externo — `mimetypes/scalable/application-x-executable-script.svg`
- Outros arquivos — `mimetypes/scalable/unknown.svg`

## Pré-requisitos

- Arch Linux (plataforma alvo)
- [.NET SDK 10.0](https://dotnet.microsoft.com/) (`net10.0`)
- Ambiente gráfico X11 ou Wayland
- `xdg-open` para abertura de pastas e arquivos
- `kitty` terminal para execução de scripts em primeiro plano

## Instalação e uso

### 1. Clone ou baixe o projeto

```bash
# Exemplo (o repositório já está no seu ambiente):
cd /mnt/disco_d/projetos/csharp/shortcutdesktop
```

### 2. Compile o programa

O projeto inclui um script de build que compila em modo Release:

```bash
./scripts/build.sh
```

O executável é gerado em `bin/Release/net10.0/ShortcutDesktop`.

### 3. Execute o programa

```bash
./scripts/start.sh
```

Ou diretamente:

```bash
./bin/Release/net10.0/ShortcutDesktop
```

O script `start.sh` ajusta automaticamente o `DOTNET_ROOT` quando necessário (útil ao abrir por duplo clique no gerenciador de arquivos, onde o `PATH` do shell não é herdado).

### 4. Instale o atalho no menu de aplicativos

O script `install-shortcut.sh` copia o arquivo `.desktop` para a pasta de aplicativos do usuário, ajustando os caminhos do executável e do projeto:

```bash
./scripts/install-shortcut.sh
```

Após isso, o Shortcut Desktop aparece no menu de aplicativos do ambiente de trabalho (KDE Plasma, GNOME, etc.).

### 5. Inicialização automática com o sistema

Nas configurações do programa, ative "Iniciar com o PC". Isso cria um arquivo de autostart em `~/.config/autostart/shortcutdesktop.desktop` que lança o programa com a opção `--hidden` (janela inicia oculta).

## Scripts auxiliares

Todos os scripts estão em `scripts/` e compartilham variáveis definidas em `vars.sh`:

| Script | Descrição |
|--------|-----------|
| `build.sh` | Compila o programa em modo Release |
| `start.sh` | Inicia o Shortcut Desktop (ajusta `DOTNET_ROOT`, aceita `--hidden`) |
| `install-shortcut.sh` | Instala o atalho `.desktop` no menu de aplicativos |
| `publish.sh` | Gera um publish autocontido para um runtime (padrão: `linux-x64`) |
| `vars.sh` | Variáveis compartilhadas (caminhos do projeto, build, executável, atalho) |

## Configuração

Toda a configuração é salva automaticamente em um único arquivo JSON (`shortcutdesktop.json`), preferencialmente ao lado do executável (instalação portátil). Se não houver permissão de gravação ali, usa a pasta de configuração do usuário (`~/.config/shortcutdesktop`).

O arquivo contém:
- Posição e tamanho da janela
- Preferências de comportamento (manter abaixo, iniciar com o sistema, matar processos ao finalizar, exibir na barra)
- Índice da aba selecionada
- Lista de abas com nome e entradas
- Para cada entrada: nome, caminho, tipo, conteúdo do script (quando aplicável) e execução em segundo plano

Scripts criados pelo programa são salvos como arquivos executáveis em uma pasta de scripts própria (`scripts/` ao lado da configuração).

Antes de gravar a nova versão, o programa faz uma cópia de segurança da anterior (`.bak`) e grava de forma segura (arquivo temporário, depois move), evitando corrupção em encerramentos abruptos.

## Atalhos de teclado

| Atalho | Ação |
|--------|------|
| Ctrl+N | Nova entrada |
| Ctrl+T | Nova aba |
| Ctrl+vírgula | Configurações |
| Ctrl+Q | Fechar o programa |

## Estrutura do projeto

```
shortcutdesktop/
├── Assets/
│   └── shortcutdesktop.png      # Imagem do programa
├── Models/
│   ├── AppConfig.cs             # Configuração persistente
│   ├── Entry.cs                 # Entrada de atalho
│   ├── EntryType.cs             # Tipos de entrada (enum)
│   ├── ObservableObject.cs      # Base para notificação de propriedade
│   ├── ProcessInfo.cs           # Informação de processo gerenciado
│   └── Tab.cs                   # Aba de entradas
├── Services/
│   ├── ConfigService.cs         # Leitura/gravação JSON e scripts
│   ├── Constants.cs             # Constantes, paleta e atalhos
│   ├── Launcher.cs              # Abertura de entradas por tipo
│   ├── ProcessManager.cs        # Gerenciamento de processos iniciados
│   ├── SingleInstanceService.cs # Garante uma única instância
│   └── SystemIntegration.cs     # Autostart e manter-abaixo (X11)
├── ViewModels/
│   └── MainViewModel.cs         # Lógica da janela principal
├── Views/
│   ├── ConfirmDialog.cs
│   ├── DialogBase.cs
│   ├── MainWindow.cs            # Janela principal (frameless)
│   ├── MessageDialog.cs
│   ├── NewEntryDialog.cs        # Diálogo nova/editar entrada
│   ├── ProcessManagerWindow.cs  # Gerenciador de processos
│   ├── SettingsDialog.cs        # Configurações
│   └── TextInputDialog.cs
├── scripts/
│   ├── build.sh
│   ├── install-shortcut.sh
│   ├── publish.sh
│   ├── start.sh
│   └── vars.sh
├── shortcutdesktop.desktop      # Template do atalho do menu
├── ShortcutDesktop.csproj       # Projeto .NET (Avalonia 12.2.0)
├── App.xaml.cs                  # Inicialização da aplicação Avalonia
├── Program.cs                   # Ponto de entrada
├── projeto.md                   # Especificação de alto nível
└── README.md
```

## Tecnologias

- [.NET 10.0](https://dotnet.microsoft.com/)
- [Avalonia UI 12.2.0](https://avaloniaui.net/) (interface multiplataforma)
- [Avalonia.Themes.Fluent](https://www.nuget.org/packages/Avalonia.Themes.Fluent/) (tema Fluent)
- C# com nullable enable e implicit usings

## Ícones

Os ícones usados pelo programa vêm do tema [YAMIS – Yet-Another-Monochrome-Icon-Theme](https://github.com/googIyEYES/YAMIS), incluídos em `Assets/YAMIS/`.

## Licença

Este é um projeto pessoal de utilidade para a área de trabalho do Arch Linux.

---

Desenvolvido por Emerson Shigueo Sugimoto.
