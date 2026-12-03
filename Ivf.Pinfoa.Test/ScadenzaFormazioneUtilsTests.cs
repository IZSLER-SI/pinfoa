using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.EntityFrameworkCore;

namespace Ivf.Pinfoa.Test;

public class ScadenzaFormazioneUtilsTests
{
    private static PinfoaDbContext CreaDb()
    {
        var options = new DbContextOptionsBuilder<PinfoaDbContext>()
            .UseInMemoryDatabase($"Scadenza_{Guid.NewGuid()}")
            .Options;
        var db = new PinfoaDbContext(options);
        db.DzClassification.AddRange(
            new DzClassification { Codice = "RUODESTFOR", Val0 = 3, Val1 = "OPERATORI", Val2 = "Operatori", Attivo = true },
            new DzClassification { Codice = "RUODESTFOR", Val0 = 5, Val1 = "TRASPORTAT", Val2 = "Trasportatori", Attivo = true },
            new DzClassification { Codice = "RUODESTFOR", Val0 = null, Val1 = "SENZAANNI", Val2 = "Senza anni", Attivo = true },
            new DzClassification { Codice = "RUODESTFOR", Val0 = 1, Val1 = "DISATTIVO", Val2 = "Disattivo", Attivo = false });
        db.SaveChanges();
        return db;
    }

    [Theory]
    [InlineData("OPERATORI", 3)]
    [InlineData("TRASPORTAT", 5)]
    [InlineData("SENZAANNI", ScadenzaFormazioneUtils.ANNI_VALIDITA_DEFAULT)]
    [InlineData("DISATTIVO", ScadenzaFormazioneUtils.ANNI_VALIDITA_DEFAULT)]
    [InlineData("INESISTENTE", ScadenzaFormazioneUtils.ANNI_VALIDITA_DEFAULT)]
    [InlineData(null, ScadenzaFormazioneUtils.ANNI_VALIDITA_DEFAULT)]
    public void AnniValidita_DaClassificationDestinatari(string? codiceRuolo, int anniAttesi)
    {
        using var db = CreaDb();

        Assert.Equal(anniAttesi, ScadenzaFormazioneUtils.AnniValidita(db, codiceRuolo));
    }

    [Fact]
    public void CalcolaDataScadenza_AggiungeGliAnni()
    {
        Assert.Equal(new DateOnly(2029, 3, 15),
            ScadenzaFormazioneUtils.CalcolaDataScadenza(new DateOnly(2026, 3, 15), 3));
        Assert.Equal(new DateOnly(2029, 2, 28),
            ScadenzaFormazioneUtils.CalcolaDataScadenza(new DateOnly(2024, 2, 29), 5));
    }
}
