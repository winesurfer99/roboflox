using System.Globalization;

namespace RoboFlox.Robo.Localization
{
    /// <summary>
    /// RoboFlox's own UI texts (Italian and English).
    /// Used from XAML via {x:Static robo:RoboText.Property}.
    /// </summary>
    public static class RoboText
    {
        private static bool IsItalian =>
            (Thread.CurrentThread.CurrentUICulture ?? CultureInfo.CurrentUICulture).TwoLetterISOLanguageName == "it";

        private static string T(string it, string en) => IsItalian ? it : en;

        // navigation
        public static string NavPlay => T("Gioca", "Play");
        public static string NavCustomize => T("Personalizza", "Customize");
        public static string NavStyle => T("Stile", "Style");
        public static string NavGraphics => T("Grafica", "Graphics");
        public static string NavInGame => T("In gioco", "In-game");
        public static string NavConnections => T("Connessioni", "Connect");
        public static string NavShortcuts => T("Collegamenti", "Shortcuts");
        public static string NavInfo => T("Info", "Info");

        // fixed page texts
        public static string RobloxWindowSection => T("Come appare la finestra di Roblox.", "How the Roblox window looks.");
        public static string Experimental => T("Da provare", "Try-outs");
        public static string ExperimentalDesc => T("Opzioni nuove e non ancora rifinite: potrebbero non funzionare sempre.", "New options that aren't polished yet: they might not always work.");
        public static string LaunchDelay => T("Ritardo (ms)", "Delay (ms)");
        public static string PreLaunch => T("Avvia prima di Roblox", "Start before Roblox");

        // user-visible messages raised from code
        public static string PleaseWait => T("Un momento…", "One moment…");
        public static string CustomThemeFallback(string reason) => T($"Il tema personalizzato non si è caricato: {reason}.\nUso la schermata di avvio di RoboFlox.", $"Your custom theme didn't load: {reason}.\nUsing the RoboFlox launch screen instead.");
        public static string PreviewFailed(string reason) => T($"Anteprima non riuscita: {reason}", $"Preview didn't work: {reason}");
        public static string SaveFailed(string reason) => T($"Salvataggio non riuscito: {reason}", $"Couldn't save: {reason}");
        public static string QaBuild => T("Questa è una build di prova di RoboFlox (bordo rosso). Si installa a parte e non tocca la tua installazione normale.", "This is a RoboFlox test build (red border). It installs separately and doesn't touch your normal setup.");

        // custom cursor
        public static string CursorFiles => T("Cursori e immagini (.png, .cur, .ani)", "Cursors and images (.png, .cur, .ani)");
        public static string CursorChange => T("Cambia…", "Change…");
        public static string CursorImportFailed(string reason) => T($"Non è stato possibile usare questo cursore: {reason}", $"This cursor couldn't be used: {reason}");
        public static string CursorAniNotice => T("Roblox non anima i cursori: verrà usato il primo fotogramma.", "Roblox doesn't animate cursors: the first frame will be used.");

        // top bar
        public static string Save => T("Salva", "Save");
        public static string SaveAndPlay => T("Salva e gioca", "Save & play");

        // page headers: (title, subtitle)
        public static (string Title, string Subtitle) PageHeader(string pageName) => pageName switch
        {
            "BehaviourPage" => (T("Gioca", "Play"), T("Cosa succede quando premi Gioca su Roblox: aggiornamenti, pulizia e accesso all'account.", "What happens when you hit Play on Roblox: updates, cleanup and account access.")),
            "ModsPage" => (T("Personalizza", "Customize"), T("Cursore, suoni, caratteri e altri ritocchi applicati al gioco.", "Cursor, sounds, fonts and other touches applied to the game.")),
            "AppearancePage" => (T("Stile", "Style"), T("L'aspetto della schermata di avvio, delle icone e della finestra di Roblox.", "How the launch screen, icons and the Roblox window look.")),
            "FastFlagsPage" or "FastFlagEditorPage" or "FastFlagEditorWarningPage" or "FastFlagsDisabled"
                => (T("Grafica", "Graphics"), T("Qualità di rendering, illuminazione e opzioni avanzate del motore di Roblox.", "Rendering quality, lighting and advanced Roblox engine options.")),
            "GlobalSettingsPage" => (T("In gioco", "In-game"), T("Le opzioni del menu di Roblox, impostate prima di entrare in partita.", "Roblox menu options, set before you join a game.")),
            "IntegrationsPage" => (T("Connessioni", "Connect"), T("Riconoscimento del gioco, programmi da avviare insieme a Roblox e controllo della finestra.", "Game detection, apps to start with Roblox and window control.")),
            "ShortcutsPage" => (T("Collegamenti", "Shortcuts"), T("Icone sul desktop e nel menu Start per partire più in fretta.", "Desktop and Start menu icons to get going faster.")),
            _ => ("RoboFlox", "")
        };
    }
}
