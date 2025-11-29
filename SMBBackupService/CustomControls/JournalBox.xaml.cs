using System.Windows.Controls;
using System.Windows.Documents;
using SMBBackupService.ApplicationLayer.Logs.Entities;
using SMBBackupService.ApplicationLayer.Models.Logging;

namespace SMBBackupService.CustomControls;

/// <summary>
/// Логика взаимодействия для JournalBox.xaml
/// </summary>
public partial class JournalBox : UserControl
{
    private const int MAX_LOG_LINES_COUNT = 2000;

    private readonly Queue<Paragraph> _logParagraphs;

    private Logger _logger;

    public JournalBox()
    {
        _logParagraphs = new Queue<Paragraph>();

        InitializeComponent();
    }

    public void Initialize(Logger logger)
    {
        _logger = logger;

        _logger.MessageAdded += OnLoggerMessageAdded;
    }

    private void OnLoggerMessageAdded(LogUnit logUnit) => Dispatcher.Invoke(() => AddLine($"{logUnit.Timestamp.ToString("dd.MM.yyyy HH-mm-ss.fff")} " +
                                                                                          $"[{logUnit.LogLevel.ToString()}]: " +
                                                                                          $"{logUnit.Message}"));

    private void AddLine(string text)
    {
        Paragraph paragraph = new Paragraph(new Run(text));

        JournalRichTextBox.Document.Blocks.Add(paragraph);
        _logParagraphs.Enqueue(paragraph);

        while (_logParagraphs.Count > MAX_LOG_LINES_COUNT)
        {
            Paragraph oldParagraph = _logParagraphs.Dequeue();

            JournalRichTextBox.Document.Blocks.Remove(oldParagraph);
        }

        if (DoAutoScrollCheckBox.IsChecked == true)
            JournalRichTextBox.ScrollToEnd();
    }
}
