using System.Security.Claims;
using Ivf.Pinfoa.Web.Models.DTO;
using Microsoft.AspNetCore.Components.Forms;
using SweetAlert.Blazor;

namespace Ivf.Pinfoa.Web.Pages;

public partial class Registration
{
    /// <summary>
    /// Dati Form
    /// </summary>
    /// 

    #region Properties

    public bool IsFileUploadStarted { get; private set; }
    public DtoUser model { get; set; }

    #endregion Properties

    #region Public Methods

    public async Task LoadModel(ClaimsPrincipal user)
    {
        try
        {
            model = new DtoUser(dbContext, LoggerFactory);
            model.LoadModel(user);

        }
        catch (Exception ex)
        {
            Logger.LogError($"{ex}");
            await SweetAlertService.ShowAlert(new AlertArgs
            {
                Title = "Error",
                Text = "Si è verificato un errore imprevisto, riprovare più tardi.",
                DangerMode = true,
                Button = new { Text = "Chiudi" }
            });
        }
    }
    
    #endregion Public Methods

    #region Private Methods

    private async Task HandleDelegaFileUpload(InputFileChangeEventArgs e)
    {
        IsFileUploadStarted = true;
        try
        {
            List<String> validExtensions = new List<String>();

            validExtensions.Add("pdf");
            validExtensions.Add("jpg");
            validExtensions.Add("jpeg");
            validExtensions.Add("png");

            if (e.GetMultipleFiles().Count == 1)
            {
                foreach (var file in e.GetMultipleFiles())
                {
                    var fileInfo = new System.IO.FileInfo(file.Name);
                    if (fileInfo == null) continue;

                    var estensioneFile = new FileInfo(file.Name).Extension.Trim().ToLower().Replace(".", String.Empty);
                    if (!validExtensions.Contains(estensioneFile))
                    {
                        throw new Exception();
                    }
                    //salva file
                }
            }

            IsFileUploadStarted = false;
            // aggiorna nome file caricato
        }
        catch (System.IO.IOException)
        {
            await SweetAlertService.ShowAlert(new AlertArgs
            {
                Title = "Error",
                Text = "Il file inserito ha superato il limite di 2 MB. Inserire un allegato di dimensioni inferiori.",
                DangerMode = true,
                Button = new { Text = "Chiudi" },
            });

        }
        catch (Exception)
        {
            await SweetAlertService.ShowAlert(new AlertArgs
            {
                Title = "Error",
                Text = "Il file inserito non è in un formato permesso.",
                DangerMode = true,
                Button = new { Text = "Chiudi" }
            });
        }
    }

    /// <summary>
    /// chiamata da FE, valida modello su cambio step
    /// </summary>
    /// <param name="stepid"></param>
    /// <returns></returns>

    private async Task<List<string>> StepValidate(int stepid)
    {
        List<string> result = new List<string>();
        switch (stepid)
        {
            case 1:
                if (!string.IsNullOrEmpty(model.step1model.RecapitoTelefonico) && model.step1model.RecapitoTelefonico.Trim().Length<8)
                {
                    result.Add("Il numero di recapito telefonico deve contenere almeno 8 caratteri");
                    return result;
                }
                result = await UserUtility.ValidateModel(model.step1model);
                break;
            
            case 2:
                if (string.IsNullOrEmpty(model.UserId))
                {
                    //verifica se non esite già un ente formatore con lo stesso codice fiscale
                    var enteFormatore = dbContext.DatiEnteFormatore.FirstOrDefault(x => x.CodiceFiscale.ToUpper().Trim() == model.step3model.CodiceFiscale.ToUpper().Trim());
                    if (enteFormatore != null)
                    {
                        result.Add("Esiste già un ente formatore con lo stesso codice fiscale");
                        return result;
                    }
                }
                result = await UserUtility.ValidateModel(model.step3model);
                break;
            case 3:
                result = await UserUtility.ValidateModel(model.step4model);
                break;
            case 4:
                if (!model.step5model.RegioneOperazioniList.Any())
                {
                    result.Add("Selezionare almeno una regione in cui opera");
                    return result;
                }
                result = await UserUtility.ValidateModel(model.step5model);
                break;
            case 5:
                result = await UserUtility.ValidateModel(model.step6model);
                break;
        }
        return result;
    }

    /// <summary>
    /// salva progressione codice stato iscrizione
    /// </summary>
    /// <param name="newStep"></param>
    /// <returns></returns>

    private async Task SaveCurrentStep(int newStep)
    {
        var dbuser = dbContext.Users.First(x => x.Id == model.UserId);
        if (dbuser.CodiceStatoIscrizione < newStep)
        {
            dbuser.CodiceStatoIscrizione = newStep;
            dbuser.DtUltimoAggiornamento = DateTime.Now;
            dbuser.UtenteUltimoAggiornamento = model.UserId;
            dbContext.Users.Update(dbuser);
            dbContext.SaveChanges();
        }
    }
    #endregion Private Methods
}
