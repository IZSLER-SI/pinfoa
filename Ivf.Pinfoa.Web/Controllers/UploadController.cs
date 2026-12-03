using System.Globalization;
using System.Security.Claims;
using System.Text.RegularExpressions;
using CsvHelper;
using CsvHelper.Configuration;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.Bean;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ivf.Pinfoa.Web.Controllers;

/// <summary>
/// Upload e download degli allegati.
/// Upload: solo utenti autenticati. Download: pubblico solo per gli allegati collegati
/// a programmi formativi, edizioni e docenti (consultabili dal portale pubblico).
/// </summary>
[Authorize]
public partial class UploadController(IWebHostEnvironment environment, ILogger<UploadController> logger, PinfoaDbContext db) : Controller
{
    // Limite tecnico della richiesta: il limite applicativo è MAXDIMALL su DZ_CLASSIFICATION
    private const long LIMITE_RICHIESTA_BYTE = 20 * 1024 * 1024;

    [HttpPost("/upload/file/{uuid}")]
    [RequestSizeLimit(LIMITE_RICHIESTA_BYTE)]
    [RequestFormLimits(MultipartBodyLengthLimit = LIMITE_RICHIESTA_BYTE)]
    public IActionResult Single(IFormFile file, string uuid)
    {
        if (file == null || file.Length == 0)
            return BadRequest("File mancante");

        // uuid e nome file finiscono nel percorso: si accettano solo un GUID e un nome semplice.
        // Il nome non viene modificato perché il client compone ALLEGATI.ENDPOINT con lo stesso nome.
        if (!AllegatiFileUtils.IsUuidValido(uuid) || !AllegatiFileUtils.IsNomeFileValido(file.FileName))
        {
            logger.LogWarning("Upload rifiutato: uuid o nome file non validi");
            return BadRequest("Nome file non valido");
        }

        var estensioniAmmesse = db.DzClassification
            .Where(dz => dz.Codice == DzType.FORMATO_OK.ToString() && dz.Attivo && dz.Val1 != null)
            .Select(dz => dz.Val1!.ToUpper())
            .ToList();
        if (!estensioniAmmesse.Contains(AllegatiFileUtils.Estensione(file.FileName)))
        {
            logger.LogWarning("Upload rifiutato: estensione {Estensione} non ammessa", AllegatiFileUtils.Estensione(file.FileName));
            return BadRequest("Formato del file non ammesso");
        }

        var dimensioneMassima = db.DzClassification
            .Where(dz => dz.Codice == DzType.MAXDIMALL.ToString() && dz.Attivo)
            .OrderBy(dz => dz.Ordine)
            .Select(dz => dz.Val1)
            .FirstOrDefault();
        if (double.TryParse(dimensioneMassima, NumberStyles.Any, CultureInfo.InvariantCulture, out var maxByte)
            && file.Length > (long)maxByte)
        {
            logger.LogWarning("Upload rifiutato: dimensione {Dimensione} oltre il limite {Limite}", file.Length, (long)maxByte);
            return BadRequest("File troppo grande");
        }

        try
        {
            var baseDirectory = Path.Combine(AllegatiFileUtils.CartellaAllegati(environment.ContentRootPath), uuid);
            Directory.CreateDirectory(baseDirectory);

            var path = Path.Combine(baseDirectory, file.FileName);
            using (Stream fileStream = new FileStream(path, FileMode.Create)) {
                file.CopyTo(fileStream);
            }
            return StatusCode(200);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Errore nel salvataggio dell'allegato");
            return StatusCode(500, "Errore nel salvataggio del file");
        }
    }
    
    [HttpPost("/upload/programmaFormativo/{idEvento:int}/{uuid}/{userId}")]
    [RequestSizeLimit(LIMITE_RICHIESTA_BYTE)]
    [RequestFormLimits(MultipartBodyLengthLimit = LIMITE_RICHIESTA_BYTE)]
    public IActionResult Single(IFormFile file, int idEvento, string uuid, string userId)
    {
        // L'utente dell'ultimo aggiornamento è quello autenticato, non quello indicato nell'URL
        userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;
        logger.LogInformation("Upload CSV avviato - idEvento={IdEvento}, file={FileName}, size={Size} bytes", idEvento, file?.FileName, file?.Length);
        try
        {
            List<SoggettiFormatiCsv> soggettiFormati = [];
            using var reader = new StreamReader(file.OpenReadStream());
            
            var config = new CsvConfiguration(CultureInfo.CurrentCulture)
            {
                Delimiter = ";",
                HasHeaderRecord = false,
                Mode = CsvMode.NoEscape
            };
            logger.LogInformation("Parsing CSV con CultureInfo={Culture}, Delimiter=';', HasHeaderRecord=false", CultureInfo.CurrentCulture.Name);
            using var csv = new CsvReader(reader, config);
            csv.Context.RegisterClassMap<SoggettiFormatiCsvMap>();
            var records = csv.GetRecords<SoggettiFormatiCsv>().ToList();
            logger.LogInformation("Parsing CSV completato - {Count} record letti", records.Count);

            int anniDurata = ScadenzaFormazioneUtils.ANNI_VALIDITA_DEFAULT;
            var edizione = db.Edizioni.Include(e => e.ProgrammaFormativo).FirstOrDefault(x => x.IdEdizione == idEvento);
            if (edizione != null)
            {
                string? codRuolo = edizione.ProgrammaFormativo.CodiceRuoloDestinazione;
                anniDurata = ScadenzaFormazioneUtils.AnniValidita(db, codRuolo);
                logger.LogInformation("Edizione trovata - IdEdizione={IdEdizione}, CodiceRuoloDestinazione={CodRuolo}, AnniDurata={AnniDurata}", idEvento, codRuolo, anniDurata);
            }
            else
            {
                logger.LogWarning("Edizione non trovata per idEvento={IdEvento}, uso default AnniDurata={AnniDurata}", idEvento, anniDurata);
            }
            
            if (records.Count != 0)
            {
                var soggettiFormatiDaRimuovere = db.SoggettiFormati.Where(pf => pf.IdEdizione == idEvento && pf.Attivo).ToList();
                logger.LogInformation("Soggetti formati esistenti da disattivare: {Count}", soggettiFormatiDaRimuovere.Count);
                foreach (var soggetti in soggettiFormatiDaRimuovere)
                {
                    soggetti.Attivo = false;   
                }
                db.SaveChanges();
            }
            
            foreach (var record in records)
            {
                logger.LogDebug("Elaborazione record - Data={Data}", record.DataSuperamentoCorso);

                var soggetto = new SoggettiFormati
                {
                    CodiceFiscale = record.CodiceFiscale.ToUpper().Trim(),
                    Nome = record.Nome.ToUpper().Trim(),
                    Cognome = record.Cognome.ToUpper().Trim(),
                    DataSuperamentoCorso = record.DataSuperamentoCorso,
                    DataScadenzaFormazione = ScadenzaFormazioneUtils.CalcolaDataScadenza(record.DataSuperamentoCorso, anniDurata),
                    IdEdizione = idEvento,
                    DtInsertimento = DateTime.Now,
                    UtenteUltimoAggiornamento = userId
                };

                var exist = db.SoggettiFormati
                    .FirstOrDefault(pf => pf.IdEdizione == idEvento && pf.CodiceFiscale == record.CodiceFiscale && pf.Attivo);
                        
                if (exist != null)
                {
                    logger.LogWarning("Record duplicato ignorato: codice fiscale già presente per idEvento={IdEvento}", idEvento);
                    record.Esito = 0;
                    soggettiFormati.Add(record);
                }
                else
                {
                    var input = soggetto.CodiceFiscale;
                    var isMatch = CodiceFiscaleUtils.ControlloFormaleOk(input);
                    logger.LogDebug("Controllo formale CF: {Esito}", isMatch ? "OK" : "FALLITO");
                    var esito = false;
                    if (isMatch)
                    {
                        try
                        {
                            db.SoggettiFormati.Add(soggetto);
                            db.SaveChanges();
                            esito = true;
                            logger.LogDebug("Record salvato con successo");
                        }
                        catch (Exception dbEx)
                        {
                            logger.LogError(dbEx, "Errore salvataggio DB soggetto formato per idEvento={IdEvento}", idEvento);
                            esito = false;
                        }
                    }
                   
                    if (esito)
                    {
                        record.Esito = 1;
                        soggettiFormati.Add(record);
                    }
                    else
                    {
                        record.Esito = 0;
                        soggettiFormati.Add(record);
                    }
                }
            }

            logger.LogInformation("Upload completato - Inseriti={Inseriti}, NonInseriti={NonInseriti}", 
                soggettiFormati.Count(s => s.Esito == 1), soggettiFormati.Count(s => s.Esito == 0));
            return Ok(soggettiFormati);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Eccezione durante upload CSV per idEvento={IdEvento}: {ExType} - {Message}", idEvento, ex.GetType().Name, ex.Message);
            return Ok(null);
            //return StatusCode(500, ex.Message);
        }
    }
    
    [HttpPost("/upload/csv")]
    [RequestSizeLimit(LIMITE_RICHIESTA_BYTE)]
    [RequestFormLimits(MultipartBodyLengthLimit = LIMITE_RICHIESTA_BYTE)]
    public IActionResult Csv(IFormFile file)
    {
        try
        {
            var configuration = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                Delimiter = ";"
            };
            
            List<SoggettiFormatiBean> records;
            
            using (var reader = new StreamReader(file.OpenReadStream()))
            using (var csv = new CsvReader(reader, configuration))
            {
                records = csv.GetRecords<SoggettiFormatiBean>().ToList();
            }
            
            return Ok(records);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Errore nella lettura del CSV");
            return StatusCode(500, "Errore nella lettura del file");
        }
    }
    
    /// <summary>
    /// Download di un allegato. Il percorso arriva con '>' al posto di '/'.
    /// - deve restare nella cartella Allegati (niente path traversal);
    /// - utenti non autenticati: solo allegati attivi collegati a programma formativo, edizione o docente,
    ///   cioè i documenti mostrati dal portale pubblico (es. locandine). Esclusi ad es. i documenti di delega.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("/download/file/{filePath}")]
    public async Task<IActionResult> DownloadFile(string filePath)
    {
        filePath = filePath.Replace(">", "/");
        if (!AllegatiFileUtils.TryRisolviPercorso(environment.ContentRootPath, filePath, out var fullPath, out var endpoint))
        {
            logger.LogWarning("Download rifiutato: percorso fuori dalla cartella allegati");
            return NotFound();
        }

        if (User.Identity?.IsAuthenticated != true)
        {
            var pubblico = await db.Allegati.AnyAsync(a => a.Attivo
                && a.Endpoint != null
                && (a.Endpoint == endpoint || a.Endpoint.Replace("\\", "/") == endpoint)
                && (a.ProgrammaFormativo != null || a.Edizione != null || a.ProgrammaFormativoDocente != null));
            if (!pubblico)
            {
                return NotFound();
            }
        }

        if (!System.IO.File.Exists(fullPath))
        {
            return NotFound();
        }

        Response.Headers.XContentTypeOptions = "nosniff";
        return PhysicalFile(fullPath, "application/octet-stream", Path.GetFileName(fullPath));
    }
}