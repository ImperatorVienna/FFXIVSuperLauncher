<h3 align="center">Kommt Ihnen das bekannt vor?</h3>
<p align="center">Sie wechseln freiwillig oder gezwungenermaßen zu <strong>Linux</strong>, möchten aber weiterhin FFXIV spielen?</p>
<p align="center">Sie spielen <strong>mehrere regionale Spielversionen</strong>, benötigen dafür aber zwei oder drei völlig unterschiedliche Launcher?</p>
<p align="center">Ein Launcher beschränkt bestimmte Plugins, während die weniger eingeschränkte Variante <strong>Linux nicht unterstützt</strong>?</p>
<p align="center">Das Spiel verlangt <strong>2FA</strong>, also müssen Sie bei jeder Anmeldung einen Code eingeben?</p>
<p align="center">Das mitgelieferte Wine läuft schlecht, aber <strong>der Wechsel zu Proton</strong> ist umständlich?</p>
<p align="center">Die Oberfläche Ihres Launchers sieht <strong>deutlich schlechter</strong> aus als die offizielle?</p>
<p align="center">Nach einem Plugin-Update stürzt das Spiel ab und Sie müssen <strong>alle Plugins deaktivieren</strong> und anschließend einzeln wieder einschalten?</p>
<p align="center">……</p>

<p align="center"><strong>FFXIV Super Launcher vereint die Lösungen an einem Ort!</strong></p>
<p align="center"><a href="https://github.com/ImperatorVienna/FFXIVSuperLauncher/releases"><strong>FFXIV Super Launcher herunterladen →</strong></a></p>

<p align="center"><img src="src/XIVLauncher.Linux/Resources/icon.png" width="128" height="128" alt="Symbol von FFXIV Super Launcher"></p>

<p align="center"><a href="README.md">English</a> · <strong>Deutsch</strong> · <a href="README.fr.md">Français</a> · <a href="README.ja.md">日本語</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a></p>

# FFXIV Super Launcher

## Version 2.2.1

Neu sind eine deutsche und französische Oberfläche. Die regionsübergreifende Reise innerhalb der chinesischen Spielversion, ihre Plugin-Kommunikation und die Auswahl des chinesischen Datenzentrums wurden entfernt. Siehe die [Versionshinweise](docs/releases/2.2.1.de.md). Windows x64 und Linux x86_64 werden gemeinsam veröffentlicht.

Ein Community-Launcher für FINAL FANTASY XIV (FFXIV) unter **Windows und Linux**, der die **chinesische, traditionell chinesische und globale Spielversion** unterstützt. Windows startet das Spiel nativ; Linux verwendet ein installiertes Proton.

Das von **[ImperatorVienna](https://github.com/ImperatorVienna)** betreute Projekt baut auf Quellcode und Erfahrungen von [XIVLauncher](https://github.com/goatcorp/FFXIVQuickLauncher), [XIVLauncherCN](https://github.com/ottercorp/FFXIVQuickLauncher) und [XIVLauncherCN (Soil)](https://github.com/AtmoOmen/FFXIVQuickLauncher) auf. [XIVTCLauncher](https://github.com/cycleapple/XIVTCLauncher) dient als Referenz für das traditionell chinesische Anmeldeprotokoll und Funktionsdesign. Es handelt sich um ein unabhängig betreutes Community-Projekt, nicht um eine offizielle Veröffentlichung von Square Enix, Shengqu Games oder USERJOY. Auch die Ursprungsprojekte betreuen oder unterstützen es nicht offiziell. Ursprüngliche Urheberrechts- und Lizenzhinweise bleiben erhalten.

> **Plattformen: Windows x64 und Linux x86_64.** Laden Sie die Windows-ZIP oder Linux-AppImage unter [Releases](https://github.com/ImperatorVienna/FFXIVSuperLauncher/releases) herunter.

Der integrierte Browser wird für offizielle Seiten und Web-Verifizierung gemeinsam genutzt und ist von den Anmeldemodulen der Spielversionen unabhängig.

## Funktionen

- **Drei Spielversionen**: gemeinsame Oberfläche, getrennte Clientverzeichnisse, Zugangsdaten, Dalamud- und Plugin-Daten. Plattformadapter übernehmen den nativen Windows- oder Linux/Proton-Start.
- **Proton unter Linux**: erkennt installierte Versionen im System und in Steam-Bibliotheken; manuelle Pfade werden unterstützt. Getestet unter CachyOS mit proton-cachyos-slr.
- **Kontoverwaltung**: Konten je Spielversion hinzufügen, auswählen, bearbeiten und löschen. Zugangsdaten werden lokal im Klartext gespeichert.
- **Bestätigungscodes**: manuelle Eingabe und lokale automatische TOTP-Erzeugung für Traditionelles Chinesisch und Global. Global verlangt einen Code nur bei aktivierter OTP-Funktion des Kontos.
- **Spielupdates**: Client-Patches der jeweiligen Spielversion prüfen und installieren, auch ohne das Spiel zu starten.
- **Dalamud und Plugins**: Dalamud optional aktivieren, Plugin-Aktivierung verwalten und Updates außerhalb des Spiels prüfen.
- **Synchronisierung zwischen Spielversionen**: Drittanbieter-Repositories, installierte Plugins und Plugin-Einstellungen getrennt synchronisieren. Die Repository-Synchronisierung ersetzt nur Liste und Aktivierungszustände; Haupt-Repository, Schalter für voreingestellte Repositories und weitere Dalamud-Einstellungen des Ziels bleiben erhalten. Originaldaten werden gesichert.
- **Steam-Integration**: beide Plattformen unterstützen die Kontoauthentifizierung für Global (Steam-Version), während Steam läuft. Linux bietet zusätzlich die Registrierung als Kompatibilitätswerkzeug, Vollbild beim Steam-Start und die Steam-Bildschirmtastatur. Windows zeigt diese Linux-spezifischen Einstellungen nicht an.
- **Oberfläche und Ankündigungen**: Electron-Oberfläche mit English, Deutsch, Français, 日本語, 简体中文 und 繁體中文 in dieser Reihenfolge; Sprachwechsel gelten sofort ohne Neustart. Offizielle Veranstaltungen, Ankündigungen und Links richten sich nach der gewählten Spielversion.
- **Drittanbieter-Repositories**: hinzufügen, bearbeiten, aktivieren, deaktivieren, löschen oder die Verbindung prüfen. China-Plugin-Updates berücksichtigen auch aktivierte voreingestellte Repositories.
- **Speicherbereinigung**: Downloadcaches, Protokolle und Browsercaches unter „Über“ löschen. Beim Start werden nachweislich veraltete Sitzungsdaten bereinigt.

Lesen Sie vor der Nutzung fremder Launcher, von Dalamud oder Plugins die geltenden Spielbedingungen und beurteilen Sie die Risiken selbst. Dalamud ist standardmäßig deaktiviert. Dieses Projekt garantiert weder Kontosicherheit noch Plugin-Verfügbarkeit.

## Besonderheiten

- Windows x64 als ZIP, Linux x86_64 als AppImage; keine macOS-, ARM- oder 32-Bit-x86-Version. Unter Windows muss der gesamte Ordner zusammenbleiben, nicht nur die EXE.
- Linux verwendet ein vorhandenes Proton statt einer mitgelieferten Wine-Umgebung; Windows benötigt kein Proton.
- Getrennte Konten, Clients und Plugins je Spielversion. Dalamud wird bei Bedarf für die jeweilige Version geladen; gemeinsame oder vorinstallierte Hilfskomponenten können im Paket enthalten sein.
- Plugins außerhalb des Spiels aktivieren, gezielt aktualisieren oder ihre Einstellungen synchronisieren.
- Lokale Klartext-Zugangsdaten und lokale TOTP-Erzeugung.
- Ein vorhandenes Global-Steam-pfx kann lokale Spiel- und Charaktereinstellungen übernehmen. Dies betrifft nicht den auf Spielservern gespeicherten Fortschritt.
- Die traditionell chinesische Dalamud-Injektion nutzt unter Linux/Proton denselben Einstiegspfad wie Global und überspringt den ursprünglichen ArgFixer. Charakterbeitritt sowie Installation und Ausführung von Plugins wurden auf realer Hardware geprüft.
- China verwendet den Dalamud-DailyRoutines-Zweig und dessen Updatequelle statt der Plugin-Sperrliste des ottercorp-Zweigs. Das garantiert weder Plugin-Kompatibilität noch die Vereinbarkeit mit den Spielbedingungen.

## Installation und erste Nutzung

### Voraussetzungen

Windows x64 oder ein grafischer x86_64-Linux-Desktop mit den erforderlichen Grafiktreibern und Spielabhängigkeiten. Unter Linux benötigen Sie außerdem Proton, dessen Steam Linux Runtime und die erforderliche Vulkan-Unterstützung. Ein vollständiger Client der jeweiligen Spielversion muss vorhanden sein: **Der Launcher lädt keinen vollständigen Client in ein leeres Verzeichnis herunter.**

.NET und Electron einschließlich Chromium und Node.js sind im Laufzeitpaket enthalten. Ein .NET SDK, Electron oder separater Browser muss nicht installiert werden. Quellen und Lizenzhinweise stehen in [SOURCES.txt](SOURCES.txt) und [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

### Linux-AppImage

Laden Sie die AppImage unter [Releases](https://github.com/ImperatorVienna/FFXIVSuperLauncher/releases) herunter, machen Sie sie ausführbar und starten Sie sie aus einem beschreibbaren Verzeichnis.

### Windows-ZIP

Entpacken Sie `FFXIVSuperLauncher-2.2.1-win-x64.zip` vollständig. Legen Sie den Ordner `FFXIV Super Launcher` an einem beschreibbaren Ort ab und starten Sie `FFXIVSuperLauncher.exe`. Nicht direkt aus der ZIP ausführen und die EXE nicht allein verschieben. .NET und Electron sind enthalten.

Der Launcher aktualisiert seine festen Startskripte und die Desktopverknüpfung einschließlich Symbol. Nach Verschieben oder Umbenennen starten Sie die EXE einmal direkt, um den Pfad zu aktualisieren. Es wird kein Startmenüeintrag registriert. Die Windows-Ersteinrichtung überspringt Steam-/Proton-Pfade. Steam-Authentifizierung benötigt einen laufenden Steam-Client, aber keine Angabe seines Installationspfades.

### Gemeinsame Ersteinrichtung

Der Assistent startet auf **Englisch**. Zuerst wählen Sie die Oberflächensprache, dann die Spielversion; unter Linux folgen die Steam-/Proton-Einstellungen. Bei Global können Sie auch Clientsprache, CDKey-Region und die Shopsprache für EU-Konten wählen. Vorgaben bleiben NA, englischer Client und English (UK) für den EU-Shop. Jede Auswahl wird sofort gespeichert. Automatische Updateprüfungen beginnen erst nach Abschluss des Assistenten.

Wählen Sie unter „Sprache und Spielversion“ die Clientverzeichnisse mit dem Unterordner `game`; Global benötigt zusätzlich einen vollständigen `boot`-Ordner. Ein China-Konto benötigt nur einen Anmeldenamen: bei der ersten Anmeldung QR-Code scannen, danach werden Schnellanmeldedaten automatisch gespeichert.

### Sprachen und Global-Kontoregion

- **Oberflächensprache**: sofort gespeichert und auf allen Seiten angewendet. Reihenfolge: English, Deutsch, Français, 日本語, 简体中文, 繁體中文; Vorgabe Englisch.
- **Global-Clientsprache**: nur für Global sichtbar; 日本語, English, Français und Deutsch. Gilt beim nächsten Spielstart, ist während des Spiels gesperrt und bleibt beim Wechsel der Spielversion erhalten. Ein Wechsel der Oberflächensprache verändert diese Einstellung nicht.
- **Konto-CDKey-Region**: JP, NA oder EU entsprechend der Lizenz; Vorgabe NA. Steuert Website, Shop, Mog Station und Ankündigungen, verändert aber nicht die Kontolizenz.
- **Website-/Shopsprache**: bei EU English(UK), Français oder Deutsch. Wird sofort gespeichert, ist unabhängig von der Clientsprache.

## Steam und Proton

### Steam-Konten

Für einen auf Steam gekauften Global-CDKey wählen Sie „Mein CDKey stammt von Steam“. Steam muss angemeldet sein und laufen. Der Launcher erfragt oder speichert kein Steam-Passwort. Steam prüft nur den CDKey-Besitz; das Spielkonto bleibt das Square Enix-Konto.

### Start über Steam — Linux

Aktivieren Sie unter „Steam- und Proton-Einstellungen“ die Steam-Startintegration. Dadurch wird **FFXIV Super Launcher** als Steam-Kompatibilitätswerkzeug registriert. Starten Sie Steam neu und wählen Sie dieses Werkzeug in den FFXIV-Eigenschaften Ihrer Bibliothek. Deaktivieren entfernt die Registrierung. Über Steam erfolgt der Start im Vollbild; ein Klick auf ein Eingabefeld fordert die Steam-Bildschirmtastatur an. Ist sie nicht verfügbar, erscheint ein Hinweis zur Tastatureingabe; Steam wird dafür niemals eigens gestartet. Desktopfenstergröße und Maximierungszustand werden separat gespeichert.

**Strg+Q** oder **Alt+F4** beendet den Launcher; Esc schließt abbrechbare Dialoge. Manche Gamescope-Sitzungen setzen nur `dxgi=n`, wodurch beim direkten Spielstart inkompatible Grafik-DLLs gemischt werden können. Der Launcher ergänzt bedingt die fehlende D3D11-Einstellung und erhält explizite Benutzerwerte. Die frühere Steam-Startoption `env WINEDLLOVERRIDES="dxgi,d3d11=n" %command%` kann für dieses Problem entfernt werden; andere eigene Optionen bleiben erhalten.

Die Integration stellt einen Starteintrag bereit und **aktiviert nicht die Steam-Kontoauthentifizierung**. Dafür gilt weiterhin die CDKey-Option.

Das feste Startskript folgt der zuletzt direkt gestarteten AppImage. Starten Sie eine verschobene oder umbenannte AppImage einmal direkt. Nach automatischen Updates geschieht dies beim Neustart automatisch.

### Kompatibilitätsumgebung / pfx — Linux

Standardmäßig verwenden alle drei Spielversionen das eingestellte Proton-Datenverzeichnis, in dem pfx automatisch erstellt wird. Für Global können Sie ein vorhandenes Steam-pfx verwenden und dessen lokale Spiel- und Charaktereinstellungen beibehalten. Deaktivieren kehrt zur gemeinsam verwendeten Umgebung zurück. Die Auswahl migriert oder synchronisiert keine Plugin-Einstellungen. Ein Proton-Wechsel kann das pfx aktualisieren; starten Sie nicht gleichzeitig den offiziellen Launcher oder das Spiel über Steam.

## Updates

### Windows-Ordnerupdates

Prüfung und Download sind mit Linux gemeinsam; Windows wählt die eigene ZIP und das signierte Manifest. Nach Bestätigung werden Signatur, Archivhash und Dateiinventar geprüft. Ein separater Helfer wartet auf das Ende des Launchers, ersetzt nur Programmdateien und startet neu. Konten, Einstellungen, Plugins und Protokolle bleiben erhalten. Alte Programmdateien liegen unter `update-backups`; bei Installationsfehlern wird eine Rücknahme versucht. Beenden Sie vorher das Spiel. Der vollständige Online-Update-/Neustartablauf unter echtem Windows benötigt weitere praktische Prüfung; automatisierte Ersetzungs- und Rücknahmetests haben bestanden.

### Linux-AppImage-Updates

Automatische Prüfungen sind standardmäßig aktiviert, nach der Ersteinrichtung und bei späteren Starts. Unter „Über“ können Sie sie neben dem Anwendungsmenüknopf abschalten; „Nach Updates suchen“ bleibt jederzeit verfügbar. Es gibt keine Auswahl eines Updatekanals. Updates benötigen Bestätigung. Nach vollständigem Download werden Manifestsignatur und SHA256 geprüft. Die neue AppImage wird im selben Verzeichnis unter ihrem Versionsnamen gespeichert; die alte bleibt als `.previous` erhalten. Steam und Anwendungsmenü nutzen `<Launcher-Verzeichnis>/appimage-launcher`. Bei mehreren AppImages gilt die zuletzt gestartete. Beenden Sie das Spiel vor dem Update. Nach Installation öffnet sich die neue Oberfläche über den absoluten AppImage-Pfad, unabhängig vom Menüeintrag. Konten und Einstellungen werden separat gespeichert; eine fehlgeschlagene Hintergrundprüfung blockiert keine Anmeldung.

Zum Zurücksetzen eine ältere AppImage starten und automatische Prüfungen abschalten, soweit diese ältere Version den Schalter unterstützt. Nach Verschieben oder Umbenennen einmal direkt starten.

Der Menüeintrag wird beim AppImage-Start automatisch erstellt; unter „Über“ kann er manuell erneuert werden. Standardpfad ist `~/.local/share/applications/xivlauncher-super.desktop`, unter Beachtung von `XDG_DATA_HOME`. Fehlende Standardkonfiguration, Startskript und Menüeintrag werden vor dem Assistenten angelegt. Verfügbare Menücaches werden ohne Terminalfenster im Hintergrund aktualisiert; Fehler dabei verhindern keine Nutzung. Das Symbol wird dauerhaft außerhalb der AppImage gespeichert.

### Spiel, Dalamud und Plugins

| Aktion | Verhalten |
| --- | --- |
| Anmelden und starten | Nach Authentifizierung Spielupdates und, falls aktiviert, Dalamud prüfen; danach starten |
| Spiel prüfen und aktualisieren | Nur ausgewählten Client aktualisieren; China und Traditionelles Chinesisch ohne Anmeldung, Global mit Authentifizierung, ohne Spielstart |
| Dalamud prüfen und aktualisieren | Dalamud der gewählten Spielversion manuell prüfen |
| Plugins prüfen und aktualisieren | In den ursprünglichen Plugin-Repositories prüfen und Updates auswählen lassen |

Bei einem Dalamud-Verbindungstimeout können Sie eine vorhandene nutzbare Version verwenden oder Dalamud deaktivieren und starten. Deaktivieren wird gespeichert. Fehlende oder inkompatible lokale Komponenten erlauben keinen garantierten Start durch Überspringen.

Plugin-Aktivierung wird sofort gespeichert und gilt beim nächsten Spielstart. Die Aktualisierung von Plugin- oder Repository-Status liest die jeweiligen Daten neu und löscht deren Meldungen. Verbindungsergebnisse erscheinen beim Repository und im Protokoll.

Änderungen an Plugins, Repositories, Clientsprache, Clientpfaden und Kompatibilitätsumgebung sind während des Spiels gesperrt und nach dessen Ende wieder verfügbar. Zugangsdaten mit mehreren Feldern benötigen weiterhin „Zugangsdaten speichern“.

Prüfen Sie vor der Synchronisierung die Dalamud-API- und Plugin-Kompatibilität. Ziele werden überschrieben. Mischen Sie derzeit keine Plugin-DLLs der traditionell chinesischen Version mit denen anderer Spielversionen.

## Spiellebensdauer

Die CN-Reisefunktion zwischen Datenzentren und die DCTravelerX-Kommunikation wurden entfernt. Die CN-Anmeldung verwendet Serveradressen des Chocobo-Eintrags der offiziellen Liste, **sendet keine AreaID** und speichert keine Datenzentrumauswahl pro Konto. Alte Auswahlfelder werden ignoriert. Nach Spielstart endet das Electron-Frontend. Linux behält einen Hintergrundprozess für den Laufzeit-Mount; Steam-Starts behalten die Spielstatusverfolgung. Bei gewöhnlichen Windows-Desktopstarts endet das Backend, sobald der Spielstart bestätigt ist.

## Speicherbereinigung

Unter „Über“ stehen drei Aktionen bereit:

| Aktion | Umfang |
| --- | --- |
| Downloadcache leeren | Launcher-Patchcaches und Download-/Installationszwischenstände; installierte Spiele, Komponenten, Plugins und Sicherungen bleiben erhalten, Dalamud-Inhalte werden nicht übernommen |
| Protokolle löschen | Launcher-Protokolle, mit dem Protokollmodul koordiniert; belegte oder unsichere Dateien sowie Dalamud-Protokolle bleiben erhalten |
| Browsercache leeren | HTTP-, Code- und Shadercaches aktueller Electron-/Verifizierungssitzungen; Cookies und Verifizierungsstatus bleiben erhalten, alte eigenständige Browserverzeichnisse sind ausgenommen |

Auch während des Spiels verfügbar. Download, Installation und Downloadcachebereinigung verwenden eine gemeinsame prozessübergreifende Sperre. Während Vorgängen oder Web-Verifizierung ist keine Browserbereinigung möglich. Ergebnisse zeigen freigegebenen Speicher und übersprungene Einträge; null Dateien bedeutet, dass nichts Geeignetes vorhanden war.

Beim Start werden nachweislich veraltete Sitzungsdaten und bekannte temporäre Dateien bereinigt. Aktive oder nicht sicher beurteilbare Dateien bleiben erhalten. Dies ist keine Bereinigung der gesamten Festplatte.

## Einstellungen und Zugangsdaten

```text
<Launcher-Verzeichnis>/
├── ffxiv_cn/    # China
├── ffxiv_tc/    # Traditionelles Chinesisch
├── ffxiv/       # Global
├── compatdata/  # Gemeinsame Standardumgebung mit pfx
└── logs/        # Diagnoseprotokolle
```

Daten liegen unter Linux neben der AppImage, unter Windows neben `FFXIVSuperLauncher.exe`. Linux-Menüeinträge beachten `XDG_DATA_HOME`; Windows erstellt eine Desktopverknüpfung, keinen Startmenüeintrag. Konto- und Dalamud-Daten bleiben je Spielversion getrennt.

`credentials.json` im jeweiligen Versionsordner enthält **Klartext**: Passwörter, 2FA-Schlüssel und Schnellanmeldedaten sind nicht verschlüsselt. Vom Launcher angelegte Zugangsdaten sind nur für den aktuellen Benutzer les- und schreibbar. Laden Sie diese Dateien nicht hoch und geben Sie sie nicht weiter.

Ein 2FA-Schlüssel erzeugt Codes und ist nicht mit einem sechsstelligen Code für die aktuelle Anmeldung gleichzusetzen. Tragen Sie keinen sechsstelligen Code ins Schlüsselfeld ein.

## Rückmeldungen

Melden Sie Probleme oder Wünsche über [GitHub Issues](https://github.com/ImperatorVienna/FFXIVSuperLauncher/issues). Der Discord-Knopf ist vorerst deaktiviert und wird nach Einrichtung der Community freigeschaltet.

Bitte nennen Sie Launcher-Version, Betriebssystem (unter Linux auch Distribution, Desktop und Proton), Spielversion, direkten oder Steam-Start, Schritte zur Reproduktion, erwartetes und tatsächliches Verhalten sowie Fehlerzeitpunkt. Ergänzen Sie geeignete Bildschirmfotos oder Diagnoseprotokolle.

Die Oberflächenprotokolle bleiben auf Englisch, sind auswählbar und kopierbar. Der Protokollbereich wird nur manuell geöffnet und scrollt intern, ohne die Hauptoberfläche zusammenzudrücken. Der vollständige Diagnosepfad steht auf jeder Seite darüber. Entfernen Sie Kontodaten, Tickets, Passwörter, 2FA-Schlüssel und QR-Codes vor dem Teilen.

## Aus Quellcode bauen

Siehe die [englische Entwicklungsanleitung](LINUX.en.md).

## Über-Seite

Zeigt Version, Betreuung und Danksagungen sowie Links zu GitHub, Fehlerberichten, Betreuerprofil, Lizenz, Drittanbieterhinweisen, Quellen und Grafikquellen. Letztere enthält Symbol, GenRyu und Cinzel. Webseiten öffnen im integrierten Browser mit Option zum Systembrowser; Lizenzen und Hinweise sind offline verfügbar.

## Ursprungsprojekte und Lizenzen

- [goatcorp / FFXIVQuickLauncher](https://github.com/goatcorp/FFXIVQuickLauncher): ursprünglicher XIVLauncher, globale Authentifizierung und Patches.
- [ottercorp / FFXIVQuickLauncher](https://github.com/ottercorp/FFXIVQuickLauncher): China-Anpassungen.
- [AtmoOmen / FFXIVQuickLauncher](https://github.com/AtmoOmen/FFXIVQuickLauncher): Soil-Zweig, wichtigste Referenz zu Projektbeginn.
- [cycleapple / XIVTCLauncher](https://github.com/cycleapple/XIVTCLauncher): traditionell chinesisches Anmeldeprotokoll und Funktionsdesign; dessen gesamtes Repository unterliegt nicht automatisch unserer Lizenz.
- [goatcorp / Dalamud](https://github.com/goatcorp/Dalamud), [Dalamud-DailyRoutines / Dalamud](https://github.com/Dalamud-DailyRoutines/Dalamud), [yanmucorp / Dalamud](https://github.com/yanmucorp/Dalamud): versionsspezifische Dalamud- und Injektionskomponenten.
- .NET, Proton, Steamworks, Electron einschließlich Chromium und Node.js, xdelta3 und weitere Komponenten und ihre Mitwirkenden.

Abstammung, Änderungen und Nachweise: [SOURCES.txt](SOURCES.txt). Drittanbieterhinweise: [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

Launcher-Code steht unter [GNU GPL Version 3](LICENSE). Fremde Komponenten und Grafiken behalten ihre eigenen Lizenzen und sind nicht pauschal GPL-lizenziert.

Das vom Betreuer bereitgestellte Symbol stammt von [PNGAAA](https://www.pngaaa.com/detail/6354760), dort als „Non-commercial Use“ gekennzeichnet. Das ist weder eine GPL-Lizenz dieses Projekts noch eine unabhängige Bestätigung der Weiterverbreitungserlaubnis durch den ursprünglichen Rechteinhaber. Siehe [Grafikherkunft](compliance/provenance/artwork.json).

[GenRyu](https://github.com/ButTaiwan/genryu-font) (ButTaiwan; v2 TC/PJP) und [Cinzel](https://github.com/NDISCOVER/Cinzel) (The Cinzel Project Authors) verwenden SIL Open Font License 1.1. Lizenzen, Quellen und Prüfsummen liegen bei; siehe [Schriftmanifest](prototypes/electron-ui/assets/font-sources.json). Die Quellen sind unter Über → Quellen der Grafiken und Schriften erreichbar.

Die [Veröffentlichungscheckliste](compliance/RELEASE-CHECKLIST.txt) dokumentiert Distributionsmaterialien und Lizenzprüfung. Falls Sie Rechteverletzungen vermuten, kontaktieren Sie den Betreuer über GitHub Issues mit Fundstelle und Nachweisen. Der Inhalt wird geprüft und bei Bedarf entfernt oder ersetzt. Veröffentlichen Sie keine sensiblen personenbezogenen Daten.
