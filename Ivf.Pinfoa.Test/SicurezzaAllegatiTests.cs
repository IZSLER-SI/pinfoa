using System.Security.Claims;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Controllers;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Ivf.Pinfoa.Test;

public class AllegatiFileUtilsTests
{
    private static readonly string Root = Path.Combine(Path.GetTempPath(), "pinfoa-test-root");

    [Theory]
    [InlineData("Allegati/3f2b9c1e-0000-4000-8000-000000000001/locandina.pdf")]
    [InlineData("Allegati\\3f2b9c1e-0000-4000-8000-000000000001\\locandina.pdf")]
    [InlineData("Allegati/esempio_soggetti_formati.csv")]
    public void TryRisolviPercorso_DentroAllegati_Accettato(string percorso)
    {
        Assert.True(AllegatiFileUtils.TryRisolviPercorso(Root, percorso, out var assoluto, out var normalizzato));
        Assert.StartsWith(AllegatiFileUtils.CartellaAllegati(Root), assoluto);
        Assert.Equal(percorso.Replace('\\', '/'), normalizzato);
    }

    [Theory]
    [InlineData("appsettings.json")]
    [InlineData("Allegati/../appsettings.PRO.json")]
    [InlineData("Allegati/../../etc/passwd")]
    [InlineData("../Allegati/x.pdf")]
    [InlineData("/etc/passwd")]
    [InlineData("AllegatiAltro/x.pdf")]
    [InlineData("Allegati")]
    [InlineData("")]
    [InlineData(null)]
    public void TryRisolviPercorso_FuoriAllegati_Rifiutato(string? percorso)
    {
        Assert.False(AllegatiFileUtils.TryRisolviPercorso(Root, percorso, out _, out _));
    }

    [Theory]
    [InlineData("cv.pdf", true)]
    [InlineData("CV Mario Rossi (2024).pdf", true)]
    [InlineData("../cv.pdf", false)]
    [InlineData("..\\cv.pdf", false)]
    [InlineData("sub/cv.pdf", false)]
    [InlineData("..", false)]
    [InlineData(" cv.pdf", false)]
    [InlineData("", false)]
    public void IsNomeFileValido(string nome, bool atteso)
    {
        Assert.Equal(atteso, AllegatiFileUtils.IsNomeFileValido(nome));
    }

    [Theory]
    [InlineData("3f2b9c1e-0000-4000-8000-000000000001", true)]
    [InlineData("..", false)]
    [InlineData("abc", false)]
    public void IsUuidValido(string uuid, bool atteso)
    {
        Assert.Equal(atteso, AllegatiFileUtils.IsUuidValido(uuid));
    }
}

public class ApiKeyUtilsTests
{
    [Theory]
    [InlineData("chiave", "chiave", true)]
    [InlineData("chiave", "altra", false)]
    [InlineData(null, null, false)]
    [InlineData("", "", false)]
    [InlineData(null, "chiave", false)]
    [InlineData("chiave", null, false)]
    public void ChiaviUguali(string? ricevuta, string? attesa, bool esito)
    {
        Assert.Equal(esito, ApiKeyUtils.ChiaviUguali(ricevuta, attesa));
    }
}

public class DownloadAllegatiTests : IDisposable
{
    private const string Guid1 = "3f2b9c1e-0000-4000-8000-000000000001";
    private readonly string _root;
    private readonly PinfoaDbContext _db;

    public DownloadAllegatiTests()
    {
        _root = Path.Combine(Path.GetTempPath(), "pinfoa-dl-" + Guid.NewGuid());
        Directory.CreateDirectory(Path.Combine(_root, "Allegati", Guid1));
        File.WriteAllText(Path.Combine(_root, "Allegati", Guid1, "locandina.pdf"), "pdf");
        File.WriteAllText(Path.Combine(_root, "Allegati", Guid1, "delega.pdf"), "pdf");
        File.WriteAllText(Path.Combine(_root, "appsettings.json"), "{\"segreto\":1}");

        _db = new PinfoaDbContext(new DbContextOptionsBuilder<PinfoaDbContext>()
            .UseInMemoryDatabase("dl-" + Guid.NewGuid()).Options);
        _db.Allegati.Add(new Allegati
        {
            IdAllegati = 1, NomeFile = "locandina.pdf", Formato = ".pdf", CodiceTipoAllegato = "X", Attivo = true,
            Endpoint = $"Allegati/{Guid1}/locandina.pdf",
            Edizione = new Edizioni { IdEdizione = 1, Titolo = "t" }
        });
        _db.Allegati.Add(new Allegati
        {
            IdAllegati = 2, NomeFile = "delega.pdf", Formato = ".pdf", CodiceTipoAllegato = "X", Attivo = true,
            Endpoint = $"Allegati/{Guid1}/delega.pdf"
        });
        _db.SaveChanges();
    }

    private UploadController Controller(bool autenticato)
    {
        var env = new Mock<IWebHostEnvironment>();
        env.SetupGet(e => e.ContentRootPath).Returns(_root);
        var identity = autenticato ? new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "u1")], "test") : new ClaimsIdentity();
        return new UploadController(env.Object, NullLogger<UploadController>.Instance, _db)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
            }
        };
    }

    [Fact]
    public async Task Anonimo_AllegatoPubblico_Scaricabile()
    {
        var result = await Controller(false).DownloadFile($"Allegati>{Guid1}>locandina.pdf");
        Assert.IsType<PhysicalFileResult>(result);
    }

    [Fact]
    public async Task Anonimo_AllegatoNonPubblico_NonTrovato()
    {
        var result = await Controller(false).DownloadFile($"Allegati>{Guid1}>delega.pdf");
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Autenticato_AllegatoNonCollegato_Scaricabile()
    {
        var result = await Controller(true).DownloadFile($"Allegati>{Guid1}>delega.pdf");
        Assert.IsType<PhysicalFileResult>(result);
    }

    [Theory]
    [InlineData("appsettings.json")]
    [InlineData("Allegati>..>appsettings.json")]
    public async Task PathTraversal_Rifiutato_AncheAutenticato(string percorso)
    {
        Assert.IsType<NotFoundResult>(await Controller(true).DownloadFile(percorso));
        Assert.IsType<NotFoundResult>(await Controller(false).DownloadFile(percorso));
    }

    public void Dispose()
    {
        _db.Dispose();
        try { Directory.Delete(_root, true); } catch { /* pulizia best effort */ }
    }
}
