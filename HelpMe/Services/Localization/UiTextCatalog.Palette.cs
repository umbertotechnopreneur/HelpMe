// SPDX-License-Identifier: MIT

namespace HelpMe.Services;

internal static partial class UiTextCatalog
{
    /// <summary>Provides short display preferences and contextual keyboard guidance across all supported languages.</summary>
    private static void AddPaletteEntries(Dictionary<string, LocalizedText> entries)
    {
        entries.Add("Cli.Preferences", new("CLI preferences", "Preferenze CLI", "Préférences CLI",
            "CLI-Einstellungen", "Preferencias CLI", "Tùy chọn CLI"));
        entries.Add("Cli.Shared", new("Shared by VibeWare CLI apps.", "Valgono per le CLI VibeWare.", "Pour les CLI VibeWare.",
            "Für alle VibeWare-CLIs.", "Para las CLI de VibeWare.", "Dùng chung cho các CLI VibeWare."));
        entries.Add("Cli.Display", new("Emoji, motion, color and density", "Emoji, animazioni, colori e densità",
            "Emoji, animations, couleurs et densité", "Emoji, Animation, Farben und Dichte",
            "Emojis, movimiento, color y densidad", "Emoji, chuyển động, màu và mật độ"));
        entries.Add("Cli.Motion", new("Motion", "Animazioni", "Animations", "Animation", "Animaciones", "Chuyển động"));
        entries.Add("Cli.Color", new("Color", "Colori", "Couleurs", "Farben", "Color", "Màu sắc"));
        entries.Add("Cli.Density", new("Density", "Densità", "Densité", "Dichte", "Densidad", "Mật độ"));
        entries.Add("Cli.Normal", new("Normal", "Normale", "Normale", "Normal", "Normal", "Bình thường"));
        entries.Add("Cli.Compact", new("Compact", "Compatta", "Compacte", "Kompakt", "Compacta", "Gọn"));
        entries.Add("Cli.On", new("On", "Sì", "Oui", "An", "Sí", "Bật"));
        entries.Add("Cli.Off", new("Off", "No", "Non", "Aus", "No", "Tắt"));
        entries.Add("Cli.PrefKeys", new("Space change · Enter apply · Esc cancel", "Spazio cambia · Invio applica · Esc annulla",
            "Espace changer · Entrée valider · Échap retour", "Leertaste ändern · Enter OK · Esc abbrechen",
            "Espacio cambiar · Intro aplicar · Esc volver", "Cách đổi · Enter áp dụng · Esc hủy"));
        entries.Add("Cli.ReadError", new("Check {0} in VibeWare/CLI.", "Controlla {0} in VibeWare/CLI.",
            "Vérifiez {0} dans VibeWare/CLI.", "{0} in VibeWare/CLI prüfen.", "Revisa {0} en VibeWare/CLI.", "Kiểm tra {0} trong VibeWare/CLI."));
        entries.Add("Cli.WriteError", new("Save failed. Check VibeWare/CLI permissions and retry.",
            "Errore di scrittura. Controlla i permessi di VibeWare/CLI e riprova.",
            "Échec de l’écriture. Vérifiez les droits sur VibeWare/CLI et réessayez.",
            "Speichern fehlgeschlagen. Rechte für VibeWare/CLI prüfen und erneut versuchen.",
            "Error al guardar. Revisa los permisos de VibeWare/CLI y vuelve a intentarlo.",
            "Không lưu được. Kiểm tra quyền ghi VibeWare/CLI rồi thử lại."));
        entries.Add("Cli.Keys", new("↑/↓ choose · Enter open · Esc back", "↑/↓ scegli · Invio apri · Esc torna",
            "↑/↓ choisir · Entrée ouvrir · Échap retour", "↑/↓ wählen · Enter öffnen · Esc zurück",
            "↑/↓ elegir · Intro abrir · Esc volver", "↑/↓ chọn · Enter mở · Esc quay lại"));
        entries.Add("Cli.Filter", new("Filter", "Filtra", "Filtrer", "Filtern", "Filtrar", "Lọc"));
        entries.Add("Cli.UseFolder", new("Use this folder", "Usa questa cartella", "Choisir ce dossier",
            "Diesen Ordner wählen", "Usar esta carpeta", "Dùng thư mục này"));
        entries.Add("Cli.TypePath", new("Type a path", "Scrivi un percorso", "Saisir un chemin",
            "Pfad eingeben", "Escribir una ruta", "Nhập đường dẫn"));
        entries.Add("Cli.FolderError", new("Cannot read this folder. Enter a path.", "Cartella non leggibile. Scrivi il percorso.",
            "Dossier illisible. Saisissez un chemin.", "Ordner nicht lesbar. Pfad eingeben.",
            "Carpeta inaccesible. Escribe una ruta.", "Không đọc được thư mục. Nhập đường dẫn."));
        entries.Add("Cli.Skip", new("Skip", "Salta", "Ignorer", "Überspringen", "Omitir", "Bỏ qua"));
        entries.Add("Cli.NoMatches", new("No matches. Backspace edits the filter.", "Nessun risultato. Cancella con Backspace.",
            "Aucun résultat. Corrigez avec Retour arrière.", "Keine Treffer. Mit Rücktaste ändern.",
            "Sin resultados. Borra con Retroceso.", "Không có kết quả. Nhấn Backspace để sửa."));
        entries.Add("Cli.Previous", new("Previous turn", "Turno precedente", "Tour précédent", "Vorheriger Beitrag",
            "Turno anterior", "Lượt trước"));
        entries.Add("Cli.Next", new("Next turn", "Turno successivo", "Tour suivant", "Nächster Beitrag",
            "Turno siguiente", "Lượt sau"));
        entries.Add("Cli.Details", new("Latest details", "Ultimi dettagli", "Derniers détails", "Letzte Details",
            "Últimos detalles", "Chi tiết gần nhất"));
    }
}
