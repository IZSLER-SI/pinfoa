using Ivf.Pinfoa.Web.Utility;

namespace Ivf.Pinfoa.Test;

public class RoleUtilsTests
{
    [Theory]
    [InlineData("AMMINISTRATORE", 1)]
    [InlineData("OPERATORE_IZSLER", 2)]
    [InlineData("ENTE_VALIDATORE", 3)]
    [InlineData("REFERENTE", 4)]
    [InlineData("ENTE_FORMATORE", 5)]
    [InlineData("CONSULTATORE", 6)]
    public void GetCodiceRuolo_RestituisceIlCodiceDelRuolo(string role, int atteso)
    {
        Assert.Equal(atteso, RoleUtils.GetCodiceRuolo(role));
    }

    [Theory]
    [InlineData("ente_formatore", 5)]
    [InlineData("  ENTE_FORMATORE  ", 5)]
    public void GetCodiceRuolo_IgnoraMaiuscoleESpazi(string role, int atteso)
    {
        Assert.Equal(atteso, RoleUtils.GetCodiceRuolo(role));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("MINISTERO")]
    [InlineData("RUOLO_INESISTENTE")]
    public void GetCodiceRuolo_RestituisceNullSeRuoloSconosciuto(string? role)
    {
        Assert.Null(RoleUtils.GetCodiceRuolo(role));
    }

    [Fact]
    public void Costanti_HannoIValoriAttesi()
    {
        Assert.Equal("AVVISOUSER", GeneralUtils.DZ_CODE_AVVISO_UTENTE);
        Assert.Equal(10, GeneralUtils.DZ_CODE_AVVISO_UTENTE.Length);
        Assert.Equal("PinfoaAvvisoPending", GeneralUtils.COOKIE_AVVISO_PENDING);
        Assert.Equal("Avviso da PINFOA", GeneralUtils.LABEL_AVVISO_PINFOA);
    }
}
