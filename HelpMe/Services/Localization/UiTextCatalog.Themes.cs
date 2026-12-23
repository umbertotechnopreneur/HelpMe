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

    /// <summary>Adds localized theme metadata, palette semantics, and bundled names for every supported language.</summary>
    private static void AddThemeEntries(Dictionary<string, LocalizedText> entries)
    {
        entries.Add("Theme.Preference.Scope", new(
            "Apply to", "Applica a", "Appliquer à", "Anwenden auf", "Aplicar a", "Áp dụng cho"));
        entries.Add("Theme.Preference.ScopeInherit", new(
            "Use common theme", "Usa il tema comune", "Utiliser le thème commun",
            "Gemeinsames Design verwenden", "Usar el tema común", "Dùng giao diện chung"));
        entries.Add("Theme.Preference.ScopeApp", new(
            "This app", "Solo questa app", "Cette application",
            "Nur diese App", "Solo esta aplicación", "Chỉ ứng dụng này"));
        entries.Add("Theme.Preference.ScopeCommon", new(
            "Set common theme", "Imposta il tema comune", "Définir le thème commun",
            "Gemeinsames Design festlegen", "Definir el tema común", "Đặt giao diện chung"));
        entries.Add("Theme.Preference.Palette", new(
            "Palette", "Palette", "Palette", "Farbpalette", "Paleta", "Bảng màu"));
        entries.Add("Theme.Preference.Preview", new(
            "Preview · {0}", "Anteprima · {0}", "Aperçu · {0}", "Vorschau · {0}", "Vista previa · {0}", "Xem trước · {0}"));
        entries.Add("Theme.Preference.Controls", new(
            "Choose an app or common palette. Save applies it. Cancel keeps the active theme.",
            "Scegli una palette per l’app o comune. Salva applica la scelta. Annulla mantiene il tema attivo.",
            "Choisissez une palette locale ou commune. Enregistrer l’applique. Annuler conserve le thème actif.",
            "Wählen Sie eine Palette für die App oder alle Apps. Speichern übernimmt sie. Abbrechen behält das aktive Design.",
            "Elige una paleta local o común. Guardar la aplica. Cancelar conserva el tema activo.",
            "Chọn bảng màu riêng hoặc chung. Lưu áp dụng lựa chọn. Hủy giữ giao diện đang dùng."));
        entries.Add("Theme.Preference.Inherit", new(
            "Use common theme · {0}", "Usa il tema comune · {0}", "Utiliser le thème commun · {0}",
            "Gemeinsames Design verwenden · {0}", "Usar el tema común · {0}", "Dùng giao diện chung · {0}"));
        entries.Add("Theme.Preference.Fallback", new(
            "Use common theme when set · currently {0}", "Usa il tema comune quando impostato · ora {0}",
            "Utiliser le thème commun s’il est défini · actuellement {0}",
            "Gemeinsames Design verwenden, wenn festgelegt · aktuell {0}",
            "Usar el tema común si está definido · ahora {0}", "Dùng giao diện chung nếu đã đặt · hiện là {0}"));
        entries.Add("Theme.Preference.Common", new(
            "Set common theme · {0}", "Imposta il tema comune · {0}", "Définir le thème commun · {0}",
            "Gemeinsames Design festlegen · {0}", "Definir el tema común · {0}", "Đặt giao diện chung · {0}"));
        entries.Add("Theme.Preference.App", new(
            "This app · {0}", "Solo questa app · {0}", "Cette application · {0}",
            "Nur diese App · {0}", "Solo esta aplicación · {0}", "Chỉ ứng dụng này · {0}"));
        entries.Add("Theme.Preference.Invalid", new(
            "Couldn't use the theme in {0}. Check the theme ID and file permissions.",
            "Impossibile usare il tema in {0}. Controlla l’identificativo e i permessi del file.",
            "Impossible d’utiliser le thème de {0}. Vérifiez son identifiant et les droits du fichier.",
            "Das Design aus {0} konnte nicht verwendet werden. Prüfen Sie Design-ID und Dateiberechtigungen.",
            "No se pudo usar el tema de {0}. Revisa el identificador y los permisos del archivo.",
            "Không dùng được giao diện trong {0}. Hãy kiểm tra mã giao diện và quyền của tệp."));
        entries.Add("Theme.Preference.SaveFailed", new(
            "Couldn't save the theme preference. Check that the VibeWare CLI configuration folder is writable.",
            "Impossibile salvare il tema. Controlla che la cartella di configurazione VibeWare CLI sia scrivibile.",
            "Impossible d’enregistrer le thème. Vérifiez les droits d’écriture du dossier VibeWare CLI.",
            "Das Design konnte nicht gespeichert werden. Prüfen Sie die Schreibrechte für den VibeWare-CLI-Ordner.",
            "No se pudo guardar el tema. Revisa los permisos de escritura de la carpeta de VibeWare CLI.",
            "Không lưu được giao diện. Hãy kiểm tra quyền ghi vào thư mục cấu hình VibeWare CLI."));
        entries.Add("Theme.Metadata.Path", new(
            English: "Theme file",
            Italian: "File del tema",
            French: "Fichier du thème",
            German: "Themendatei",
            Spanish: "Archivo del tema",
            Vietnamese: "Tệp giao diện"));
        entries.Add("Theme.Metadata.Author", new(
            English: "Author",
            Italian: "Autore",
            French: "Auteur",
            German: "Autor",
            Spanish: "Autor",
            Vietnamese: "Tác giả"));
        entries.Add("Theme.Metadata.Website", new(
            English: "Website",
            Italian: "Sito web",
            French: "Site web",
            German: "Website",
            Spanish: "Sitio web",
            Vietnamese: "Trang web"));
        entries.Add("Theme.Metadata.Description", new(
            English: "Description",
            Italian: "Descrizione",
            French: "Description",
            German: "Beschreibung",
            Spanish: "Descripción",
            Vietnamese: "Mô tả"));
        entries.Add("Theme.Metadata.Unavailable", new(
            English: "Not provided",
            Italian: "Non specificato",
            French: "Non renseigné",
            German: "Nicht angegeben",
            Spanish: "No indicado",
            Vietnamese: "Chưa cung cấp"));
        entries.Add("Theme.Semantic.Success", new(
            English: "Success",
            Italian: "Successo",
            French: "Réussite",
            German: "Erfolg",
            Spanish: "Éxito",
            Vietnamese: "Thành công"));
        entries.Add("Theme.Semantic.SuccessHelp", new(
            English: "Action completed",
            Italian: "Operazione riuscita",
            French: "Action réussie",
            German: "Aktion abgeschlossen",
            Spanish: "Acción completada",
            Vietnamese: "Đã hoàn thành"));
        entries.Add("Theme.Semantic.Warning", new(
            English: "Warning",
            Italian: "Attenzione",
            French: "Attention",
            German: "Warnung",
            Spanish: "Atención",
            Vietnamese: "Cảnh báo"));
        entries.Add("Theme.Semantic.WarningHelp", new(
            English: "Needs attention",
            Italian: "Richiede attenzione",
            French: "À vérifier",
            German: "Aufmerksamkeit nötig",
            Spanish: "Requiere atención",
            Vietnamese: "Cần chú ý"));
        entries.Add("Theme.Semantic.Error", new(
            English: "Error",
            Italian: "Errore",
            French: "Erreur",
            German: "Fehler",
            Spanish: "Error",
            Vietnamese: "Lỗi"));
        entries.Add("Theme.Semantic.ErrorHelp", new(
            English: "Action failed",
            Italian: "Operazione fallita",
            French: "Échec de l'action",
            German: "Aktion fehlgeschlagen",
            Spanish: "Acción fallida",
            Vietnamese: "Không thành công"));
        entries.Add("Theme.Ocean", new(
            English: "Ocean",
            Italian: "Oceano",
            French: "Océan",
            German: "Ozean",
            Spanish: "Océano",
            Vietnamese: "Đại dương"));
        entries.Add("Theme.Cobalt", new(
            English: "Cobalt",
            Italian: "Cobalto",
            French: "Cobalt",
            German: "Kobalt",
            Spanish: "Cobalto",
            Vietnamese: "Coban"));
        entries.Add("Theme.Violet", new(
            English: "Violet",
            Italian: "Viola",
            French: "Violet",
            German: "Violett",
            Spanish: "Violeta",
            Vietnamese: "Tím"));
        entries.Add("Theme.Rose", new(
            English: "Rose",
            Italian: "Rosa",
            French: "Rose",
            German: "Rosa",
            Spanish: "Rosa",
            Vietnamese: "Hồng"));
        entries.Add("Theme.Coral", new(
            English: "Coral",
            Italian: "Corallo",
            French: "Corail",
            German: "Koralle",
            Spanish: "Coral",
            Vietnamese: "San hô"));
        entries.Add("Theme.Forest", new(
            English: "Forest",
            Italian: "Foresta",
            French: "Forêt",
            German: "Wald",
            Spanish: "Bosque",
            Vietnamese: "Rừng"));
        entries.Add("Theme.Mint", new(
            English: "Mint",
            Italian: "Menta",
            French: "Menthe",
            German: "Minze",
            Spanish: "Menta",
            Vietnamese: "Bạc hà"));
        entries.Add("Theme.Midnight", new(
            English: "Midnight",
            Italian: "Mezzanotte",
            French: "Minuit",
            German: "Mitternacht",
            Spanish: "Medianoche",
            Vietnamese: "Nửa đêm"));
        entries.Add("Theme.Coffee", new(
            English: "Coffee",
            Italian: "Caffè",
            French: "Café",
            German: "Kaffee",
            Spanish: "Café",
            Vietnamese: "Cà phê"));
        entries.Add("Theme.Graphite", new(
            English: "Graphite",
            Italian: "Grafite",
            French: "Graphite",
            German: "Graphit",
            Spanish: "Grafito",
            Vietnamese: "Than chì"));
    }

    #endregion
}
