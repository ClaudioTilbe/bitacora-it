using System.IO;
using System.Windows;
using System.Windows.Documents;

namespace Calendario.Helpers;

public static class RtfHelper
{
    public static string ConvertToPlainText(string filePath)
    {
        using FileStream stream = File.OpenRead(filePath);

        FlowDocument document = new();

        TextRange textRange = new(
            document.ContentStart,
            document.ContentEnd);

        textRange.Load(stream, DataFormats.Rtf);

        return textRange.Text;
    }
}