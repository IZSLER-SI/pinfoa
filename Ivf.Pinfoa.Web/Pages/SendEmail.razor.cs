using Ivf.Pinfoa.Web.Models.DTO;
using Ivf.Pinfoa.Web.Shared;
using Ivf.Pinfoa.Web.Utility;
using Ivf.Pinfoa.Web.ViewModels;
using Microsoft.AspNetCore.Components;
using Radzen;
using SweetAlert.Blazor;

namespace Ivf.Pinfoa.Web.Pages
{
    public partial class SendEmail
    {
        [CascadingParameter] public MainLayout mainLayout { get; set; }

        private bool accessoConsentito;
        private bool invioInCorso;
        private string utenteCorrente = string.Empty;

        private record GruppoOption(GruppoDestinatari Valore, string Descrizione);

        private readonly List<GruppoOption> gruppi = new()
        {
            new GruppoOption(GruppoDestinatari.EntiFormatori, "Enti Formatori"),
            new GruppoOption(GruppoDestinatari.EntiValidatori, "Enti Validatori"),
            new GruppoOption(GruppoDestinatari.Consultatori, "Consultatori")
        };

        protected override async Task OnInitializedAsync()
        {
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            utenteCorrente = authState.User.Identity?.Name ?? string.Empty;
            var dtoUser = new DtoUser(dbContext, LoggerFactory);
            var role = await dtoUser.GetRole(authState.User);

            accessoConsentito = RoleUtils.isAmministratore(role) || RoleUtils.isOperatoreIszler(role);

            if (!accessoConsentito)
            {
                NavigationManager.NavigateTo("/Home", true);
            }
        }

        private void Cancella()
        {
            ViewModel.Pulisci();
        }

        /// <summary>
        /// Aggiorna l'indicatore di caricamento su MainLayout senza propagare l'eccezione se il
        /// componente è già stato disposto (es. l'utente ha chiuso la scheda durante un invio lungo):
        /// il flusso di Invia() deve poter proseguire e loggare comunque l'esito dell'invio.
        /// </summary>
        private void TryToggleLoading(bool loading, ILogger logger)
        {
            try
            {
                mainLayout?.ToggleLoading(loading);
            }
            catch (ObjectDisposedException)
            {
                logger.LogWarning(
                    "Impossibile aggiornare l'interfaccia (componente disposto): la scheda è probabilmente stata chiusa durante l'invio.");
            }
        }

        private async Task Invia()
        {
            if (invioInCorso)
            {
                return;
            }

            invioInCorso = true;
            StateHasChanged();

            try
            {
                if (ViewModel.Gruppo == null)
                {
                    return;
                }

                var settings = ViewModel.GetSmtpSettings();
                if (settings == null)
                {
                    await SweetAlertService.ShowAlert(new AlertArgs
                    {
                        Title = "Invio Email",
                        Text = "Servizio email non configurato. Contattare l'assistenza.",
                        DangerMode = true,
                        Button = new { Text = "Chiudi" }
                    });
                    return;
                }

                var gruppo = ViewModel.Gruppo.Value;
                var descrizioneGruppo = gruppi.First(g => g.Valore == gruppo).Descrizione;

                var (messaggi, riepilogo) = await ViewModel.BuildMessagesAsync(
                    gruppo, ViewModel.Titolo, ViewModel.Testo, settings);

                if (messaggi.Count == 0)
                {
                    await SweetAlertService.ShowAlert(new AlertArgs
                    {
                        Title = "Invio Email",
                        Text = $"Nessun destinatario trovato per il gruppo {descrizioneGruppo}.",
                        Button = new { Text = "Chiudi" }
                    });
                    return;
                }

                var conferma = await Dialog.Confirm(
                    $"Stai per inviare l'email a {riepilogo.DestinatariTotali} destinatari del gruppo {descrizioneGruppo}, " +
                    $"suddivisi in {riepilogo.MessaggiTotali} messaggi. Procedere?",
                    "Invio Email",
                    new ConfirmOptions { OkButtonText = "Si", CancelButtonText = "No" });

                if (conferma != true)
                {
                    return;
                }

                var logger = LoggerFactory.CreateLogger<SendEmail>();
                logger.LogInformation(
                    "Invio email massivo avviato da {Utente} - gruppo {Gruppo} - destinatari {Destinatari} - messaggi {Messaggi} - titolo {Titolo}",
                    utenteCorrente, descrizioneGruppo, riepilogo.DestinatariTotali, riepilogo.MessaggiTotali, ViewModel.Titolo);

                TryToggleLoading(true, logger);

                // Valorizzata solo in modalità di prova: i messaggi vengono salvati su file, non inviati.
                string? cartellaProva = null;

                try
                {
                    var esito = await ViewModel.SendMessagesAsync(settings, messaggi);
                    riepilogo.Inviate = esito.Inviate;
                    riepilogo.Fallite = esito.Fallite;
                    riepilogo.DestinatariNonRaggiunti = SendEmailViewModel.ContaDestinatari(
                        esito.MessaggiFalliti, settings.SenderAddress);
                    cartellaProva = esito.CartellaSalvataggio;
                }
                finally
                {
                    // L'aggiornamento dell'interfaccia può fallire (es. scheda chiusa durante l'invio,
                    // circuito Blazor disposto): il log dell'esito deve comunque essere scritto sempre.
                    TryToggleLoading(false, logger);
                }

                logger.LogInformation(
                    "Invio email massivo concluso - gruppo {Gruppo} - messaggi inviati {Inviate} - messaggi falliti {Fallite} - " +
                    "destinatari non raggiunti {DestinatariNonRaggiunti} - enti scartati {EntiScartati} - indirizzi scartati {IndirizziScartati}",
                    descrizioneGruppo, riepilogo.Inviate, riepilogo.Fallite, riepilogo.DestinatariNonRaggiunti,
                    riepilogo.EntiScartati.Count, riepilogo.IndirizziScartati.Count);

                // "Messaggi", non "Email": per i gruppi per ruolo un messaggio è un blocco fino a 100
                // persone in BCC, quindi un solo messaggio fallito può significare centinaia di destinatari
                // senza nulla. Il conteggio dei destinatari coinvolti rende la cosa inequivocabile.
                var righe = new List<string>
                {
                    cartellaProva == null
                        ? $"Messaggi inviati correttamente: {riepilogo.Inviate} di {riepilogo.MessaggiTotali}"
                        : $"MODALITÀ DI PROVA: nessuna email inviata. Messaggi salvati su file: {riepilogo.Inviate} di {riepilogo.MessaggiTotali}, nella cartella {cartellaProva}"
                };

                if (riepilogo.Fallite > 0)
                {
                    righe.Add(cartellaProva == null
                        ? $"Messaggi NON inviati: {riepilogo.Fallite} (destinatari non raggiunti: {riepilogo.DestinatariNonRaggiunti})"
                        : $"Messaggi NON salvati: {riepilogo.Fallite} (destinatari coinvolti: {riepilogo.DestinatariNonRaggiunti})");
                }

                if (riepilogo.EntiScartati.Count > 0)
                {
                    righe.Add($"Enti senza referente valido, esclusi dall'invio: {riepilogo.EntiScartati.Count}");
                }

                if (riepilogo.IndirizziScartati.Count > 0)
                {
                    righe.Add($"Indirizzi email non validi, esclusi dall'invio: {riepilogo.IndirizziScartati.Count}");
                }

                await SweetAlertService.ShowAlert(new AlertArgs
                {
                    Title = "Invio Email",
                    Text = string.Join(" - ", righe),
                    DangerMode = riepilogo.Fallite > 0,
                    Button = new { Text = "Chiudi" }
                });

                if (riepilogo.Fallite == 0)
                {
                    ViewModel.Pulisci();
                }
            }
            finally
            {
                invioInCorso = false;
            }
        }
    }
}
