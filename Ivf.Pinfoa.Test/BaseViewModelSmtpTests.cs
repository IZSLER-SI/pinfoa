using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.ViewModels;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Moq;

namespace Ivf.Pinfoa.Test;

public class BaseViewModelSmtpTests
{
    private static BaseViewModel CreateViewModel(PinfoaDbContext db, string? cartellaProva = null)
        => new(db, Mock.Of<IJSRuntime>(), new LoggerFactory(), SendEmailTestData.CreateConfiguration(cartellaProva));

    [Fact]
    public void GetSmtpSettings_LeggeLaConfigurazioneDaDatabase()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedSmtpConfig(db);
        var viewModel = CreateViewModel(db);

        var settings = viewModel.GetSmtpSettings();

        Assert.NotNull(settings);
        Assert.Equal("smtp.test", settings!.Host);
        Assert.Equal(25, settings.Port);
        Assert.Equal(SecureSocketOptions.None, settings.SecureSocketOptions);
        Assert.Equal("utente", settings.Username);
        Assert.Equal("PINFOA", settings.SenderName);
        Assert.Equal("noreply@pinfoa.it", settings.SenderAddress);
    }

    [Fact]
    public void GetSmtpSettings_RestituisceNullSeEndpointMancante()
    {
        using var db = SendEmailTestData.CreateDbContext();
        var viewModel = CreateViewModel(db);

        Assert.Null(viewModel.GetSmtpSettings());
    }

    [Fact]
    public void GetSmtpSettings_RestituisceNullSeMittenteSenzaIndirizzo()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedSmtpConfig(db, note: "{\"Name\":\"PINFOA\"}");
        var viewModel = CreateViewModel(db);

        Assert.Null(viewModel.GetSmtpSettings());
    }

    [Fact]
    public void GetSmtpSettings_RestituisceNullSeSslNonConfigurato()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedSmtpConfig(db, val0: null);
        var viewModel = CreateViewModel(db);

        Assert.Null(viewModel.GetSmtpSettings());
    }

    /// <summary>
    /// Modalità di prova: nessun invio, un file .eml per messaggio. Il test userebbe comunque un host
    /// SMTP inesistente, quindi se l'invio venisse tentato i messaggi risulterebbero falliti.
    /// </summary>
    [Fact]
    public async Task SendMessagesAsync_ConCartellaDiProva_SalvaSuFileSenzaInviare()
    {
        var cartella = Path.Combine(Path.GetTempPath(), $"pinfoa-prova-{Guid.NewGuid()}");
        using var db = SendEmailTestData.CreateDbContext();
        var viewModel = CreateViewModel(db, cartella);
        var messaggi = new[] { CreateMessaggio("uno@test.it"), CreateMessaggio("due@test.it") };

        try
        {
            var esito = await viewModel.SendMessagesAsync(SendEmailTestData.CreateSmtpSettings(), messaggi);

            Assert.Equal(2, esito.Inviate);
            Assert.Equal(0, esito.Fallite);
            Assert.Equal(cartella, esito.CartellaSalvataggio);
            Assert.Equal(2, Directory.GetFiles(cartella, "*.eml").Length);
        }
        finally
        {
            if (Directory.Exists(cartella))
            {
                Directory.Delete(cartella, recursive: true);
            }
        }
    }

    /// <summary>
    /// Il file salvato deve conservare i destinatari in copia nascosta, che sono il motivo per cui
    /// si ispezionano i messaggi prima di un invio massivo.
    /// </summary>
    [Fact]
    public async Task SendMessagesAsync_ConCartellaDiProva_IlFileConservaIDestinatariInBcc()
    {
        var cartella = Path.Combine(Path.GetTempPath(), $"pinfoa-prova-{Guid.NewGuid()}");
        using var db = SendEmailTestData.CreateDbContext();
        var viewModel = CreateViewModel(db, cartella);
        var messaggio = CreateMessaggio("referente@ente.it");
        messaggio.Bcc.Add(MailboxAddress.Parse("nascosto@ente.it"));

        try
        {
            await viewModel.SendMessagesAsync(SendEmailTestData.CreateSmtpSettings(), new[] { messaggio });

            var file = Assert.Single(Directory.GetFiles(cartella, "*.eml"));
            var salvato = await MimeMessage.LoadAsync(file);

            Assert.Equal("referente@ente.it", Assert.Single(salvato.To.Mailboxes).Address);
            Assert.Equal("nascosto@ente.it", Assert.Single(salvato.Bcc.Mailboxes).Address);
        }
        finally
        {
            if (Directory.Exists(cartella))
            {
                Directory.Delete(cartella, recursive: true);
            }
        }
    }

    /// <summary>
    /// Con la chiave vuota il comportamento resta l'invio reale: qui l'host non esiste, quindi tutti
    /// i messaggi risultano falliti e non viene creato alcun file.
    /// </summary>
    [Fact]
    public async Task SendMessagesAsync_SenzaCartellaDiProva_TentaLInvioReale()
    {
        using var db = SendEmailTestData.CreateDbContext();
        var viewModel = CreateViewModel(db);

        var esito = await viewModel.SendMessagesAsync(
            SendEmailTestData.CreateSmtpSettings(), new[] { CreateMessaggio("uno@test.it") });

        Assert.Null(esito.CartellaSalvataggio);
        Assert.Equal(0, esito.Inviate);
        Assert.Equal(1, esito.Fallite);
    }

    private static MimeMessage CreateMessaggio(string destinatario)
    {
        var messaggio = new MimeMessage();
        messaggio.From.Add(new MailboxAddress("PINFOA", "noreply@pinfoa.it"));
        messaggio.To.Add(MailboxAddress.Parse(destinatario));
        messaggio.Subject = "Oggetto";
        messaggio.Body = new TextPart("html") { Text = "Testo" };
        return messaggio;
    }
}
