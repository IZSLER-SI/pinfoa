using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Utility;
using Ivf.Pinfoa.Web.ViewModels;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using MimeKit;
using Moq;

namespace Ivf.Pinfoa.Test;

public class SendEmailViewModelTests
{
    private static SendEmailViewModel CreateViewModel(PinfoaDbContext db)
        => new(db, Mock.Of<IJSRuntime>(), new LoggerFactory(), SendEmailTestData.CreateConfiguration());

    [Fact]
    public void BuildCorpoHtml_EscapaHtmlEConverteGliACapo()
    {
        var corpo = SendEmailViewModel.BuildCorpoHtml("<b>ciao</b>\nmondo");

        Assert.Equal("&lt;b&gt;ciao&lt;/b&gt;<br>mondo", corpo);
    }

    [Fact]
    public void BuildCorpoHtml_GestisceACapoWindows()
    {
        var corpo = SendEmailViewModel.BuildCorpoHtml("riga1\r\nriga2\rriga3");

        Assert.Equal("riga1<br>riga2<br>riga3", corpo);
    }

    [Fact]
    public void BuildCorpoHtml_RestituisceStringaVuotaSeTestoNullo()
    {
        Assert.Equal(string.Empty, SendEmailViewModel.BuildCorpoHtml(null));
    }

    [Fact]
    public void Pulisci_SvuotaTuttiICampi()
    {
        using var db = SendEmailTestData.CreateDbContext();
        var viewModel = CreateViewModel(db);
        viewModel.Gruppo = GruppoDestinatari.Consultatori;
        viewModel.Titolo = "Titolo";
        viewModel.Testo = "Testo";

        viewModel.Pulisci();

        Assert.Null(viewModel.Gruppo);
        Assert.Equal(string.Empty, viewModel.Titolo);
        Assert.Equal(string.Empty, viewModel.Testo);
    }

    [Fact]
    public async Task BuildMessagesAsync_EntiFormatori_ReferenteInToSedeOperativaInCcUtentiInBcc()
    {
        using var db = SendEmailTestData.CreateDbContext();
        var ente = SendEmailTestData.SeedEnte(db, "Ente Alfa", "referente@alfa.it", "uo@alfa.it");
        var utente = SendEmailTestData.SeedUtente(db, "utente@alfa.it", RoleUtils.ROLE_ENTE_FORMATORE);
        SendEmailTestData.CollegaUtenteAEnte(db, ente, utente);
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiFormatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        var messaggio = Assert.Single(messaggi);
        Assert.Equal("referente@alfa.it", Assert.Single(messaggio.To.Mailboxes).Address);
        Assert.Equal("uo@alfa.it", Assert.Single(messaggio.Cc.Mailboxes).Address);
        Assert.Equal("utente@alfa.it", Assert.Single(messaggio.Bcc.Mailboxes).Address);
        Assert.Equal("Oggetto", messaggio.Subject);
        Assert.Equal(1, riepilogo.MessaggiTotali);
        Assert.Equal(3, riepilogo.DestinatariTotali);
        Assert.Empty(riepilogo.EntiScartati);
    }

    [Fact]
    public async Task BuildMessagesAsync_EntiFormatori_IsolaIDestinatariTraEntiDiversi()
    {
        using var db = SendEmailTestData.CreateDbContext();
        var enteAlfa = SendEmailTestData.SeedEnte(db, "Ente Alfa", "referente@alfa.it", "uo@alfa.it");
        var utenteAlfa = SendEmailTestData.SeedUtente(db, "utente@alfa.it", RoleUtils.ROLE_ENTE_FORMATORE);
        SendEmailTestData.CollegaUtenteAEnte(db, enteAlfa, utenteAlfa);

        var enteBeta = SendEmailTestData.SeedEnte(db, "Ente Beta", "referente@beta.it", "uo@beta.it");
        var utenteBeta = SendEmailTestData.SeedUtente(db, "utente@beta.it", RoleUtils.ROLE_ENTE_FORMATORE);
        SendEmailTestData.CollegaUtenteAEnte(db, enteBeta, utenteBeta);

        var viewModel = CreateViewModel(db);

        var (messaggi, _) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiFormatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Equal(2, messaggi.Count);

        foreach (var messaggio in messaggi)
        {
            var toAddress = Assert.Single(messaggio.To.Mailboxes).Address;
            var dominio = toAddress[(toAddress.IndexOf('@') + 1)..];

            Assert.EndsWith("@" + dominio, Assert.Single(messaggio.Cc.Mailboxes).Address);
            Assert.EndsWith("@" + dominio, Assert.Single(messaggio.Bcc.Mailboxes).Address);
        }
    }

    [Fact]
    public async Task BuildMessagesAsync_EntiFormatori_ScartaEnteSenzaReferenteEProsegue()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedEnte(db, "Ente Senza Referente", emailRefSegr: "   ");
        SendEmailTestData.SeedEnte(db, "Ente Beta", "referente@beta.it");
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiFormatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Single(messaggi);
        Assert.Equal("Ente Senza Referente", Assert.Single(riepilogo.EntiScartati));
    }

    [Fact]
    public async Task BuildMessagesAsync_EntiFormatori_SenzaSedeOperativaNonMetteNullaInCc()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedEnte(db, "Ente Gamma", "referente@gamma.it", emailSop: null);
        var viewModel = CreateViewModel(db);

        var (messaggi, _) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiFormatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Empty(Assert.Single(messaggi).Cc.Mailboxes);
    }

    [Fact]
    public async Task BuildMessagesAsync_EntiFormatori_EscludeUtentiNonAttiviONonIscritti()
    {
        using var db = SendEmailTestData.CreateDbContext();
        var ente = SendEmailTestData.SeedEnte(db, "Ente Delta", "referente@delta.it");
        var attivo = SendEmailTestData.SeedUtente(db, "buono@delta.it", RoleUtils.ROLE_ENTE_FORMATORE);
        var disattivo = SendEmailTestData.SeedUtente(db, "disattivo@delta.it", RoleUtils.ROLE_ENTE_FORMATORE, attivo: false);
        var nonIscritto = SendEmailTestData.SeedUtente(db, "parziale@delta.it", RoleUtils.ROLE_ENTE_FORMATORE, statoIscrizione: 1);
        var senzaEmail = SendEmailTestData.SeedUtente(db, null, RoleUtils.ROLE_ENTE_FORMATORE);
        var racDisattivo = SendEmailTestData.SeedUtente(db, "staccato@delta.it", RoleUtils.ROLE_ENTE_FORMATORE);
        SendEmailTestData.CollegaUtenteAEnte(db, ente, attivo);
        SendEmailTestData.CollegaUtenteAEnte(db, ente, disattivo);
        SendEmailTestData.CollegaUtenteAEnte(db, ente, nonIscritto);
        SendEmailTestData.CollegaUtenteAEnte(db, ente, senzaEmail);
        SendEmailTestData.CollegaUtenteAEnte(db, ente, racDisattivo, racAttivo: false);
        var viewModel = CreateViewModel(db);

        var (messaggi, _) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiFormatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Equal("buono@delta.it", Assert.Single(Assert.Single(messaggi).Bcc.Mailboxes).Address);
    }

    [Fact]
    public async Task BuildMessagesAsync_EntiFormatori_EscludeEntiNonAttivi()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedEnte(db, "Ente Chiuso", "referente@chiuso.it", attivo: false);
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiFormatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Empty(messaggi);
        Assert.Empty(riepilogo.EntiScartati);
        Assert.Equal(0, riepilogo.DestinatariTotali);
    }

    [Fact]
    public async Task BuildMessagesAsync_EntiFormatori_ScartaEnteConIndirizzoReferenteMalformato()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedEnte(db, "Ente Storto", "non-un-indirizzo");
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiFormatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Empty(messaggi);
        Assert.Equal("Ente Storto", Assert.Single(riepilogo.EntiScartati));
    }

    [Fact]
    public async Task BuildMessagesAsync_EntiValidatori_UnSoloMessaggioConTuttiInBcc()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedUtente(db, "val1@test.it", RoleUtils.ROLE_ENTE_VALIDATORE);
        SendEmailTestData.SeedUtente(db, "val2@test.it", RoleUtils.ROLE_ENTE_VALIDATORE);
        SendEmailTestData.SeedUtente(db, "referente@test.it", RoleUtils.ROLE_REFERENTE);
        SendEmailTestData.SeedUtente(db, "consultatore@test.it", RoleUtils.ROLE_CONSULTATORE);
        var settings = SendEmailTestData.CreateSmtpSettings();
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiValidatori, "Oggetto", "Testo", settings);

        var messaggio = Assert.Single(messaggi);
        Assert.Equal(settings.SenderAddress, Assert.Single(messaggio.To.Mailboxes).Address);
        var bcc = messaggio.Bcc.Mailboxes.Select(m => m.Address).OrderBy(a => a).ToList();
        Assert.Equal(new[] { "val1@test.it", "val2@test.it" }, bcc);
        Assert.Equal(2, riepilogo.DestinatariTotali);
    }

    [Fact]
    public async Task BuildMessagesAsync_Consultatori_PrendeSoloIlRuoloConsultatore()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedUtente(db, "cons1@test.it", RoleUtils.ROLE_CONSULTATORE);
        SendEmailTestData.SeedUtente(db, "val1@test.it", RoleUtils.ROLE_ENTE_VALIDATORE);
        var viewModel = CreateViewModel(db);

        var (messaggi, _) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.Consultatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Equal("cons1@test.it", Assert.Single(Assert.Single(messaggi).Bcc.Mailboxes).Address);
    }

    [Fact]
    public async Task BuildMessagesAsync_EscludeUtentiNonAttiviONonIscritti()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedUtente(db, "buono@test.it", RoleUtils.ROLE_CONSULTATORE);
        SendEmailTestData.SeedUtente(db, "disattivo@test.it", RoleUtils.ROLE_CONSULTATORE, attivo: false);
        SendEmailTestData.SeedUtente(db, "parziale@test.it", RoleUtils.ROLE_CONSULTATORE, statoIscrizione: 1);
        SendEmailTestData.SeedUtente(db, null, RoleUtils.ROLE_CONSULTATORE);
        var viewModel = CreateViewModel(db);

        var (messaggi, _) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.Consultatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Equal("buono@test.it", Assert.Single(Assert.Single(messaggi).Bcc.Mailboxes).Address);
    }

    [Fact]
    public async Task BuildMessagesAsync_DeduplicaGliIndirizziIgnorandoMaiuscole()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedUtente(db, "doppio@test.it", RoleUtils.ROLE_CONSULTATORE);
        SendEmailTestData.SeedUtente(db, "DOPPIO@test.it", RoleUtils.ROLE_CONSULTATORE);
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.Consultatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Single(Assert.Single(messaggi).Bcc.Mailboxes);
        Assert.Equal(1, riepilogo.DestinatariTotali);
    }

    [Fact]
    public async Task BuildMessagesAsync_SpezzaLaListaOltreLaSoglia()
    {
        using var db = SendEmailTestData.CreateDbContext();
        for (var i = 0; i < SendEmailViewModel.MaxDestinatariPerMessaggio + 5; i++)
        {
            SendEmailTestData.SeedUtente(db, $"cons{i}@test.it", RoleUtils.ROLE_CONSULTATORE);
        }
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.Consultatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Equal(2, messaggi.Count);
        Assert.Equal(SendEmailViewModel.MaxDestinatariPerMessaggio, messaggi[0].Bcc.Mailboxes.Count());
        Assert.Equal(5, messaggi[1].Bcc.Mailboxes.Count());
        Assert.Equal(SendEmailViewModel.MaxDestinatariPerMessaggio + 5, riepilogo.DestinatariTotali);
    }

    [Fact]
    public async Task BuildMessagesAsync_NessunDestinatarioRestituisceListaVuota()
    {
        using var db = SendEmailTestData.CreateDbContext();
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiValidatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Empty(messaggi);
        Assert.Equal(0, riepilogo.MessaggiTotali);
        Assert.Equal(0, riepilogo.DestinatariTotali);
    }

    [Fact]
    public async Task BuildMessagesAsync_IlCorpoDelMessaggioEQuelloGenerato()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedUtente(db, "cons@test.it", RoleUtils.ROLE_CONSULTATORE);
        var viewModel = CreateViewModel(db);

        var (messaggi, _) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.Consultatori, "Oggetto", "<b>ciao</b>\nmondo", SendEmailTestData.CreateSmtpSettings());

        var corpo = Assert.IsType<TextPart>(Assert.Single(messaggi).Body);
        Assert.Equal("&lt;b&gt;ciao&lt;/b&gt;<br>mondo", corpo.Text);
    }
}
