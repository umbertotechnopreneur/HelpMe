// SPDX-License-Identifier: MIT
/* VBWR B
 *
 * Project: HelpMe
 * Repository: https://github.com/umbertotechnopreneur/PromptMeUp
 * Creator: Umberto Giacobbi | https://umbertogiacobbi.biz
 *
 * VibeWare: Human intent, AI execution, and plenty of tokens
 * Manifesto: https://umbertogiacobbi.biz/vibeware/manifesto
 *
 * Modified with AI: OpenAI Codex; added this header on 2026-10-10.
 * Human guidance: Umberto Giacobbi; requested VibeWare branding.
 *
 * Copyright (c) 2026 Umberto Giacobbi
 * License: MIT - see LICENSE
 *
 * VBWR E */

namespace HelpMe.Services;

/// <summary>Provides localized terminal messages in all six supported languages.</summary>
internal static partial class UiTextCatalog
{
    #region Implementation

    /// <summary>Adds the complete six-language project-information screen catalog.</summary>
    private static void AddAboutEntries(Dictionary<string, LocalizedText> entries)
    {
        entries.Add("About.MenuLabel", new(
            English: "About",
            Italian: "Informazioni",
            French: "À propos",
            German: "Über",
            Spanish: "Acerca de",
            Vietnamese: "Giới thiệu"));
        entries.Add("About.OpenHint", new(
            English: "Enter: open About. Close it to return here.",
            Italian: "Invio apre Informazioni. Chiudi la finestra per tornare qui.",
            French: "Entrée : ouvrir À propos. Fermez pour revenir.",
            German: "Enter: Infoseite öffnen. Schließen führt zurück.",
            Spanish: "Intro: abrir Acerca de. Ciérralo para volver.",
            Vietnamese: "Enter: mở giới thiệu. Đóng để quay lại."));
        entries.Add("About.SettingsHint", new(
            English: "Project information.",
            Italian: "Informazioni sul progetto.",
            French: "Informations sur le projet.",
            German: "Informationen zum Projekt.",
            Spanish: "Información del proyecto.",
            Vietnamese: "Thông tin dự án."));
        entries.Add("Form.OpenFooter", new(
            English: "Up/Down: navigate | Tab/F6: switch focus | Enter: choose | Esc: cancel",
            Italian: "Su/Giù: naviga | Tab/F6: cambia area | Invio: scegli | Esc: annulla",
            French: "Haut/Bas : naviguer | Tab/F6 : changer de zone | Entrée : choisir | Esc : annuler",
            German: "Auf/Ab: navigieren | Tab/F6: Bereich wechseln | Enter: wählen | Esc: abbrechen",
            Spanish: "Arriba/Abajo: navegar | Tab/F6: cambiar área | Intro: elegir | Esc: cancelar",
            Vietnamese: "Lên/Xuống: di chuyển | Tab/F6: đổi vùng | Enter: chọn | Esc: hủy"));
        entries.Add("Form.OpenFooterCompact", new(
            English: "F6: switch focus | Enter: choose | Esc: cancel",
            Italian: "F6: cambia area | Invio: scegli | Esc: annulla",
            French: "F6: changer de zone | Entrée: choisir | Esc: annuler",
            German: "F6: Bereich wechseln | Enter: wählen | Esc: Abbruch",
            Spanish: "F6: cambiar área | Intro: elegir | Esc: cancelar",
            Vietnamese: "F6: đổi vùng | Enter: chọn | Esc: hủy"));
        entries.Add("Help.Browse.OpenKeys", new(
            English: "Enter/Right: open | F6: switch focus | Esc/Q: close",
            Italian: "Invio/Destra: apri | F6: cambia area | Esc/Q: chiudi",
            French: "Entrée/Droite : ouvrir | F6 : changer de zone | Esc/Q : fermer",
            German: "Enter/Rechts: öffnen | F6: Bereich wechseln | Esc/Q: schließen",
            Spanish: "Intro/Derecha: abrir | F6: cambiar área | Esc/Q: cerrar",
            Vietnamese: "Enter/Phải: mở | F6: đổi vùng | Esc/Q: đóng"));
        entries.Add("Help.Browse.OpenKeysCompact", new(
            English: "Enter: open | F6: switch focus | Esc/Q: close",
            Italian: "Invio: apri | F6: cambia area | Esc/Q: chiudi",
            French: "Entrée: ouvrir | F6: changer de zone | Esc/Q: fermer",
            German: "Enter: öffnen | F6: Bereich wechseln | Esc/Q: schließen",
            Spanish: "Intro: abrir | F6: cambiar área | Esc/Q: cerrar",
            Vietnamese: "Enter: mở | F6: đổi vùng | Esc/Q: đóng"));
        entries.Add("About.Slogan", new(
            English: "From your words to terminal commands.",
            Italian: "Dalle tue parole ai comandi del terminale.",
            French: "De vos mots aux commandes du terminal.",
            German: "Von deinen Worten zu Terminalbefehlen.",
            Spanish: "De tus palabras a los comandos del terminal.",
            Vietnamese: "Từ lời bạn nói đến lệnh terminal."));
        entries.Add("About.Installation", new(
            English: "Installation details",
            Italian: "Dati dell’installazione",
            French: "Détails de l’installation",
            German: "Installationsdetails",
            Spanish: "Datos de la instalación",
            Vietnamese: "Thông tin cài đặt"));
        entries.Add("About.Description", new(
            English: "A lightweight, portable terminal assistant. Turn natural-language requests into commands you can review before running.",
            Italian: "Un assistente per il terminale leggero e portatile. Trasforma le richieste in linguaggio naturale in comandi da controllare prima di eseguirli.",
            French: "Un assistant de terminal léger et portable. Transformez vos demandes en langage naturel en commandes à vérifier avant de les exécuter.",
            German: "Ein schlanker, portabler Terminal-Assistent. Formulieren Sie Ihre Anliegen in natürlicher Sprache und prüfen Sie die vorgeschlagenen Befehle vor der Ausführung.",
            Spanish: "Un asistente de terminal ligero y portátil. Convierte tus peticiones en lenguaje natural en comandos que puedes revisar antes de ejecutarlos.",
            Vietnamese: "Trợ lý dòng lệnh gọn nhẹ, có thể mang theo. Biến yêu cầu bằng ngôn ngữ tự nhiên thành các lệnh để bạn xem xét trước khi chạy."));
        entries.Add("About.Purpose", new(
            English: "I built HelpMe to turn your requests into terminal commands you can review before running them.",
            Italian: "Ho creato HelpMe per trasformare le tue richieste in comandi da controllare prima di eseguirli.",
            French: "J’ai créé HelpMe pour transformer vos demandes en commandes que vous pouvez vérifier avant de les exécuter.",
            German: "Ich habe HelpMe entwickelt, um deine Anfragen in Terminalbefehle umzuwandeln, die du vor dem Ausführen prüfen kannst.",
            Spanish: "Creé HelpMe para convertir tus peticiones en comandos de terminal que puedes revisar antes de ejecutarlos.",
            Vietnamese: "Tôi tạo HelpMe để chuyển yêu cầu của bạn thành lệnh. Bạn có thể xem lại lệnh trước khi chạy."));
        entries.Add("About.BuildDate", new(
            English: "Built at",
            Italian: "Compilato il",
            French: "Compilé le",
            German: "Kompiliert am",
            Spanish: "Compilado el",
            Vietnamese: "Thời điểm biên dịch"));
        entries.Add("About.BuildCommit", new(
            English: "Git commit",
            Italian: "Commit Git",
            French: "Commit Git",
            German: "Git-Commit",
            Spanish: "Commit Git",
            Vietnamese: "Commit Git"));
        entries.Add("About.BuildMachine", new(
            English: "Build machine",
            Italian: "Macchina di compilazione",
            French: "Machine de compilation",
            German: "Build-Rechner",
            Spanish: "Equipo de compilación",
            Vietnamese: "Máy biên dịch"));
        entries.Add("About.GitCommit", new(
            English: "Git commit",
            Italian: "Commit Git",
            French: "Commit Git",
            German: "Git-Commit",
            Spanish: "Commit de Git",
            Vietnamese: "Bản ghi Git"));
        entries.Add("About.Author", new(
            English: "Author",
            Italian: "Autore",
            French: "Auteur",
            German: "Autor",
            Spanish: "Autor",
            Vietnamese: "Tác giả"));
        entries.Add("About.AuthorCredit", new(
            "by Umberto Giacobbi", "di Umberto Giacobbi", "par Umberto Giacobbi",
            "von Umberto Giacobbi", "por Umberto Giacobbi", "của Umberto Giacobbi"));
        entries.Add("About.VibeWareMember", new(
            "Member of the VibeWare movement", "Parte del movimento VibeWare", "Membre du mouvement VibeWare",
            "Teil der VibeWare-Bewegung", "Parte del movimiento VibeWare", "Thành viên phong trào VibeWare"));
        entries.Add("About.Manifesto", new(
            "Read the manifesto", "Leggi il manifesto", "Lire le manifeste",
            "Manifest lesen", "Leer el manifiesto", "Đọc tuyên ngôn"));
        entries.Add("About.StackLicense", new(
            "C# · Spectre.Console · SQLite | Open source · MIT",
            "C# · Spectre.Console · SQLite | Open source · MIT",
            "C# · Spectre.Console · SQLite | Code ouvert · MIT",
            "C# · Spectre.Console · SQLite | Open Source · MIT",
            "C# · Spectre.Console · SQLite | Código abierto · MIT",
            "C# · Spectre.Console · SQLite | Mã nguồn mở · MIT"));
        entries.Add("About.StoreLicense", new(
            "C# · Spectre.Console · SQLite | Microsoft Store edition",
            "C# · Spectre.Console · SQLite | Edizione Microsoft Store",
            "C# · Spectre.Console · SQLite | Édition Microsoft Store",
            "C# · Spectre.Console · SQLite | Microsoft Store-Edition",
            "C# · Spectre.Console · SQLite | Edición de Microsoft Store",
            "C# · Spectre.Console · SQLite | Phiên bản Microsoft Store"));
        entries.Add("About.Credits", new(
            "Library credits · hm --third-party",
            "Crediti librerie · hm --third-party",
            "Crédits des bibliothèques · hm --third-party",
            "Bibliotheken · hm --third-party",
            "Créditos de bibliotecas · hm --third-party",
            "Ghi công thư viện · hm --third-party"));
        entries.Add("About.CopyVersion", new(
            "Copy version",
            "Copia versione",
            "Copier la version",
            "Version kopieren",
            "Copiar versión",
            "Sao chép phiên bản"));
        entries.Add("About.VersionCopied", new(
            "Copied {0}",
            "Copiata la versione {0}",
            "Version {0} copiée",
            "Version {0} kopiert",
            "Versión {0} copiada",
            "Đã sao chép {0}"));
        entries.Add("About.CopyManually", new(
            "Clipboard unavailable. Copy {0}",
            "Appunti non disponibili. Copia {0}",
            "Presse-papiers indisponible. Copiez {0}",
            "Zwischenablage nicht verfügbar. Kopiere {0}",
            "Portapapeles no disponible. Copia {0}",
            "Không dùng được bộ nhớ tạm. Hãy sao chép {0}"));
        entries.Add("About.OpenLinkFailed", new(
            "Link unavailable. Copy {0}",
            "Link non disponibile. Copia {0}",
            "Lien indisponible. Copiez {0}",
            "Link nicht verfügbar. Kopiere {0}",
            "Enlace no disponible. Copia {0}",
            "Không mở được liên kết. Hãy sao chép {0}"));
        entries.Add("About.Platforms", new(
            English: "Platforms",
            Italian: "Piattaforme",
            French: "Plateformes",
            German: "Plattformen",
            Spanish: "Plataformas",
            Vietnamese: "Nền tảng"));
        entries.Add("About.CloseHint", new(
            "[Esc] Close",
            "[Esc] Chiudi",
            "[Esc] Fermer",
            "[Esc] Schließen",
            "[Esc] Cerrar",
            "[Esc] Đóng"));
        entries.Add("About.ScrollHint", new(
            English: "Up/Down / PgUp / PgDn: scroll | Enter / Esc: close",
            Italian: "Su/Giù / PgUp / PgDn: scorri | Invio / Esc: chiudi",
            French: "Haut/Bas / PgUp / PgDn : défiler | Entrée / Échap : fermer",
            German: "Auf/Ab / PgUp / PgDn: scrollen | Enter / Esc: schließen",
            Spanish: "Arriba/Abajo / PgUp / PgDn: desplazar | Intro / Esc: cerrar",
            Vietnamese: "Lên/Xuống / PgUp / PgDn: cuộn | Enter / Esc: đóng"));
        entries.Add("About.ScrollHintCompact", new(
            English: "Up/Down: scroll | Enter/Esc: close",
            Italian: "Su/Giù: scorri | Invio/Esc: chiudi",
            French: "Haut/Bas : défiler | Entrée/Échap : fermer",
            German: "Auf/Ab: scrollen | Enter/Esc: schließen",
            Spanish: "Arriba/Abajo: desplazar | Intro/Esc: cerrar",
            Vietnamese: "Lên/Xuống: cuộn | Enter/Esc: đóng"));
        entries.Add("About.DiagnosticsPreviewShortcut", new(
            "[L] Review diagnostics",
            "[L] Anteprima diagnostica",
            "[L] Aperçu du diagnostic",
            "[L] Diagnose prüfen",
            "[L] Ver diagnóstico",
            "[L] Xem chẩn đoán"));
        entries.Add("About.DiagnosticsShortcuts", new(
            "[L] Review diagnostics   [E] Open draft",
            "[L] Anteprima diagnostica   [E] Apri bozza",
            "[L] Aperçu du diagnostic   [E] Brouillon",
            "[L] Diagnose prüfen   [E] Entwurf öffnen",
            "[L] Ver diagnóstico   [E] Abrir borrador",
            "[L] Xem chẩn đoán   [E] Mở thư nháp"));
        entries.Add("About.DiagnosticsCli", new(
            English: "To create a log ZIP, run hm --prepare-logs.",
            Italian: "Per creare uno ZIP dei log, esegui hm --prepare-logs.",
            French: "Pour créer un ZIP des journaux, exécutez hm --prepare-logs.",
            German: "Erstelle ein Protokoll-ZIP mit hm --prepare-logs.",
            Spanish: "Para crear un ZIP de registros, ejecuta hm --prepare-logs.",
            Vietnamese: "Chạy hm --prepare-logs để tạo ZIP nhật ký."));
        entries.Add("About.Review", new(
            "Check the technical details below. Saving a ZIP does not send it.",
            "Controlla i dati tecnici qui sotto. Salvare lo ZIP non lo invia.",
            "Vérifiez les données techniques ci-dessous. Enregistrer le ZIP ne l’envoie pas.",
            "Prüfe die technischen Daten. Beim Speichern wird die ZIP-Datei nicht versendet.",
            "Revisa los datos técnicos. Guardar el ZIP no lo envía.",
            "Kiểm tra dữ liệu kỹ thuật bên dưới. Lưu tệp ZIP sẽ không gửi tệp."));
        entries.Add("About.AddLogs", new(
            "[R] Include redacted logs ({0})",
            "[R] Includi log filtrati ({0})",
            "[R] Inclure les journaux filtrés ({0})",
            "[R] Bereinigte Protokolle einschließen ({0})",
            "[R] Añadir registros filtrados ({0})",
            "[R] Thêm nhật ký đã lọc ({0})"));
        entries.Add("About.NoLogs", new(
            "No recent logs.",
            "Nessun log recente.",
            "Aucun journal récent.",
            "Keine aktuellen Protokolle.",
            "Sin registros recientes.",
            "Không có nhật ký gần đây."));
        entries.Add("About.SaveZip", new(
            "[S] Save ZIP locally",
            "[S] Salva ZIP in locale",
            "[S] Enregistrer le ZIP en local",
            "[S] ZIP lokal speichern",
            "[S] Guardar ZIP localmente",
            "[S] Lưu ZIP trên máy"));
        entries.Add("About.DiagnosticsSaved", new(
            "ZIP saved ({1} logs). Review it before [E] opens a draft. {0}",
            "ZIP salvato ({1} log). Controllalo prima di aprire la bozza con [E]. {0}",
            "ZIP enregistré ({1} journaux). Vérifiez-le avant d’ouvrir un brouillon avec [E]. {0}",
            "ZIP gespeichert ({1} Protokolle). Prüfe sie, bevor du mit [E] einen Entwurf öffnest. {0}",
            "ZIP guardado ({1} registros). Revísalo antes de abrir el borrador con [E]. {0}",
            "Đã lưu ZIP ({1} nhật ký). Kiểm tra tệp trước khi nhấn [E] để mở thư nháp. {0}"));
        entries.Add("About.DiagnosticsPrepareFirst", new(
            "Use [L] to review, then [S] to save a ZIP.",
            "Prima verifica con [L], poi salva lo ZIP con [S].",
            "Vérifiez avec [L], puis enregistrez le ZIP avec [S].",
            "Prüfe mit [L], speichere dann die ZIP-Datei mit [S].",
            "Revisa con [L] y guarda el ZIP con [S].",
            "Nhấn [L] để xem rồi [S] để lưu ZIP."));
        entries.Add("About.DiagnosticsEmailOpened", new(
            English: "Review the draft and ZIP before sending. ZIP: {0}",
            Italian: "Controlla la bozza e lo ZIP prima di inviare. ZIP: {0}",
            French: "Vérifiez le brouillon et le ZIP avant l’envoi. ZIP : {0}",
            German: "Prüfe Entwurf und ZIP vor dem Senden. ZIP: {0}",
            Spanish: "Revisa el borrador y el ZIP antes de enviar. ZIP: {0}",
            Vietnamese: "Kiểm tra thư nháp và tệp ZIP trước khi gửi. ZIP: {0}"));
        entries.Add("About.DiagnosticsEmailUnavailable", new(
            English: "No email app is available. ZIP: {0}",
            Italian: "Nessuna app email disponibile. ZIP: {0}",
            French: "Aucune application de messagerie disponible. ZIP : {0}",
            German: "Keine E-Mail-App verfügbar. ZIP: {0}",
            Spanish: "No hay ninguna aplicación de correo disponible. ZIP: {0}",
            Vietnamese: "Không có ứng dụng email. ZIP: {0}"));
        entries.Add("About.DiagnosticsFailed", new(
            English: "The diagnostics action failed.",
            Italian: "L’operazione sui log non è riuscita.",
            French: "L’opération sur les journaux a échoué.",
            German: "Die Diagnoseaktion ist fehlgeschlagen.",
            Spanish: "No se pudo completar la acción de diagnóstico.",
            Vietnamese: "Không thể hoàn tất thao tác chẩn đoán."));
        entries.Add("About.TooSmall", new(
            English: "Enlarge the terminal to at least 60 columns and 20 rows. Enter or Esc closes About.",
            Italian: "Allarga il terminale ad almeno 60 colonne e 20 righe. Invio o Esc chiude le informazioni.",
            French: "Agrandissez le terminal à au moins 60 colonnes et 20 lignes. Entrée ou Échap ferme la page À propos.",
            German: "Vergrößern Sie das Terminal auf mindestens 60 Spalten und 20 Zeilen. Enter oder Esc schließt die Infoseite.",
            Spanish: "Amplía el terminal a un mínimo de 60 columnas y 20 filas. Intro o Esc cierra Acerca de.",
            Vietnamese: "Mở rộng cửa sổ dòng lệnh đến ít nhất 60 cột và 20 dòng. Nhấn Enter hoặc Esc để đóng trang giới thiệu."));
        entries.Add("About.Unavailable", new(
            English: "The About screen is unavailable.",
            Italian: "La schermata delle informazioni non è disponibile.",
            French: "La page À propos n'est pas disponible.",
            German: "Die Infoseite ist nicht verfügbar.",
            Spanish: "La pantalla Acerca de no está disponible.",
            Vietnamese: "Trang giới thiệu hiện không khả dụng."));
        entries.Add("Help.About", new(
            English: "View project information and the HELP ME banner.",
            Italian: "Mostra le informazioni sul progetto e il banner HELP ME.",
            French: "Affiche les informations du projet et la bannière HELP ME.",
            German: "Zeigt Projektinformationen und das HELP ME-Banner an.",
            Spanish: "Muestra la información del proyecto y el banner HELP ME.",
            Vietnamese: "Xem thông tin dự án và dòng chữ nghệ thuật HELP ME."));
    }

    #endregion
}
