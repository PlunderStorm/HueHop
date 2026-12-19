# HueHop

*[Read in English](README.md)*

Cambia la **vera modalità immagine** del monitor in base al programma in primo piano: sRGB in Windows, Gamer 1 in un gioco, FPS in un altro. Esci con Alt+Tab e torna la modalità di Windows.

È una piccola app per Windows che sta vicino all'orologio. Cambia la modalità dentro il monitor via DDC/CI invece di applicare un filtro colore sulla scheda video, e non serve il software del produttore.

## Guida rapida

Il concetto chiave: **Cattura salva la modalità che il monitor sta usando in quel momento.** Per salvarne più di una, tra una cattura e l'altra cambi modalità sul monitor.

1. Avvia `HueHop.exe` e scegli il monitor.
2. Con i tasti del monitor (il joystick sugli LG) scegli la modalità che vuoi in Windows, per esempio **sRGB**. Premi **Cattura** e dalle un nome.
3. Ora **cambia modalità sul monitor**, per esempio **FPS**, e premi di nuovo **Cattura**. Ripeti per ogni modalità che vuoi usare (Gamer 1, Gamer 2...).
4. Apri un gioco, torna su HueHop con Alt+Tab, premi **Aggiungi aperto...** e scegli il profilo per quel gioco. In alternativa usa **Cerca .exe...** senza aprire il gioco.
5. Spunta **Avvia con Windows** se lo vuoi sempre attivo.

Da lì in poi fa tutto da solo. **Prova** mostra un profilo per qualche secondo. **Altro > Guida rapida** ripete questi passi dentro l'app.

Vuoi scegliere a mano la modalità in Windows? Imposta **In Windows usa** su **Non modificare**: HueHop agisce solo nei programmi in elenco, poi rimette la modalità che aveva trovato.

**Avvisi:** quando il monitor cambia profilo compare un breve avviso vicino all'orologio. Lo spegni profilo per profilo con l'interruttore nella colonna **Avviso**. Windows nasconde gli avvisi mentre giochi a schermo intero (Assistente notifiche / Non disturbare), quindi li vedrai soprattutto quando fai Alt+Tab.

**Ctrl+Alt+H** mette in pausa o riprende HueHop da qualsiasi programma, senza aprirlo.

Chiudendo la finestra HueHop resta attivo vicino all'orologio. Clic destro sull'icona per mettere in pausa o uscire; se è attiva una modalità di gioco, entrambi rimettono quella di Windows.

## Backup e reinstallazione

HueHop tiene una **copia automatica** dei profili in `Documenti\HueHop\HueHop backup.json`, aggiornata a ogni modifica. Se Documenti è sincronizzato (OneDrive) o copi quella cartella prima di reinstallare, sei coperto senza fare niente.

**Altro > Esporta profili...** salva profili, programmi e impostazioni in un file `.json` (di default in Documenti). Dopo aver reinstallato Windows, o su un altro PC, usa **Altro > Importa profili...** per riavere tutto. Tieni il file in un posto sicuro, come una chiavetta o il cloud.

## Lingua

HueHop è in italiano e in inglese. Di default segue la lingua di Windows; puoi cambiarla da **Altro > Lingua / Language**. L'app si riavvia per applicarla.

## Requisiti

- Windows 10 o 11 (.NET Framework 4.8, di solito già presente)
- Un monitor con DDC/CI attivo che espone la modalità immagine

| Codice | Significato |
|---|---|
| `15` | Modalità immagine sui monitor LG (predefinito) |
| `DC` | Modalità standard "display application" |
| `14` | Preset colore |

Se catturando due modalità ottieni lo stesso valore, prova un altro codice.

Valori noti: LG UltraGear OLED 27" 540 Hz: codice `15`, sRGB = 15, FPS = 30, Gamer 1 = 45. Segnalazioni per altri monitor sono benvenute.

## Da sapere

- In HDR i monitor usano spesso un altro gruppo di modalità, quindi i profili catturati in SDR potrebbero non valere lì.
- HueHop scrive solo i tre codici qui sopra. Non tocca mai ingresso, accensione o ripristino di fabbrica.
- Legge il nome del programma in primo piano e nient'altro: nessuna iniezione, nessun accesso ai file o alla memoria dei giochi, nessuna rete.
- Le impostazioni sono in `%APPDATA%\HueHop\config.json`. "Avvia con Windows" è una voce per utente, visibile anche in Gestione attività > App di avvio.

## Compilare

Doppio clic su `build.bat`, che usa il compilatore incluso in Windows, oppure `dotnet build -c Release`. Test: `dotnet run --project tests/Tests.csproj`.

## Licenza

Copyright (C) 2026 Matteo Grimoldi

HueHop è software libero: puoi ridistribuirlo e/o modificarlo secondo i termini della [GNU General Public License](LICENSE), versione 3 o (a tua scelta) successiva. È fornito senza alcuna garanzia. Chi distribuisce una versione modificata deve mantenerla sotto GPL, con il codice sorgente disponibile.
