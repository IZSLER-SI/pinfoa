using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.Bean;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class ViewSoggettoFormatoViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : BaseViewModel(db, jS, lf, cfg)
{
    public List<SoggettiFormatiBean> Search { get; set; } = new ();
    public SoggettiFormatiBean SoggettoFormato { get; set; } = new ();

    public async Task LoadSoggettoFormato(int id)
    {
        try
        {
            var soggetto = await db.SoggettiFormati.FindAsync(id);

            if (soggetto == null)
            {
                return;
            }

            SoggettoFormato.Nome = soggetto.Nome.ToUpper();
            SoggettoFormato.Cognome = soggetto.Cognome.ToUpper();
            SoggettoFormato.CodiceFiscale = soggetto.CodiceFiscale.ToUpper();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error loading user");
        }
    }

    public async Task LoadCurrentUser(string id)
    {
        try
        {
            var user = await db.Users.FindAsync(id);

            if (user == null)
            {
                return;
            }

            SoggettoFormato.Nome = user.Nome.ToUpper();
            SoggettoFormato.Cognome = user.Cognome.ToUpper();
            SoggettoFormato.CodiceFiscale = user.CodiceFiscale.ToUpper();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error loading user");
        }
    }

    public async Task LoadSoggettiFormati()
    {
        try
        {
            var listDestinatario = GetAllDzGeneric(DzType.RUODESTFOR);
            var listGruppoAnimale = GetAllDzGeneric(DzType.GRPANIMALE);
            var listAree = GetAllDzGeneric(DzType.REGIONI_2);

            var a = await db.VSoggettiFormati
                .Include(v => v.ProgrammaFormativo)
                .ThenInclude(v => v.ProgrammaFormativoAreaPertinenza)
                .Include(v => v.ProgrammaFormativo)
                .ThenInclude(v => v.ProgrammaFormativoGruppoAnimale)
                .Include(v => v.ProgrammaFormativo)
                .Include(v => v.ProgrammaFormativo)
                .ThenInclude(v => v.NormeRiferimento)
                .Where(v => v.Codice_Fiscale == SoggettoFormato.CodiceFiscale)
                .Select(A => new SoggettiFormatiBean()
                {
                    Id = A.Id_Soggetto_Formato.ToString(),
                    IdProgrammaFormativo = A.Id_Programma_Formativo.ToString(),
                    CodiceFiscale = A.Codice_Fiscale,
                    Cognome = A.Cognome,
                    Nome = A.Nome,
                    Norma = A.ProgrammaFormativo.NormeRiferimento.Nome,
                    NormaBreve = A.ProgrammaFormativo.NormeRiferimento.NomeBreve,
                    Titolo = A.ProgrammaFormativo.Titolo,
                    DtSuperamentoCorso = A.Dt_Superamento_corso,
                    DtScadenzaFormazione = A.Dt_Scadenza_Formazione,
                    Destinatario = A.ProgrammaFormativo.CodiceRuoloDestinazione,
                    GruppoAnimale = string.Join(",", A.ProgrammaFormativo.ProgrammaFormativoGruppoAnimale.Where(a =>a.Attivo).Select(ga => ga.CodiceGruppoAnimale)),
                    Aree = string.Join(",", A.ProgrammaFormativo.ProgrammaFormativoAreaPertinenza.Where(a =>a.Attivo).Select(ap => ap.CodRegione2))
                }).ToListAsync();

            foreach (var bean in a)
            {
                bean.DataScadenzaFormazione = bean.DtScadenzaFormazione.Value.ToString(GeneralUtils.FORMATO_DATA_ITALICA);
                bean.DataSuperamentoCorso = bean.DtSuperamentoCorso.Value.ToString(GeneralUtils.FORMATO_DATA_ITALICA);
                bean.Destinatario = listDestinatario.FirstOrDefault(d => d.Codice == bean.Destinatario)?.Valore;
                bean.Aree = AreeLabelConverter(bean.Aree, listAree);
                bean.GruppoAnimale = string.Join(", ",
                    bean.GruppoAnimale.Split(",").Select(ga =>
                        listGruppoAnimale.FirstOrDefault(d => d.Codice ==  ga)?.Valore));
            }

            Search = a;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error loading users");
        }
    }


}
