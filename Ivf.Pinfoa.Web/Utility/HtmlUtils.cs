using System.Text.Encodings.Web;

namespace Ivf.Pinfoa.Web.Utility;

/// <summary>
/// Codifica di testi inseriti dagli utenti prima di inserirli in HTML
/// (pagine con MarkupString, template email).
/// </summary>
public static class HtmlUtils
{
    /// <summary>
    /// Codifica il testo per l'HTML e trasforma gli a capo in &lt;br/&gt;.
    /// Null diventa stringa vuota.
    /// </summary>
    public static string Codifica(string? testo)
    {
        if (string.IsNullOrEmpty(testo))
        {
            return string.Empty;
        }

        var codificato = HtmlEncoder.Default.Encode(testo);
        return codificato
            .Replace("&#xD;&#xA;", "<br/>")
            .Replace("&#xA;", "<br/>")
            .Replace("&#xD;", "<br/>");
    }
}
