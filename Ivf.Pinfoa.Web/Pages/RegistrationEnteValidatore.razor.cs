using Ivf.Pinfoa.Data.Model;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.DTO;
using Microsoft.AspNetCore.Components.Forms;
using SweetAlert.Blazor;
using System.ComponentModel.DataAnnotations;
using MailKit.Net.Smtp;
using MimeKit;
using Newtonsoft.Json;

namespace Ivf.Pinfoa.Web.Pages;

public partial class RegistrationEnteValidatore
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
            await model.LoadModel(user);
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
                result = await UserUtility.ValidateModel(model.step1model);
                break;
            case 7:
                result = await UserUtility.ValidateModel(model.step7model);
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
