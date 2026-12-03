using Ivf.Pinfoa.Web.Utility;
using Ivf.Pinfoa.Web.ViewModels;
using Xunit;

namespace Ivf.Pinfoa.Test;

public class HtmlUtilsTests
{
    [Fact]
    public void Codifica_NeutralizzaIlMarkup()
    {
        var risultato = HtmlUtils.Codifica("<img src=x onerror=alert(1)>");
        Assert.DoesNotContain("<img", risultato);
        Assert.Contains("&lt;img", risultato);
    }

    [Fact]
    public void Codifica_TrasformaGliACapoInBr()
    {
        Assert.Equal("riga1<br/>riga2<br/>riga3", HtmlUtils.Codifica("riga1\r\nriga2\nriga3"));
    }

    [Fact]
    public void Codifica_NullDiventaVuoto()
    {
        Assert.Equal(string.Empty, HtmlUtils.Codifica(null));
    }

    [Fact]
    public void SostituisciSegnaposto_CodificaIValoriDegliUtenti()
    {
        var body = BaseViewModel.SostituisciSegnaposto("Evento {TITOLO}: {NOTE}", new Dictionary<string, object?>
        {
            ["TITOLO"] = "<a href=\"http://phishing\">clicca</a>",
            ["NOTE"] = null
        });
        Assert.DoesNotContain("<a href", body);
        Assert.StartsWith("Evento &lt;a href", body);
    }

    [Fact]
    public void SostituisciSegnaposto_LasciaIntattaLaTabellaCostruitaDalCodice()
    {
        var body = BaseViewModel.SostituisciSegnaposto("{TABELLA}", new Dictionary<string, object?>
        {
            ["TABELLA"] = "<table><tr><td>x</td></tr></table>"
        });
        Assert.Equal("<table><tr><td>x</td></tr></table>", body);
    }
}
