// HueHop - Copyright (C) 2026 Matteo Grimoldi
// SPDX-License-Identifier: GPL-3.0-or-later
using System.Globalization;

namespace HueHop
{
    /// <summary>Interface strings in Italian and English. By default Italian on Italian systems, English everywhere else.</summary>
    public static class T
    {
        public static bool Italian = SystemItalian;
        static bool SystemItalian { get { return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "it"; } }

        /// <summary>"it", "en", or empty/null to follow Windows.</summary>
        public static void Use(string language)
        {
            Italian = language == "it" || (language != "en" && SystemItalian);
        }
        static string S(string it, string en) { return Italian ? it : en; }

        public static string Monitor { get { return "Monitor"; } }
        public static string Refresh { get { return S("Aggiorna", "Refresh"); } }
        public static string Profiles { get { return S("Profili", "Profiles"); } }
        public static string ProfilesHint { get { return S("Scegli la modalità col joystick del monitor, poi premi Cattura.", "Pick a mode with the monitor's own buttons, then press Capture."); } }
        public static string Capture { get { return S("Cattura", "Capture"); } }
        public static string Test { get { return S("Prova", "Test"); } }
        public static string Rename { get { return S("Rinomina", "Rename"); } }
        public static string Remove { get { return S("Elimina", "Remove"); } }
        public static string ColProfile { get { return S("Profilo", "Profile"); } }
        public static string ColValue { get { return S("Valore", "Value"); } }
        public static string DesktopUses { get { return S("In Windows usa", "On the desktop use"); } }
        public static string KeepDesktop { get { return S("Non modificare", "Don't change"); } }
        public static string Unchanged { get { return S("non modificato", "unchanged"); } }
        public static string Games { get { return S("Giochi e programmi", "Games and programs"); } }
        public static string GamesHint { get { return S("Quando uno di questi è in primo piano, il monitor passa al suo profilo.", "When one of these is in the foreground, the monitor switches to its profile."); } }
        public static string AddRunning { get { return S("Aggiungi aperto...", "Add running..."); } }
        public static string AddFile { get { return S("Cerca .exe...", "Browse .exe..."); } }
        public static string ColProgram { get { return S("Programma", "Program"); } }
        public static string StartWithWindows { get { return S("Avvia con Windows", "Start with Windows"); } }
        public static string Pause { get { return S("Pausa", "Pause"); } }
        public static string Resume { get { return S("Riprendi", "Resume"); } }
        public static string Open { get { return S("Apri", "Open"); } }
        public static string Exit { get { return S("Esci", "Exit"); } }
        public static string Cancel { get { return S("Annulla", "Cancel"); } }
        public static string Add { get { return S("Aggiungi", "Add"); } }
        public static string NamePrompt { get { return S("Nome del profilo", "Profile name"); } }
        public static string PickProgram { get { return S("Scegli il programma (il gioco deve essere aperto)", "Pick the program (the game must be open)"); } }
        public static string NameTaken { get { return S("Esiste già un profilo con questo nome.", "A profile with this name already exists."); } }
        public static string CaptureFirst { get { return S("Prima cattura almeno un profilo.", "Capture at least one profile first."); } }
        public static string NotConfigured { get { return S("Cattura i profili per iniziare", "Capture your profiles to get started"); } }
        public static string Paused { get { return S("In pausa", "Paused"); } }
        public static string MonitorError { get { return S("Il monitor non risponde, riprovo...", "The monitor isn't responding, retrying..."); } }
        public static string TrayHint { get { return S("Resto attivo qui, vicino all'orologio.", "Still running here, next to the clock."); } }
        public static string AlreadySaved(string name) { return S("Questa modalità è già salvata come \"" + name + "\". Cambia modalità col joystick del monitor e riprova.", "This mode is already saved as \"" + name + "\". Change mode with the monitor's buttons and try again."); }
        public static string ConfirmRemove(string name) { return S("Eliminare il profilo \"" + name + "\"? Verranno tolti anche i programmi che lo usano.", "Remove the profile \"" + name + "\"? Programs that use it are removed too."); }
        public static string ReadFailed { get { return S("Il monitor non ha risposto.\n\n- Attiva DDC/CI nel menu del monitor, se c'è.\n- Chiudi l'app del produttore.\n- Collega il monitor direttamente alla scheda video.", "The monitor didn't answer.\n\n- Turn on DDC/CI in the monitor's menu, if it has it.\n- Close the manufacturer's app.\n- Connect the monitor directly to the graphics card."); } }
        public static string WriteFailed { get { return S("Il monitor non ha accettato il comando.", "The monitor didn't accept the command."); } }
        public static string CodeLabel { get { return S("Codice", "Code"); } }
        public static string CodeChanged { get { return S("I profili valgono solo per il codice con cui sono stati catturati. Cambiando codice verranno eliminati. Continuare?", "Profiles only work with the code they were captured with. Changing it removes them. Continue?"); } }
        public static string More { get { return S("Altro...", "More..."); } }
        public static string Export { get { return S("Esporta profili...", "Export profiles..."); } }
        public static string Import { get { return S("Importa profili...", "Import profiles..."); } }
        public static string ExportFileName { get { return S("HueHop profili.json", "HueHop profiles.json"); } }
        public static string FileFilter { get { return S("Profili HueHop (*.json)|*.json", "HueHop profiles (*.json)|*.json"); } }
        public static string ConfirmImport(int profiles, int games) { return S("Sostituire profili e programmi attuali con quelli del file (" + profiles + " profili, " + games + " programmi)?", "Replace the current profiles and programs with the ones in the file (" + profiles + " profiles, " + games + " programs)?"); }
        public static string ImportFailed { get { return S("Questo file non contiene profili HueHop validi.", "This file doesn't contain valid HueHop profiles."); } }
        public static string Exported { get { return S("Profili esportati. Dopo aver reinstallato Windows usa Altro > Importa profili.\n\nHueHop tiene anche una copia automatica in Documenti\\HueHop.", "Profiles exported. After reinstalling Windows use More > Import profiles.\n\nHueHop also keeps an automatic copy in Documents\\HueHop."); } }
        public static string Guide { get { return S("Guida rapida", "Quick guide"); } }
        public static string GuideText { get { return S(
            "Come funziona\n\n" +
            "1. Con il joystick del monitor scegli la modalità che vuoi in Windows (per esempio sRGB), poi premi Cattura e dalle un nome.\n\n" +
            "2. Cattura salva solo la modalità attiva in quel momento. Per salvarne un'altra, cambia di nuovo modalità col joystick (per esempio FPS) e premi ancora Cattura. Ripeti per ogni modalità che ti serve.\n\n" +
            "3. Apri un gioco, torna su HueHop con Alt+Tab, premi Aggiungi aperto... e scegli quale profilo usare per quel gioco.\n\n" +
            "4. Da qui in poi fa tutto da solo: quando il gioco è in primo piano il monitor passa al suo profilo, quando esci torna a quello di Windows.\n\n" +
            "Usa Prova per vedere un profilo per qualche secondo. Nella colonna Avviso scegli per quali profili vedere un avviso vicino all'orologio. Ctrl+Alt+H mette in pausa o riprende da qualsiasi programma.\n\n" +
            "HueHop salva da solo una copia dei profili in Documenti\\HueHop. Dopo aver reinstallato Windows usa Altro > Importa profili.",
            "How it works\n\n" +
            "1. With the monitor's own buttons pick the mode you want on the desktop (for example sRGB), then press Capture and name it.\n\n" +
            "2. Capture only saves the mode that is active right now. To save another one, switch mode again on the monitor (for example FPS) and press Capture again. Repeat for each mode you need.\n\n" +
            "3. Open a game, Alt+Tab back to HueHop, press Add running... and choose the profile for that game.\n\n" +
            "4. From then on it's automatic: while the game is in the foreground the monitor uses its profile, and goes back to the desktop one when you leave.\n\n" +
            "Use Test to see a profile for a few seconds. In the Notice column choose which profiles show a notice next to the clock. Ctrl+Alt+H pauses or resumes from any program.\n\n" +
            "HueHop keeps a copy of your profiles in Documents\\HueHop by itself. After reinstalling Windows use More > Import profiles."); } }
        public static string NextCapture(string name) { return S("Salvato \"" + name + "\". Ora cambia modalità col joystick del monitor (per esempio FPS) e premi di nuovo Cattura per ogni altra modalità che vuoi usare.", "Saved \"" + name + "\". Now switch mode with the monitor's buttons (for example FPS) and press Capture again for each other mode you want to use."); }
        public static string ColNotice { get { return S("Avviso", "Notice"); } }
        public static string On { get { return S("Sì", "On"); } }
        public static string Off { get { return S("No", "Off"); } }
        public static string SwitchedTo(string name) { return S("Monitor su \"" + name + "\"", "Monitor set to \"" + name + "\""); }
        public static string PausedNotice { get { return S("In pausa (Ctrl+Alt+H per riprendere)", "Paused (Ctrl+Alt+H to resume)"); } }
        public static string ResumedNotice { get { return S("Di nuovo attivo", "Running again"); } }
        public static string Language { get { return "Lingua / Language"; } }
        public static string LanguageAuto { get { return S("Come Windows", "Same as Windows"); } }
        public static string About { get { return S("Informazioni", "About"); } }
        public static string AboutText(string version)
        {
            return "HueHop " + version + "\nCopyright (C) 2026 Matteo Grimoldi\n\n" + S(
                "Questo programma è software libero: puoi ridistribuirlo e/o modificarlo secondo i termini della GNU General Public License, versione 3 o (a tua scelta) successiva, pubblicata dalla Free Software Foundation.\n\nÈ distribuito SENZA ALCUNA GARANZIA. Il testo completo è nel file LICENSE e su https://www.gnu.org/licenses/gpl-3.0.html",
                "This program is free software: you can redistribute it and/or modify it under the terms of the GNU General Public License, version 3 or (at your option) any later version, as published by the Free Software Foundation.\n\nIt comes WITH ABSOLUTELY NO WARRANTY. The full text is in the LICENSE file and at https://www.gnu.org/licenses/gpl-3.0.html");
        }
    }
}
