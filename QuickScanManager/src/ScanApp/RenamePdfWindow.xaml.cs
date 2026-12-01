using System.IO;
using System.Windows;

namespace ScanApp;

public partial class RenamePdfWindow : Window
{
    public RenamePdfWindow(string currentName)
    {
        InitializeComponent();
        FileNameTextBox.Text = Path.GetFileNameWithoutExtension(currentName);
        Loaded += (_, _) =>
        {
            FileNameTextBox.Focus();
            FileNameTextBox.SelectAll();
        };
    }

    public string NewName { get; private set; } = string.Empty;

    private void Rename_Click(object sender, RoutedEventArgs e)
    {
        var newName = FileNameTextBox.Text.Trim();
        if (newName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            newName = Path.GetFileNameWithoutExtension(newName);
        }

        if (string.IsNullOrWhiteSpace(newName) ||
            newName is "." or ".." ||
            newName.EndsWith('.') ||
            newName.EndsWith(' ') ||
            newName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            MessageBox.Show(
                this,
                "Nhß║¡p t├¬n file hß╗úp lß╗ç, kh├┤ng chß╗⌐a k├╜ tß╗▒ cß║Ñm.",
                "T├¬n file kh├┤ng hß╗úp lß╗ç",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            FileNameTextBox.Focus();
            FileNameTextBox.SelectAll();
            return;
        }

        NewName = newName;
        DialogResult = true;
    }
}
