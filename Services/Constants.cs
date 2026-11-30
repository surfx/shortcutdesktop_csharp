namespace ShortcutDesktop.Services;

public static class Constants
{
    public const string ConfigFileName = "shortcutdesktop.json";
    public const string BackupExtension = ".bak";
    public const string ScriptsFolderName = "scripts";
    public const string DefaultScript = "#!/bin/zsh\nsource ~/.zshrc\n";

    public static readonly string[] AudioExtensions =
        { ".mp3", ".flac", ".ogg", ".wav", ".m4a", ".aac", ".wma", ".opus" };

    public static readonly string[] ScriptExtensions = { ".sh", ".zsh", ".bash" };

    // Nomes padrão
    public const string DefaultTabName = "Geral";
    public const string NewTabDefaultName = "Nova aba";

    // Tipografia padrão
    public const double FontTitle = 13;
    public const double FontBody = 12;
    public const double FontSmall = 11;
    public const double FontTiny = 10;

    // Janela principal
    public const double DefaultWindowWidth = 960;
    public const double DefaultWindowHeight = 700;
    public const double MinWindowWidth = 260;
    public const double MinWindowHeight = 150;
    public const double MaxWindowWidth = 1440;
    public const double MaxWindowHeight = 900;
    public const double DefaultWindowX = 100;
    public const double DefaultWindowY = 100;

    // Layout
    public const double EntryRowHeight = 32;
    public const double DragThreshold = 5;

    // Paleta de cores centralizada (tema escuro, sempre opaca).
    // Chaves usadas em Resources da aplicação e em DialogBase.Res().
    public static readonly Dictionary<string, string> ThemePalette = new()
    {
        ["WindowBackground"] = "#1E1E2E",
        ["TitleBarBackground"] = "#181825",
        ["SurfaceBackground"] = "#313244",
        ["SurfaceHover"] = "#45475A",
        ["EntryBorder"] = "#45475A",
        ["TextPrimary"] = "#CDD6F4",
        ["TextSecondary"] = "#A6ADC8",
        ["TextDisabled"] = "#585B70",
        ["Accent"] = "#89B4FA",
        ["AccentHover"] = "#7379C4",
        ["Success"] = "#A6E3A1",
        ["SuccessHover"] = "#8BE08A",
        ["Danger"] = "#F38BA8",
        ["DangerHover"] = "#E06C75"
    };

    // Dimensões de diálogos (Largura x Altura)
    public const double DialogMessageWidth = 420;
    public const double DialogNewEntryEditWidth = 500;
    public const double DialogMessageHeight = 190;
    public const double DialogConfirmWidth = 300;
    public const double DialogConfirmHeight = 190;
    public const double DialogTextInputWidth = 320;
    public const double DialogTextInputHeight = 230;
    public const double DialogNewEntryWidth = 580;
    public const double DialogNewEntryHeight = 500;
    public const double DialogSettingsWidth = 520;
    public const double DialogSettingsHeight = 560;
    public const double DialogProcessManagerWidth = 640;
    public const double DialogProcessManagerHeight = 400;

    // Atalhos de teclado (exibidos em tooltips)
    public const string ShortcutNewEntry = "Ctrl+N";
    public const string ShortcutNewTab = "Ctrl+T";
    public const string ShortcutSettings = "Ctrl+[,]";  // Ctrl+vírgula
    public const string ShortcutClose = "Ctrl+Q";

    // Mensagens comuns
    public const string MsgMustKeepOneTab = "Deve permanecer ao menos uma aba.";
    public const string MsgTabRemoved = "Remover a aba \"{0}\" e suas entradas?";
    public const string MsgEntryRemoved = "Remover a entrada \"{0}\"?";

    // Itens de menu de contexto
    public const string MenuNewEntry = "Nova Entrada";
    public const string MenuNewTab = "Nova Aba";
    public const string MenuSettings = "Configurações";
    public const string MenuExit = "Sair";

    // Nome do aplicativo
    public const string AppName = "Shortcut Desktop";

    // Strings do gerenciador de processos
    public const string PmTitle = "Gerenciador de Processos";
    public const string PmHint = "Processos iniciados pelo programa (áudio e scripts em segundo plano):";
    public const string PmKillSelected = "Encerrar selecionado";
    public const string PmKillAll = "Encerrar todos";
    public const string PmClose = "Fechar";

    // Seções e opções do SettingsDialog
    public const string SettingsSectionSystem = "Sistema";
    public const string SettingsSectionWindow = "Comportamento da janela";
    public const string SettingsSectionTabs = "Abas";
    public const string SettingsOptAutostart = "Iniciar com o PC";
    public const string SettingsOptAutostartHint = "Cria ou remove o atalho de autostart do ambiente de trabalho.";
    public const string SettingsOptTaskbar = "Aparecer na barra de tarefas";
    public const string SettingsOptTaskbarHint = "Desligado por padrão: o programa fica oculto da barra e do alt+tab.";
    public const string SettingsOptKeepBelow = "Manter abaixo de outras janelas";
    public const string SettingsOptKeepBelowHint = "A janela funciona como um painel de fundo.";
    public const string SettingsOptKillProcesses = "Matar processos ao finalizar";
    public const string SettingsOptKillProcessesHint = "Ao fechar, encerra áudio e scripts em segundo plano iniciados pelo programa.";

    // Transparência da janela principal
    public const string SettingsOptOpacity = "Transparência da janela";
    public const string SettingsOptOpacityHint = "100% = opaco. Valores mais baixos deixam a janela semitransparente.";
    public const double OpacityMin = 0.3;
    public const double OpacityMax = 1;
    public const double OpacityStep = 0.05;
    public const string SettingsBtnAdd = "Adicionar";
    public const string SettingsBtnRename = "Renomear";
    public const string SettingsBtnRemove = "Remover";
    public const string SettingsBtnClose = "Fechar";
    public const string SettingsTabNamePlaceholder = "Nova aba";

    // Botões comuns em diálogos
    public const string BtnCancel = "Cancelar";
    public const string BtnSave = "Salvar";

    // Títulos do NewEntryDialog
    public const string NewEntryTitleNew = "Nova entrada";
    public const string NewEntryTitleEdit = "Editar entrada";
    public const string NewEntryTabSelection = "Pasta / Arquivo";
    public const string NewEntryTabScript = "Script";
}
