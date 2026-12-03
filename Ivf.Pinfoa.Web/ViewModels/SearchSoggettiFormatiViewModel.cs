using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.Bean;
using Ivf.Pinfoa.Web.Models.DTO;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class SearchSoggettiFormatiViewModel : BaseViewModel
{
    public Search<SoggettiFormatiBean> Search { get; set; } = new ();
    public bool ShowResults { get; set; }
    public List<dzGenericDTO> ListAree { get; set; }
    public List<dzGenericDTO> ListEntiFormatori { get; set; }

    public SearchSoggettiFormatiViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : base(db, jS, lf, cfg)
    {
        Search.Fields = new ();
        Search.Values = new();
        ListAree = GetAllDzGeneric(DzType.REGIONI_2, true);
        ListEntiFormatori = GetAllEntiFormatori(true);
    }

    public List<SoggettiFormatiBean> RicercaSoggettiFormati(SoggettiFormatiBean fields)
    {
        try
        {
            int idEnteFormatoreInt = 0;
            if (!string.IsNullOrEmpty(fields.IdEnteFormatore))
            {
                idEnteFormatoreInt = Convert.ToInt32(fields.IdEnteFormatore.Trim());
            }
            var listStatiInseriti = new List<int>();
            listStatiInseriti.Add(GeneralUtils.VALIDATO);
            listStatiInseriti.Add(GeneralUtils.VALIDATO_SA);
            
            var soggettiFormatiBeans = _dbContext.VSoggettiFormati.
                Include(VSG => VSG.ProgrammaFormativo).
                ThenInclude(PF => PF.ProgrammaFormativoAreaPertinenza.Where(PFAP => PFAP.Attivo)).
                Include(VSG => VSG.ProgrammaFormativo).
                ThenInclude(PF => PF.ProgrammaFormativoGruppoAnimale.Where(PFGA => PFGA.Attivo)).
                Include(VSG => VSG.ProgrammaFormativo).
                ThenInclude(PF => PF.NormeRiferimento).
                Where(V => 
                     (idEnteFormatoreInt == 0 || V.ProgrammaFormativo.IdEnteFormatore == idEnteFormatoreInt) 
                     && (string.IsNullOrEmpty(fields.IdNorma) || V.ProgrammaFormativo.IdNormaRiferimento.Equals(int.Parse(fields.IdNorma)))
                    && (string.IsNullOrEmpty(fields.Destinatario) || V.ProgrammaFormativo.CodiceRuoloDestinazione.Contains(fields.Destinatario))
                    && (string.IsNullOrEmpty(fields.GruppoAnimale) ||  V.ProgrammaFormativo.ProgrammaFormativoGruppoAnimale.Any(ga => ga.CodiceGruppoAnimale == fields.GruppoAnimale))
                && (string.IsNullOrEmpty(fields.Aree) || V.ProgrammaFormativo.ProgrammaFormativoAreaPertinenza.Any(AP => AP.CodRegione2 == fields.Aree && AP.Attivo))
                && (
                        string.IsNullOrEmpty(fields.CodiceFiscale) || fields.CodiceFiscale.Trim().ToUpper().Equals(V.Codice_Fiscale.Trim().ToUpper())
                         
                )).Select(A => new SoggettiFormatiBean()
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
                }).
                OrderByDescending(x => x.CodiceFiscale).ToList();
            
            var listDestinatario = GetAllDzGeneric(DzType.RUODESTFOR);
            var listGruppoAnimale = GetAllDzGeneric(DzType.GRPANIMALE);
            var listAree = GetAllDzGeneric(DzType.REGIONI_2);
            
            foreach (var bean in soggettiFormatiBeans)
            {
                bean.DataScadenzaFormazione = bean.DtScadenzaFormazione.Value.ToString(GeneralUtils.FORMATO_DATA_ITALICA);
                bean.DataSuperamentoCorso = bean.DtSuperamentoCorso.Value.ToString(GeneralUtils.FORMATO_DATA_ITALICA);
                bean.Destinatario = listDestinatario.FirstOrDefault(d => d.Codice == bean.Destinatario)?.Valore;
                bean.Aree = AreeLabelConverter(bean.Aree, listAree);
                bean.GruppoAnimale = string.Join(", ",
                    bean.GruppoAnimale.Split(",").Select(ga =>
                        listGruppoAnimale.FirstOrDefault(d => d.Codice ==  ga)?.Valore));
            }
            return soggettiFormatiBeans;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return [];
        }
    }
}
