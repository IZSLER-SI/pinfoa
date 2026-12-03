using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Ivf.Pinfoa.Test;

public class DtoAvvisoUtenteTests
{
    private static PinfoaDbContext CreaDb(params DzClassification[] righe)
    {
        var options = new DbContextOptionsBuilder<PinfoaDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        var db = new PinfoaDbContext(options);
        db.DzClassification.AddRange(righe);
        db.SaveChanges();
        return db;
    }

    private static DzClassification Riga(
        int? vlr0,
        string? titolo,
        string? testo,
        int ordine,
        bool attivo = true,
        string codice = "AVVISOUSER") => new()
    {
        Codice = codice,
        Val0 = vlr0,
        Val2 = titolo,
        Val3 = testo,
        Ordine = ordine,
        Attivo = attivo,
        DtInsertimento = DateTime.Now
    };

    [Fact]
    public void GetAvvisi_IncludeAvvisiDelRuoloEAvvisiGenerici()
    {
        using var db = CreaDb(
            Riga(null, "Generico", "Testo generico", 1),
            Riga(5, "Enti Formatori", "Testo enti formatori", 2));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Equal(2, avvisi.Count);
        Assert.Equal("Generico", avvisi[0].Titolo);
        Assert.Equal("Enti Formatori", avvisi[1].Titolo);
    }

    [Fact]
    public void GetAvvisi_EscludeAvvisiDiAltriRuoli()
    {
        using var db = CreaDb(
            Riga(3, "Ente Validatore", "Non deve comparire", 1),
            Riga(5, "Ente Formatore", "Deve comparire", 2));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Single(avvisi);
        Assert.Equal("Deve comparire", avvisi[0].Testo);
    }

    [Fact]
    public void GetAvvisi_EscludeRigheDisattivate()
    {
        using var db = CreaDb(
            Riga(null, "Spento", "Non deve comparire", 1, attivo: false),
            Riga(null, "Acceso", "Deve comparire", 2));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Single(avvisi);
        Assert.Equal("Deve comparire", avvisi[0].Testo);
    }

    [Fact]
    public void GetAvvisi_EscludeAltriCodici()
    {
        using var db = CreaDb(
            Riga(null, "Blocco", "Non deve comparire", 1, codice: "BLOCKINVIO"),
            Riga(null, "Avviso", "Deve comparire", 2));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Single(avvisi);
        Assert.Equal("Deve comparire", avvisi[0].Testo);
    }

    [Fact]
    public void GetAvvisi_OrdinaPerOrdine()
    {
        using var db = CreaDb(
            Riga(null, "Terzo", "C", 30),
            Riga(null, "Primo", "A", 10),
            Riga(null, "Secondo", "B", 20));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Equal(new[] { "A", "B", "C" }, avvisi.Select(a => a.Testo).ToArray());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void GetAvvisi_ScartaRigheSenzaTesto(string? testo)
    {
        using var db = CreaDb(
            Riga(null, "Vuoto", testo, 1),
            Riga(null, "Pieno", "Deve comparire", 2));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Single(avvisi);
        Assert.Equal("Deve comparire", avvisi[0].Testo);
    }

    [Fact]
    public void GetAvvisi_RuoloSconosciutoRiceveSoloIGenerici()
    {
        using var db = CreaDb(
            Riga(null, "Generico", "Deve comparire", 1),
            Riga(5, "Enti Formatori", "Non deve comparire", 2));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("RUOLO_INESISTENTE");

        Assert.Single(avvisi);
        Assert.Equal("Deve comparire", avvisi[0].Testo);
    }

    [Fact]
    public void GetAvvisi_IgnoraVlr0FuoriDallIntervalloDeiRuoli()
    {
        using var db = CreaDb(
            Riga(99, "Codice inesistente", "Non deve comparire", 1),
            Riga(0, "Codice zero", "Non deve comparire", 2),
            Riga(5, "Ente Formatore", "Deve comparire", 3));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Single(avvisi);
        Assert.Equal("Deve comparire", avvisi[0].Testo);
    }

    [Fact]
    public void GetAvvisi_TitoloVuotoNonScartaLaRiga()
    {
        using var db = CreaDb(Riga(null, null, "Testo senza titolo", 1));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Single(avvisi);
        Assert.Null(avvisi[0].Titolo);
        Assert.Equal("Testo senza titolo", avvisi[0].Testo);
    }

    [Fact]
    public void GetAvvisi_SenzaRigheRestituisceListaVuota()
    {
        using var db = CreaDb();

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Empty(avvisi);
    }

    [Fact]
    public void GetAvvisi_ContestoDbDisposedRestituisceListaVuota()
    {
        var db = CreaDb();
        db.Dispose();

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Empty(avvisi);
    }
}
