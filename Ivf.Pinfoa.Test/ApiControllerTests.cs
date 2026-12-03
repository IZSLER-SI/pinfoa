using Ivf.Pinfoa.Web.Client;
using Ivf.Pinfoa.Web.Controllers;
using Ivf.Pinfoa.Data.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Ivf.Pinfoa.Web.Controllers.ApiController;

namespace Ivf.Pinfoa.Test;

/// <summary>
/// Test di /Api/AddSoggettoFormato su database in memoria (uno per test).
/// IsJwtValid è simulato: "valid_token" è valido, ogni altro token no.
/// </summary>
public class ApiControllerTests
{
    private const int IdProgrammaFormativo = 1;
    private const int IdEdizione = 10;

    private readonly PinfoaDbContext _db;
    private readonly ApiController _controller;

    public ApiControllerTests()
    {
        var options = new DbContextOptionsBuilder<PinfoaDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _db = new PinfoaDbContext(options);

        var userManagerMock = new Mock<UserManager<ApplicationUser>>(
            Mock.Of<IUserStore<ApplicationUser>>(), null!, null!, null!, null!, null!, null!, null!, null!);

        // FastIdClient non usato da questi test
        var controllerMock = new Mock<ApiController>(
            Mock.Of<ILogger<ApiController>>(), _db, userManagerMock.Object,
            Mock.Of<IUserStore<ApplicationUser>>(), Mock.Of<IPasswordHasher<ApplicationUser>>(), (FastIdClient)null!);
        controllerMock.Setup(c => c.IsJwtValid(It.IsAny<string>())).Returns(false);
        controllerMock.Setup(c => c.IsJwtValid("valid_token")).Returns(true);
        _controller = controllerMock.Object;
        ImpostaToken("valid_token");
    }

    private void ImpostaToken(string token)
    {
        _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        _controller.HttpContext.Request.Headers.Authorization = "Bearer " + token;
    }

    private void InserisciEdizione()
    {
        _db.Edizioni.Add(new Edizioni
        {
            IdEdizione = IdEdizione,
            IdProgrammaFormativo = IdProgrammaFormativo,
            Titolo = "Edizione di prova",
            DataInizio = new DateTime(2023, 1, 1),
            DataFine = new DateTime(2023, 1, 2),
            Attivo = true,
            DtInsertimento = DateTime.Now
        });
        _db.SaveChanges();
    }

    private SoggettiFormati InserisciSoggetto()
    {
        var soggetto = new SoggettiFormati
        {
            CodiceFiscale = "RSSMRA80A01F205X",
            Nome = "Mario",
            Cognome = "Rossi",
            DataSuperamentoCorso = new DateOnly(2023, 1, 1),
            DataScadenzaFormazione = new DateOnly(2026, 1, 1),
            IdEdizione = IdEdizione,
            Attivo = true,
            DtInsertimento = DateTime.Now
        };
        _db.SoggettiFormati.Add(soggetto);
        _db.SaveChanges();
        _db.ChangeTracker.Clear();
        return soggetto;
    }

    private static SoggettoFormatoDto Dto(string nome = "Mario") => new()
    {
        CodiceFiscale = "RSSMRA80A01F205X",
        Nome = nome,
        Cognome = "Rossi",
        DataSuperamentoCorso = new DateOnly(2023, 1, 1),
        DataScadenzaFormazione = new DateOnly(2026, 1, 1),
        IdProgrammaFormativo = IdProgrammaFormativo
    };

    private static SoggettoFormatoResponseDto Risposta(ActionResult result)
    {
        var json = Assert.IsType<JsonResult>(result);
        return Assert.IsType<SoggettoFormatoResponseDto>(json.Value);
    }

    [Fact]
    public async Task AddSoggettoFormato_TokenNonValido_Restituisce401()
    {
        ImpostaToken("invalid_token");

        var response = Risposta(await _controller.AddSoggettoFormato(Dto(), 0, 0));

        Assert.Equal("401", response.ReturnCode);
        Assert.Equal("Unauthorized", response.Message);
    }

    [Fact]
    public async Task AddSoggettoFormato_EdizioneAssente_Restituisce400()
    {
        var response = Risposta(await _controller.AddSoggettoFormato(Dto(), 0, 0));

        Assert.Equal("400", response.ReturnCode);
        Assert.Equal("Edizione non trovata", response.Message);
    }

    [Fact]
    public async Task AddSoggettoFormato_SoggettoInesistente_Restituisce400()
    {
        InserisciEdizione();

        var response = Risposta(await _controller.AddSoggettoFormato(Dto(), 999, 0));

        Assert.Equal("400", response.ReturnCode);
        Assert.Equal("Soggetto formato non trovato", response.Message);
    }

    [Fact]
    public async Task AddSoggettoFormato_IdZero_InserisceIlSoggetto()
    {
        InserisciEdizione();

        var response = Risposta(await _controller.AddSoggettoFormato(Dto(), 0, 0));

        Assert.Equal("0", response.ReturnCode);
        Assert.Equal("soggetto aggiunto correttamente", response.Message);
        var salvato = await _db.SoggettiFormati.SingleAsync();
        Assert.Equal(salvato.IdSoggettoFormato, response.IdSoggettoFormato);
        Assert.Equal(IdEdizione, salvato.IdEdizione);
        Assert.Equal("RSSMRA80A01F205X", salvato.CodiceFiscale);
    }

    [Fact]
    public async Task AddSoggettoFormato_AzioneZero_ModificaIlSoggetto()
    {
        InserisciEdizione();
        var esistente = InserisciSoggetto();

        var response = Risposta(await _controller.AddSoggettoFormato(Dto(nome: "Luigi"), esistente.IdSoggettoFormato, 0));

        Assert.Equal("0", response.ReturnCode);
        Assert.Equal("Soggettoformato modificato corretamente", response.Message);
        var modificato = await _db.SoggettiFormati.AsNoTracking().SingleAsync();
        Assert.Equal("Luigi", modificato.Nome);
        Assert.True(modificato.Attivo);
    }

    [Fact]
    public async Task AddSoggettoFormato_AzioneUno_DisattivaIlSoggetto()
    {
        InserisciEdizione();
        var esistente = InserisciSoggetto();

        var response = Risposta(await _controller.AddSoggettoFormato(Dto(), esistente.IdSoggettoFormato, 1));

        Assert.Equal("0", response.ReturnCode);
        Assert.Equal("Eliminazione effettuata corretamente", response.Message);
        var eliminato = await _db.SoggettiFormati.AsNoTracking().SingleAsync();
        Assert.False(eliminato.Attivo);
    }
}
