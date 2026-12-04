<h3 align="center">Ça vous rappelle quelque chose ?</h3>
<p align="center">Vous passez à <strong>Linux</strong>, par choix ou par nécessité, mais craignez de ne plus pouvoir profiter de FFXIV ?</p>
<p align="center">Vous jouez à <strong>plusieurs versions régionales</strong>, mais devez jongler entre deux ou trois lanceurs aux interfaces différentes ?</p>
<p align="center">Un lanceur restreint certains plugins, tandis que sa variante moins restrictive <strong>ne prend pas en charge Linux</strong> ?</p>
<p align="center">Le jeu exige la <strong>2FA</strong>, et vous devez saisir un code à chaque connexion ?</p>
<p align="center">Le Wine fourni fonctionne mal, mais <strong>passer à Proton</strong> est un casse-tête ?</p>
<p align="center">L’interface de votre lanceur est <strong>bien moins soignée</strong> que l’officielle ?</p>
<p align="center">Une mise à jour de plugin fait planter le jeu, et vous devez <strong>désactiver tous les plugins</strong>, puis réactiver les autres un par un ?</p>
<p align="center">……</p>

<p align="center"><strong>FFXIV Super Launcher réunit les solutions au même endroit !</strong></p>
<p align="center"><a href="https://github.com/ImperatorVienna/FFXIVSuperLauncher/releases"><strong>Télécharger FFXIV Super Launcher →</strong></a></p>

<p align="center"><img src="src/XIVLauncher.Linux/Resources/icon.png" width="128" height="128" alt="Icône de FFXIV Super Launcher"></p>

<p align="center"><a href="README.md">English</a> · <a href="README.de.md">Deutsch</a> · <strong>Français</strong> · <a href="README.ja.md">日本語</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a></p>

# FFXIV Super Launcher

## Version 2.2.1

Ajout d’une interface allemande et française. Suppression du voyage entre centres de données de la version chinoise, de la communication associée avec le plugin et de la sélection du centre de données chinois. Consultez les [notes de version](docs/releases/2.2.1.fr.md). Windows x64 et Linux x86_64 sont publiés ensemble.

Un lanceur communautaire pour FINAL FANTASY XIV (FFXIV) sous **Windows et Linux**, prenant en charge les clients **chinois, chinois traditionnel et global**. Windows lance le jeu nativement ; Linux utilise une installation de Proton.

Maintenu par **[ImperatorVienna](https://github.com/ImperatorVienna)**, ce projet poursuit le développement à partir du code et de l’expérience de [XIVLauncher](https://github.com/goatcorp/FFXIVQuickLauncher), [XIVLauncherCN](https://github.com/ottercorp/FFXIVQuickLauncher) et [XIVLauncherCN (Soil)](https://github.com/AtmoOmen/FFXIVQuickLauncher), avec [XIVTCLauncher](https://github.com/cycleapple/XIVTCLauncher) comme référence pour le protocole de connexion et la conception des fonctions de la version chinoise traditionnelle. Il s’agit d’un dérivé communautaire indépendant, ni publication officielle de Square Enix, Shengqu Games ou USERJOY, ni projet maintenu ou approuvé par les projets d’origine. Leurs mentions de droits d’auteur et de licence sont conservées.

> **Plateformes : Windows x64 et Linux x86_64.** Téléchargez le ZIP Windows ou l’AppImage Linux depuis les [publications](https://github.com/ImperatorVienna/FFXIVSuperLauncher/releases).

Le navigateur intégré est commun aux pages officielles et à la vérification web, et indépendant des modules de connexion de chaque version du jeu.

## Fonctionnalités

- **Trois versions du jeu** : une interface commune, avec dossiers clients, identifiants, données Dalamud et plugins séparés. Les adaptateurs propres à chaque plateforme assurent le lancement natif Windows ou Linux/Proton.
- **Proton sous Linux** : détection des installations système et des bibliothèques Steam, avec chemins manuels possibles. Testé sur CachyOS avec proton-cachyos-slr.
- **Gestion des comptes** : ajout, sélection, modification et suppression par version du jeu. Les identifiants sont enregistrés localement en clair.
- **Codes de vérification** : saisie manuelle et génération TOTP locale automatique pour les versions chinoise traditionnelle et globale. La version globale ne demande un code que si l’OTP du compte est activé.
- **Mises à jour du jeu** : vérification et installation des correctifs du client correspondant, y compris sans lancer le jeu.
- **Dalamud et plugins** : activation facultative de Dalamud, gestion de l’activation des plugins et recherche de mises à jour hors du jeu.
- **Synchronisation entre versions** : dépôts tiers, plugins installés et paramètres des plugins se synchronisent séparément après sélection des sources et destinations. Pour les dépôts, seuls la liste et les états d’activation sont remplacés ; le dépôt principal, l’option des dépôts prédéfinis et les autres paramètres Dalamud des destinations sont conservés. Les données originales sont sauvegardées.
- **Intégration Steam** : les deux plateformes authentifient les comptes globaux (version Steam) avec Steam en cours d’exécution. Linux propose aussi l’enregistrement comme outil de compatibilité, le plein écran au lancement Steam et le clavier virtuel Steam. Windows masque ces réglages propres à Linux.
- **Interface et annonces** : interface Electron en English, Deutsch, Français, 日本語, 简体中文 et 繁體中文, dans cet ordre. Le changement est immédiat, sans redémarrage. Événements, annonces et liens officiels correspondent à la version du jeu sélectionnée.
- **Dépôts tiers** : ajouter, modifier, activer, désactiver, supprimer ou vérifier les connexions depuis le panneau des plugins. Les mises à jour chinoises reconnaissent aussi les dépôts prédéfinis activés.
- **Nettoyage du stockage** : caches de téléchargement, journaux et caches du navigateur dans « À propos ». Au démarrage, les enregistrements de session dont l’obsolescence est confirmée sont nettoyés.

Avant d’utiliser un lanceur tiers, Dalamud ou des plugins, lisez les conditions applicables du jeu et évaluez les risques. Dalamud est désactivé par défaut. Ce projet ne garantit ni la sécurité du compte ni la disponibilité des plugins.

## Points particuliers

- ZIP Windows x64 et AppImage Linux x86_64 ; aucune version macOS, ARM ou x86 32 bits. Conservez tout le dossier Windows, pas uniquement son EXE.
- Linux utilise un Proton installé au lieu d’un Wine fourni. Windows n’a pas besoin de Proton.
- Comptes, clients et plugins restent séparés par version. Dalamud est téléchargé à la demande ; des composants auxiliaires communs ou préinstallés peuvent être inclus dans le paquet.
- Les plugins peuvent être activés, mis à jour individuellement ou synchronisés hors du jeu.
- Identifiants locaux en clair et génération locale des codes TOTP.
- Réutilisation d’un pfx Steam global existant pour conserver les paramètres locaux du jeu et des personnages. Cela ne concerne pas la progression conservée sur les serveurs du jeu.
- Adaptation de l’injection Dalamud chinoise traditionnelle sous Linux/Proton : même point d’entrée que la version globale, sans l’ArgFixer du mécanisme d’origine. L’entrée en jeu avec un personnage, l’installation et l’utilisation de plugins ont été vérifiées sur machine réelle.
- La version chinoise utilise la branche et la source de mise à jour Dalamud-DailyRoutines, plutôt que la liste d’interdiction de plugins de la branche ottercorp. Cela ne garantit ni leur compatibilité ni leur conformité aux conditions du jeu.

## Installation et première utilisation

### Prérequis

Windows x64 ou bureau graphique Linux x86_64, avec les pilotes graphiques et dépendances nécessaires au jeu. Linux nécessite aussi Proton, son Steam Linux Runtime et la prise en charge Vulkan correspondante. Un client complet de la version voulue doit déjà être installé : **ce projet ne télécharge pas un client complet dans un dossier vide.**

.NET et Electron, dont Chromium et Node.js, sont inclus. Aucune installation séparée du SDK .NET, d’Electron ou d’un navigateur n’est requise. Consultez [SOURCES.txt](SOURCES.txt) et les [mentions tierces](THIRD-PARTY-NOTICES.txt) pour les sources et licences.

### AppImage Linux

Téléchargez l’AppImage depuis les [publications](https://github.com/ImperatorVienna/FFXIVSuperLauncher/releases), rendez-la exécutable et lancez-la depuis un dossier accessible en écriture.

### ZIP Windows

Extrayez intégralement `FFXIVSuperLauncher-2.2.1-win-x64.zip`. Placez le dossier `FFXIV Super Launcher` dans un emplacement accessible en écriture et lancez `FFXIVSuperLauncher.exe`. Ne l’exécutez pas depuis le ZIP et ne déplacez pas l’EXE seul. .NET et Electron sont inclus.

Le lanceur actualise ses scripts de lancement fixes et son raccourci de bureau, icône comprise. Après déplacement ou renommage, exécutez directement l’EXE une fois pour actualiser son chemin. Aucune entrée du menu Démarrer n’est enregistrée. L’assistant Windows ignore les chemins Steam/Proton. L’authentification Steam nécessite un client Steam actif, mais pas la saisie de son dossier d’installation.

### Configuration initiale commune

L’assistant démarre en **anglais**. Choisissez d’abord la langue de l’interface, puis la version du jeu ; sous Linux viennent ensuite les paramètres Steam/Proton. Pour la version globale, vous pouvez choisir la langue du client, la région CDKey et la langue de boutique des comptes EU. Les valeurs initiales restent NA, client anglais et English (UK) pour la boutique EU. Chaque choix est enregistré immédiatement. Les recherches automatiques de mises à jour commencent uniquement à la fin de l’assistant.

Dans « Langue et version », sélectionnez le dossier contenant le sous-dossier `game` ; la version globale nécessite aussi un dossier `boot` complet. Un compte chinois n’a besoin que d’un nom de connexion : scannez le code QR à la première connexion ; les identifiants de connexion rapide seront enregistrés automatiquement.

### Langues et région du compte global

- **Interface du lanceur** : enregistrée et appliquée immédiatement à toutes les pages. Ordre : English, Deutsch, Français, 日本語, 简体中文, 繁體中文 ; anglais par défaut.
- **Langue du client global** : visible uniquement pour la version globale ; 日本語, English, Français et Deutsch. Prend effet au prochain lancement, est verrouillée pendant le jeu et reste conservée lors d’un changement de version. Changer la langue du lanceur ne modifie pas ce choix.
- **Région CDKey du compte** : JP, NA ou EU selon la licence réelle ; NA par défaut. Détermine le site, la boutique, la Station Mog et les annonces, sans modifier la licence du compte.
- **Langue du site et de la boutique** : pour EU, English(UK), Français ou Deutsch. Enregistrement immédiat, indépendant de la langue du client.

## Steam et Proton

### Comptes autorisés par Steam

Pour une clé CDKey globale achetée sur Steam, cochez « Ma clé CDKey provient de Steam ». Steam doit être connecté et actif. Le lanceur ne demande ni ne conserve le mot de passe Steam : Steam vérifie seulement la propriété de la clé ; le compte de jeu reste celui de Square Enix.

### Lancement via Steam — Linux

Activez l’intégration du lancement Steam dans « Paramètres Steam et Proton ». **FFXIV Super Launcher** sera enregistré comme outil de compatibilité Steam. Redémarrez Steam, puis choisissez cet outil dans les propriétés de FFXIV de votre bibliothèque. Désactiver l’option retire cet enregistrement. Le lancement via Steam utilise le plein écran et un clic dans un champ appelle son clavier virtuel. S’il est indisponible, un message demande d’utiliser un clavier ; Steam n’est jamais démarré uniquement pour cela. Taille et maximisation de la fenêtre sur le bureau sont conservées séparément.

**Ctrl+Q** ou **Alt+F4** quitte le lanceur ; Échap ferme les dialogues annulables. Certaines sessions Gamescope définissent seulement `dxgi=n`, ce qui peut mélanger des DLL graphiques incompatibles lors du lancement direct. Le lanceur complète sous conditions le réglage D3D11 manquant en conservant les valeurs explicites de l’utilisateur. L’ancienne option Steam `env WINEDLLOVERRIDES="dxgi,d3d11=n" %command%` peut être retirée pour ce problème ; gardez les autres options personnalisées.

Cette intégration fournit une entrée de lancement ; **elle n’active pas l’authentification du compte Steam**, toujours contrôlée par l’option CDKey.

Le script fixe suit la dernière AppImage exécutée directement. Exécutez une AppImage déplacée ou renommée une fois. Après une mise à jour automatique, le redémarrage actualise le chemin sans intervention.

### Environnement de compatibilité / pfx — Linux

Par défaut, les trois versions partagent le dossier Proton configuré, où le pfx est créé automatiquement. Pour la version globale, vous pouvez réutiliser un pfx Steam existant et ses paramètres locaux de jeu et de personnages. Décocher revient à l’environnement commun. Ce choix ne migre ni ne synchronise les paramètres des plugins. Changer de Proton peut mettre le pfx à niveau ; ne lancez pas simultanément le jeu ou le lanceur officiel via Steam.

## Mises à jour

### Mise à jour du dossier Windows

La recherche et le téléchargement sont communs avec Linux, mais Windows choisit son ZIP et son manifeste signé. Après confirmation, signature, empreinte d’archive et inventaire des fichiers sont vérifiés. Un assistant séparé attend la fermeture du lanceur, remplace uniquement les fichiers du programme puis redémarre. Comptes, paramètres, plugins et journaux sont conservés. Les anciens fichiers restent dans `update-backups` ; un retour arrière est tenté en cas d’échec. Quittez le jeu avant la mise à jour. Le cycle complet de mise à jour en ligne et de redémarrage sous Windows natif nécessite encore des vérifications sur le terrain ; les tests automatisés de remplacement et de retour arrière ont réussi.

### Mise à jour de l’AppImage Linux

Les recherches automatiques sont activées par défaut, après l’assistant puis aux lancements suivants. Vous pouvez les désactiver dans « À propos », à droite du bouton du menu des applications ; la recherche manuelle reste disponible. Aucun sélecteur de canal n’est proposé. Une mise à jour nécessite confirmation. Après téléchargement complet, signature du manifeste et SHA256 sont vérifiées. La nouvelle AppImage est enregistrée dans le même dossier avec son numéro de version ; l’ancienne reste sous `.previous`. Steam et le menu passent par `<dossier du lanceur>/appimage-launcher`. Entre plusieurs AppImages, la dernière exécutée est utilisée. Quittez le jeu avant la mise à jour. La nouvelle interface est ensuite ouverte par son chemin absolu, indépendamment du menu. Comptes et paramètres sont enregistrés séparément ; l’échec d’une vérification en arrière-plan ne bloque pas la connexion au jeu.

Pour revenir en arrière, lancez une ancienne AppImage et désactivez les recherches automatiques si cette version possède l’option. Après déplacement ou renommage, exécutez-la directement une fois.

L’entrée du menu est créée automatiquement au lancement ; elle peut être reconstruite dans « À propos ». Son chemin par défaut est `~/.local/share/applications/xivlauncher-super.desktop`, en respectant `XDG_DATA_HOME`. Configuration manquante, script fixe et entrée du menu sont créés avant l’assistant. Les caches de menu disponibles sont actualisés en arrière-plan sans terminal ; un échec n’empêche pas l’utilisation. L’icône est conservée durablement hors de l’AppImage.

### Jeu, Dalamud et plugins

| Action | Comportement |
| --- | --- |
| Se connecter et lancer | Après authentification, vérifie le jeu et, si activé, Dalamud, puis lance le jeu |
| Vérifier et mettre à jour le jeu | Met à jour seulement le client sélectionné ; sans connexion préalable pour les versions chinoises, avec authentification sans lancement pour la version globale |
| Vérifier et mettre à jour Dalamud | Vérifie manuellement Dalamud de la version sélectionnée |
| Vérifier et mettre à jour les plugins | Consulte les dépôts d’installation d’origine et permet de choisir les mises à jour |

Si la connexion de mise à jour Dalamud expire, vous pouvez utiliser une version locale utilisable ou désactiver Dalamud et lancer. La désactivation est enregistrée. Si les composants locaux manquent ou sont incompatibles, ignorer la mise à jour ne garantit pas le lancement.

L’activation des plugins est enregistrée immédiatement et prend effet au prochain lancement. L’actualisation de leur état ou de celui des dépôts relit les données correspondantes et efface leurs messages. Les résultats des vérifications de connexion apparaissent sous le dépôt et dans le journal.

Plugins, dépôts, langue du client, chemins et environnement de compatibilité ne sont pas modifiables pendant le jeu ; ils le redeviennent après sa fermeture. Les identifiants à plusieurs champs nécessitent toujours « Enregistrer les identifiants ».

Avant une synchronisation, vérifiez la compatibilité des API Dalamud et des plugins. Les destinations sont remplacées. Ne mélangez pas actuellement les DLL chinoises traditionnelles avec celles des autres versions.

## Durée de vie des processus

Le voyage CN entre centres de données et la communication DCTravelerX sont supprimés. La connexion CN utilise les adresses de l’entrée Chocobo de la liste officielle, **n’envoie aucune AreaID** et n’enregistre plus de centre de données par compte. Les anciens champs sont ignorés. Après lancement, l’interface Electron se ferme. Linux conserve un superviseur pour le montage des composants d’exécution ; les lancements Steam conservent le suivi de l’état du jeu. Sous Windows sur le bureau, le serveur local se ferme après confirmation du démarrage du jeu.

## Nettoyage du stockage

Trois actions sont disponibles dans « À propos » :

| Action | Portée |
| --- | --- |
| Vider le cache de téléchargement | Caches de correctifs et fichiers intermédiaires gérés par le lanceur ; jeux, composants, plugins et sauvegardes conservés, sans prendre en charge les données gérées par Dalamud |
| Effacer les journaux | Journaux du lanceur, en coordination avec le module de journalisation ; fichiers occupés ou incertains et journaux Dalamud conservés |
| Vider le cache du navigateur | Caches HTTP, code et shaders des sessions Electron et de vérification actuelles ; cookies et état de vérification conservés, anciens dossiers de navigateur autonome exclus |

Disponible pendant le jeu. Téléchargement, installation et nettoyage du cache de téléchargement partagent un verrou interprocessus. Le nettoyage du navigateur est indisponible pendant une opération ou une vérification web. Les résultats indiquent l’espace libéré et les éléments ignorés ; zéro fichier signifie qu’aucun élément admissible n’était présent.

Le démarrage nettoie aussi les sessions confirmées obsolètes et les fichiers temporaires connus. Les sessions actives et les fichiers dont la sécurité ne peut être confirmée sont conservés. Ce n’est pas un nettoyeur de disque entier.

## Paramètres et identifiants

```text
<dossier du lanceur>/
├── ffxiv_cn/    # Chine
├── ffxiv_tc/    # Chinois traditionnel
├── ffxiv/       # Globale
├── compatdata/  # Environnement commun par défaut, avec pfx
└── logs/        # Journaux de diagnostic
```

Les données résident à côté de l’AppImage sous Linux ou de `FFXIVSuperLauncher.exe` sous Windows. Les entrées Linux respectent `XDG_DATA_HOME` ; Windows crée un raccourci de bureau, pas d’entrée du menu Démarrer. Les données des comptes et de Dalamud restent séparées par version.

`credentials.json`, dans chaque dossier de version, contient des données **en clair** : mots de passe, clés 2FA et identifiants de connexion rapide ne sont pas chiffrés. Les fichiers créés par le lanceur sont lisibles et modifiables uniquement par l’utilisateur courant. Ne les téléversez pas et ne les partagez pas.

Une clé 2FA génère des codes ; elle est différente du code à six chiffres utilisé pour une seule connexion. Ne saisissez pas de code à six chiffres dans le champ de clé.

## Retours

Signalez problèmes et suggestions via [GitHub Issues](https://github.com/ImperatorVienna/FFXIVSuperLauncher/issues). Le bouton Discord est désactivé jusqu’à l’ouverture de la communauté.

Indiquez version du lanceur, système (sous Linux : distribution, bureau et Proton), version du jeu, lancement direct ou via Steam, étapes, résultat attendu, comportement observé et heure de l’erreur. Ajoutez captures ou journaux pertinents.

Les journaux de l’interface restent en anglais, sélectionnables et copiables. Leur panneau ne s’ouvre que manuellement et défile intérieurement sans réduire l’interface principale. Le chemin du journal de diagnostic complet figure au-dessus sur chaque page. Retirez comptes, tickets, mots de passe, clés 2FA et codes QR avant tout partage.

## Compilation

Consultez le [guide de développement en anglais](LINUX.en.md).

## Page À propos

Affiche version, responsable et remerciements, avec liens vers GitHub, signalements, profil, licence, mentions tierces, sources et éléments graphiques. Ces derniers comprennent l’icône, GenRyu et Cinzel. Les pages web s’ouvrent dans le navigateur intégré avec une option de navigateur système ; licences et mentions sont disponibles hors ligne.

## Projets d’origine et licences

- [goatcorp / FFXIVQuickLauncher](https://github.com/goatcorp/FFXIVQuickLauncher) : XIVLauncher d’origine, authentification globale et correctifs.
- [ottercorp / FFXIVQuickLauncher](https://github.com/ottercorp/FFXIVQuickLauncher) : adaptation chinoise.
- [AtmoOmen / FFXIVQuickLauncher](https://github.com/AtmoOmen/FFXIVQuickLauncher) : branche Soil, principale référence au début du projet.
- [cycleapple / XIVTCLauncher](https://github.com/cycleapple/XIVTCLauncher) : protocole chinois traditionnel et conception des fonctions ; son dépôt entier n’est pas automatiquement soumis à notre licence.
- [goatcorp / Dalamud](https://github.com/goatcorp/Dalamud), [Dalamud-DailyRoutines / Dalamud](https://github.com/Dalamud-DailyRoutines/Dalamud), [yanmucorp / Dalamud](https://github.com/yanmucorp/Dalamud) : Dalamud et injection des versions correspondantes.
- .NET, Proton, Steamworks, Electron avec Chromium et Node.js, xdelta3, les autres composants et leurs contributeurs.

Filiation, modifications et preuves : [SOURCES.txt](SOURCES.txt). Mentions tierces : [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

Le code du lanceur est sous [GNU GPL version 3](LICENSE). Composants et ressources tiers conservent leurs propres licences ; ils ne sont pas tous sous GPL.

L’icône fournie par le responsable provient de [PNGAAA](https://www.pngaaa.com/detail/6354760), dont la page indique « Non-commercial Use ». Ce n’est ni une licence GPL accordée par ce projet ni une confirmation indépendante de l’autorisation de redistribution du détenteur d’origine. Voir la [provenance graphique](compliance/provenance/artwork.json).

[GenRyu](https://github.com/ButTaiwan/genryu-font) (ButTaiwan ; v2 TC/PJP) et [Cinzel](https://github.com/NDISCOVER/Cinzel) (The Cinzel Project Authors) sont fournis sous SIL Open Font License 1.1. Licences, sources et empreintes accompagnent la distribution ; voir le [manifeste des polices](prototypes/electron-ui/assets/font-sources.json). Les sources sont accessibles via À propos → Sources des éléments graphiques.

La [liste de contrôle de publication](compliance/RELEASE-CHECKLIST.txt) consigne les éléments distribués et les vérifications de licences. Si vous estimez qu’un contenu enfreint vos droits, contactez le responsable via GitHub Issues avec son emplacement et des preuves. Il sera examiné puis retiré ou remplacé si nécessaire. Ne publiez pas de données personnelles sensibles.
