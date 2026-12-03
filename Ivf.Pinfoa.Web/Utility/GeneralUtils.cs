using System.Text.RegularExpressions;
using Ivf.Pinfoa.Web.Models.DTO;
using Microsoft.IdentityModel.Tokens;

namespace Ivf.Pinfoa.Web.Utility;

public class GeneralUtils
{
    /// <summary>Messaggio restituito ai chiamanti in caso di errore imprevisto: i dettagli vanno solo nel log.</summary>
    /// <summary>Nome della policy di rate limiting applicata ai login con password.</summary>
    public const string RATE_LIMIT_LOGIN = "login";

    public const string MESSAGGIO_ERRORE_INTERNO = "Errore interno, consultare il log applicativo";

    public static int ESITO_OK = 0;
    public static string ESITO_OK_S = "0";
    public static int VALIDATO = 9;
    public static int VALIDATO_SA = 8;
    public static int ARCHIVIATO = 8;
    public static int IN_DEFINIZIONE = 1;
    public static int DA_VALIDARE = 2;
    public static int IN_RATIFICA = 14;
    public static int CANCELLAZIONE_UFFICIO = 22;
    public static string ESITO_OK_MESSAGE = "Operazione effettuata con successo";
    public static string CODICECV = "ALTRO_ALL";
    public static string CODICEDOCUMENTOEDIZIONE = "ALTRO_ALL";
    public static string CODICEDOCUMENTOPF = "ALTRO_ALL";
    public static string PATHFOLDERALLEGATI = "Allegati";
    public static string CODICEPRESENTE = "INPRESENZA";
    public static string COD_ATTIVO_S = "1";
    public static string COD_DISATTIVO_S = "0";
    public static int COD_ATTIVO_I = 1;
    public static int COD_DISATTIVO_I = 0;
    public static int COD_EVENTO_GIA_VALIDATO = 2;
    public static string SYSTEM_ADMIN = "PINFOA_SYSTEM";
    public static string DZ_CODE_BLOCCO_INVIO = "BLOCKINVIO";
    // Credenziali API delle piattaforme esterne (VAL0 = id ente formatore)
    public static string DZ_CODE_APIKEY = "APIKEY";
    public static string MESSAGGIO_BLOCCO_PIATTAFORMA_ESTERNA = "Utente abilitato da piattaforma esterna. Impossibile creare evento formativo all'interno di PINFOA.";
    // Avviso mostrato all'utente al login (righe di DZ_CLASSIFICATION)
    public static string DZ_CODE_AVVISO_UTENTE = "AVVISOUSER";
    // Cookie marcatore scritto al login, consumato dal client per mostrare il popup una volta sola
    public static string COOKIE_AVVISO_PENDING = "PinfoaAvvisoPending";
    // Etichetta del link utile e titolo di ripiego del popup
    public static string LABEL_AVVISO_PINFOA = "Avviso da PINFOA";
    public static string FLAG_S = "S";
    public static int TOTALE_AREE_COMPETENZA = 21;
    public static string LABEL_NAZIONALE = "Nazionale";
    public static string SI_LABEL = "Sì";
    public static string NO_LABEL = "No";
    public static int[] STATI_VALIDATI = [VALIDATO_SA,VALIDATO];
    public static string BACK_HISTORY = "history.back";
    public static int NUM_GIORNI_VALIDAZIONA_AUTOMATICA = -30;
    public static int LENGTH_CF = 16;
    public static string FORMATO_DATA_ITALICA = "dd/MM/yyyy";
    public static string FORMATO_DATA_ORA_ITALICA = "dd/MM/yyyy HH:mm";
    public static string ITEM_ALL = "--";
    public static string OLD_LOGIN = "OldLogin";
    public static string TRUE_VALE = "TRUE";
    public static string DOMINIO_FITTIZIO = "@fitt.izsler.it";
    public static string EMAIL_REGEX = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
    
    public static string[] STATI_VALIDATI_STRING = [VALIDATO_SA.ToString(),VALIDATO.ToString()];
    public static int[] STATI_VALIDATI_INT = [VALIDATO_SA,VALIDATO];
    public static string[] STATI_FASE_1 = [IN_DEFINIZIONE.ToString(),DA_VALIDARE.ToString()];
    
    public static dzGenericDTO ELEMENTDEFAULTDROPDOWN = new ()
    {
        Codice = string.Empty,
        Valore = ITEM_ALL
    };
    
    public static dzGenericDTO CODICERESPONSABILE = new ()
    {
        Codice = "RESP_COORD",
        Valore = "Responsabile e coordinatore"
    };
    
    public static dzGenericDTO CODICEDOCENTE = new ()
    {
        Codice = "DOCENTE",
        Valore = "Docente"
    };
    
    public static dzGenericDTO ITEM_NAZIONALE = new ()
    {
        Codice = string.Empty,
        Valore = "Nazionale"
    };

    public static List<dzGenericDTO> ELEMENTSSTATOATTIVODROPDOWN =
    [
        new dzGenericDTO
        {
            Codice = string.Empty,
            Valore = ITEM_ALL
        },
        
        new dzGenericDTO
        {
            Codice = COD_ATTIVO_S,
            Valore = "Attivo"
        },
        
        new dzGenericDTO
        {
            Codice = COD_DISATTIVO_S,
            Valore = "Cessato"
        }
    ];
    
    public static List<dzGenericDTO> ELEMENTSSTATIISCRIZIONIDROPDOWN =
    [
        new dzGenericDTO
        {
            Codice = string.Empty,
            Valore = ITEM_ALL
        },
        
        new dzGenericDTO
        {
            Codice = "Iscritto",
            Valore = "Iscritto"
        },
        
        new dzGenericDTO
        {
            Codice = "Iscrizione in corso",
            Valore = "Iscrizione in corso"
        }
    ];
    
    public static string getValueFromList(List<dzGenericDTO> list, string code)
    {
        string value = string.Empty;
        dzGenericDTO row = new dzGenericDTO();
        if(!list.IsNullOrEmpty())
        {
            row = list.Where(a => a.Codice != null && a.Codice.ToUpper().Trim().Equals(code)).FirstOrDefault();
            if(row!=null)
            { 
                value = row.Valore;
            }
        }
        return value;
    }
    
    public static int getIntFromBool(bool valueBoolean)
    {
        return valueBoolean ? COD_ATTIVO_I : COD_DISATTIVO_I;
    }
    
    private static string toYyyyMmDd(DateTime? value)
    {
        return value.HasValue ? value.Value.ToString("yyyyMMdd") : string.Empty;
    }
    
    public static string getTimeString(DateTime dt)
    {
        return toYyyyMmDd(dt) + "_" + dt.Hour.ToString() + dt.Minute.ToString() + dt.Second.ToString();
    }
    
    public static string booleanToSiNo(bool valueBoolean)
    {
        return valueBoolean ? SI_LABEL : NO_LABEL;
    }
    
    public static bool GetStringToBoolConvert(string valueString)
    {
        return valueString.Length == 1 ? "1".Equals(valueString) : "TRUE".Equals(valueString.ToUpper());
    }
    
    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        return Regex.IsMatch(email, EMAIL_REGEX, RegexOptions.IgnoreCase);
    }

    public static bool IsValidEmailFormat(string email)
    {
        return IsValidEmail(email);
    }
}
