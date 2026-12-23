// SPDX-License-Identifier: MIT

namespace HelpMe.Services;

/// <summary>Provides the command catalog’s localized previews.</summary>
internal static partial class UiTextCatalog
{
    /// <summary>Adds the purpose and practical details shown for catalog tasks.</summary>
    private static void AddHomeCommandHelpEntries(Dictionary<string, LocalizedText> entries)
    {
        entries.Add("Catalog.Ask.Detail", new(
            "Enter a question in your own words, such as how to list the largest files in a folder.",
            "Scrivi una domanda con parole tue, per esempio come elencare i file più grandi in una cartella.",
            "Posez votre question avec vos propres mots, par exemple comment lister les plus gros fichiers d’un dossier.",
            "Stelle deine Frage in eigenen Worten, etwa wie du die größten Dateien in einem Ordner findest.",
            "Escribe tu pregunta con tus propias palabras, por ejemplo cómo listar los archivos más grandes de una carpeta.",
            "Đặt câu hỏi bằng lời của bạn, chẳng hạn cách liệt kê các tệp lớn nhất trong một thư mục."));
        entries.Add("Catalog.Direct.Description", new(
            "Describe a task and review the command HelpMe proposes for it.",
            "Descrivi un’attività e controlla il comando che HelpMe propone.",
            "Décrivez une tâche et examinez la commande proposée par HelpMe.",
            "Beschreibe eine Aufgabe und prüfe den Befehl, den HelpMe vorschlägt.",
            "Describe una tarea y revisa el comando que propone HelpMe.",
            "Mô tả tác vụ và xem lại lệnh HelpMe đề xuất."));
        entries.Add("Catalog.Direct.Detail", new(
            "After local and AI review, you can cancel during the five-second countdown. High or critical risk blocks execution.",
            "I controlli locali e AI precedono un conto alla rovescia di cinque secondi che puoi annullare. Il rischio alto o critico blocca l’esecuzione.",
            "Les contrôles locaux et IA précèdent un compte à rebours annulable de cinq secondes. Un risque élevé ou critique bloque l’exécution.",
            "Auf lokale und KI-Prüfungen folgt ein abbrechbarer Fünf-Sekunden-Countdown. Hohes oder kritisches Risiko blockiert die Ausführung.",
            "Las revisiones local y de IA preceden a una cuenta atrás de cinco segundos que puedes cancelar. Un riesgo alto o crítico bloquea la ejecución.",
            "Kiểm tra cục bộ và bằng AI diễn ra trước khi đếm ngược năm giây. Bạn có thể hủy trong lúc đếm. Rủi ro cao hoặc nghiêm trọng sẽ chặn lệnh."));
        entries.Add("Catalog.Diagnose.Description", new(
            "Ask the AI to explain an error and suggest what to check next.",
            "Chiedi all’AI di spiegare un errore e suggerire cosa controllare.",
            "Demandez à l’IA d’expliquer une erreur et de suggérer quoi vérifier ensuite.",
            "Bitte die KI, einen Fehler zu erklären und nächste Prüfschritte vorzuschlagen.",
            "Pide a la IA que explique un error y sugiera qué revisar después.",
            "Nhờ AI giải thích lỗi và gợi ý bước kiểm tra tiếp theo."));
        entries.Add("Catalog.Diagnose.Detail", new(
            "Paste the error message or describe what happened, including which command failed.",
            "Incolla il messaggio d’errore o descrivi cos’è successo, indicando quale comando è fallito.",
            "Collez le message d’erreur ou décrivez ce qui s’est passé en indiquant la commande qui a échoué.",
            "Füge die Fehlermeldung ein oder beschreibe, was passiert ist und welcher Befehl fehlgeschlagen ist.",
            "Pega el mensaje de error o describe qué pasó e indica qué comando falló.",
            "Dán thông báo lỗi hoặc mô tả sự cố và cho biết lệnh nào bị lỗi."));
        entries.Add("Catalog.DiagnoseFile.Detail", new(
            "Choose a text log file to use as the source for the diagnosis.",
            "Scegli il file di log da usare come base per la diagnosi.",
            "Sélectionnez le journal texte à utiliser pour le diagnostic.",
            "Wähle eine Textprotokolldatei als Grundlage für die Diagnose.",
            "Elige el archivo de registro de texto que se usará para el diagnóstico.",
            "Chọn tệp nhật ký văn bản để dùng cho việc chẩn đoán."));
        entries.Add("Catalog.Script.Detail", new(
            "You can also supply a source file and choose where to save the resulting script.",
            "Puoi anche indicare un file di partenza e scegliere dove salvare lo script.",
            "Vous pouvez aussi fournir un fichier source et choisir où enregistrer le script.",
            "Du kannst auch eine Quelldatei angeben und den Speicherort des Skripts wählen.",
            "También puedes indicar un archivo de origen y elegir dónde guardar el script.",
            "Bạn cũng có thể chọn tệp nguồn và nơi lưu tập lệnh."));
        entries.Add("Catalog.Plan.Description", new(
            "Turn a goal into a saved plan with commands and checks.",
            "Trasforma un obiettivo in un piano salvato con comandi e verifiche.",
            "Transformez un objectif en plan enregistré avec des commandes et des vérifications.",
            "Erstelle aus einem Ziel einen gespeicherten Plan mit Befehlen und Prüfungen.",
            "Convierte un objetivo en un plan guardado con comandos y comprobaciones.",
            "Chuyển mục tiêu thành kế hoạch lưu được, gồm các lệnh và bước kiểm tra."));
        entries.Add("Catalog.Plan.Detail", new(
            "Describe the goal, then review the proposed steps before starting the plan.",
            "Descrivi l’obiettivo e controlla i passaggi proposti prima di avviare il piano.",
            "Décrivez l’objectif, puis examinez les étapes proposées avant de lancer le plan.",
            "Beschreibe das Ziel und prüfe die vorgeschlagenen Schritte, bevor du startest.",
            "Describe el objetivo y revisa los pasos propuestos antes de iniciar el plan.",
            "Mô tả mục tiêu rồi xem lại các bước đề xuất trước khi bắt đầu kế hoạch."));
        entries.Add("Catalog.Resume.Description", new(
            "Continue a saved plan from its original working folder.",
            "Riprendi un piano salvato dalla cartella di lavoro originale.",
            "Reprenez un plan enregistré depuis son dossier de travail d’origine.",
            "Setze einen gespeicherten Plan aus seinem ursprünglichen Arbeitsordner fort.",
            "Retoma un plan guardado desde su carpeta de trabajo original.",
            "Tiếp tục kế hoạch đã lưu từ thư mục làm việc ban đầu."));
        entries.Add("Catalog.Resume.Detail", new(
            "Enter the plan ID. HelpMe verifies previously completed or interrupted steps as it resumes.",
            "Inserisci l’ID del piano. Alla ripresa HelpMe verifica i passaggi già completati o interrotti.",
            "Indiquez l’identifiant du plan. À la reprise, HelpMe vérifie les étapes déjà terminées ou interrompues.",
            "Gib die Plan-ID ein. Beim Fortsetzen prüft HelpMe abgeschlossene oder unterbrochene Schritte.",
            "Introduce el ID del plan. Al retomarlo, HelpMe comprueba los pasos completados o interrumpidos.",
            "Nhập mã kế hoạch. Khi tiếp tục, HelpMe kiểm tra các bước đã hoàn tất hoặc bị gián đoạn."));
        entries.Add("Catalog.Copy.Description", new(
            "See which files would be copied and where each copy would go.",
            "Controlla quali file verrebbero copiati e dove finirebbe ogni copia.",
            "Voyez quels fichiers seraient copiés et où chaque copie serait placée.",
            "Sieh dir an, welche Dateien kopiert würden und wohin die Kopien kämen.",
            "Comprueba qué archivos se copiarían y dónde quedaría cada copia.",
            "Xem tệp nào sẽ được sao chép và từng bản sao sẽ nằm ở đâu."));
        entries.Add("Catalog.Move.Description", new(
            "See where files would end up before approving the move.",
            "Controlla dove finirebbero i file prima di autorizzare lo spostamento.",
            "Vérifiez où les fichiers arriveraient avant d’approuver leur déplacement.",
            "Prüfe, wohin die Dateien verschoben würden, bevor du zustimmst.",
            "Comprueba dónde quedarían los archivos antes de aprobar el traslado.",
            "Xem tệp sẽ đến đâu trước khi duyệt việc di chuyển."));
        entries.Add("Catalog.Transfer.Detail", new(
            "Choose the source and destination. You can add a pattern to limit which files are included.",
            "Scegli origine e destinazione. Puoi aggiungere un filtro per limitare i file inclusi.",
            "Choisissez la source et la destination. Vous pouvez filtrer les fichiers à inclure par motif.",
            "Wähle Quelle und Ziel. Mit einem Suchmuster kannst du die Dateiauswahl eingrenzen.",
            "Elige el origen y el destino. Puedes añadir un patrón para limitar los archivos incluidos.",
            "Chọn nguồn và đích. Bạn có thể dùng mẫu để giới hạn các tệp được đưa vào."));
        entries.Add("Catalog.Rename.Description", new(
            "Preview the new names with a prefix added to each selected file.",
            "Vedi in anteprima i nuovi nomi con un prefisso davanti a ogni file selezionato.",
            "Prévisualisez les nouveaux noms avec un préfixe ajouté à chaque fichier sélectionné.",
            "Sieh dir die neuen Namen mit einem Präfix für jede ausgewählte Datei an.",
            "Previsualiza los nombres con un prefijo añadido a cada archivo seleccionado.",
            "Xem trước tên mới khi thêm tiền tố vào từng tệp được chọn."));
        entries.Add("Catalog.Rename.Detail", new(
            "Choose the source and prefix. You can use a pattern to select only some files.",
            "Scegli l’origine e il prefisso. Puoi usare un filtro per selezionare solo alcuni file.",
            "Choisissez la source et le préfixe. Un motif permet de ne sélectionner que certains fichiers.",
            "Wähle Quelle und Präfix. Mit einem Suchmuster kannst du einzelne Dateien auswählen.",
            "Elige el origen y el prefijo. Puedes usar un patrón para seleccionar solo algunos archivos.",
            "Chọn nguồn và tiền tố. Bạn có thể dùng mẫu để chỉ chọn một số tệp."));
        entries.Add("Catalog.Delete.Detail", new(
            "Choose a file or folder. When choosing a folder, you can add a pattern to narrow the list.",
            "Scegli un file o una cartella. Per una cartella puoi aggiungere un filtro per restringere l’elenco.",
            "Choisissez un fichier ou un dossier. Pour un dossier, un motif permet de limiter la liste.",
            "Wähle eine Datei oder einen Ordner. Bei einem Ordner kannst du die Liste per Suchmuster eingrenzen.",
            "Elige un archivo o una carpeta. Para una carpeta, puedes añadir un patrón para limitar la lista.",
            "Chọn một tệp hoặc thư mục. Với thư mục, bạn có thể dùng mẫu để thu hẹp danh sách."));
        entries.Add("Catalog.Memories.Detail", new(
            "Use this view to correct a preference or remove outdated information before your next chat.",
            "Usa questa vista per correggere una preferenza o eliminare un’informazione superata prima della prossima chat.",
            "Utilisez cette vue pour corriger une préférence ou supprimer une information périmée avant la prochaine discussion.",
            "Korrigiere hier eine Vorliebe oder entferne veraltete Informationen vor deinem nächsten Chat.",
            "Usa esta vista para corregir una preferencia o quitar información obsoleta antes de tu próximo chat.",
            "Dùng màn hình này để sửa một tùy chọn hoặc xóa thông tin đã lỗi thời trước cuộc trò chuyện tiếp theo."));
        entries.Add("Catalog.Remember.Detail", new(
            "Enter a specific note, for example that you prefer PowerShell examples.",
            "Scrivi una nota precisa, per esempio che preferisci gli esempi in PowerShell.",
            "Saisissez une note précise, par exemple que vous préférez les exemples en PowerShell.",
            "Gib eine konkrete Notiz ein, etwa dass du PowerShell-Beispiele bevorzugst.",
            "Escribe una nota concreta, por ejemplo que prefieres los ejemplos en PowerShell.",
            "Nhập một ghi nhớ cụ thể, chẳng hạn bạn thích ví dụ dùng PowerShell."));
        entries.Add("Catalog.Forget.Description", new(
            "Find a saved memory and choose whether to delete it.",
            "Trova un ricordo salvato e scegli se eliminarlo.",
            "Retrouvez un souvenir enregistré et choisissez de le supprimer ou de le garder.",
            "Suche eine gespeicherte Erinnerung und entscheide, ob du sie löschen möchtest.",
            "Busca un recuerdo guardado y decide si quieres borrarlo.",
            "Tìm một ghi nhớ đã lưu rồi chọn có xóa hay không."));
        entries.Add("Catalog.Forget.Detail", new(
            "Enter a memory ID or describe what you want to forget. Description search uses AI.",
            "Inserisci l’ID del ricordo o descrivi cosa vuoi dimenticare. La ricerca per descrizione usa l’AI.",
            "Saisissez l’identifiant du souvenir ou décrivez ce que vous voulez oublier. La recherche par description utilise l’IA.",
            "Gib eine Erinnerungs-ID ein oder beschreibe, was du vergessen möchtest. Die Suche per Beschreibung nutzt KI.",
            "Introduce el ID del recuerdo o describe qué quieres olvidar. La búsqueda por descripción usa IA.",
            "Nhập mã ghi nhớ hoặc mô tả điều muốn quên. Tìm kiếm theo mô tả dùng AI."));
        entries.Add("Catalog.Skills.Description", new(
            "Manage tools for tasks such as working with files, the web, or reminders.",
            "Gestisci gli strumenti per attività come lavorare con file, web o promemoria.",
            "Gérez les outils pour les fichiers, le Web ou les rappels.",
            "Verwalte Werkzeuge etwa für Dateien, das Web oder Erinnerungen.",
            "Gestiona herramientas para tareas con archivos, la web o recordatorios.",
            "Quản lý công cụ cho các tác vụ với tệp, web hoặc lời nhắc."));
        entries.Add("Catalog.Skills.Detail", new(
            "Choose which skills to enable or import. Running a skill action requires your approval.",
            "Scegli quali skill attivare o importare. Per eseguire un’azione serve la tua conferma.",
            "Choisissez les compétences à activer ou à importer. Leur exécution nécessite votre accord.",
            "Wähle, welche Skills du aktivieren oder importieren willst. Ihre Aktionen brauchen deine Zustimmung.",
            "Elige qué skills activar o importar. Ejecutar una acción requiere tu aprobación.",
            "Chọn kỹ năng cần bật hoặc nhập. Chạy thao tác của kỹ năng cần bạn phê duyệt."));
        entries.Add("Catalog.Learning.Description", new(
            "Choose whether to collect messages from future chats for memory suggestions.",
            "Scegli se raccogliere i messaggi delle prossime chat per suggerire ricordi.",
            "Choisissez si vous voulez recueillir les messages des prochaines discussions pour proposer des souvenirs.",
            "Entscheide, ob Nachrichten aus künftigen Chats für Erinnerungsvorschläge gesammelt werden sollen.",
            "Elige si quieres recopilar mensajes de chats futuros para sugerir recuerdos.",
            "Chọn có thu thập tin nhắn từ các cuộc trò chuyện sau để đề xuất ghi nhớ hay không."));
        entries.Add("Catalog.Learning.Detail", new(
            "You can read or delete messages that have already been collected.",
            "Puoi consultare o cancellare i messaggi già raccolti.",
            "Vous pouvez consulter ou supprimer les messages déjà recueillis.",
            "Du kannst bereits gesammelte Nachrichten lesen oder löschen.",
            "Puedes consultar o borrar los mensajes que ya se han recopilado.",
            "Bạn có thể xem hoặc xóa các tin nhắn đã thu thập."));
        entries.Add("Catalog.Proposals.Description", new(
            "Review new memories and proposed changes to those you already saved.",
            "Rivedi i nuovi ricordi e le modifiche suggerite per quelli già salvati.",
            "Examinez les nouveaux souvenirs et les changements proposés pour ceux déjà enregistrés.",
            "Prüfe neue Erinnerungen und Änderungsvorschläge für bereits gespeicherte Einträge.",
            "Revisa recuerdos nuevos y cambios propuestos para los que ya guardaste.",
            "Xem lại các ghi nhớ mới và đề xuất thay đổi cho ghi nhớ đã lưu."));
        entries.Add("Catalog.Proposals.Detail", new(
            "Edit the wording, then approve the proposals you want to keep or reject them.",
            "Modifica il testo, poi approva le proposte che vuoi tenere o scartale.",
            "Corrigez le texte, puis acceptez les propositions à garder ou rejetez-les.",
            "Passe den Text an und nimm die Vorschläge an, die du behalten willst, oder verwirf sie.",
            "Edita el texto y luego aprueba las propuestas que quieras conservar o recházalas.",
            "Chỉnh sửa nội dung rồi duyệt đề xuất muốn giữ hoặc từ chối."));
        entries.Add("Catalog.Dream.Description", new(
            "Ask the AI to suggest memories from messages already collected.",
            "Chiedi all’AI di suggerire ricordi dai messaggi già raccolti.",
            "Demandez à l’IA de proposer des souvenirs à partir des messages déjà recueillis.",
            "Lass die KI aus bereits gesammelten Nachrichten Erinnerungen vorschlagen.",
            "Pide a la IA que sugiera recuerdos a partir de los mensajes recopilados.",
            "Nhờ AI đề xuất ghi nhớ từ các tin nhắn đã thu thập."));
        entries.Add("Catalog.Dream.Detail", new(
            "Suggestions can include preferences about how you want answers. You decide which to save.",
            "I suggerimenti possono includere come preferisci ricevere le risposte. Decidi tu quali salvare.",
            "Les suggestions peuvent concerner vos préférences de réponse. Vous choisissez lesquelles enregistrer.",
            "Die Vorschläge können deinen bevorzugten Antwortstil enthalten. Du entscheidest, was gespeichert wird.",
            "Las sugerencias pueden incluir cómo prefieres recibir las respuestas. Tú decides cuáles guardar.",
            "Đề xuất có thể gồm cách bạn muốn nhận câu trả lời. Bạn chọn nội dung cần lưu."));
        entries.Add("Catalog.Heartbeat.Description", new(
            "Find duplicate memories and see which ones could be merged.",
            "Trova i ricordi duplicati e vedi quali si potrebbero unire.",
            "Repérez les souvenirs en double et voyez lesquels pourraient être regroupés.",
            "Finde doppelte Erinnerungen und sieh, welche sich zusammenführen lassen.",
            "Encuentra recuerdos duplicados y mira cuáles podrían combinarse.",
            "Tìm ghi nhớ trùng lặp và xem những mục nào có thể gộp."));
        entries.Add("Catalog.Heartbeat.Detail", new(
            "You can request an AI review. Every change to a saved memory needs your approval.",
            "Puoi chiedere una revisione all’AI. Ogni modifica a un ricordo salvato richiede la tua conferma.",
            "Vous pouvez demander un examen par l’IA. Toute modification d’un souvenir enregistré nécessite votre accord.",
            "Du kannst eine KI-Prüfung anfordern. Jede Änderung an einer gespeicherten Erinnerung braucht deine Zustimmung.",
            "Puedes pedir una revisión con IA. Cada cambio a un recuerdo guardado requiere tu aprobación.",
            "Bạn có thể yêu cầu AI xem xét. Mọi thay đổi với ghi nhớ đã lưu cần bạn duyệt."));
        entries.Add("Catalog.AI.Description", new(
            "Open the AI settings to choose a provider and model.",
            "Apri le impostazioni AI per scegliere provider e modello.",
            "Ouvrez les réglages de l’IA pour choisir un fournisseur et un modèle.",
            "Öffne die KI-Einstellungen, um Anbieter und Modell zu wählen.",
            "Abre los ajustes de IA para elegir un proveedor y un modelo.",
            "Mở cài đặt AI để chọn nhà cung cấp và mô hình."));
        entries.Add("Catalog.AI.Detail", new(
            "Set up the credentials required by your provider here before making an AI request.",
            "Configura qui le credenziali richieste dal provider prima di inviare una richiesta all’AI.",
            "Configurez ici les identifiants requis par votre fournisseur avant d’envoyer une requête à l’IA.",
            "Richte hier die Zugangsdaten für deinen Anbieter ein, bevor du eine KI-Anfrage sendest.",
            "Configura aquí las credenciales de tu proveedor antes de enviar una petición a la IA.",
            "Thiết lập thông tin xác thực của nhà cung cấp tại đây trước khi gửi yêu cầu cho AI."));
        entries.Add("Catalog.Theme.Detail", new(
            "Use the preview to see how text and highlights read before applying a theme.",
            "Usa l’anteprima per vedere come si leggono testo ed evidenziazioni prima di applicare il tema.",
            "Vérifiez la lisibilité du texte et des éléments mis en évidence dans l’aperçu avant d’appliquer le thème.",
            "Prüfe in der Vorschau, wie gut Text und Hervorhebungen lesbar sind, bevor du das Design anwendest.",
            "Usa la vista previa para comprobar si el texto y los elementos destacados se leen bien antes de aplicar el tema.",
            "Dùng bản xem trước để kiểm tra độ dễ đọc của chữ và phần nổi bật trước khi áp dụng chủ đề."));
        entries.Add("Catalog.Status.Detail", new(
            "See which model is selected and where HelpMe stores its database and logs.",
            "Vedi quale modello è selezionato e dove HelpMe salva il database e i log.",
            "Voyez quel modèle est sélectionné et où HelpMe enregistre sa base de données et ses journaux.",
            "Sieh, welches Modell gewählt ist und wo HelpMe seine Datenbank und Protokolle speichert.",
            "Consulta qué modelo está seleccionado y dónde guarda HelpMe la base de datos y los registros.",
            "Xem mô hình đang chọn và nơi HelpMe lưu cơ sở dữ liệu và nhật ký."));
        entries.Add("Catalog.Costs.Detail", new(
            "Use the monthly summary to see how usage translates into estimated spending.",
            "Consulta il riepilogo mensile per vedere a quale spesa stimata corrisponde l’utilizzo.",
            "Consultez le récapitulatif mensuel pour voir à quelle dépense estimée correspond votre utilisation.",
            "Sieh in der Monatsübersicht, welche geschätzten Kosten sich aus deiner Nutzung ergeben.",
            "Consulta el resumen mensual para ver qué gasto estimado corresponde a tu uso.",
            "Xem báo cáo tháng để biết mức sử dụng tương ứng với chi phí ước tính bao nhiêu."));
        entries.Add("Catalog.Logs.Description", new(
            "Create a redacted support ZIP on your desktop.",
            "Crea sul desktop uno ZIP per l’assistenza con i dati sensibili oscurati.",
            "Créez sur le bureau un ZIP pour l’assistance avec les données sensibles masquées.",
            "Erstelle auf deinem Desktop ein Support-ZIP mit unkenntlich gemachten sensiblen Daten.",
            "Crea en el escritorio un ZIP para soporte con los datos sensibles ocultos.",
            "Tạo tệp ZIP hỗ trợ trên màn hình nền với dữ liệu nhạy cảm được che."));
        entries.Add("Catalog.Logs.Detail", new(
            "Review the ZIP before attaching it to a support email. HelpMe leaves sending it to you.",
            "Controlla lo ZIP prima di allegarlo a un’email per l’assistenza. L’invio spetta a te.",
            "Vérifiez le ZIP avant de le joindre à un e-mail pour l’assistance. C’est vous qui l’envoyez.",
            "Prüfe das ZIP, bevor du es an eine Support-E-Mail anhängst. Den Versand übernimmst du selbst.",
            "Revisa el ZIP antes de adjuntarlo a un correo para soporte. Tú decides cuándo enviarlo.",
            "Kiểm tra tệp ZIP trước khi đính kèm vào email hỗ trợ. Bạn sẽ tự gửi tệp."));
        entries.Add("Catalog.Where.Description", new(
            "Show the executable and folder used by this copy of HelpMe.",
            "Mostra l’eseguibile e la cartella usati da questa copia di HelpMe.",
            "Affichez l’exécutable et le dossier utilisés par cette copie de HelpMe.",
            "Zeige die Programmdatei und den Ordner dieser HelpMe-Kopie an.",
            "Muestra el ejecutable y la carpeta que usa esta copia de HelpMe.",
            "Xem tệp thực thi và thư mục mà bản HelpMe này đang dùng."));
        entries.Add("Catalog.Where.Detail", new(
            "You can open that folder or show the shell command to change to it.",
            "Puoi aprire la cartella o vedere il comando per raggiungerla dalla shell.",
            "Vous pouvez ouvrir ce dossier ou afficher la commande qui permet d’y accéder dans le terminal.",
            "Du kannst den Ordner öffnen oder den Shellbefehl für den Wechsel dorthin anzeigen.",
            "Puedes abrir la carpeta o ver el comando para acceder a ella desde la terminal.",
            "Bạn có thể mở thư mục hoặc xem lệnh để chuyển đến đó trong shell."));
        entries.Add("Catalog.Path.Detail", new(
            "Choose an action from the menu. HelpMe previews the exact change before asking you to apply it.",
            "Scegli un’azione dal menu. HelpMe mostra la modifica esatta prima di chiederti di applicarla.",
            "Choisissez une action dans le menu. HelpMe affiche la modification exacte avant de vous demander de l’appliquer.",
            "Wähle eine Aktion im Menü. HelpMe zeigt die genaue Änderung an, bevor du sie bestätigst.",
            "Elige una acción en el menú. HelpMe muestra el cambio exacto antes de pedirte que lo apliques.",
            "Chọn thao tác trong menu. HelpMe hiển thị thay đổi cụ thể trước khi hỏi bạn có muốn áp dụng không."));
        entries.Add("Catalog.PathStatus.Description", new(
            "Show which folder HelpMe checks and where the system stores your user PATH.",
            "Vedi quale cartella controlla HelpMe e dove il sistema salva il PATH utente.",
            "Voyez quel dossier HelpMe vérifie et où le système enregistre votre PATH utilisateur.",
            "Sieh, welchen Ordner HelpMe prüft und wo das System deinen Benutzer-PATH speichert.",
            "Consulta qué carpeta comprueba HelpMe y dónde guarda el sistema tu PATH de usuario.",
            "Xem HelpMe kiểm tra thư mục nào và hệ thống lưu PATH người dùng ở đâu."));
        entries.Add("Catalog.PathStatus.Detail", new(
            "Use this read-only check before adding or removing the hm entry.",
            "Usa questo controllo in sola lettura prima di aggiungere o rimuovere la voce di hm.",
            "Utilisez cette vérification en lecture seule avant d’ajouter ou de retirer l’entrée hm.",
            "Prüfe den Eintrag damit, bevor du hm zum PATH hinzufügst oder entfernst.",
            "Usa esta consulta de solo lectura antes de añadir o quitar la entrada de hm.",
            "Dùng chức năng chỉ đọc này trước khi thêm hoặc xóa mục hm."));
        entries.Add("Catalog.PathInstall.Detail", new(
            "Review the folder before confirming. The entry lets you type hm from other folders in new terminal sessions.",
            "Controlla la cartella prima di confermare. Nelle nuove sessioni del terminale potrai digitare hm anche da altre cartelle.",
            "Vérifiez le dossier avant de confirmer. L’entrée permet de lancer hm depuis d’autres dossiers dans les nouvelles sessions.",
            "Prüfe den Ordner vor der Bestätigung. Der Eintrag lässt dich hm in neuen Terminalsitzungen auch aus anderen Ordnern starten.",
            "Revisa la carpeta antes de confirmar. La entrada permite ejecutar hm desde otras carpetas en nuevas sesiones de terminal.",
            "Kiểm tra thư mục trước khi xác nhận. Mục PATH cho phép chạy hm từ thư mục khác trong các phiên terminal mới."));
        entries.Add("Catalog.PathRemove.Detail", new(
            "Confirm the PATH change. You can still run this copy of HelpMe by opening its executable directly.",
            "Conferma la modifica al PATH. Puoi ancora avviare questa copia di HelpMe aprendo direttamente l’eseguibile.",
            "Confirmez la modification du PATH. Vous pouvez toujours lancer cette copie de HelpMe en ouvrant son exécutable.",
            "Bestätige die PATH-Änderung. Du kannst diese HelpMe-Kopie weiterhin direkt über ihre Programmdatei starten.",
            "Confirma el cambio en PATH. Puedes seguir ejecutando esta copia de HelpMe al abrir su ejecutable directamente.",
            "Xác nhận thay đổi PATH. Bạn vẫn có thể chạy bản HelpMe này bằng cách mở trực tiếp tệp thực thi."));
        entries.Add("Catalog.FontPreview.Detail", new(
            "See the installation command for your system before deciding to install the font.",
            "Guarda il comando di installazione per il tuo sistema prima di decidere se installare il font.",
            "Voyez la commande d’installation pour votre système avant de décider d’installer la police.",
            "Sieh dir den Installationsbefehl für dein System an, bevor du über die Installation entscheidest.",
            "Consulta el comando de instalación para tu sistema antes de decidir si instalas la fuente.",
            "Xem lệnh cài đặt cho hệ thống của bạn trước khi quyết định có cài phông chữ hay không."));
        entries.Add("Catalog.Version.Detail", new(
            "Use --about for build and runtime details.",
            "Usa --about per i dettagli della build e del runtime.",
            "Utilisez --about pour les détails de compilation et d’exécution.",
            "Mit --about erhältst du Build- und Laufzeitangaben.",
            "Usa --about para los detalles de compilación y del entorno de ejecución.",
            "Dùng --about để xem chi tiết bản dựng và môi trường chạy."));
        entries.Add("Catalog.Licenses.Detail", new(
            "Look here to find the license and attribution for a library used by HelpMe.",
            "Consulta questa sezione per trovare la licenza e i crediti di una libreria usata da HelpMe.",
            "Consultez cette section pour trouver la licence et les crédits d’une bibliothèque utilisée par HelpMe.",
            "Hier findest du die Lizenz und die Urheberangaben zu einer von HelpMe verwendeten Bibliothek.",
            "Consulta esta sección para encontrar la licencia y los créditos de una biblioteca que usa HelpMe.",
            "Xem mục này để tìm giấy phép và thông tin ghi công của thư viện mà HelpMe dùng."));
        entries.Add("Catalog.About.Detail", new(
            "Find the project’s links and information about the installed build.",
            "Trova i link del progetto e le informazioni sulla build installata.",
            "Retrouvez les liens du projet et les informations sur la version installée.",
            "Hier findest du die Projektlinks und Informationen zum installierten Build.",
            "Encuentra los enlaces del proyecto y los datos de la versión instalada.",
            "Tìm liên kết của dự án và thông tin về bản dựng đã cài đặt."));
        entries.Add("Catalog.Help.Description", new(
            "Browse CLI commands by category and see examples of their syntax.",
            "Consulta i comandi CLI per categoria e guarda gli esempi di sintassi.",
            "Parcourez les commandes CLI par catégorie et consultez des exemples de syntaxe.",
            "Durchsuche die CLI-Befehle nach Kategorien und sieh dir Syntaxbeispiele an.",
            "Explora los comandos CLI por categoría y consulta ejemplos de sintaxis.",
            "Duyệt lệnh CLI theo danh mục và xem ví dụ về cú pháp."));
        entries.Add("Catalog.Help.Detail", new(
            "For shortcuts available while you’re chatting, type /help in the chat.",
            "Per vedere le scorciatoie disponibili durante una conversazione, digita /help nella chat.",
            "Pour afficher les raccourcis disponibles en cours de discussion, saisissez /help dans la discussion.",
            "Für die verfügbaren Chat-Kurzbefehle gib im Chat /help ein.",
            "Para ver los atajos disponibles durante una conversación, escribe /help en el chat.",
            "Để xem lệnh tắt khi đang trò chuyện, nhập /help trong cuộc trò chuyện."));
        entries.Add("Catalog.Reset.Description", new(
            "Run first-time setup again the next time you open HelpMe.",
            "Ripeti la configurazione iniziale al prossimo avvio di HelpMe.",
            "Relancez la configuration initiale à la prochaine ouverture de HelpMe.",
            "Starte die Ersteinrichtung beim nächsten Öffnen von HelpMe erneut.",
            "Repite la configuración inicial la próxima vez que abras HelpMe.",
            "Chạy lại thiết lập ban đầu vào lần mở HelpMe tiếp theo."));
        entries.Add("Catalog.Reset.Detail", new(
            "Your memories and chat history are kept. Direct execution is turned off.",
            "I ricordi e la cronologia delle chat vengono conservati. L’esecuzione diretta viene disattivata.",
            "Vos souvenirs et l’historique des discussions sont conservés. L’exécution directe est désactivée.",
            "Deine Erinnerungen und dein Chatverlauf bleiben erhalten. Die direkte Ausführung wird ausgeschaltet.",
            "Se conservan los recuerdos y el historial de chat. Se desactiva la ejecución directa.",
            "Ghi nhớ và lịch sử trò chuyện được giữ lại. Chế độ thực thi trực tiếp được tắt."));
        entries.Add("Catalog.ResetAll.Description", new(
            "Recreate the local database and run first-time setup on the next launch.",
            "Ricrea il database locale e ripeti la configurazione iniziale al prossimo avvio.",
            "Recréez la base de données locale et relancez la configuration initiale au prochain démarrage.",
            "Erstelle die lokale Datenbank neu und starte beim nächsten Öffnen die Ersteinrichtung.",
            "Vuelve a crear la base de datos local y ejecuta la configuración inicial en el próximo inicio.",
            "Tạo lại cơ sở dữ liệu cục bộ và chạy thiết lập ban đầu vào lần mở tiếp theo."));
        entries.Add("Catalog.ResetAll.Detail", new(
            "If you confirm, HelpMe erases the local settings, memories, and chat history in the database.",
            "Se confermi, HelpMe cancella impostazioni, ricordi e cronologia delle chat dal database locale.",
            "Si vous confirmez, HelpMe efface les réglages, les souvenirs et l’historique des discussions de la base locale.",
            "Wenn du bestätigst, löscht HelpMe Einstellungen, Erinnerungen und Chatverlauf aus der lokalen Datenbank.",
            "Si confirmas, HelpMe borra los ajustes, los recuerdos y el historial de chat de la base de datos local.",
            "Nếu bạn xác nhận, HelpMe sẽ xóa cài đặt, ghi nhớ và lịch sử trò chuyện khỏi cơ sở dữ liệu cục bộ."));
        entries.Add("Catalog.Lenna.Description", new(
            "Display the Lenna calibration image to see how your terminal renders it.",
            "Visualizza l’immagine di calibrazione Lenna per vedere come la riproduce il tuo terminale.",
            "Affichez l’image d’étalonnage Lenna pour voir comment votre terminal la rend.",
            "Zeige das Kalibrierungsbild Lenna an, um zu sehen, wie dein Terminal es darstellt.",
            "Muestra la imagen de calibración Lenna para ver cómo se reproduce en tu terminal.",
            "Hiển thị ảnh hiệu chuẩn Lenna để xem terminal của bạn tái hiện ảnh như thế nào."));
        entries.Add("Catalog.Lenna.Detail", new(
            "HelpMe downloads the image the first time you use this command.",
            "La prima volta che usi questo comando, HelpMe scarica l’immagine.",
            "HelpMe télécharge l’image à la première utilisation de cette commande.",
            "HelpMe lädt das Bild bei der ersten Verwendung dieses Befehls herunter.",
            "HelpMe descarga la imagen la primera vez que usas este comando.",
            "HelpMe tải ảnh xuống trong lần đầu bạn dùng lệnh này."));
    }
}
