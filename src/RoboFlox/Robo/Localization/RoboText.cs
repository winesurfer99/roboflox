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

        // avatar outfits
        public static string NavAvatar => T("Avatar", "Avatar");
        public static string AvatarConnectTitle => T("Collega il tuo account Roblox", "Connect your Roblox account");
        public static string AvatarConnectDesc => T("RoboFlox usa l'accesso a Roblox già presente su questo PC: non chiede la password e parla solo con i server di Roblox. Puoi spegnerlo quando vuoi dalla pagina Gioca.", "RoboFlox uses the Roblox login already on this PC: it never asks for your password and only talks to Roblox's servers. You can switch it off any time on the Play page.");
        public static string AvatarConnect => T("Usa il mio accesso", "Use my login");
        public static string AvatarLoading => T("Carico i tuoi outfit…", "Loading your outfits…");
        public static string AvatarNoLogin => T("Non trovo un accesso a Roblox su questo PC. Apri Roblox, accedi, poi premi Riprova.", "No Roblox login found on this PC. Open Roblox, sign in, then press Try again.");
        public static string AvatarLoginExpired => T("L'accesso a Roblox su questo PC non è valido o è scaduto. Accedi di nuovo da Roblox, poi premi Riprova.", "The Roblox login on this PC isn't valid or has expired. Sign in again from Roblox, then press Try again.");
        public static string AvatarRetry => T("Riprova", "Try again");
        public static string AvatarRefresh => T("Aggiorna", "Refresh");
        public static string AvatarOpenEditor => T("Editor avatar", "Avatar editor");
        public static string AvatarSignedIn(string display, string user) => T($"Connesso come {display}", $"Signed in as {display}") + $"  ·  @{user}";
        public static string AvatarOutfitsTitle => T("I tuoi outfit", "Your outfits");
        public static string AvatarOutfitsDesc => T("«Indossa» cambia l'avatar del tuo account Roblox: lo vedrai in ogni gioco e sul sito.", "Wear changes the avatar on your Roblox account: you'll see it in every game and on the website.");
        public static string AvatarEmpty => T("Non hai ancora outfit salvati: usa «Salva come outfit» qui sopra per creare il primo.", "No saved outfits yet: use Save as outfit above to make your first one.");
        public static string AvatarSaveTitle => T("Salva l'aspetto attuale", "Save your current look");
        public static string AvatarSaveDesc => T("Crea un nuovo outfit nel tuo account con quello che indossi adesso.", "Creates a new outfit on your account from what you're wearing now.");
        public static string AvatarSaveName => T("Nome dell'outfit (facoltativo)", "Outfit name (optional)");
        public static string AvatarSave => T("Salva come outfit", "Save as outfit");
        public static string AvatarSaving => T("Salvo l'outfit…", "Saving the outfit…");
        public static string AvatarSaved => T("Outfit salvato! Lo trovi qui sotto e anche in Roblox, tra i Costumi.", "Outfit saved! It's below and in Roblox too, under Costumes.");
        public static string AvatarWear =>T("Indossa", "Wear");
        public static string AvatarWearing(string name) => T($"Indosso «{name}»…", $"Putting on “{name}”…");
        public static string AvatarWorn(string name) => T($"Fatto! Ora indossi «{name}».", $"Done! You're now wearing “{name}”.");
        public static string AvatarWornPartial(string name, int skipped) => T($"Ora indossi «{name}», ma {skipped} oggetti non sono più disponibili e sono stati saltati.", $"You're now wearing “{name}”, but {skipped} item(s) are no longer available and were skipped.");
        public static string AvatarFailed(string reason) => T($"Non ci sono riuscito: {reason}", $"That didn't work: {reason}");

        // in-game effects
        public static string NavEffects => T("Effetti", "Effects");
        public static string FxMasterTitle => T("Effetti in gioco", "In-game effects");
        public static string FxMasterDesc => T("Disegnati in una finestra trasparente sopra Roblox: non cambiano il gioco e li vedi solo tu.", "Drawn in a see-through window above Roblox: they don't change the game and only you see them.");
        public static string FxPreviewTitle => T("Prova qui", "Try it here");
        public static string FxPreviewDesc => T("Clicca nel riquadro per provare le scintille, oppure usa i pulsanti.", "Click inside the box to try the sparks, or use the buttons.");
        public static string FxPreviewHint => T("Clicca qui!", "Click here!");
        public static string FxConfetti => T("Coriandoli", "Confetti");
        public static string FxRain => T("Pioggia", "Rain");
        public static string FxCombo => T("Combo", "Combo");
        public static string FxClickTitle => T("Scintille al clic", "Click sparks");
        public static string FxClickDesc => T("Un piccolo scoppio colorato dove clicchi.", "A little colourful pop where you click.");
        public static string FxComboTitle => T("Combo di clic", "Click combo");
        public static string FxComboDesc => T("Ogni 10 clic veloci di fila: scoppio gigante e scritta COMBO.", "Every 10 quick clicks in a row: a giant pop and a COMBO label.");
        public static string FxConfettiTitle => T("Coriandoli all'ingresso", "Confetti on join");
        public static string FxConfettiDesc => T("Festa quando entri in un gioco. Usa il riconoscimento del gioco (pagina Connessioni).", "A party when you join a game. Uses game detection (Connect page).");
        public static string FxRainTitle => T("Pioggia di emoji", "Emoji rain");
        public static string FxRainDesc => T("Premi Ctrl+Maiusc+E mentre giochi.", "Press Ctrl+Shift+E while you play.");
        public static string FxGreetingTitle => T("Robo ti saluta", "Robo says hi");
        public static string FxGreetingDesc => T("Robo spunta nell'angolo e ti dice in che gioco sei entrato.", "Robo pops up in the corner and tells you which game you joined.");
        public static string FxBreakTitle => T("Promemoria pausa", "Break reminder");
        public static string FxBreakDesc => T("Robo ti ricorda di fare una pausa dopo un po' che giochi.", "Robo reminds you to take a break after a while.");
        public static string FxSoundsTitle => T("Suoni", "Sounds");
        public static string FxSoundsDesc => T("Suoni di RoboFlox per coriandoli, pioggia, combo e Robo.", "RoboFlox sounds for confetti, rain, combos and Robo.");
        public static string FxClickSound => T("Suono anche a ogni clic", "Also play a sound on every click");
        public static string FxVolume => T("Volume", "Volume");
        public static string FxSoundsFolder => T("Cartella suoni", "Sounds folder");
        public static string FxSoundsFolderDesc => T("Metti lì i tuoi file .wav o .mp3 per sostituire i suoni (pop, join, rain, combo, robo, break).", "Put your own .wav or .mp3 files there to replace the sounds (pop, join, rain, combo, robo, break).");
        public static string FxSeasonTitle => T("Tema stagionale", "Seasonal theme");
        public static string FxSeasonDesc => T("Cambia la schermata di avvio e gli effetti per le feste. «Automatico» segue il calendario.", "Changes the launch screen and effects for the holidays. Auto follows the calendar.");
        public static string FxSeasonNow(string name) => T($"In questo momento: {name}", $"Right now: {name}");
        public static string FxTest => T("Prova", "Try");

        public static string FxClickStyleName(ClickEffectStyle style) => style switch
        {
            ClickEffectStyle.Hearts => T("Cuori", "Hearts"),
            ClickEffectStyle.Stars => T("Stelle", "Stars"),
            ClickEffectStyle.Robots => T("Robottini", "Little robots"),
            ClickEffectStyle.Seasonal => T("Del periodo", "Seasonal"),
            _ => T("Scintille", "Sparkles")
        };

        public static string FxRainSetName(EmojiRainSet set) => set switch
        {
            EmojiRainSet.Party => T("Festa", "Party"),
            EmojiRainSet.Love => T("Amore", "Love"),
            EmojiRainSet.Treasure => T("Tesoro", "Treasure"),
            EmojiRainSet.Robots => T("Robot", "Robots"),
            _ => T("Del periodo", "Seasonal")
        };

        public static string FxSeasonName(SeasonalTheme theme) => theme switch
        {
            SeasonalTheme.Off => T("Spento", "Off"),
            SeasonalTheme.Winter => T("Inverno e Natale", "Winter holidays"),
            SeasonalTheme.Halloween => T("Halloween", "Halloween"),
            SeasonalTheme.Valentine => T("San Valentino", "Valentine's"),
            SeasonalTheme.Spring => T("Primavera", "Spring"),
            SeasonalTheme.Summer => T("Estate", "Summer"),
            _ => T("Automatico", "Auto")
        };

        public static string FxBreakName(int minutes) => minutes <= 0 ? T("Mai", "Never") : T($"Ogni {minutes} minuti", $"Every {minutes} minutes");

        public static string EffectCombo(int count) => $"COMBO x{count}!";
        public static string EffectGreeting(string? game) => string.IsNullOrWhiteSpace(game)
            ? T("Ciao! Buon divertimento!", "Hi! Have fun!")
            : T($"Ciao! Si entra in {game}: buon divertimento!", $"Hi! Off to {game}, have fun!");
        public static string EffectBreak(int minutes) => T($"Stai giocando da {minutes} minuti: che ne dici di una pausa? Bevi un po' d'acqua!", $"You've been playing for {minutes} minutes: how about a break? Grab some water!");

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
            "EffectsPage" => (T("Effetti", "Effects"), T("Scintille, coriandoli, pioggia di emoji e Robo che ti fa compagnia mentre giochi.", "Sparks, confetti, emoji rain and Robo keeping you company while you play.")),
            "AvatarPage" => (T("Avatar", "Avatar"), T("Passa da un outfit all'altro tra quelli salvati nel tuo account Roblox.", "Switch between the outfits saved on your Roblox account.")),
            "ShortcutsPage" => (T("Collegamenti", "Shortcuts"), T("Icone sul desktop e nel menu Start per partire più in fretta.", "Desktop and Start menu icons to get going faster.")),
            _ => ("RoboFlox", "")
        };
    }
}
